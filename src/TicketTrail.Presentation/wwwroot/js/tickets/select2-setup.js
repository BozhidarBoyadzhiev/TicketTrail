$(document).ready(function() {
    console.log("Select2 script loaded on Read page");
    $('.users-select').select2({
        theme: 'bootstrap-5',
        width: '100%',
        placeholder: $('.users-select').data('search-placeholder'),
        language: {
            noResults: function () {
                return $('.users-select').data('search-notfound');
            }
        },
        allowClear: true,
        closeOnSelect: false,
        tags: false,
    }).on('change', function () {
        $('.select2-search__field').attr('placeholder', $('.users-select').data('search-placeholder') + '...');
    });
    
    const selectedValue = $('.users-select').val();

    if (selectedValue) {
        $('.users-select').val(selectedValue).trigger('change');
    }

});

function formatUser(user) {
    if (!user.id) return user.text;

    return $(`
        <div class="user-option d-flex align-items-center p-1">
            <div class="user-email">${user.text}</div>
        </div>
    `);
}

function formatUserSelection(user) {
    if (!user.id) return user.text;
    return user.text;
}

function customMatcher(params, data) {
    if ($.trim(params.term) === '') {
        return data;
    }

    if (typeof data.text === 'undefined') {
        return null;
    }

    if (data.text.toLowerCase().indexOf(params.term.toLowerCase()) > -1) {
        return data;
    }

    return null;
}