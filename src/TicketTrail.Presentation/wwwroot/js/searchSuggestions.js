document.addEventListener('DOMContentLoaded', function() {
    const searchInput = document.querySelector('.search-field input[name="query"]');
    const searchForm = document.querySelector('.search-field form');

    if (!searchInput) return;

    const suggestionsContainer = document.createElement('div');
    suggestionsContainer.className = 'search-suggestions';
    suggestionsContainer.style.cssText = `
        position: absolute;
        top: calc(100% + 5px);
        left: -10px;
        right: -10px;
        background: #fff;
        border-radius: 8px;
        max-height: 400px;
        overflow-y: auto;
        z-index: 1000;
        box-shadow: 0 10px 25px rgba(0,0,0,0.15);
        display: none;
        padding: 10px 0;
        transition: all 0.2s ease;
        border: 1px solid #eaeaea;
    `;
    searchForm.style.position = 'relative';
    searchForm.appendChild(suggestionsContainer);

    const suggestionsHeader = document.createElement('div');
    suggestionsHeader.className = 'suggestions-header';
    suggestionsHeader.style.cssText = `
        padding: 0 15px 10px;
        margin-bottom: 8px;
        border-bottom: 1px solid #eaeaea;
        font-weight: 500;
        color: #555;
        font-size: 0.85rem;
    `;
    suggestionsContainer.appendChild(suggestionsHeader);

    const noResults = document.createElement('div');
    noResults.className = 'no-results';
    noResults.style.cssText = `
        padding: 20px 15px;
        text-align: center;
        color: #777;
        font-style: italic;
        display: none;
    `;
    noResults.innerText = 'Няма намерени резултати';
    suggestionsContainer.appendChild(noResults);

    let debounceTimer;
    const debounceDelay = 300;

    searchInput.addEventListener('input', function() {
        const query = this.value.trim();

        clearTimeout(debounceTimer);

        if (query.length < 2) {
            suggestionsContainer.style.display = 'none';
            return;
        }

        suggestionsContainer.style.display = 'block';
        suggestionsHeader.innerHTML = `<i class="mdi mdi-magnify"></i> Търсене на "<strong>${query}</strong>"...`;

        debounceTimer = setTimeout(() => {
            fetchSuggestions(query);
        }, debounceDelay);
    });

    document.addEventListener('click', function(e) {
        if (!searchForm.contains(e.target)) {
            suggestionsContainer.style.display = 'none';
        }
    });

    async function fetchSuggestions(query) {
        try {
            const response = await fetch(`/suggestions?query=${encodeURIComponent(query)}`);
            if (!response.ok) throw new Error('Network response was not ok');

            const suggestions = await response.json();
            renderSuggestions(suggestions, query);
        } catch (error) {
            console.error('Error fetching suggestions:', error);
            suggestionsHeader.innerHTML = '<i class="mdi mdi-alert-circle"></i> Error loading suggestions';
        }
    }

    function renderSuggestions(suggestions, query) {
        Array.from(suggestionsContainer.querySelectorAll('.suggestion-item, .suggestion-category')).forEach(el => el.remove());

        if (suggestions.length === 0) {
            suggestionsHeader.innerHTML = `<i class="mdi mdi-magnify"></i> Резултати за "<strong>${query}</strong>"`;
            noResults.style.display = 'block';
            return;
        }

        noResults.style.display = 'none';
        suggestionsHeader.innerHTML = `<i class="mdi mdi-magnify"></i> Резултати за "<strong>${query}</strong>"`;

        const groupedSuggestions = {
            Project: [],
            Incident: [],
            Ticket: []
        };

        suggestions.forEach(suggestion => {
            if (groupedSuggestions[suggestion.type]) {
                groupedSuggestions[suggestion.type].push(suggestion);
            }
        });

        Object.keys(groupedSuggestions).forEach(type => {
            if (groupedSuggestions[type].length === 0) return;

            const categoryElement = document.createElement('div');
            categoryElement.className = 'suggestion-category';
            categoryElement.style.cssText = `
                padding: 8px 15px 5px;
                color: #666;
                font-size: 0.75rem;
                font-weight: 600;
                text-transform: uppercase;
                letter-spacing: 0.5px;
                margin-top: 5px;
            `;

            var bulgarianTranslations
            switch (type) {
                case 'Project':
                    bulgarianTranslations = 'Проект';
                    break;
                case 'Incident':
                    bulgarianTranslations = 'Проблем';
                    break;
                case 'Ticket':
                    bulgarianTranslations = 'Задача';
                    break;
            }

            categoryElement.innerText = `${bulgarianTranslations}`;
            suggestionsContainer.appendChild(categoryElement);

            const listGroup = document.createElement('div');
            listGroup.className = 'list-group';
            listGroup.style.cssText = `
                margin-left: 10px;
                margin-right: 10px;
            `;
            suggestionsContainer.appendChild(listGroup);

            groupedSuggestions[type].forEach(suggestion => {
                createSuggestionItem(suggestion, listGroup);
            });
        });

        suggestionsContainer.style.display = 'block';
    }

    function createSuggestionItem(suggestion, listGroup) {
        const item = document.createElement('div');
        item.className = 'suggestion-item list-group-item list-group-item-action p-0 border rounded mb-2 shadow-sm';
        item.style.cssText = `
            cursor: pointer;
            transition: background-color 0.15s ease;
            display: block;
            padding: 0;
            border-radius: 4px;
            overflow: hidden;
        `;

        // Create the flex container for the item content
        const flexContainer = document.createElement('div');
        flexContainer.className = 'd-flex align-items-center';
        flexContainer.style.cssText = `
            display: flex;
            align-items: center;
        `;

        // Create the icon container
        const iconContainer = document.createElement('div');
        iconContainer.style.cssText = `
            padding: 0.5rem;
            display: flex;
            align-items: center;
            justify-content: center;
            width: 50px;
            height: 50px;
        `;

        // Create the icon element
        const iconElement = document.createElement('i');
        iconElement.style.cssText = `
            font-size: 1.5rem;
        `;

        // Set icon class and color based on suggestion type
        switch (suggestion.type) {
            case 'Project':
                iconElement.className = 'mdi mdi-folder-outline';
                iconElement.style.color = 'var(--bs-primary, #0d6efd)';
                iconContainer.className = 'text-primary';
                break;
            case 'Incident':
                iconElement.className = 'mdi mdi-alert-circle-outline';
                iconElement.style.color = 'var(--bs-danger, #dc3545)';
                iconContainer.className = 'text-danger';
                break;
            case 'Ticket':
                iconElement.className = 'mdi mdi-ticket-outline';
                iconElement.style.color = 'var(--bs-success, #198754)';
                iconContainer.className = 'text-success';
                break;
        }

        iconContainer.appendChild(iconElement);
        flexContainer.appendChild(iconContainer);

        // Create the content container
        const contentContainer = document.createElement('div');
        contentContainer.style.cssText = `
            padding: 0.5rem;
            flex-grow: 1;
        `;

        // Create the title element
        const titleElement = document.createElement('div');
        titleElement.className = 'mb-1';
        titleElement.style.cssText = `
            margin-bottom: 0.1rem;
            font-size: 0.9rem;
            font-weight: 500;
        `;

        // Highlight matching text in title
        const query = searchInput.value.trim();
        const lowerValue = suggestion.value.toLowerCase();
        const lowerQuery = query.toLowerCase();
        const index = lowerValue.indexOf(lowerQuery);

        if (index !== -1) {
            const before = suggestion.value.substring(0, index);
            const match = suggestion.value.substring(index, index + query.length);
            const after = suggestion.value.substring(index + query.length);
            titleElement.innerHTML = `${before}<strong>${match}</strong>${after}`;
        } else {
            titleElement.innerText = suggestion.value;
        }

        // Create the description element (optional - can be removed if too tall)
        const descElement = document.createElement('div');
        descElement.className = 'text-muted';
        descElement.style.cssText = `
            font-size: 0.75rem;
            color: #6c757d;
            white-space: nowrap;
            overflow: hidden;
            text-overflow: ellipsis;
            max-width: 200px;
        `;
        descElement.innerText = suggestion.description || 'No description available';

        contentContainer.appendChild(titleElement);
        contentContainer.appendChild(descElement);
        flexContainer.appendChild(contentContainer);
        
        item.appendChild(flexContainer);

        item.addEventListener('mouseover', function() {
            this.style.backgroundColor = '#f8f9fa';
        });

        item.addEventListener('mouseout', function() {
            if (!this.classList.contains('active')) {
                this.style.backgroundColor = '';
            }
        });

        item.addEventListener('click', function() {
            searchInput.value = suggestion.value;
            suggestionsContainer.style.display = 'none';

            let url;
            switch (suggestion.type) {
                case 'Project':
                    url = `/projects/view?projectId=${suggestion.id}`;
                    break;
                case 'Incident':
                    url = `/${encodeURIComponent(suggestion.projectname)}/incidents/view?&incidentId=${suggestion.id}`;
                    break;
                case 'Ticket':
                    url = `/${encodeURIComponent(suggestion.projectname)}/${encodeURIComponent(suggestion.incidentname)}/tickets/view?&ticketId=${suggestion.id}`;
                    break;
                default:
                    searchForm.submit();
                    return;
            }

            window.location.href = url;
        });

        listGroup.appendChild(item);
    }

    searchInput.addEventListener('keydown', function(e) {
        if (suggestionsContainer.style.display !== 'block') return;

        const items = suggestionsContainer.querySelectorAll('.suggestion-item');
        if (items.length === 0) return;

        const active = suggestionsContainer.querySelector('.suggestion-item.active');

        if (e.key === 'Enter' && active) {
            e.preventDefault();
            active.click();
        } else if (e.key === 'Escape') {
            suggestionsContainer.style.display = 'none';
        }
    });

    const style = document.createElement('style');
    style.textContent = `
        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(-10px); }
            to { opacity: 1; transform: translateY(0); }
        }
        
        .search-suggestions {
            animation: fadeIn 0.2s ease-out;
        }
    `;
    document.head.appendChild(style);
});