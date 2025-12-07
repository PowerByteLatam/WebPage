// SPA Routing Handler
// Este archivo maneja rutas limpias para SEO sin ocultar secciones (Single Page Application)
// Mantiene compatibilidad con el comportamiento hash-based original del custom.js
$(document).ready(function() {
    // Función para hacer scroll a una sección sin ocultar las demás
    function scrollToSection(sectionId) {
        var target = $('#' + sectionId);
        if (target.length) {
            var gap = 70;
            if ($('.navbar-default').hasClass('no-sticky')) {
                gap = 0;
            }
            
            // Scroll suave a la sección usando el mismo mecanismo que custom.js
            $('html,body').animate({
                scrollTop: target.offset().top - gap
            }, 900);
        }
    }

    // Función para actualizar la URL sin recargar la página
    function updateURL(path) {
        if (history.pushState) {
            history.pushState(null, null, path);
        }
    }

    // Función para manejar navegación
    function handleNavigation(path) {
        const sectionMap = {
            '/about': 'about',
            '/services': 'service', 
            '/portfolio': 'portfolio',
            '/contact': 'contact'
        };

        const sectionId = sectionMap[path];
        if (sectionId) {
            scrollToSection(sectionId);
            updateURL(path);
        }
    }

    // Manejar clics en enlaces de navegación con rutas limpias (ej: /about)
    // Solo interceptar rutas específicas, no hash-based
    $(document).on('click', 'a[href]', function(e) {
        const href = $(this).attr('href');
        
        // Solo interceptar si es una ruta de sección conocida sin hash
        if (href.match(/^\/(about|services|portfolio|contact)(\/|$)/)) {
            e.preventDefault();
            handleNavigation(href);
        }
        // Si no es ruta limpia, dejar que custom.js maneje el hash-based
    });

    // Manejar navegación del navegador (botones atrás/adelante)
    window.addEventListener('popstate', function(e) {
        const path = window.location.pathname;
        if (path !== '/' && !path.match(/^\/(es|en)(\/|$)/)) {
            handleNavigation(path);
        }
    });

    // Manejar carga inicial de la página
    $(window).on('load', function() {
        const initialPath = window.location.pathname;
        if (initialPath !== '/' && !initialPath.match(/^\/(es|en)(\/|$)/)) {
            setTimeout(function() {
                handleNavigation(initialPath);
            }, 500); // Delay para que todas las secciones estén cargadas
        }
    });
});
