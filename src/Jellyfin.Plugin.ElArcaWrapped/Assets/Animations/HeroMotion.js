(() => {
  const clamp = (value, min, max) => Math.max(min, Math.min(max, value));

  document.querySelectorAll('.hero').forEach((hero) => {
    const year = hero.querySelector('.hero-year-row');
    const title = hero.querySelector('h1');
    if (!year && !title) return;

    let touchActive = false;
    let activePointerId = null;

    const reset = () => {
      touchActive = false;
      activePointerId = null;
      if (year) {
        year.classList.remove('is-tilting');
        year.style.transform = '';
        year.style.removeProperty('--tilt-x');
        year.style.removeProperty('--tilt-y');
      }
      if (title) title.style.transform = '';
    };

    const update = (event) => {
      if (event.pointerType === 'touch' && !touchActive) return;
      // Do not change the hero while the user is directly manipulating a canvas.
      if (event.target instanceof Element && event.target.closest('canvas')) return;

      const rect = hero.getBoundingClientRect();
      if (!rect.width || !rect.height) return;

      const nx = clamp((event.clientX - rect.left) / rect.width, 0, 1);
      const ny = clamp((event.clientY - rect.top) / rect.height, 0, 1);
      const rotateY = (nx - 0.5) * 11;
      const rotateX = (0.5 - ny) * 7;

      if (year) {
        year.classList.add('is-tilting');
        year.style.transform =
          `perspective(1200px) rotateX(${rotateX.toFixed(2)}deg) rotateY(${rotateY.toFixed(2)}deg) translateZ(0)`;
        year.style.setProperty('--tilt-x', `${(nx * 100).toFixed(1)}%`);
        year.style.setProperty('--tilt-y', `${(ny * 100).toFixed(1)}%`);
      }

      if (title) {
        const shiftX = (nx - 0.5) * 9;
        const shiftY = (ny - 0.5) * 6;
        title.style.transform =
          `translate3d(${shiftX.toFixed(1)}px,${shiftY.toFixed(1)}px,0) rotateX(${(rotateX * 0.32).toFixed(2)}deg) rotateY(${(rotateY * 0.32).toFixed(2)}deg)`;
      }
    };

    hero.addEventListener('pointerenter', (event) => {
      if (event.pointerType !== 'touch') update(event);
    });
    hero.addEventListener('pointermove', update);
    hero.addEventListener('pointerleave', (event) => {
      if (event.pointerType !== 'touch') reset();
    });
    hero.addEventListener('pointerdown', (event) => {
      if (event.pointerType !== 'touch') return;
      touchActive = true;
      activePointerId = event.pointerId;
      try { hero.setPointerCapture(event.pointerId); } catch (_) { /* Pointer capture is optional. */ }
      update(event);
    });
    hero.addEventListener('pointerup', (event) => {
      if (event.pointerType === 'touch' && event.pointerId === activePointerId) reset();
    });
    hero.addEventListener('pointercancel', reset);
    hero.addEventListener('lostpointercapture', reset);
  });
})();
