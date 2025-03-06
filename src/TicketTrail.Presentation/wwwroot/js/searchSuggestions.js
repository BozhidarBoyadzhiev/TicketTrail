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
        suggestionsHeader.innerHTML = `<i class="mdi mdi-magnify"></i> Searching for "<strong>${query}</strong>"...`;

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
            `;
            categoryElement.innerText = `${type}`;
            suggestionsContainer.appendChild(categoryElement);

            groupedSuggestions[type].forEach(suggestion => {
                createSuggestionItem(suggestion);
            });
        });

        suggestionsContainer.style.display = 'block';
    }

    function createSuggestionItem(suggestion) {
        const item = document.createElement('div');
        item.className = 'suggestion-item';
        item.style.cssText = `
            padding: 10px 15px;
            cursor: pointer;
            transition: background-color 0.15s ease;
            display: flex;
            align-items: center;
        `;

        item.addEventListener('mouseover', function() {
            this.style.backgroundColor = '#f5f8ff';
        });

        item.addEventListener('mouseout', function() {
            if (!this.classList.contains('active')) {
                this.style.backgroundColor = 'transparent';
            }
        });

        const iconElement = document.createElement('i');
        iconElement.style.cssText = `
            font-size: 1.25rem;
            margin-right: 12px;
            color: #4B49AC;
        `;

        switch (suggestion.type) {
            case 'Project':
                iconElement.className = 'mdi mdi-folder-outline';
                break;
            case 'Incident':
                iconElement.className = 'mdi mdi-alert-circle-outline';
                break;
            case 'Ticket':
                iconElement.className = 'mdi mdi-ticket-outline';
                break;
        }

        const contentContainer = document.createElement('div');
        contentContainer.style.cssText = `
            flex: 1;
        `;

        const valueElement = document.createElement('div');
        valueElement.className = 'suggestion-title';
        valueElement.style.cssText = `
            font-weight: 500;
            margin-bottom: 3px;
        `;

        const query = searchInput.value.trim();
        const lowerValue = suggestion.value.toLowerCase();
        const lowerQuery = query.toLowerCase();
        const index = lowerValue.indexOf(lowerQuery);

        if (index !== -1) {
            const before = suggestion.value.substring(0, index);
            const match = suggestion.value.substring(index, index + query.length);
            const after = suggestion.value.substring(index + query.length);
            valueElement.innerHTML = `${before}<strong style="color: #4B49AC">${match}</strong>${after}`;
        } else {
            valueElement.innerText = suggestion.value;
        }

        contentContainer.appendChild(valueElement);

        item.appendChild(iconElement);
        item.appendChild(contentContainer);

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

        suggestionsContainer.appendChild(item);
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
