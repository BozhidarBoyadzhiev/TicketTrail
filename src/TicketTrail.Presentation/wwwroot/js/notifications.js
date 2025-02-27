
let notificationInterval;

function loadNotifications() {
    fetch('/get-notifications')
        .then(response => response.json())
        .then(data => {
            updateNotificationDropdown(data.notifications);
            updateUnreadCount(data.unreadCount);
        })
        .catch(error => console.error('Error loading notifications:', error));
}

function updateNotificationDropdown(notifications) {
    const container = document.getElementById('notificationsContainer');
    if (!container) return console.error('Notification container not found!');

    if (notifications.length === 0) {
        container.innerHTML = '<p class="text-center text-muted p-2">Няма нови известия</p>';
        return;
    }

    let notificationsList = '';
    notifications.forEach(notification => {
        notificationsList += `
            <a class="dropdown-item preview-item ${notification.isRead ? 'read' : ''}" 
               href="${notification.link}"
               onclick="markAsRead(event, '${notification.id}')">
                <div class="preview-thumbnail">
                    <div class="preview-icon ${getNotificationColor(notification.type)}">
                        <i class="${getNotificationIcon(notification.type)}"></i>
                    </div>
                </div>
                <div class="preview-item-content d-flex align-items-start flex-column justify-content-center">
                    <h6 class="preview-subject font-weight-normal mb-1">
                        ${notification.title} 
                        ${notification.isRead ? '' : '<span class="unread-badge">Ново</span>'}
                    </h6>
                    <p class="text-gray ellipsis mb-0">${notification.message}</p>
                </div>
            </a>
            <div class="dropdown-divider"></div>
        `;
    });

    container.innerHTML = notificationsList;
}


function loadAllNotifications() {
    const modalBody = document.getElementById("allNotificationsModalBody");
    const loadingIndicator = document.getElementById("allNotificationsLoading");

    loadingIndicator.style.display = "block";
    modalBody.innerHTML = "";

    fetch('/get-all-notifications')
        .then(response => response.json())
        .then(data => {
            loadingIndicator.style.display = "none";
            updateAllNotificationsModal(data.notifications);
        })
        .catch(error => {
            loadingIndicator.style.display = "none";
            console.error('Error loading all notifications:', error);
        });
}


function updateAllNotificationsModal(notifications) {
    const modalBody = document.getElementById("allNotificationsModalBody");

    if (notifications.length === 0) {
        modalBody.innerHTML = '<p class="text-center text-muted p-2">No notifications found.</p>';
        return;
    }

    modalBody.innerHTML = notifications.map(notification => `
        <a href="${notification.link}" class="list-group-item list-group-item-action ${notification.isRead ? 'read' : ''}" 
           onclick="markAsRead(event, '${notification.id}')">
            <div class="d-flex justify-content-between">
                <div>
                    <strong>
                        ${notification.title} на 
                        ${new Date(notification.createdAt).toLocaleDateString('bg-BG', { day: '2-digit', month: '2-digit', year: 'numeric' })} 
                        в 
                        ${new Date(notification.createdAt).toLocaleTimeString('bg-BG', { hour: '2-digit', minute: '2-digit' })}
                    </strong>
                    <p class="text-muted small mb-0">${notification.message}</p>
                </div>
                ${notification.isRead ? '' : '<span class="badge bg-danger">Не прочетено</span>'}
            </div>
        </a>
    `).join('');
}


function updateUnreadCount(count) {
    const badge = document.getElementById('notificationCount');
    if (!badge) return console.error('Notification badge element not found!');

    if (count > 0) {
        badge.textContent = count;
        badge.style.display = 'flex';
    } else {
        badge.style.display = 'none';
    }
}
function markAsRead(event, notificationId) {
    event.preventDefault();

    const notificationElement = event.target.closest('.dropdown-item, .list-group-item');
    const notificationLink = notificationElement.getAttribute('href');

    fetch('/mark-as-read', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-Requested-With': 'XMLHttpRequest'
        },
        body: JSON.stringify(notificationId)
    }).then(response => {
        if (response.ok) {
            notificationElement.classList.add('read');
            window.location.href = notificationLink;
        }
    }).catch(error => console.error('Error marking notification as read:', error));
}

function markAllAsRead() {
    fetch('/mark-all-read', {
        method: 'POST',
        headers: { 'X-Requested-With': 'XMLHttpRequest' }
    }).then(() => {
        loadNotifications();
        location.reload();
    }).catch(error => console.error('Error marking all notifications as read:', error));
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

document.addEventListener('DOMContentLoaded', () => {
    loadNotifications();
    if (!notificationInterval) {
        notificationInterval = setInterval(loadNotifications, 30000);
    }

    const viewAllButton = document.getElementById('viewAllButton');
    if (viewAllButton) {
        viewAllButton.addEventListener('click', () => {
            loadAllNotifications();
        });
    }
});