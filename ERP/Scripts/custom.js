$(document).ready(function () {
    if (localStorage.getItem('content') == "1") {
        setTimeout(function () {
            $('#sidebarCollapse2').trigger('click');
        }, 100);
    }
    else {
        setTimeout(function () {
            $('#sidebarCollapse1').trigger('click');
        }, 100);
    }
    $("#sidebarCollapse1").on('click', function () {
        localStorage.clear();
        $("#sidebar").toggleClass('active');
        $("#sidebar").removeClass('inactive');
        $("#sidebarCollapse1").css("display", "none");
        $("#sidebarCollapse2").css("display", "inline");
        localStorage.setItem('content', '2');
    });
    $("#sidebarCollapse2").on('click', function () {
        localStorage.clear();
        $("#sidebar").toggleClass('inactive');
        $("#sidebar").removeClass('active');
        $("#sidebarCollapse2").css("display", "none");
        $("#sidebarCollapse1").css("display", "inline");
        localStorage.setItem('content', '1');
    });
});