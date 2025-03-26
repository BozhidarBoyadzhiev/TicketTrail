function isValidFileName(fileName) {
    const fileNameRegex = /^[a-zA-Z0-9]([a-zA-Z0-9\s_-]*[a-zA-Z0-9])?$/;

    if (!fileName) return false;
    if (fileName.length > 255) return false;

    const invalidChars = /[<>:"/\\|?*]/;
    if (invalidChars.test(fileName)) return false;

    return fileNameRegex.test(fileName);
}

$(document).ready(function () {
    if (localStorage.getItem('scrollToBottom') === 'true') {
        setTimeout(function() {
            window.scrollTo(0, document.body.scrollHeight);
        }, 100);

        localStorage.removeItem('scrollToBottom');
    }
    const statistics = modelData;
    const today = new Date();
    const twoDaysAhead = new Date(today);
    twoDaysAhead.setDate(twoDaysAhead.getDate() + 2);

    const startDateValue = $('#CreatedAfter').val() || new Date(today.getFullYear(), today.getMonth() - 1, 1).toISOString().split('T')[0];
    const endDateValue = $('#CreatedBefore').val() || twoDaysAhead.toISOString().split('T')[0];

    $('input[name="CreatedAfter"]').val(startDateValue);
    $('input[name="CreatedBefore"]').val(endDateValue);

    $('#pdfStartDate').val(startDateValue);
    $('#pdfEndDate').val(endDateValue);

    initializeCharts(statistics);

    $('#generatePdfBtn').click(function () {
        $('#pdfGenerationModal').modal('show');
    });

    $('#clearFiltersBtn').click(function() {
        $('select[name="EntityType"]').val('');
        $('select[name="Status"]').val('');
        $('input[name="CreatedAfter"]').val('');
        $('input[name="CreatedBefore"]').val('');
        $(this).closest('form').submit();
    });

    $('#pdfGenerationForm').submit(function(e) {
        e.preventDefault();
        localStorage.setItem('scrollToBottom', 'true');

        $('.validation-summary').remove();
        $('.is-invalid').removeClass('is-invalid');

        const reportName = $('#reportName').val().trim();
        const isAnyCheckboxChecked = $('input[type="checkbox"][name^="Include"]').is(':checked');

        let isValid = true;
        let errorMessages = [];

        if (!reportName) {
            isValid = false;
            errorMessages.push('Въведете име на отчета');
            $('#reportName').addClass('is-invalid');
        } else if (!isValidFileName(reportName)) {
            isValid = false;
            errorMessages.push('Невалидно име на файл. Използвайте букви, цифри, интервали, долни черти и тирета.');
            $('#reportName').addClass('is-invalid');
        } else {
            $('#reportName').removeClass('is-invalid');
        }

        if (!isAnyCheckboxChecked) {
            isValid = false;
            errorMessages.push('Изберете поне една секция от секциите');
            $('.card-body .form-check-input').addClass('is-invalid');
        } else {
            $('.card-body .form-check-input').removeClass('is-invalid');
        }

        if (!isValid) {
            const errorHtml = '<i class="fa fa-exclamation-circle me-2"></i>' + errorMessages.join('<br><i class="fa fa-exclamation-circle me-2"></i>');

            if ($('.validation-summary').length === 0) {
                $('<div class="alert alert-danger validation-summary mt-3"></div>')
                    .html(errorHtml)
                    .prependTo('.modal-body');
            } else {
                $('.validation-summary').html(errorHtml);
            }

            return false;
        }

        const entityType = $('select[name="EntityType"]').val();
        const status = $('select[name="Status"]').val();
        const createdAfter = $('input[name="CreatedAfter"]').val();
        const createdBefore = $('input[name="CreatedBefore"]').val();

        $('#pdfGenerationForm').append(`<input type="hidden" name="EntityType" value="${entityType}">`);
        $('#pdfGenerationForm').append(`<input type="hidden" name="Status" value="${status}">`);
        $('#pdfGenerationForm').append(`<input type="hidden" name="CreatedAfter" value="${createdAfter}">`);
        $('#pdfGenerationForm').append(`<input type="hidden" name="CreatedBefore" value="${createdBefore}">`);

        $('#generateReportBtn').html('<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span> Генериране...');
        
        this.submit();
        setTimeout(function() {
            $('#pdfGenerationModal').modal('hide');
            $('#generateReportBtn').html('<i class="fas fa-file-pdf me-2"></i>Генерирай отчет');
            showNotification('Отчетът е създаден успешно!');
            $('#pdfGenerationForm')[0].reset();
            $('.validation-summary').remove();
            $('.is-invalid').removeClass('is-invalid');
        }, 500);
    });

    $('#pdfGenerationModal').on('shown.bs.modal', function() {
        $(this).find('.modal-content').css({
            'max-height': '90vh',
            'overflow': 'hidden'
        });

        $(this).find('.modal-body').css({
            'max-height': 'calc(90vh - 120px)',
            'overflow-y': 'auto',
            'padding': '20px'
        });

        $(this).find('.modal-footer').css({
            'border-top': '1px solid #dee2e6',
            'padding': '5px',
            'display': 'flex',
            'justify-content': 'flex-end',
            'flex-wrap': 'wrap',
            'gap': '10px'
        });

        $(this).find('.modal-footer button').css({
            'margin': '0',
            'white-space': 'nowrap'
        });
    });

    $('.form-check').css({
        'margin-bottom': '12px'
    });
});

function initializeCharts(statistics) {
    const months = statistics.months || [];
    if (months.length === 0) {
        const monthNames = ['Яну', 'Фев', 'Мар', 'Апр', 'Май', 'Юни', 'Юли', 'Авг', 'Сеп', 'Окт', 'Ное', 'Дек'];
        const today = new Date();

        for (let i = 5; i >= 0; i--) {
            const d = new Date(today);
            d.setMonth(d.getMonth() - i);
            months.push(monthNames[d.getMonth()]);
        }
    }

    const ticketStatusCtx = document.getElementById('ticketStatusChart').getContext('2d');
    new Chart(ticketStatusCtx, {
        type: 'doughnut',
        data: {
            labels: ['Завършени', 'В процес', 'Просрочени'],
            datasets: [{
                data: [statistics.finishedTickets, statistics.inProgressTickets, statistics.overdueTickets],
                backgroundColor: ['#4BC0C0', '#F2A354', '#FF6384'],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'right' } }
        }
    });

    const incidentSeverityCtx = document.getElementById('incidentSeverityChart').getContext('2d');
    new Chart(incidentSeverityCtx, {
        type: 'pie',
        data: {
            labels: ['Ниски', 'Средни', 'Критични', 'Разрешени'],
            datasets: [{
                data: [statistics.lowIncidents, statistics.mediumIncidents, statistics.criticalIncidents, statistics.resolvedIncidents],
                backgroundColor: ['#5ECBCD', '#F2A354', '#F47C7C', '#4A9FF9'],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'right' } }
        }
    });

    let projectsData, incidentsData, ticketsData;

    if (statistics.monthlyProjects && Array.isArray(statistics.monthlyProjects)) {
        projectsData = statistics.monthlyProjects;
    } else {
        projectsData = getActualMonthlyData(statistics.totalProjects);
    }

    if (statistics.monthlyIncidents && Array.isArray(statistics.monthlyIncidents)) {
        incidentsData = statistics.monthlyIncidents;
    } else {
        incidentsData = getActualMonthlyData(statistics.totalIncidents);
    }

    if (statistics.monthlyTickets && Array.isArray(statistics.monthlyTickets)) {
        ticketsData = statistics.monthlyTickets;
    } else {
        ticketsData = getActualMonthlyData(statistics.totalTickets);
    }

    const monthlyTrendCtx = document.getElementById('monthlyTrendChart').getContext('2d');
    new Chart(monthlyTrendCtx, {
        type: 'line',
        data: {
            labels: months,
            datasets: [
                {
                    label: 'Нови проекти',
                    data: statistics.monthlyProjects || getActualMonthlyData(statistics.totalProjects),
                    borderColor: '#36A2EB',
                    backgroundColor: 'rgba(54, 162, 235, 0.2)',
                    borderWidth: 2,
                    tension: 0.3,
                    fill: true
                },
                {
                    label: 'Нови проблеми',
                    data: statistics.monthlyIncidents || getActualMonthlyData(statistics.totalIncidents),
                    borderColor: '#FF6384',
                    backgroundColor: 'rgba(255, 99, 132, 0.2)',
                    borderWidth: 2,
                    tension: 0.3,
                    fill: true
                },
                {
                    label: 'Нови задачи',
                    data: statistics.monthlyTickets || getActualMonthlyData(statistics.totalTickets),
                    borderColor: '#4BC0C0',
                    backgroundColor: 'rgba(75, 192, 192, 0.2)',
                    borderWidth: 2,
                    tension: 0.3,
                    fill: true
                }
            ]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: { y: { beginAtZero: true } }
        }
    });
}

function getActualMonthlyData(total) {
    if (modelData) {
        if (modelData.monthlyProjects && arguments.callee.caller.name.includes('project')) {
            return modelData.monthlyProjects;
        }
        if (modelData.monthlyIncidents && arguments.callee.caller.name.includes('incident')) {
            return modelData.monthlyIncidents;
        }
        if (modelData.monthlyTickets && arguments.callee.caller.name.includes('ticket')) {
            return modelData.monthlyTickets;
        }
    }

    const monthlyData = [];
    const monthlyDistribution = [0.14, 0.16, 0.18, 0.19, 0.17, 0.16];

    let accounted = 0;
    for (let i = 0; i < 5; i++) {
        const monthValue = Math.round(total * monthlyDistribution[i]);
        monthlyData.push(monthValue);
        accounted += monthValue;
    }

    monthlyData.push(total - accounted);

    return monthlyData;
}
function showNotification(message) {
    const notification = $('<div class="notification">' + message + '</div>');
    $('body').append(notification);
    notification.css({
        position: 'fixed',
        bottom: '20px',
        right: '20px',
        backgroundColor: 'var(--bs-primary)',
        color: 'white',
        padding: '15px 25px',
        borderRadius: '5px',
        boxShadow: '0 4px 8px rgba(0,0,0,0.1)',
        zIndex: 9999,
        opacity: 0
    });
    notification.animate({ opacity: 1 }, 300);
    setTimeout(() => {
        notification.animate({ opacity: 0 }, 300, () => notification.remove());
    }, 3000);
}