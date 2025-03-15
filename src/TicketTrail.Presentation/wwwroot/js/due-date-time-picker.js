document.addEventListener('DOMContentLoaded', function() {
    flatpickr("#dueTo-datetime", {
        enableTime: true,
        dateFormat: "d/m/Y в H:i",
        time_24hr: true,
        locale: "bg",
        minDate: '@DateTime.Now.ToString("yyyy-MM-dd")',
        defaultDate: new Date(),
        position: "above",
        allowInput: true,
        onReady: function(selectedDates, dateStr, instance) {
            const initialValue = instance.input.getAttribute('value');
            if (initialValue) {
                const date = new Date(initialValue);
                if (!isNaN(date.getTime())) {
                    instance.setDate(date, true);
                } else {
                    instance.setDate(new Date(), true);
                }
            }
        }
    });
});