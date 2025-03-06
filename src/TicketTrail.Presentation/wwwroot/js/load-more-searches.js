document.addEventListener("DOMContentLoaded", function () {
    const query = window.searchConfig.query;
    const pageSize = window.searchConfig.pageSize || 10;

    let page = 1;
    let isLoading = false;
    let hasAnyResults = false;
    const searchResults = document.getElementById("search-results");
    const loadingIndicator = document.getElementById("loading");
    const filterButtons = document.querySelectorAll('.filter-btn');

    let searchTypes = ["all", "projects", "incidents", "tickets"];
    let currentTypeIndex = 0;
    let currentFilter = window.searchConfig.type;

    if (window.searchInitialized) {
        return;
    }
    window.searchInitialized = true;

    filterButtons.forEach(button => {
        button.addEventListener('click', function() {
            const selectedType = this.getAttribute('data-type');

            if (selectedType === currentFilter) return;

            filterButtons.forEach(btn => btn.classList.remove('active'));
            this.classList.add('active');

            currentFilter = selectedType;
            resetSearch();
        });
    });

    function resetSearch() {
        searchResults.innerHTML = '';
        page = 1;
        currentTypeIndex = 0;
        hasAnyResults = false;

        loadMoreResults();
    }

    async function loadMoreResults() {
        if (isLoading || (currentFilter !== "all" && currentTypeIndex >= searchTypes.length)) return;
        isLoading = true;
        if (loadingIndicator) {
            loadingIndicator.style.display = "block";
        }

        try {
            let type;

            if (currentFilter === "all") {
                type = searchTypes[currentTypeIndex];
            } else {
                type = currentFilter;
            }

            const encodedQuery = encodeURIComponent(query);

            const response = await fetch(`/search?query=${encodedQuery}&page=${page}&pageSize=${pageSize}&type=${type}`, {
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });
            const html = await response.text();

            if (html.trim() === "") {
                if (currentFilter === "all") {
                    currentTypeIndex++;
                    page = 1;

                } else {
                    currentTypeIndex = searchTypes.length;
                }
                if (searchResults.innerHTML.trim() === "") {
                    document.getElementById("no-results-message").style.display = "block";
                }
            } else {
                const tempDiv = document.createElement('div');
                tempDiv.innerHTML = html.trim();

                const existingIds = new Set(Array.from(document.querySelectorAll('[id]')).map(el => el.id));

                tempDiv.querySelectorAll('[id]').forEach(el => {
                    if (existingIds.has(el.id)) {
                        el.removeAttribute('id');
                    }
                });

                searchResults.insertAdjacentHTML("beforeend", tempDiv.innerHTML);
                hasAnyResults = true;

                page++;
            }
        } catch (error) {
            console.error("Error fetching search results:", error);
        } finally {
            isLoading = false;
            if (loadingIndicator) {
                loadingIndicator.style.display = "none";
            }
        }
    }

    function handleScroll() {
        if (window.innerHeight + window.scrollY >= document.body.offsetHeight - 100) {
            loadMoreResults();
        }
    }

    window.addEventListener("scroll", handleScroll);

    if (searchResults.children.length === 0) {
        hasAnyResults = false;
        loadMoreResults();
    } else {
        hasAnyResults = true;
    }
});
