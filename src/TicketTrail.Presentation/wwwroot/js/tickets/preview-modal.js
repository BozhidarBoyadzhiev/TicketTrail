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
});
