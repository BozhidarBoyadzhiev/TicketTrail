document.addEventListener('DOMContentLoaded', () => {
    const notificationDropdown = document.getElementById('notificationDropdown');
    const notificationsContainer = document.getElementById('notificationsContainer');
    const allNotificationsModalBody = document.getElementById('allNotificationsModalBody');
    const allNotificationsLoading = document.getElementById('allNotificationsLoading');
    const notificationCountElement = document.getElementById('notificationCount');

    const bulgarianTranslations = {
        justNow: 'Преди малко',
        minutesAgo: (minutes) => `Преди ${minutes} минути`,
        hoursAgo: (hours) => `Преди ${hours} часа`,
        daysAgo: (days) => `Преди ${days} дни`,
        markAllAsRead: 'Маркирай всички като прочетени',
        noNotifications: 'Нямате нови известия',
        viewAll: 'Виж всички',
    };
    
    let page = 1;
    const pageSize = 10;
    let isLoading = false;
    let hasMoreNotifications = true;

    async function fetchNotifications() {
        try {
            const response = await fetch('/get-notifications');
            const data = await response.json();

            updateNotificationCount(data.unreadCount);

            renderDropdownNotifications(data.notifications);
        } catch (error) {
            console.error('Error fetching notifications:', error);
        }
    }

    function updateNotificationCount(count) {
        if (count > 0) {
            notificationCountElement.textContent = count;
            notificationCountElement.style.display = 'flex';
        } else {
            notificationCountElement.style.display = 'none';
        }
    }

    function renderDropdownNotifications(notifications) {
        if (notifications.length === 0) {
            notificationsContainer.innerHTML = `
                <div class="dropdown-item text-center text-muted py-3">
                    ${bulgarianTranslations.noNotifications}
                </div>
            `;
            return;
        }

        notificationsContainer.innerHTML = notifications.map(notification => `
            <a class="dropdown-item preview-item ${notification.isRead ? 'bg-light' : 'bg-white font-weight-bold'}" 
               data-notification-id="${notification.id}" 
               href="${notification.link}">
                <div class="preview-thumbnail">
                    <div class="preview-icon ${getNotificationColor(notification.type)}">
                        <i class="${getNotificationIcon(notification.type)} text-white"></i>
                    </div>
                </div>
                <div class="preview-item-content d-flex align-items-start flex-column justify-content-center">
                    <h6 class="preview-subject mb-1 ${notification.isRead ? 'text-muted' : 'text-dark'}">
                        ${notification.title}
                        ${!notification.isRead ? '<span class="badge bg-danger ms-2">Ново</span>' : ''}
                    </h6>
                    <p class="text-muted ellipsis mb-0">${notification.message}</p>
                    <small class="text-${notification.isRead ? 'muted' : 'primary'}">${formatTimeAgo(notification.createdAt)}</small>
                </div>
            </a>
        `).join('');

        attachNotificationClickHandlers();
    }

    async function fetchAllNotifications() {
        if (isLoading || !hasMoreNotifications) return;

        isLoading = true;
        allNotificationsLoading.style.display = 'block';

        try {
            const response = await fetch(`/get-all-notifications?page=${page}&pageSize=${pageSize}`);
            const data = await response.json();

            if (data.notifications.length < pageSize) {
                hasMoreNotifications = false;
            }

            const notificationsHtml = data.notifications.map(notification => `
                <div class="list-group-item list-group-item-action ${notification.isRead ? 'bg-light' : 'bg-white'}" 
                     data-notification-id="${notification.id}" style="height: 88px;">
                    <div class="mb-2 d-flex w-100 justify-content-between">
                        <h5 class="mb-1 ${notification.isRead ? 'text-muted' : 'text-dark'}">
                            ${notification.title}
                            ${!notification.isRead ? '<span class="badge bg-danger ms-2">Ново</span>' : ''}
                        </h5>
                        <small class="text-${notification.isRead ? 'muted' : 'primary'}">${formatTimeAgo(notification.createdAt)}</small>
                    </div>
                    <p style="margin-top: 1px" class="${notification.isRead ? 'text-muted' : ''}">${notification.message}</p>                 
                    <a href="${notification.link}" class="stretched-link"></a>
                </div>
            `).join('');

            if (page === 1) {
                allNotificationsModalBody.innerHTML = notificationsHtml;
            } else {
                allNotificationsModalBody.innerHTML += notificationsHtml;
            }

            attachNotificationClickHandlers();
            
            page++;
        } catch (error) {
            console.error('Error fetching all notifications:', error);
        } finally {
            isLoading = false;
            allNotificationsLoading.style.display = 'none';
        }
    }

    function handleInfiniteScroll() {
        const modalBody = allNotificationsModal.querySelector('.modal-body');

        if ((modalBody.scrollHeight - modalBody.scrollTop - modalBody.clientHeight) < 100) {
            fetchAllNotifications();
        }
    }

    document.getElementById('viewAllButton').addEventListener('click', () => {
        page = 1;
        hasMoreNotifications = true;
        allNotificationsModalBody.innerHTML = '';
        fetchAllNotifications();
    });

    allNotificationsModal.querySelector('.modal-body').addEventListener('scroll', handleInfiniteScroll);

    async function markNotificationAsRead(notificationId) {
        try {
            const response = await fetch('/mark-as-read', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(notificationId)
            });

            if (response.ok) {
                return true;
            }
            return false;
        } catch (error) {
            console.error('Error marking notification as read:', error);
            return false;
        }
    }

    async function markAllAsRead() {
        try {
            await fetch('/mark-all-read', { method: 'POST' });
            await fetchNotifications();
            page = 1;
            hasMoreNotifications = true;
            allNotificationsModalBody.innerHTML = '';
            fetchAllNotifications();
            location.reload();
        } catch (error) {
            console.error('Error marking all notifications as read:', error);
        }
    }


    function formatTimeAgo(dateString) {
        console.log(dateString)
        const notificationDate = new Date(dateString);
        const currentDate = new Date();

        const diffSeconds = Math.floor((currentDate - notificationDate) / 1000);

        if (diffSeconds < 30) return bulgarianTranslations.justNow;
        if (diffSeconds < 60) return bulgarianTranslations.justNow;
        if (diffSeconds < 3600) {
            const minutes = Math.floor(diffSeconds / 60);
            return bulgarianTranslations.minutesAgo(minutes);
        }
        if (diffSeconds < 86400) {
            const hours = Math.floor(diffSeconds / 3600);
            return bulgarianTranslations.hoursAgo(hours);
        }

        const days = Math.floor(diffSeconds / 86400);
        return bulgarianTranslations.daysAgo(days);
    }

    function attachNotificationClickHandlers() {
        document.querySelectorAll('.dropdown-item[data-notification-id]').forEach(item => {
            item.addEventListener('click', async (e) => {
                e.preventDefault(); // Prevent immediate navigation
                const notificationId = item.getAttribute('data-notification-id');
                const link = item.getAttribute('href');

                try {
                    // Mark as read first
                    await markNotificationAsRead(notificationId);

                    // Refresh notifications
                    await fetchNotifications();

                    // Navigate to the link
                    window.location.href = link;
                } catch (error) {
                    // If marking as read fails, still navigate
                    window.location.href = link;
                }
            });
        });

        // Similar handler for modal notifications
        document.querySelectorAll('#allNotificationsModalBody .list-group-item[data-notification-id]').forEach(item => {
            item.addEventListener('click', async (e) => {
                e.preventDefault(); // Prevent immediate navigation
                const notificationId = item.getAttribute('data-notification-id');
                const link = item.querySelector('.stretched-link').getAttribute('href');

                try {
                    // Mark as read first
                    await markNotificationAsRead(notificationId);

                    // Refresh notifications
                    await fetchNotifications();

                    // Navigate to the link
                    window.location.href = link;
                } catch (error) {
                    // If marking as read fails, still navigate
                    window.location.href = link;
                }
            });
        });
    }
    
    function getNotificationColor(type) {
        const colors = {
            'NewTicketCreated': 'bg-info',
            'TicketAssigned': 'bg-primary',
            'TicketStatusChanged': 'bg-success',
            'NewCommentAdded': 'bg-info',
            'TicketPriorityUpdated': 'bg-warning',
            'TicketDeadlineApproaching': 'bg-warning',
            'TicketCompleted': 'bg-success',
            'TicketReopened': 'bg-warning',
            'NewProjectCreated': 'bg-info',
            'RoleAssignmentChanged': 'bg-primary',
            'TicketBlocked': 'bg-danger',
            'TicketEscalated': 'bg-danger',
            'BugReported': 'bg-danger',
            'TestCaseAssigned': 'bg-primary',
            'TestCaseResultUpdated': 'bg-info',
            'LateTicketNotification': 'bg-danger',
            'TicketReassigned': 'bg-warning',
            'TicketCommentMentioned': 'bg-info'
        };
        return colors[type] || 'bg-primary';
    }

    function getNotificationIcon(type) {
        const icons = {
            'NewTicketCreated': 'mdi mdi-ticket-plus',
            'TicketAssigned': 'mdi mdi-account-check',
            'TicketStatusChanged': 'mdi mdi-swap-horizontal',
            'NewCommentAdded': 'mdi mdi-comment-text',
            'TicketPriorityUpdated': 'mdi mdi-flag',
            'TicketDeadlineApproaching': 'mdi mdi-clock-alert',
            'TicketCompleted': 'mdi mdi-check-circle',
            'TicketReopened': 'mdi mdi-restart',
            'NewProjectCreated': 'mdi mdi-folder-plus',
            'RoleAssignmentChanged': 'mdi mdi-account-convert',
            'TicketBlocked': 'mdi mdi-block-helper',
            'TicketEscalated': 'mdi mdi-arrow-up-bold',
            'BugReported': 'mdi mdi-bug',
            'TestCaseAssigned': 'mdi mdi-test-tube',
            'TestCaseResultUpdated': 'mdi mdi-clipboard-check',
            'LateTicketNotification': 'mdi mdi-alert',
            'TicketReassigned': 'mdi mdi-account-switch',
            'TicketCommentMentioned': 'mdi mdi-at'
        };
        return icons[type] || 'mdi mdi-bell';
    }

    window.markAllAsRead = markAllAsRead;

    fetchNotifications();

    document.getElementById('allNotificationsModal').addEventListener('scroll', (e) => {
        const { scrollTop, scrollHeight, clientHeight } = e.target;
        if (scrollTop + clientHeight >= scrollHeight - 100) {
            fetchAllNotifications();
        }
    });

    document.getElementById('viewAllButton').addEventListener('click', () => {
        page = 1;
        hasMoreNotifications = true;
        allNotificationsModalBody.innerHTML = '';
        fetchAllNotifications();
    });
});