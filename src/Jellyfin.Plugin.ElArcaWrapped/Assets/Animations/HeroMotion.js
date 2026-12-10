(() => {
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

  // Tilt del año: equivalente a la tarjeta 3D del ejemplo, limitado al bloque del año.
  document.querySelectorAll('.hero-year-row').forEach((surface) => {
    let touchActive = false;
    const reset = () => {
      touchActive = false;
      surface.classList.remove('is-tilting');
      surface.style.transform = 'perspective(1100px) rotateX(0deg) rotateY(0deg) translateZ(0)';
    };
    const update = (event) => {
      if (reducedMotion) return;
      if (event.pointerType === 'touch' && !touchActive) return;
      const rect = surface.getBoundingClientRect();
      if (!rect.width || !rect.height) return;
      const nx = Math.max(0, Math.min(1, (event.clientX - rect.left) / rect.width));
      const ny = Math.max(0, Math.min(1, (event.clientY - rect.top) / rect.height));
      const rotateY = (nx - 0.5) * 13;
      const rotateX = (0.5 - ny) * 9;
      surface.classList.add('is-tilting');
      surface.style.transform = `perspective(1100px) rotateX(${rotateX.toFixed(2)}deg) rotateY(${rotateY.toFixed(2)}deg) translateZ(0)`;
      surface.style.setProperty('--tilt-x', `${(nx * 100).toFixed(1)}%`);
      surface.style.setProperty('--tilt-y', `${(ny * 100).toFixed(1)}%`);
    };
    surface.addEventListener('pointerenter', (event) => {
      if (event.pointerType !== 'touch') update(event);
    });
    surface.addEventListener('pointermove', update);
    surface.addEventListener('pointerdown', (event) => {
      if (event.pointerType === 'touch') {
        touchActive = true;
        try { surface.setPointerCapture(event.pointerId); } catch (_) {}
        update(event);
      }
    });
    surface.addEventListener('pointerup', (event) => {
      if (event.pointerType === 'touch') reset();
    });
    surface.addEventListener('pointercancel', reset);
    surface.addEventListener('lostpointercapture', reset);
    surface.addEventListener('pointerleave', (event) => {
      if (event.pointerType !== 'touch') reset();
    });
  });

  if (reducedMotion || typeof Element.prototype.animate !== 'function') return;
  const animate = (selector, frames, options) => {
    document.querySelectorAll(selector).forEach((element) => {
      try {
        element.animate(frames, { ...options, iterations: Infinity });
      } catch (_) { /* La composición sigue siendo válida aunque WAAPI no esté disponible. */ }
    });
  };

  // Aura: el objeto central flota; sus dos anillos giran a velocidades distintas.
  animate('.aura-hero-art', [
    { transform: 'translate3d(0,-7px,0) rotate(-1.5deg)' },
    { transform: 'translate3d(0,8px,0) rotate(1.5deg)' }
  ], { duration: 6200, direction: 'alternate', easing: 'ease-in-out' });
  animate('.aura-orbit-one', [
    { transform: 'rotate(0deg)' },
    { transform: 'rotate(360deg)' }
  ], { duration: 23000, easing: 'linear' });
  animate('.aura-orbit-two', [
    { transform: 'rotate(360deg)' },
    { transform: 'rotate(0deg)' }
  ], { duration: 17000, easing: 'linear' });

  // Hyperloop: bobbing perceptible del casete y giro continuo de los carretes.
  animate('.hyperloop-cassette', [
    { transform: 'translateY(-13px) rotateX(8deg) rotateY(-12deg) rotateZ(-3deg)' },
    { transform: 'translateY(13px) rotateX(-7deg) rotateY(12deg) rotateZ(4deg)' }
  ], { duration: 5400, direction: 'alternate', easing: 'ease-in-out' });
  animate('.cassette-reel-left', [
    { transform: 'rotate(0deg)' },
    { transform: 'rotate(360deg)' }
  ], { duration: 2100, easing: 'linear' });
  animate('.cassette-reel-right', [
    { transform: 'rotate(360deg)' },
    { transform: 'rotate(0deg)' }
  ], { duration: 2100, easing: 'linear' });
})();