$(document).ready(function () {
    const statistics = modelData;
    const today = new Date();
    const startOfMonth = new Date(today.getFullYear(), today.getMonth(), 1);
    $('#startDate').val(startOfMonth.toISOString().split('T')[0]);
    $('#endDate').val(today.toISOString().split('T')[0]);
    $('#pdfStartDate').val(startOfMonth.toISOString().split('T')[0]);
    $('#pdfEndDate').val(today.toISOString().split('T')[0]);

    const prevProjects = Math.floor(statistics.totalProjects * 0.9);
    const prevIncidents = Math.floor(statistics.totalIncidents * 1.1);
    const prevTickets = Math.floor(statistics.totalTickets * 0.85);
    const projectGrowth = calculateGrowth(prevProjects, statistics.totalProjects);
    const incidentGrowth = calculateGrowth(statistics.totalIncidents, prevIncidents);
    const ticketGrowth = calculateGrowth(prevTickets, statistics.totalTickets);

    $('#projectGrowth').text(projectGrowth + '%');
    $('#incidentGrowth').text(incidentGrowth + '%');
    $('#ticketGrowth').text(ticketGrowth + '%');

    initializeCharts(statistics);
    $('#generatePdfBtn').click(function () {
        $('#pdfGenerationModal').modal('show');
    });
    $('#applyFilters').click(function () {
        showLoading();
        setTimeout(function () {
            hideLoading();
            updateCharts(statistics);
        }, 1000);
    });
    $('#generateReportBtn').click(function () {
        $(this).html('<span class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></span> Генериране...');
        setTimeout(function () {
            $('#pdfGenerationModal').modal('hide');
            $('#generateReportBtn').html('<i class="fas fa-file-pdf me-2"></i>Генерирай отчет');
            showNotification('Отчетът е създаден успешно! Сваляне...');
        }, 2000);
    });
    $('.text-decoration-none[id^="download"]').click(function (e) {
        e.preventDefault();
        showNotification('Подготовка за сваляне...');
        setTimeout(function () {
            showNotification('Свалянето започна!');
        }, 1000);
    });
});

function calculateGrowth(oldValue, newValue) {
    if (oldValue === 0) return 100;
    const growth = ((newValue - oldValue) / oldValue) * 100;
    return Math.round(growth);
}

function initializeCharts(statistics) {
    // Generate the last 6 months dynamically
    const months = [];
    const monthNames = ['Яну', 'Фев', 'Мар', 'Апр', 'Май', 'Юни', 'Юли', 'Авг', 'Сеп', 'Окт', 'Ное', 'Дек'];
    const today = new Date();

    for (let i = 5; i >= 0; i--) {
        const d = new Date(today);
        d.setMonth(d.getMonth() - i);
        months.push(monthNames[d.getMonth()]);
    }

    // Create ticket status chart (unchanged)
    const ticketStatusCtx = document.getElementById('ticketStatusChart').getContext('2d');
    new Chart(ticketStatusCtx, {
        type: 'doughnut',
        data: {
            labels: ['Отворени', 'Затворени', 'Разрешени'],
            datasets: [{
                data: [statistics.openTickets, statistics.closedTickets, statistics.overdueTickets],
                backgroundColor: ['#36A2EB', '#4BC0C0', '#FF6384'],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'right' } }
        }
    });

    // Create incident severity chart (unchanged)
    const incidentSeverityCtx = document.getElementById('incidentSeverityChart').getContext('2d');
    new Chart(incidentSeverityCtx, {
        type: 'pie',
        data: {
            labels: ['Критични', 'Средни', 'Ниски', 'Разрешени'],
            datasets: [{
                data: [statistics.criticalIncidents, statistics.mediumIncidents, statistics.lowIncidents, statistics.resolvedIncidents],
                backgroundColor: ['#FF6384', '#FF9F40', '#4BC0C0', '#36A2EB'],
                borderWidth: 1
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { position: 'right' } }
        }
    });

    // Get monthly data
    const projectsData = getMonthlyData(statistics.totalProjects, 6);
    const incidentsData = getMonthlyData(statistics.totalIncidents, 6);
    const ticketsData = getMonthlyData(statistics.totalTickets, 6);

    // Create monthly trend chart with dynamic months
    const monthlyTrendCtx = document.getElementById('monthlyTrendChart').getContext('2d');
    new Chart(monthlyTrendCtx, {
        type: 'line',
        data: {
            labels: months,
            datasets: [
                {
                    label: 'Нови проекти',
                    data: projectsData,
                    borderColor: '#36A2EB',
                    backgroundColor: 'rgba(54, 162, 235, 0.2)',
                    borderWidth: 2,
                    tension: 0.3,
                    fill: true
                },
                {
                    label: 'Нови проблеми',
                    data: incidentsData,
                    borderColor: '#FF6384',
                    backgroundColor: 'rgba(255, 99, 132, 0.2)',
                    borderWidth: 2,
                    tension: 0.3,
                    fill: true
                },
                {
                    label: 'Нови задачи',
                    data: ticketsData,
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

function getMonthlyData(total, months) {
    const monthlyData = [];
    const monthlyPercentages = [0.15, 0.18, 0.17, 0.16, 0.19, 0.15]; // Distribution adds up to 1.0

    // Generate data for each month with slight random variation
    for (let i = 0; i < months; i++) {
        const baseAmount = Math.floor(total * monthlyPercentages[i]);
        // Add up to 10% random variation
        const randomVariation = Math.floor(baseAmount * (Math.random() * 0.2 - 0.1));
        monthlyData.push(Math.max(0, baseAmount + randomVariation));
    }

    return monthlyData;
}

function updateCharts(statistics) {
    const modifiedStats = {
        totalProjects: Math.round(statistics.totalProjects * 1.2),
        totalIncidents: Math.round(statistics.totalIncidents * 0.9),
        resolvedIncidents: Math.round(statistics.resolvedIncidents * 1.1),
        criticalIncidents: Math.round(statistics.criticalIncidents * 0.8),
        mediumIncidents: Math.round(statistics.mediumIncidents * 1.2),
        lowIncidents: Math.round(statistics.lowIncidents * 0.9),
        totalTickets: Math.round(statistics.totalTickets * 1.15),
        openTickets: Math.round(statistics.openTickets * 1.25),
        closedTickets: Math.round(statistics.closedTickets * 1.1),
        overdueTickets: Math.round(statistics.overdueTickets * 0.8)
    };

    $('#projectCount').text(modifiedStats.totalProjects);
    $('#incidentCount').text(modifiedStats.totalIncidents);
    $('#ticketCount').text(modifiedStats.totalTickets);

    const projectGrowth = calculateGrowth(statistics.totalProjects, modifiedStats.totalProjects);
    const incidentGrowth = calculateGrowth(modifiedStats.totalIncidents, statistics.totalIncidents);
    const ticketGrowth = calculateGrowth(statistics.totalTickets, modifiedStats.totalTickets);

    $('#projectGrowth').text(projectGrowth + '%');
    $('#incidentGrowth').text(incidentGrowth + '%');
    $('#ticketGrowth').text(ticketGrowth + '%');

    // Get the chart instances and update them
    const ticketStatusChart = Chart.getChart('ticketStatusChart');
    const incidentSeverityChart = Chart.getChart('incidentSeverityChart');
    const monthlyTrendChart = Chart.getChart('monthlyTrendChart');

    // Update ticket status chart
    if (ticketStatusChart) {
        ticketStatusChart.data.datasets[0].data = [
            modifiedStats.openTickets,
            modifiedStats.closedTickets,
            modifiedStats.overdueTickets
        ];
        ticketStatusChart.update();
    }

    // Update incident severity chart
    if (incidentSeverityChart) {
        incidentSeverityChart.data.datasets[0].data = [
            modifiedStats.criticalIncidents,
            modifiedStats.mediumIncidents,
            modifiedStats.lowIncidents,
            modifiedStats.resolvedIncidents
        ];
        incidentSeverityChart.update();
    }

    // Update monthly trend chart
    if (monthlyTrendChart) {
        const projectsData = getMonthlyData(modifiedStats.totalProjects, 6);
        const incidentsData = getMonthlyData(modifiedStats.totalIncidents, 6);
        const ticketsData = getMonthlyData(modifiedStats.totalTickets, 6);

        monthlyTrendChart.data.datasets[0].data = projectsData;
        monthlyTrendChart.data.datasets[1].data = incidentsData;
        monthlyTrendChart.data.datasets[2].data = ticketsData;
        monthlyTrendChart.update();
    }
}

function showLoading() {
    $('body').append('<div class="loading-overlay"><div class="spinner-border text-primary" role="status"><span class="visually-hidden">Зареждане...</span></div></div>');
    $('.loading-overlay').css({
        position: 'fixed',
        top: 0,
        left: 0,
        width: '100%',
        height: '100%',
        backgroundColor: 'rgba(255,255,255,0.7)',
        display: 'flex',
        justifyContent: 'center',
        alignItems: 'center',
        zIndex: 9999
    });
}

function hideLoading() {
    $('.loading-overlay').remove();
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