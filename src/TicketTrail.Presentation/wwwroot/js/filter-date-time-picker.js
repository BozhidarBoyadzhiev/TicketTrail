document.addEventListener('DOMContentLoaded', function() {
    const clearFiltersBtn = document.getElementById('clearFiltersBtn');
    const clearFiltersBtnReport = document.getElementById('clearFiltersBtnReport');

    clearFiltersBtn.addEventListener('click', function(e) {
        e.preventDefault();

        const inputs = document.querySelectorAll('form select, form input:not([type="hidden"])');

        inputs.forEach(function(input) {
            if (input.tagName === 'SELECT') {
                input.selectedIndex = 0;
            } else {
                input.value = '';
            }
        });
    });

    clearFiltersBtnReport.addEventListener('click', function(e) {
        e.preventDefault();

        const inputs = document.querySelectorAll('form select, form input:not([type="hidden"])');

        inputs.forEach(function(input) {
            if (input.tagName === 'SELECT') {
                input.selectedIndex = 0;
            } else {
                input.value = '';
            }
        });
    });
});

document.addEventListener('DOMContentLoaded', function() {
    const dateConfig = {
        dateFormat: "Y-m-d",
        altInput: true,
        altFormat: "d/m/Y",
        locale: "bg",
        position: "above",
        allowInput: true
    };
    
    function initializeDatePickers(afterSelector, beforeSelector) {
        const afterInput = document.querySelector(afterSelector);
        const beforeInput = document.querySelector(beforeSelector);

        if (!afterInput || !beforeInput) return;

        const afterPicker = flatpickr(afterInput, {
            ...dateConfig,
            onChange: function(selectedDates) {
                if (selectedDates[0]) {
                    beforePicker.set('minDate', selectedDates[0]);
                }
            }
        });

        const beforePicker = flatpickr(beforeInput, {
            ...dateConfig,
            onChange: function(selectedDates) {
                if (selectedDates[0]) {
                    afterPicker.set('maxDate', selectedDates[0]);
                }
            }
        });

        if (afterInput.value) {
            beforePicker.set('minDate', afterInput.value);
        }
        if (beforeInput.value) {
            afterPicker.set('maxDate', beforeInput.value);
        }

        return { afterPicker, beforePicker };
    }
    
    initializeDatePickers("input[name='CreatedAfter']:not([type='hidden'])", "input[name='CreatedBefore']:not([type='hidden'])");
    initializeDatePickers("input[name='ResolvedAfter']", "input[name='ResolvedBefore']");
    initializeDatePickers("input[name='DueAfter']", "input[name='DueBefore']");
    initializeDatePickers("input[name='UpdateAfter']", "input[name='UpdateBefore']");
    initializeDatePickers("input[name='ReportAfter']", "input[name='ReportBefore']");
    initializeDatePickers("input[name='DateRangeAfter']", "input[name='DateRangeBefore']");
    initializeDatePickers("input[name='DateRangeStart']", "input[name='DateRangeEnd']");
});