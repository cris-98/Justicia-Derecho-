document.addEventListener('DOMContentLoaded', function () {
    // Obtener la URL actual
    const currentPath = window.location.pathname;

    // Buscar todos los enlaces del sidebar
    const sidebarLinks = document.querySelectorAll('.sidebar-item');

    sidebarLinks.forEach(link => {
        // Quitar clase active de todos
        link.classList.remove('active');

        // Agregar active al que coincida con la URL
        if (link.getAttribute('href') === currentPath ||
            (currentPath.includes(link.getAttribute('href')) && link.getAttribute('href') !== '/')) {
            link.classList.add('active');
        }
    });
});
