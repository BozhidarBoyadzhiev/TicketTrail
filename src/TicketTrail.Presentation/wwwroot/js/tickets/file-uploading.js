document.addEventListener("DOMContentLoaded", function () {
    const imageModal = document.getElementById('imageModal');
    if (imageModal) {
        imageModal.addEventListener('show.bs.modal', function (event) {
            const trigger = event.relatedTarget;
            const src = trigger.getAttribute('data-src');
            const modalImage = document.getElementById('modalImage');
            modalImage.src = src;
        });
    }

    document.querySelectorAll('[id^="textModal-"]').forEach(modal => {
        modal.addEventListener('show.bs.modal', async function (event) {
            const trigger = event.relatedTarget;
            const fileUrl = trigger.closest('.col').querySelector('a[download]').href;
            const pre = this.querySelector('pre');

            try {
                const response = await fetch(fileUrl);
                const text = await response.text();
                pre.textContent = text;
            } catch (error) {
                pre.textContent = 'Error loading file content';
            }
        });
    });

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
                this.innerHTML = '<i class="bi bi-arrow-counterclockwise"></i> @Ticket.UndoDeleteAttachmentText';
            } else {
                input.value = '';
                container.style.opacity = '1';
                this.classList.remove('btn-warning');
                this.classList.add('btn-danger');
                this.innerHTML = '<i class="bi bi-trash"></i> @Ticket.DeleteAttachmentText';
            }
        });
    });
});