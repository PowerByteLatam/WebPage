// Lazy Loading para imágenes - Optimización SEO y Performance
document.addEventListener('DOMContentLoaded', function() {
    // Configuración de Intersection Observer para lazy loading
    const imageObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const img = entry.target;
                
                // Cargar imagen real
                img.src = img.dataset.src;
                img.classList.remove('lazy');
                img.classList.add('loaded');
                
                // Remover observer después de cargar
                observer.unobserve(img);
            }
        });
    }, {
        rootMargin: '50px 0px', // Cargar 50px antes de que sea visible
        threshold: 0.1
    });

    // Aplicar lazy loading a todas las imágenes con clase 'lazy'
    const lazyImages = document.querySelectorAll('img[data-src]');
    lazyImages.forEach(img => {
        imageObserver.observe(img);
    });

    // Lazy loading para imágenes de fondo
    const backgroundObserver = new IntersectionObserver((entries, observer) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const element = entry.target;
                const bgImage = element.dataset.bg;
                
                if (bgImage) {
                    element.style.backgroundImage = `url(${bgImage})`;
                    element.classList.add('bg-loaded');
                    observer.unobserve(element);
                }
            }
        });
    }, {
        rootMargin: '50px 0px',
        threshold: 0.1
    });

    // Aplicar lazy loading a elementos con fondo
    const lazyBackgrounds = document.querySelectorAll('[data-bg]');
    lazyBackgrounds.forEach(element => {
        backgroundObserver.observe(element);
    });
});

// Función para precargar imágenes críticas
function preloadCriticalImages() {
    const criticalImages = [
        '/images/logo.png',
        '/images/slider/slider-1.webp',
        '/images/slider/slider-2.webp'
    ];

    criticalImages.forEach(src => {
        const img = new Image();
        img.src = src;
    });
}

// Precargar imágenes críticas al cargar la página
preloadCriticalImages();

