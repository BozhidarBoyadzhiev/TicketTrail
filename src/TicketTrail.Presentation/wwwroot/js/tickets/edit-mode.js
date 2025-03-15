document.addEventListener("DOMContentLoaded", function () {
    const commentBox = document.getElementById("commentBox");
    const hiddenContent = document.getElementById("hiddenContent");

    function updatePlaceholder() {
        if (commentBox && commentBox.innerText.trim() === "") {
            commentBox.classList.add("empty");
        } else if (commentBox) {
            commentBox.classList.remove("empty");
        }
    }

    if (commentBox) {
        commentBox.addEventListener("input", function () {
            let content = commentBox.innerHTML;

            const emailPattern = /(@)([\w.-]+@[\w.-]+\.\w+)/g;
            content = content.replace(emailPattern, (_, atSymbol, email) => {
                return `<span class="mention"><span class="at-symbol">${atSymbol}</span><span class="email-text">${email}</span></span>`;
            });

            commentBox.innerHTML = content;
            placeCaretAtEnd(commentBox);

            if (hiddenContent) {
                hiddenContent.value = commentBox.innerText.replace(/\u00A0/g, " ");
            }

            updatePlaceholder();
        });

        commentBox.addEventListener("keydown", function (e) {
            if (e.key === " ") {
                commentBox.innerHTML = commentBox.innerText;
                placeCaretAtEnd(commentBox);
            }
        });

        commentBox.addEventListener("focus", updatePlaceholder);
        commentBox.addEventListener("blur", updatePlaceholder);

        updatePlaceholder();
    }

    function placeCaretAtEnd(el) {
        el.focus();
        const range = document.createRange();
        const selection = window.getSelection();
        range.selectNodeContents(el);
        range.collapse(false);
        selection.removeAllRanges();
        selection.addRange(range);
    }

    const toggleEditMode = document.getElementById('toggleEditMode');
    const saveChangesBtn = document.getElementById('saveChanges');
    const cancelEditBtn = document.getElementById('cancelEdit');
    const titleEl = document.getElementById('ticket-title');
    const descriptionEl = document.getElementById('ticket-description');
    const statusBadge = document.querySelector('.ticket-status-badge');
    const priorityBadge = document.querySelector('.ticket-priority-badge');
    const assignedUsersList = document.querySelector('.assigned-users-list');
    const editAssignedUsers = document.getElementById('edit-assigned-users');
    const editAttachments = document.getElementById('edit-attachments');
    const dueDateInput = document.getElementById('dueTo-datetime');
    const dueDateDisplay = document.getElementById('due-date-display');
    let flatpickrInstance = null;

    let originalValues = {
        title: titleEl?.innerText || '',
        description: descriptionEl?.innerHTML || '',
        status: statusBadge?.innerText || '',
        priority: priorityBadge?.innerText || '',
        assignedUsers: Array.from(document.querySelectorAll('.assigned-user span')).map(span => span.innerText)
    };

    let editorInstance = null;
    let select2Instance = null;

    function initializeFlatpickr() {
        if (!dueDateInput) return;

        if (flatpickrInstance) {
            flatpickrInstance.destroy();
        }

        const displayDateText = dueDateDisplay ? dueDateDisplay.textContent.trim() : '';

        flatpickrInstance = flatpickr(dueDateInput, {
            enableTime: true,
            dateFormat: "Y-m-d H:i",
            altInput: true,
            altFormat: "d/m/Y в H:i",
            time_24hr: true,
            locale: "bg",
            minDate: new Date().toISOString().split('T')[0],
            position: "above",
            allowInput: true,
            onReady: function(selectedDates, dateStr, instance) {
                if (instance.altInput) {
                    instance.altInput.style.maxWidth = '150px';
                }

                const inputValue = instance.input.value;

                if (inputValue && inputValue.trim() !== '') {
                    try {
                        instance.setDate(inputValue, false, instance.config.dateFormat);
                    } catch (e) {
                        console.error('Error parsing input date:', e);
                    }
                }
                else if (displayDateText && displayDateText !== '') {
                    try {
                        const parsedDate = parseDisplayDate(displayDateText);
                        if (parsedDate && !isNaN(parsedDate.getTime())) {
                            instance.setDate(parsedDate, false);
                        }
                    } catch (e) {
                        console.error('Error parsing display date:', e);
                    }
                }
            }
        });
    }

    function decodeHtmlEntities(text) {
        const textArea = document.createElement('textarea');
        textArea.innerHTML = text;
        return textArea.value;
    }

    function createStatusSelect(currentStatus) {
        const options = window.ticketData?.statusOptions || {
            open: 'Отворен',
            inProgress: 'В процес',
            closed: 'Затворен'
        };

        const decodedOptions = {
            open: decodeHtmlEntities(options.open),
            inProgress: decodeHtmlEntities(options.inProgress),
            closed: decodeHtmlEntities(options.closed)
        };

        const decodedCurrentStatus = decodeHtmlEntities(currentStatus).trim();

        return `
    <select id="status-select" class="form-select form-select-sm">
        <option value="${decodedOptions.open}" ${decodedCurrentStatus === decodedOptions.open ? 'selected' : ''}>
            ${decodedOptions.open}
        </option>
        <option value="${decodedOptions.inProgress}" ${decodedCurrentStatus === decodedOptions.inProgress ? 'selected' : ''}>
            ${decodedOptions.inProgress}
        </option>
        <option value="${decodedOptions.closed}" ${decodedCurrentStatus === decodedOptions.closed ? 'selected' : ''}>
            ${decodedOptions.closed}
        </option>
    </select>
    `;
    }

    function createPrioritySelect(currentPriority) {
        const options = window.ticketData?.priorityOptions || {
            low: 'Нисък',
            medium: 'Среден',
            high: 'Висок'
        };

        const decodedOptions = {
            low: decodeHtmlEntities(options.low),
            medium: decodeHtmlEntities(options.medium),
            high: decodeHtmlEntities(options.high)
        };

        const decodedCurrentPriority = decodeHtmlEntities(currentPriority).trim();

        return `
    <select id="priority-select" class="form-select form-select-sm">
        <option value="${decodedOptions.low}" ${decodedCurrentPriority === decodedOptions.low ? 'selected' : ''}>
            ${decodedOptions.low}
        </option>
        <option value="${decodedOptions.medium}" ${decodedCurrentPriority === decodedOptions.medium ? 'selected' : ''}>
            ${decodedOptions.medium}
        </option>
        <option value="${decodedOptions.high}" ${decodedCurrentPriority === decodedOptions.high ? 'selected' : ''}>
            ${decodedOptions.high}
        </option>
    </select>
    `;
    }

    function initializeSelect2() {
        select2Instance = $('.users-select').select2({
            theme: 'bootstrap-5',
            width: '100%',
            placeholder: $('.users-select').data('search-placeholder'),
            language: {
                noResults: function () {
                    return $('.users-select').data('search-notfound');
                }
            },
            allowClear: true,
            closeOnSelect: false,
            tags: false
        }).on('change', function () {
            $('.select2-search__field').attr('placeholder', $('.users-select').data('search-placeholder') + '...');
        });

        const selectedValue = $('.users-select').val();

        if (selectedValue) {
            $('.users-select').val(selectedValue).trigger('change');
        }

        const currentUsers = originalValues.assignedUsers;
        const selectElement = document.getElementById('assigned-users-select');

        if (window.availableUsers && selectElement) {
            window.availableUsers.forEach(user => {
                const option = new Option(user.text, user.value, false, currentUsers.includes(user.text));
                selectElement.appendChild(option);
            });
        }

        select2Instance.val(currentUsers).trigger('change');
    }

    function enableEditMode() {
        if (!titleEl || !descriptionEl || !statusBadge || !priorityBadge) {
            console.error('Required elements not found');
            return;
        }

        titleEl.contentEditable = true;
        descriptionEl.contentEditable = true;

        if (editAttachments) {
            editAttachments.style.display = 'block';
        }

        titleEl.classList.add('border', 'border-primary', 'p-2', 'rounded');
        descriptionEl.classList.add('border', 'border-primary', 'p-2', 'rounded');

        statusBadge.innerHTML = createStatusSelect(originalValues.status);
        priorityBadge.innerHTML = createPrioritySelect(originalValues.priority);

        if (assignedUsersList && editAssignedUsers) {
            assignedUsersList.style.display = 'none';
            editAssignedUsers.style.display = 'block';
            initializeSelect2();
        }

        toggleEditMode.style.display = 'none';
        document.getElementById('editModeButtons').style.display = 'block';

        if (dueDateInput && dueDateDisplay) {
            dueDateDisplay.style.display = 'none';
            dueDateInput.style.display = 'block';
            initializeFlatpickr();
        }

        ClassicEditor.create(descriptionEl)
            .then(editor => {
                editorInstance = editor;
            })
            .catch(error => {
                console.error('Editor initialization error:', error);
            });
    }

    function resetEditMode() {
        if (!titleEl || !descriptionEl || !statusBadge || !priorityBadge) {
            return;
        }

        if (editorInstance) {
            editorInstance.destroy();
            editorInstance = null;
        }

        if (select2Instance) {
            select2Instance.select2('destroy');
            select2Instance = null;
        }

        if (flatpickrInstance) {
            flatpickrInstance.destroy();
            flatpickrInstance = null;
        }

        if (editAttachments) {
            editAttachments.style.display = 'none';
        }

        titleEl.innerText = originalValues.title;
        descriptionEl.innerHTML = originalValues.description;
        statusBadge.innerText = originalValues.status;
        priorityBadge.innerText = originalValues.priority;

        if (assignedUsersList && editAssignedUsers) {
            assignedUsersList.style.display = 'block';
            editAssignedUsers.style.display = 'none';
        }

        titleEl.contentEditable = false;
        descriptionEl.contentEditable = false;

        titleEl.classList.remove('border', 'border-primary', 'p-2', 'rounded');
        descriptionEl.classList.remove('border', 'border-primary', 'p-2', 'rounded');

        toggleEditMode.style.display = 'block';
        document.getElementById('editModeButtons').style.display = 'none';

        if (dueDateDisplay && dueDateInput) {
            dueDateDisplay.style.display = 'block';
            dueDateInput.style.display = 'none';
        }
    }

    function getProjectName() {
        if (window.ticketData && window.ticketData.projectName) {
            return window.ticketData.projectName;
        }

        const pathParts = window.location.pathname.split('/');
        if (pathParts.length >= 2) {
            return pathParts[1];
        }
        throw new Error('Project name could not be determined');
    }

    function getIncidentTitle() {
        if (window.ticketData && window.ticketData.incidentTitle) {
            return window.ticketData.incidentTitle;
        }

        const pathParts = window.location.pathname.split('/');
        if (pathParts.length >= 3) {
            return pathParts[2];
        }

        throw new Error('Incident title could not be determined');
    }

    function saveChanges() {
        try {
            const formData = new FormData();
            formData.append("Page", "Read");

            if (!titleEl || !descriptionEl) {
                throw new Error('Required form elements not found');
            }

            formData.append("Title", titleEl.innerText.trim());
            formData.append("Description", editorInstance ? editorInstance.getData() : descriptionEl.innerHTML);

            const statusSelect = document.getElementById('status-select');
            if (statusSelect) {
                formData.append("Status", statusSelect.value);
            } else {
                formData.append("Status", originalValues.status);
            }

            const prioritySelect = document.getElementById('priority-select');
            if (prioritySelect) {
                formData.append("Priority", prioritySelect.value);
            } else {
                formData.append("Priority", originalValues.priority);
            }

            const selectedUsers = $('#assigned-users-select').val();
            if (selectedUsers) {
                selectedUsers.forEach((user, index) => {
                    formData.append(`AssignedUserEmails[${index}]`, user);
                });
            } else {
                originalValues.assignedUsers.forEach((user, index) => {
                    formData.append(`AssignedUserEmails[${index}]`, user);
                });
            }

            const ticketId = window.ticketData?.ticketId || document.querySelector('[name="ticketId"]')?.value;
            const projectId = window.ticketData?.projectId || document.querySelector('[name="ProjectId"]')?.value;

            formData.append("ticketId", ticketId);
            formData.append("ProjectId", projectId);

            const dueDateInput = document.querySelector('input[name="DueTo"]');
            if (dueDateInput) {
                formData.append("DueTo", dueDateInput.value);
            }

            const tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
            if (tokenElement) {
                formData.append("__RequestVerificationToken", tokenElement.value);
            }

            const projectName = getProjectName();
            const incidentTitle = getIncidentTitle();

            const encodedProjectName = projectName.replace(/&#x([0-9A-F]+);/gi,
                (match, hex) => String.fromCharCode(parseInt(hex, 16))
            );

            const encodedIncidentTitle = incidentTitle.replace(/&#x([0-9A-F]+);/gi,
                (match, hex) => String.fromCharCode(parseInt(hex, 16))
            );

            fetch(`/${encodedProjectName}/${encodedIncidentTitle}/tickets/update`, {
                method: 'POST',
                body: formData
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Server returned error response');
                    }
                    window.location.reload();
                })
                .catch(error => {
                    console.error('Error updating ticket:', error);
                    alert('There was an error saving your changes. Please try again.');
                });
        } catch (error) {
            console.error('Error preparing ticket update:', error);
            alert('There was an error preparing your changes. Please check all fields and try again.');
        }
    }

    function parseDisplayDate(dateStr) {
        const parts = dateStr.split(' в ');
        if (parts.length !== 2) return null;

        const dateParts = parts[0].split('/');
        const timeParts = parts[1].split(':');

        if (dateParts.length !== 3 || timeParts.length !== 2) return null;

        const day = parseInt(dateParts[0], 10);
        const month = parseInt(dateParts[1], 10) - 1;
        const year = parseInt(dateParts[2], 10);
        const hour = parseInt(timeParts[0], 10);
        const minute = parseInt(timeParts[1], 10);

        return new Date(year, month, day, hour, minute);
    }
    
    if (toggleEditMode) {
        toggleEditMode.addEventListener('click', enableEditMode);
    }
    if (saveChangesBtn) {
        saveChangesBtn.addEventListener('click', saveChanges);
    }
    if (cancelEditBtn) {
        cancelEditBtn.addEventListener('click', resetEditMode);
    }
});