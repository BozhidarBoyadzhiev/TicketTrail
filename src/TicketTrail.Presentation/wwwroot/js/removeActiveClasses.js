document.addEventListener('DOMContentLoaded', () => {
    const sidebar = document.querySelector('#sidebar');

    if (sidebar) {
        const collapseElements = sidebar.querySelectorAll('.collapse');
        collapseElements.forEach(collapse => {
            collapse.classList.remove('show');
        });

        const observer = new MutationObserver((mutations) => {
            mutations.forEach((mutation) => {
                if (mutation.type === 'attributes' || mutation.type === 'childList') {
                    const activeElements = sidebar.querySelectorAll('.active');
                    activeElements.forEach((element) => element.classList.remove('active'));

                    const collapseElements = sidebar.querySelectorAll('.collapse.show');
                    collapseElements.forEach(collapse => {
                        if (!collapse.dataset.userOpened) {
                            collapse.classList.remove('show');
                        }
                    });
                }
            });
        });

        const toggleButtons = sidebar.querySelectorAll('[data-bs-toggle="collapse"]');
        toggleButtons.forEach(button => {
            button.addEventListener('click', (e) => {
                const targetId = button.getAttribute('href') || button.dataset.bsTarget;
                const target = document.querySelector(targetId);
                if (target) {
                    if (target.classList.contains('show')) {
                        target.dataset.userOpened = false;
                    } else {
                        target.dataset.userOpened = true;
                    }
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