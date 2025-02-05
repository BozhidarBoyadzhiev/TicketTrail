document.addEventListener("DOMContentLoaded", function () {
    if (!window.ticketData) {
        console.error("ticketData not found!");
        return;
    }

    const { role, ticketId, projectId, deleteMessage, projectName } = window.ticketData;

    window.role = role;
    window.ticketId = ticketId;
    window.projectId = projectId;
    window.deleteMessage = deleteMessage;
    window.projectName = projectName;
});
