(() => {
  const experience = document.querySelector('[data-story-experience]');
  const track = experience?.querySelector('[data-story-track]');
  if (!experience || !track) return;

  const chapters = Array.from(track.querySelectorAll('[data-story-chapter]'));
  if (!chapters.length) return;

  const controls = experience.querySelector('[data-story-controls]');
  const previous = experience.querySelector('[data-story-prev]');
  const next = experience.querySelector('[data-story-next]');
  const status = experience.querySelector('[data-story-status]');
  const progress = experience.querySelector('[data-story-progress]');
  const progressFill = experience.querySelector('[data-story-progress-fill]');
  const dotsHost = experience.querySelector('[data-story-dots]');
  const reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;

  let activeIndex = 0;
  let framePending = false;
  const dots = [];

  const chapterTitle = (chapter, index) => {
    const heading = chapter.querySelector('h3');
    return heading?.textContent?.trim() || 'Capítulo ' + (index + 1);
  };

  chapters.forEach((chapter, index) => {
    const title = chapterTitle(chapter, index);
    if (dotsHost) {
      const dot = document.createElement('button');
      dot.type = 'button';
      dot.className = 'story-dot';
      dot.setAttribute('aria-label', 'Ir al capítulo ' + (index + 1) + ': ' + title);
      dot.setAttribute('aria-current', index === 0 ? 'true' : 'false');
      dot.addEventListener('click', () => goTo(index));
      dotsHost.appendChild(dot);
      dots.push(dot);
    }
  });

  function update() {
    framePending = false;
    const trackRect = track.getBoundingClientRect();
    const center = trackRect.left + trackRect.width / 2;
    let nearest = 0;
    let distance = Number.POSITIVE_INFINITY;

    chapters.forEach((chapter, index) => {
      const rect = chapter.getBoundingClientRect();
      const candidate = Math.abs(rect.left + rect.width / 2 - center);
      if (candidate < distance) {
        distance = candidate;
        nearest = index;
      }
    });

    activeIndex = nearest;
    if (status) status.textContent = 'Capítulo ' + (activeIndex + 1) + ' de ' + chapters.length;
    if (previous) previous.disabled = activeIndex === 0;
    if (next) next.disabled = activeIndex === chapters.length - 1;
    if (progress) progress.setAttribute('aria-valuenow', String(activeIndex + 1));
    if (progressFill) progressFill.style.width = ((activeIndex + 1) / chapters.length * 100).toFixed(2) + '%';

    dots.forEach((dot, index) => dot.setAttribute('aria-current', index === activeIndex ? 'true' : 'false'));
    chapters.forEach((chapter, index) => {
      chapter.toggleAttribute('data-story-active', index === activeIndex);
    });
  }

  function scheduleUpdate() {
    if (framePending) return;
    framePending = true;
    requestAnimationFrame(update);
  }

  function goTo(index) {
    const safeIndex = Math.max(0, Math.min(chapters.length - 1, index));
    const chapter = chapters[safeIndex];
    const trackRect = track.getBoundingClientRect();
    const chapterRect = chapter.getBoundingClientRect();
    track.scrollTo({
      left: track.scrollLeft + chapterRect.left - trackRect.left,
      behavior: reducedMotion ? 'auto' : 'smooth'
    });
    activeIndex = safeIndex;
    scheduleUpdate();
  }

  previous?.addEventListener('click', () => goTo(activeIndex - 1));
  next?.addEventListener('click', () => goTo(activeIndex + 1));
  track.addEventListener('scroll', scheduleUpdate, { passive: true });
  window.addEventListener('resize', scheduleUpdate, { passive: true });

  track.addEventListener('keydown', (event) => {
    if (event.target.closest('a,button,input,select,textarea,summary')) return;
    if (event.key === 'ArrowRight' || event.key === 'PageDown') {
      event.preventDefault();
      goTo(activeIndex + 1);
    } else if (event.key === 'ArrowLeft' || event.key === 'PageUp') {
      event.preventDefault();
      goTo(activeIndex - 1);
    } else if (event.key === 'Home') {
      event.preventDefault();
      goTo(0);
    } else if (event.key === 'End') {
      event.preventDefault();
      goTo(chapters.length - 1);
    }
  });

  if (controls) controls.hidden = false;
  update();
})();