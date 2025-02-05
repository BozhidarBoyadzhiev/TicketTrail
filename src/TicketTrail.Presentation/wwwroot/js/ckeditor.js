document.addEventListener("DOMContentLoaded", function () {
    ClassicEditor
        .create(document.querySelector('#description-editor'))
        .catch(error => {
            console.error(error);
        });
});
