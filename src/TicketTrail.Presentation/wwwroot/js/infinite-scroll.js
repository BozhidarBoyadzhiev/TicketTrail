document.addEventListener('DOMContentLoaded', function () {
    var batchSize = 5;
    var totalComments = document.querySelectorAll('.comment-item').length;
    var currentIndex = 0;

    function loadMoreComments() {
        var items = document.querySelectorAll('.comment-item');
        for (var i = currentIndex; i < currentIndex + batchSize && i < totalComments; i++) {
            items[i].style.display = "block";
        }
        currentIndex += batchSize;
    }

    loadMoreComments();

    window.addEventListener('scroll', function () {
        if ((window.innerHeight + window.scrollY) >= document.body.offsetHeight - 100) {
            loadMoreComments();
        }
    });
});
