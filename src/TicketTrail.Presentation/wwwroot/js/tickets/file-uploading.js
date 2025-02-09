document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll('.delete-attachment').forEach(button => {
        button.addEventListener('click', function() {
            const container = this.closest('.col');
            const input = container.querySelector('.attachment-to-delete');
            const filePath = this.getAttribute('data-file-path');

            if (input.value === '') {
                input.value = filePath;
                container.style.opacity = '0.5';
                this.classList.remove('btn-danger');
                this.classList.add('btn-warning');
                this.innerHTML = '<i class="bi bi-arrow-counterclockwise"></i> Отмени изтриването';
            } else {
                input.value = '';
                container.style.opacity = '1';
                this.classList.remove('btn-warning');
                this.classList.add('btn-danger');
                this.innerHTML = '<i class="bi bi-trash"></i> Изтрий';
            }
        });
    });
});