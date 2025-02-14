document.getElementById('UpdatePassword').addEventListener('change', function() {
    const passwordFields = document.getElementById('passwordFields');
    passwordFields.style.display = this.checked ? 'block' : 'none';
});