function confirmDelete(event, message, title, confirmButtonText, cancelButtonText) {
    event.preventDefault();

    Swal.fire({
        title: title,
        text: message,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: confirmButtonText,
        cancelButtonText: cancelButtonText,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33'
    }).then((result) => {
        if (result.isConfirmed) {
            event.target.closest("form").submit();
        }
    });

    return false;
}
function confirmMarkigForReview(event, message, title, confirmButtonText, cancelButtonText) {
    event.preventDefault();

    Swal.fire({
        title: title,
        text: message,
        icon: 'warning',
        showCancelButton: true,
        confirmButtonText: confirmButtonText,
        cancelButtonText: cancelButtonText,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33'
    }).then((result) => {
        if (result.isConfirmed) {
            event.target.closest("form").submit();
        }
    });

    return false;
}
