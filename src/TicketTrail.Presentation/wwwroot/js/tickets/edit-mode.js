document.addEventListener("DOMContentLoaded", function () {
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

    let originalValues = {
        title: titleEl?.innerText || '',
        description: descriptionEl?.innerHTML || '',
        status: statusBadge?.innerText || '',
        priority: priorityBadge?.innerText || '',
        assignedUsers: Array.from(document.querySelectorAll('.assigned-user span')).map(span => span.innerText)
    };

    let editorInstance = null;
    let select2Instance = null;

    function createStatusSelect(currentStatus) {
        const options = window.ticketData?.statusOptions || {
            open: 'Open',
            inProgress: 'In Progress',
            closed: 'Closed'
        };

        return `
            <select id="status-select" class="form-select form-select-sm">
                <option value="${options.open}" ${currentStatus === options.open ? 'selected' : ''}>
                    ${options.open}
                </option>
                <option value="${options.inProgress}" ${currentStatus === options.inProgress ? 'selected' : ''}>
                    ${options.inProgress}
                </option>
                <option value="${options.closed}" ${currentStatus === options.closed ? 'selected' : ''}>
                    ${options.closed}
                </option>
            </select>
        `;
    }

    function createPrioritySelect(currentPriority) {
        const options = window.ticketData?.priorityOptions || {
            low: 'Low',
            medium: 'Medium',
            high: 'High'
        };

        return `
            <select id="priority-select" class="form-select form-select-sm">
                <option value="${options.low}" ${currentPriority === options.low ? 'selected' : ''}>
                    ${options.low}
                </option>
                <option value="${options.medium}" ${currentPriority === options.medium ? 'selected' : ''}>
                    ${options.medium}
                </option>
                <option value="${options.high}" ${currentPriority === options.high ? 'selected' : ''}>
                    ${options.high}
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

        if (window.role === "Admin") {
            const dueDateDisplay = document.getElementById('due-date-display');
            const dueDateInput = document.getElementById('due-date-input');
            if (dueDateDisplay && dueDateInput) {
                dueDateDisplay.style.display = 'none';
                dueDateInput.style.display = 'block';
            }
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

        const dueDateDisplay = document.getElementById('due-date-display');
        const dueDateInput = document.getElementById('due-date-input');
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

    function saveChanges() {
        try {
            const formData = new FormData();

            formData.append("Page", "Read")
            
            if (!titleEl || !descriptionEl) {
                throw new Error('Required form elements not found');
            }

            formData.append("Title", titleEl.innerText.trim());
            formData.append("Description", editorInstance ? editorInstance.getData() : descriptionEl.innerHTML);
            formData.append("Status", document.getElementById('status-select')?.value || originalValues.status);
            formData.append("Priority", document.getElementById('priority-select')?.value || originalValues.priority);

            const selectedUsers = $('#assigned-users-select').val();
            if (selectedUsers) {
                selectedUsers.forEach((user, index) => {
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
            if (!projectName) {
                throw new Error('Project name not found');
            }

            const encodedProjectName = projectName.replace(/&#x([0-9A-F]+);/gi,
                (match, hex) => String.fromCharCode(parseInt(hex, 16))
            );

            fetch(`/${encodedProjectName}/tickets/update`, {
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