function initCalendar(calendarData) {
    let currentDate = new Date();
    let currentMonth = currentDate.getMonth();
    let currentYear = currentDate.getFullYear();

    renderCalendar(currentMonth, currentYear);

    document.querySelector('.prev-month').addEventListener('click', function () {
        currentMonth--;
        if (currentMonth < 0) {
            currentMonth = 11;
            currentYear--;
        }
        renderCalendar(currentMonth, currentYear);
    });

    document.querySelector('.next-month').addEventListener('click', function () {
        currentMonth++;
        if (currentMonth > 11) {
            currentMonth = 0;
            currentYear++;
        }
        renderCalendar(currentMonth, currentYear);
    });

    function renderCalendar(month, year) {
        const monthNames = ["Януари", "Февруари", "Март", "Април", "Май", "Юни",
            "Юли", "Август", "Септември", "Октомври", "Ноември", "Декември"];
        document.querySelector('.month-display').textContent = `${monthNames[month]} ${year}`;

        const daysGrid = document.querySelector('.days-grid');
        daysGrid.innerHTML = '';

        const firstDay = new Date(year, month, 1).getDay();

        const lastDay = new Date(year, month + 1, 0).getDate();

        const prevMonthLastDay = new Date(year, month, 0).getDate();

        const totalCells = 42;

        for (let i = 0; i < firstDay; i++) {
            const dayNum = prevMonthLastDay - firstDay + i + 1;
            const prevMonth = month - 1 < 0 ? 11 : month - 1;
            const prevYear = prevMonth === 11 ? year - 1 : year;

            const day = createDayElement(dayNum, true);
            day.querySelector('.day-content').dataset.date = `${prevYear}-${prevMonth + 1}-${dayNum}`;
            daysGrid.appendChild(day);
        }
        for (let i = 1; i <= lastDay; i++) {
            const day = createDayElement(i, false);

            if (i === currentDate.getDate() && month === currentDate.getMonth() && year === currentDate.getFullYear()) {
                day.classList.add('today');
            }

            day.querySelector('.day-content').dataset.date = `${year}-${month + 1}-${i}`;
            daysGrid.appendChild(day);
        }

        const remainingCells = totalCells - (firstDay + lastDay);
        for (let i = 1; i <= remainingCells; i++) {
            const nextMonth = month + 1 > 11 ? 0 : month + 1;
            const nextYear = nextMonth === 0 ? year + 1 : year;

            const day = createDayElement(i, true);
            day.querySelector('.day-content').dataset.date = `${nextYear}-${nextMonth + 1}-${i}`;
            daysGrid.appendChild(day);
        }

        populateCalendarData(month, year);
    }

    function createDayElement(dayNumber, isInactive) {
        const day = document.createElement('div');
        day.className = isInactive ? 'calendar-day inactive' : 'calendar-day';

        day.innerHTML = `
            <div class="day-number">${dayNumber}</div>
            <div class="day-content"></div>
        `;

        return day;
    }

    function populateCalendarData(month, year) {
        if (!calendarData || !calendarData.length) return;

        const monthData = processCalendarData(month, year);
        populateCalendarEvents(monthData);
    }

    function processCalendarData(month, year) {
        const processedData = [];
        const daysData = {};

        calendarData.forEach(item => {
            if (item.createdOn) {
                const createdDate = new Date(item.createdOn);
                const dateKey = `${createdDate.getFullYear()}-${createdDate.getMonth() + 1}-${createdDate.getDate()}`;

                if (!daysData[dateKey]) {
                    daysData[dateKey] = {
                        date: createdDate,
                        incidentCount: 0,
                        createdTicketCount: 0, // Renamed to createdTicketCount
                        dueTicketCount: 0,     // Added dueTicketCount
                        incidents: [],
                        createdTickets: [],    // Renamed to createdTickets
                        dueTickets: []         // Added dueTickets
                    };
                }

                if (item.type === "Incident") {
                    daysData[dateKey].incidentCount++;
                    daysData[dateKey].incidents.push({
                        id: item.id || 0,
                        title: item.title,
                        status: item.status,
                        severity: item.severity,
                        projectName: item.projectName,
                        createdOn: createdDate
                    });
                } else if (item.type === "Ticket") {
                    daysData[dateKey].createdTicketCount++; // Changed to createdTicketCount
                    daysData[dateKey].createdTickets.push({ // Changed to createdTickets
                        id: item.id || 0,
                        title: item.title,
                        status: item.status,
                        priority: item.priority,
                        projectName: item.projectName,
                        incidentName: item.incidentName,
                        createdOn: createdDate,
                        dueTo: item.dueTo ? new Date(item.dueTo) : null,
                        isCreationDate: true // Flag to indicate this is a creation date entry
                    });
                }
            }

            if (item.type === "Ticket" && item.dueTo) {
                const dueDate = new Date(item.dueTo);
                const dateKey = `${dueDate.getFullYear()}-${dueDate.getMonth() + 1}-${dueDate.getDate()}`;

                if (!daysData[dateKey]) {
                    daysData[dateKey] = {
                        date: dueDate,
                        incidentCount: 0,
                        createdTicketCount: 0, // Changed name
                        dueTicketCount: 0,     // Added field
                        incidents: [],
                        createdTickets: [],    // Changed name
                        dueTickets: []         // Added field
                    };
                }

                const createdDate = item.createdOn ? new Date(item.createdOn) : null;
                const createdDateKey = createdDate ?
                    `${createdDate.getFullYear()}-${createdDate.getMonth() + 1}-${createdDate.getDate()}` : "";

                // Always track due tickets, regardless of whether they were created on the same day
                daysData[dateKey].dueTicketCount++;
                daysData[dateKey].dueTickets.push({
                    id: item.id || 0,
                    title: item.title,
                    status: item.status,
                    priority: item.priority,
                    createdOn: createdDate,
                    projectName: item.projectName,
                    incidentName: item.incidentName,
                    dueTo: dueDate,
                    isDueDate: true
                });
            }
        });

        Object.keys(daysData).forEach(key => {
            processedData.push(daysData[key]);
        });

        return processedData;
    }

    function populateCalendarEvents(data) {
        data.forEach(item => {
            const date = new Date(item.date);
            const year = date.getFullYear();
            const month = date.getMonth() + 1;
            const day = date.getDate();

            const dateKey = `${year}-${month}-${day}`;

            const dayContent = document.querySelector(`.day-content[data-date="${dateKey}"]`);

            if (dayContent) {
                if (item.incidentCount > 0) {
                    const incidentEl = document.createElement('div');
                    incidentEl.className = 'event-item incident-count';
                    incidentEl.innerHTML = `<span class="event-dot incident-dot"></span> ${item.incidentCount} Проблем${item.incidentCount > 1 ? 'и' : ''}`;
                    incidentEl.dataset.date = dateKey;
                    incidentEl.addEventListener('click', showEventDetails);
                    dayContent.appendChild(incidentEl);
                }

                if (item.createdTicketCount > 0) {
                    const ticketEl = document.createElement('div');
                    ticketEl.className = 'event-item created-ticket-count';
                    ticketEl.innerHTML = `<span class="event-dot created-ticket-dot"></span> ${item.createdTicketCount} Нова задача${item.createdTicketCount > 1 ? 'и' : ''}`;
                    ticketEl.dataset.date = dateKey;
                    ticketEl.addEventListener('click', showEventDetails);
                    dayContent.appendChild(ticketEl);
                }

                if (item.dueTicketCount > 0) {
                    const dueTicketEl = document.createElement('div');
                    dueTicketEl.className = 'event-item due-ticket-count';
                    dueTicketEl.innerHTML = `<span class="event-dot due-ticket-dot"></span> ${item.dueTicketCount} Краен срок ${item.dueTicketCount > 1 ? 'а' : ''}`;
                    dueTicketEl.dataset.date = dateKey;
                    dueTicketEl.addEventListener('click', showEventDetails);
                    dayContent.appendChild(dueTicketEl);
                }
            }
        });
    }

    function showEventDetails(e) {
        const dateKey = e.currentTarget.dataset.date;

        const dateData = findDateData(dateKey);
        if (dateData) {
            displayEventModal(dateKey, dateData);
        }
    }

    function findDateData(dateKey) {
        if (!calendarData || !calendarData.length) return null;

        const [year, month, day] = dateKey.split('-').map(num => parseInt(num));
        const targetDate = new Date(year, month - 1, day);

        const incidents = [];
        const createdTickets = [];
        const dueTickets = [];

        calendarData.forEach(item => {
            if (item.createdOn) {
                const createdDate = new Date(item.createdOn);

                if (isSameDay(createdDate, targetDate)) {
                    if (item.type === "Incident") {
                        incidents.push({
                            id: item.id || 0,
                            title: item.title,
                            status: item.status,
                            severity: item.severity,
                            projectName: item.projectName,
                            createdOn: createdDate
                        });
                    } else if (item.type === "Ticket") {
                        createdTickets.push({
                            id: item.id || 0,
                            title: item.title,
                            status: item.status,
                            priority: item.priority,
                            projectName: item.projectName,
                            incidentName: item.incidentName,
                            createdOn: createdDate,
                            dueTo: item.dueTo ? new Date(item.dueTo) : null,
                            isCreationDate: true
                        });
                    }
                }
            }

            if (item.type === "Ticket" && item.dueTo) {
                const dueDate = new Date(item.dueTo);

                if (isSameDay(dueDate, targetDate)) {
                    dueTickets.push({
                        id: item.id || 0,
                        title: item.title,
                        status: item.status,
                        priority: item.priority,
                        projectName: item.projectName,
                        incidentName: item.incidentName,
                        createdOn: item.createdOn ? new Date(item.createdOn) : null,
                        dueTo: dueDate,
                        isDueDate: true
                    });
                }
            }
        });

        return {
            incidents: incidents,
            createdTickets: createdTickets,
            dueTickets: dueTickets
        };
    }

    function isSameDay(date1, date2) {
        return date1.getFullYear() === date2.getFullYear() &&
            date1.getMonth() === date2.getMonth() &&
            date1.getDate() === date2.getDate();
    }

    function displayEventModal(dateStr, data) {
        
        const [year, month, day] = dateStr.split('-').map(num => parseInt(num));

        const date = new Date(year, month - 1, day);

        const formattedDate = date.toLocaleDateString('bg-BG', {
            weekday: 'long',
            year: 'numeric',
            month: 'long',
            day: 'numeric'
        });

        let modalContent = `<h6>${formattedDate[0].toUpperCase() + formattedDate.substring(1)}</h6><hr>`;

        if (data.incidents && data.incidents.length > 0) {
            let incidentLabel = (data.incidents.length === 1) ? 'Проблем' : 'Проблеми';
            modalContent += `<h6>${incidentLabel} (${data.incidents.length})</h6><ul class="list-unstyled">`;

            data.incidents.forEach(incident => {
                modalContent += `
                    <li>
                        <i class="mdi mdi-alert-circle-outline me-2"></i><a href="/${encodeURI(incident.projectName)}/incidents/view?incidentId=${incident.id}">${incident.title}</a>
                        <span data-bs-toggle="tooltip" data-bs-placement="top" title="Сериозност" class="badge badge-${getSeverityBadge(incident.severity)}">${incident.severity}</span>
                        <span data-bs-toggle="tooltip" data-bs-placement="top" title="Статус" class="badge badge-${getStatusBadge(incident.status)}">${incident.status}</span>
                    </li>
                `;
            });
            modalContent += `</ul>`;
        }

        if (data.createdTickets && data.createdTickets.length > 0) {

            let newTicketLabel = (data.incidents.length === 1) ? 'Нова задача' : 'Нови задачи';
            modalContent += `<h6>${newTicketLabel} (${data.createdTickets.length})</h6><ul class="list-unstyled">`;
            data.createdTickets.forEach(ticket => {
                modalContent += `
                    <li>
                        <i class="mdi mdi-ticket-outline me-2"></i><a href="${encodeURI(ticket.projectName)}/${encodeURI(ticket.incidentName)}/tickets/view?ticketId=${ticket.id}">${ticket.title}</a>
                        <span class="badge badge-${getPriorityBadge(ticket.priority)}">${ticket.priority}</span>
                        <span class="badge badge-${getStatusBadge(ticket.status)}">${ticket.status}</span>
                        <span class="badge badge-outline-info">Създадена</span>
                    </li>
                `;
            });
            modalContent += `</ul>`;
        }

        if (data.dueTickets && data.dueTickets.length > 0) {
            let dueTicketLabel = (data.dueTickets.length === 1) ? 'Задача с краен срок ' : 'Задачи с краен срок';
            modalContent += `<h6>${dueTicketLabel} (${data.dueTickets.length})</h6><ul class="list-unstyled">`;
            data.dueTickets.forEach(ticket => {
                modalContent += `
                    <li>
                        <i class="mdi mdi-timer-outline me-2"></i><a href="${encodeURI(ticket.projectName)}/${encodeURI(ticket.incidentName)}/tickets/view?ticketId=${ticket.id}">${ticket.title}</a>
                        <span class="badge badge-${getPriorityBadge(ticket.priority)}">${ticket.priority}</span>
                        <span class="badge badge-${getStatusBadge(ticket.status)}">${ticket.status}</span>
                        <span class="badge badge-outline-danger">Краен срок ${new Date(ticket.dueTo).toLocaleString('bg-BG', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })}</span>
                    </li>
                `;
            });
            modalContent += `</ul>`;
        }

        document.getElementById('eventDetails').innerHTML = modalContent;
        
        var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
        const modalDialog = document.querySelector('#eventModal .modal-dialog');
        if (modalDialog) {
            // Remove any existing size classes first (if needed)
            modalDialog.classList.remove('modal-lg', 'modal-xl');

            // Add a custom width that's just a bit larger than default
            modalDialog.style.maxWidth = '600px'; // Adjust this value as needed
            modalDialog.style.width = '95%'; // Keep it responsive
        }


        const modal = new bootstrap.Modal(document.getElementById('eventModal'));
        modal.show();
    }

    function closeModal() {
        const modal = document.getElementById('eventModal');
        modal.style.display = 'none';
        modal.classList.remove('show');
        document.body.classList.remove('modal-open');

        const backdrop = document.querySelector('.modal-backdrop');
        if (backdrop) {
            backdrop.remove();
        }
    }

    function getSeverityBadge(severity) {
        switch (severity?.toLowerCase()) {
            case 'критичен':
                return 'danger';
            case 'среден':
                return 'warning';
            case 'нисък':
                return 'success';
            default:
                return 'secondary';
        }
    }

    function getPriorityBadge(priority) {
        switch (priority?.toLowerCase()) {
            case 'висок':
                return 'danger';
            case 'среден':
                return 'warning';
            case 'нисък':
                return 'success';
            default:
                return 'secondary';
        }
    }

    function getStatusBadge(status) {
        switch (status?.toLowerCase()) {
            case 'отворен':
                return 'success';
            case 'в процес':
                return 'warning';
            case 'затворен':
                return 'danger';
            case 'отворена':
                return 'success';
            case 'затворена':
                return 'danger';
            default:
                return 'secondary';
        }
    }
}