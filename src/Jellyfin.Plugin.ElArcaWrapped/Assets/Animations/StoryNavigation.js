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
  const hint = experience.querySelector('[data-story-hint]');
  const currentTitle = experience.querySelector('[data-story-current]');
  const progress = experience.querySelector('[data-story-progress]');
  const progressFill = experience.querySelector('[data-story-progress-fill]');
  const dotsHost = experience.querySelector('[data-story-dots]');
  const openReport = experience.querySelector('[data-story-open-report]');
  const reportDetails = document.querySelector('[data-full-report]');
  const returnToStory = document.querySelector('[data-story-back]');
  const restartButtons = experience.querySelectorAll('[data-story-restart]');
  const reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;
  const desktopPointer = window.matchMedia?.('(hover:hover) and (pointer:fine)').matches ?? false;

  let activeIndex = 0;
  let framePending = false;
  let mouseDrag = null;
  let suppressClick = false;
  const dots = [];

  const chapterTitle = (chapter, index) =>
    chapter.getAttribute('data-story-title')?.trim()
    || chapter.querySelector('h3')?.textContent?.trim()
    || 'Sección ' + (index + 1);

  chapters.forEach((chapter, index) => {
    if (!dotsHost) return;
    const dot = document.createElement('button');
    dot.type = 'button';
    dot.className = 'story-dot';
    dot.setAttribute('aria-label', 'Ir a la sección ' + (index + 1) + ': ' + chapterTitle(chapter, index));
    dot.setAttribute('aria-current', index === 0 ? 'true' : 'false');
    dot.addEventListener('click', () => goTo(index));
    dotsHost.appendChild(dot);
    dots.push(dot);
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
    if (status) status.textContent = String(activeIndex + 1).padStart(2, '0') + ' / ' + String(chapters.length).padStart(2, '0');
    if (hint) hint.textContent = activeIndex === chapters.length - 1 ? 'FIN DEL RECORRIDO' : desktopPointer ? 'ARRASTRA O USA LAS FLECHAS' : activeIndex === 0 ? 'DESLIZA PARA CONTINUAR' : 'SIGUE DESLIZANDO';
    if (currentTitle) currentTitle.textContent = chapterTitle(chapters[activeIndex], activeIndex);
    if (previous) previous.disabled = activeIndex === 0;
    if (next) next.disabled = activeIndex === chapters.length - 1;
    if (progress) progress.setAttribute('aria-valuenow', String(activeIndex + 1));
    if (progressFill) progressFill.style.width = ((activeIndex + 1) / chapters.length * 100).toFixed(2) + '%';

    dots.forEach((dot, index) => dot.setAttribute('aria-current', index === activeIndex ? 'true' : 'false'));
    chapters.forEach((chapter, index) => {
      chapter.toggleAttribute('data-story-active', index === activeIndex);
      chapter.setAttribute('aria-hidden', index === activeIndex ? 'false' : 'true');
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

  // Shift + wheel is the familiar mouse-wheel fallback for horizontal navigation.
  // Ordinary vertical wheel input remains inside the active chapter's own scroll area.
  track.addEventListener('wheel', (event) => {
    const horizontalTrackpadGesture = Math.abs(event.deltaX) > Math.abs(event.deltaY);
    const shiftWheelGesture = event.shiftKey && Math.abs(event.deltaY) > Math.abs(event.deltaX);

    if (horizontalTrackpadGesture) {
      track.scrollLeft += event.deltaX;
      event.preventDefault();
    } else if (shiftWheelGesture) {
      track.scrollLeft += event.deltaY;
      event.preventDefault();
    }
  }, { passive: false });

  // Mouse users can grab and drag the story rail. Touch users keep native
  // browser panning so the browser can distinguish horizontal swipes from
  // vertical reading inside each chapter.
  track.addEventListener('pointerdown', (event) => {
    if (event.pointerType !== 'mouse' || event.button !== 0 || !event.isPrimary) return;
    if (event.target.closest('a,button,input,select,textarea,summary')) return;

    mouseDrag = {
      pointerId: event.pointerId,
      startX: event.clientX,
      startY: event.clientY,
      startScrollLeft: track.scrollLeft,
      dragging: false
    };
  });

  track.addEventListener('pointermove', (event) => {
    if (!mouseDrag || event.pointerId !== mouseDrag.pointerId) return;

    const deltaX = event.clientX - mouseDrag.startX;
    const deltaY = event.clientY - mouseDrag.startY;

    if (!mouseDrag.dragging) {
      if (Math.max(Math.abs(deltaX), Math.abs(deltaY)) < 8) return;
      if (Math.abs(deltaY) >= Math.abs(deltaX)) {
        mouseDrag = null;
        return;
      }

      mouseDrag.dragging = true;
      track.classList.add('story-is-dragging');
      track.setPointerCapture?.(event.pointerId);
    }

    track.scrollLeft = mouseDrag.startScrollLeft - deltaX;
    event.preventDefault();
  });

  function finishMouseDrag(event) {
    if (!mouseDrag || event.pointerId !== mouseDrag.pointerId) return;
    if (mouseDrag.dragging) {
      suppressClick = true;
      window.setTimeout(() => { suppressClick = false; }, 250);
      track.classList.remove('story-is-dragging');
      if (track.hasPointerCapture?.(event.pointerId)) {
        track.releasePointerCapture(event.pointerId);
      }
    }
    mouseDrag = null;
  }

  track.addEventListener('pointerup', finishMouseDrag);
  track.addEventListener('pointercancel', finishMouseDrag);
  track.addEventListener('click', (event) => {
    if (!suppressClick) return;
    event.preventDefault();
    event.stopPropagation();
    suppressClick = false;
  }, true);

  track.addEventListener('keydown', (event) => {
    if (event.target.closest('a,button,input,select,textarea,summary')) return;
    if (event.key === 'ArrowRight') {
      event.preventDefault();
      goTo(activeIndex + 1);
    } else if (event.key === 'ArrowLeft') {
      event.preventDefault();
      goTo(activeIndex - 1);
    }
  });

  function showFullReport() {
    if (!reportDetails) return;
    reportDetails.open = true;
    document.body.classList.remove('story-ready');
    document.body.classList.add('story-report-mode');
    window.scrollTo({ top: 0, behavior: 'auto' });
  }

  function showStory() {
    if (reportDetails) reportDetails.open = false;
    document.body.classList.remove('story-report-mode');
    document.body.classList.add('story-ready');
    window.scrollTo({ top: 0, behavior: 'auto' });
    goTo(0);
  }

  restartButtons.forEach((button) => button.addEventListener('click', (event) => {
    event.preventDefault();
    goTo(0);
  }));
  openReport?.addEventListener('click', (event) => {
    event.preventDefault();
    showFullReport();
  });
  returnToStory?.addEventListener('click', (event) => {
    event.preventDefault();
    showStory();
  });

  // In the HTML-only fallback the report starts open. Once this script is
  // available, take control and return to the immersive story presentation.
  if (reportDetails) reportDetails.open = false;
  if (controls) controls.hidden = false;
  document.body.classList.add('story-ready');
  update();
})();
