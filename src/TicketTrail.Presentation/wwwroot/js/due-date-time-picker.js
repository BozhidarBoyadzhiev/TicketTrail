document.addEventListener('DOMContentLoaded', function() {
    const dateInput = document.getElementById("dueTo-datetime");
    const isUpdateForm = document.querySelector('form[asp-action="Update"]') !== null;

    flatpickr("#dueTo-datetime", {
        enableTime: true,
        dateFormat: "Y-m-d H:i",
        altInput: true,
        altFormat: "d/m/Y в H:i",
        time_24hr: true,
        locale: "bg",
        minDate: new Date().toISOString().split('T')[0],
        position: "above",
        allowInput: true,
        onReady: function(selectedDates, dateStr, instance) {
            const initialValue = instance.input.getAttribute('value');

            if (initialValue && initialValue.trim() !== '') {
                try {
                    const date = new Date(initialValue);

                    if (!isNaN(date.getTime())) {
                        instance.setDate(date, true);
                    } else {
                        if (!isUpdateForm) {
                            const now = new Date();
                            instance.setDate(now, true);
                        }
                    }
                } catch (e) {
                    if (!isUpdateForm) {
                        const now = new Date();
                        instance.setDate(now, true);
                    }
                }
            } else if (!isUpdateForm) {
                const now = new Date();
                instance.setDate(now, true);
            }
        }
    });
});