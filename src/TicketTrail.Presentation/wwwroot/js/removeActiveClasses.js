document.addEventListener('DOMContentLoaded', () => {
    const sidebar = document.querySelector('#sidebar');

    if (sidebar) {
        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                if (mutation.type === 'attributes' || mutation.type === 'childList') {
                    const activeElements = sidebar.querySelectorAll('.active');
                    activeElements.forEach((element) => element.classList.remove('active'));
                }
            });
        });
        
        observer.observe(sidebar, {
            attributes: true,
            childList: true,
            subtree: true
        });
    }
});