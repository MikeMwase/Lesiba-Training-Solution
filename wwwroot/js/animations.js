(() => {
    const header = document.querySelector('.site-header');
    const bar = document.querySelector('.scroll-progress');
    if (!header || !bar) return;

    const update = () => {
        const max = document.documentElement.scrollHeight - innerHeight;
        bar.style.transform = `scaleX(${max > 0 ? scrollY / max : 0})`;
        // Two thresholds stop the header flickering as its height changes
        if (scrollY > 80) header.classList.add('scrolled');
        else if (scrollY < 10) header.classList.remove('scrolled');
    };

    addEventListener('scroll', update, { passive: true });
    addEventListener('resize', update);
    update();
})();

// Hero slides change automatically unless the visitor prefers reduced motion
(() => {
    const slides = document.getElementById('heroSlides');
    if (!slides || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    new bootstrap.Carousel(slides, { interval: 5000, ride: 'carousel', pause: 'hover' });
})();