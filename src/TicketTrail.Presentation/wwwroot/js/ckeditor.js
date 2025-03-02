document.addEventListener("DOMContentLoaded", function () {
    ClassicEditor
        .create(document.querySelector('#description-editor'))
        .catch(error => {
            console.error(error);
        });

    ClassicEditor
        .create(document.querySelector('#root-cause-editor'))
        .catch(error => {
            console.error(error);
        });    
    
    ClassicEditor
        .create(document.querySelector('#resolution-editor'))
        .catch(error => {
            console.error(error);
        });
});
