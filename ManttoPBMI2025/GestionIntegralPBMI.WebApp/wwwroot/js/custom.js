// Custom JavaScript for the layout
$(document).ready(function () {
    $('.navbar-toggler').on('click', function () {
        $('#navbarNav').toggleClass('show');
    });

    $('#menu-toggle').on('click', function () {
        $('#wrapper').toggleClass('toggled');
        if ($('#wrapper').hasClass('toggled')) {
            $('#sidebar-wrapper').css('margin-left', '-250px');
            $('#page-content-wrapper').css('margin-left', '0');
        } else {
            $('#sidebar-wrapper').css('margin-left', '0');
            $('#page-content-wrapper').css('margin-left', '250px');
        }
    });
});