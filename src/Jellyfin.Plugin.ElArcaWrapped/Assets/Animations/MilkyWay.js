(() => {
  const stage = document.querySelector('.constellation-galaxy-stage');
  const canvas = stage?.querySelector('.constellation-galaxy-canvas');
  if (!stage || !canvas) return;

  const ctx = canvas.getContext('2d', { alpha: true });
  if (!ctx) return;

  const width = canvas.width;
  const height = canvas.height;
  const cx = width / 2;
  const cy = height / 2;
  const squashY = 0.42;
  const armCount = 4;
  const totalStars = window.matchMedia('(max-width: 680px)').matches ? 1500 : 2300;

  // Paint the galaxy once. Rotation is then a compositor transform, not a
  // per-frame canvas redraw of thousands of stars.
  let seed = 314159;
  function rand() {
    seed = (seed * 1664525 + 1013904223) % 4294967296;
    return seed / 4294967296;
  }

  ctx.clearRect(0, 0, width, height);
  ctx.save();
  ctx.translate(cx, cy);
  ctx.scale(1, squashY);

  const cyanGlow = ctx.createRadialGradient(-16, 8, 12, 0, 0, 315);
  cyanGlow.addColorStop(0, 'rgba(232,252,255,.52)');
  cyanGlow.addColorStop(.32, 'rgba(145,232,255,.34)');
  cyanGlow.addColorStop(.66, 'rgba(72,196,245,.16)');
  cyanGlow.addColorStop(.9, 'rgba(32,130,200,.06)');
  cyanGlow.addColorStop(1, 'rgba(0,0,0,0)');
  ctx.fillStyle = cyanGlow;
  ctx.beginPath();
  ctx.arc(0, 0, 315, 0, Math.PI * 2);
  ctx.fill();

  const purpleGlow = ctx.createRadialGradient(14, -8, 16, 0, 0, 295);
  purpleGlow.addColorStop(0, 'rgba(162,82,242,.36)');
  purpleGlow.addColorStop(.48, 'rgba(122,48,205,.20)');
  purpleGlow.addColorStop(.8, 'rgba(82,28,155,.08)');
  purpleGlow.addColorStop(1, 'rgba(0,0,0,0)');
  ctx.fillStyle = purpleGlow;
  ctx.beginPath();
  ctx.arc(0, 0, 295, 0, Math.PI * 2);
  ctx.fill();

  const coreGlow = ctx.createRadialGradient(0, 0, 2, 0, 0, 145);
  coreGlow.addColorStop(0, 'rgba(255,251,232,.95)');
  coreGlow.addColorStop(.32, 'rgba(250,226,175,.42)');
  coreGlow.addColorStop(.75, 'rgba(220,195,145,.12)');
  coreGlow.addColorStop(1, 'rgba(0,0,0,0)');
  ctx.fillStyle = coreGlow;
  ctx.beginPath();
  ctx.arc(0, 0, 145, 0, Math.PI * 2);
  ctx.fill();
  ctx.restore();

  // Keep the star field comfortably inside the luminous oval. The clip is
  // applied in the same flattened coordinate space as the galaxy glow.
  const STAR_FIELD_RADIUS = 226;
  const STAR_FIELD_CLIP_RADIUS = 238;
  ctx.save();
  ctx.translate(cx, cy);
  ctx.scale(1, squashY);
  ctx.beginPath();
  ctx.arc(0, 0, STAR_FIELD_CLIP_RADIUS, 0, Math.PI * 2);
  ctx.clip();

  for (let i = 0; i < totalStars; i++) {
    const u = Math.pow(rand(), 0.55);
    const radius = u * STAR_FIELD_RADIUS;
    const armIndex = Math.floor(rand() * armCount);
    const armAngle = (armIndex / armCount) * Math.PI * 2;
    const angle = armAngle + u * 5.15 + (rand() - .5) * .82;
    const isBright = rand() < .05;
    const size = isBright ? 1.35 + rand() * .9 : .45 + rand() * .85;
    const coreFactor = Math.max(0, 1 - u * 1.6);
    const red = Math.round(225 + coreFactor * 30);
    const green = Math.round(230 + coreFactor * 18);
    const blue = Math.round(248 - coreFactor * 26);
    const alpha = isBright
      ? .65 + rand() * .35
      : Math.max(.14, (1 - u * .65) * (.25 + rand() * .55));

    ctx.fillStyle = 'rgba(' + red + ',' + green + ',' + blue + ',' + alpha.toFixed(2) + ')';
    ctx.beginPath();
    ctx.arc(Math.cos(angle) * radius, Math.sin(angle) * radius, size, 0, Math.PI * 2);
    ctx.fill();
  }

  ctx.restore();

  stage.classList.add('is-enhanced');

  // A single compositor animation keeps the established automatic spin.
  // A slow but visible orbit, matching the SVG fallback rotation.
  const rotationDuration = 48000;
  const reducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)').matches ?? false;
  const spin = !reducedMotion && typeof canvas.animate === 'function'
    ? canvas.animate(
        [{ transform: 'rotate(0deg)' }, { transform: 'rotate(360deg)' }],
        { duration: rotationDuration, iterations: Infinity, easing: 'linear' }
      )
    : null;

  if (!spin && !reducedMotion) {
    canvas.style.animation = 'constellation-milky-way-spin 48s linear infinite';
  }

  let activePointerId = null;
  let lastX = 0;
  let lastY = 0;
  let tiltAngle = -0.26;
  let fallbackAngle = 0;
  canvas.style.rotate = tiltAngle + 'rad';
  canvas.style.cursor = 'grab';
  canvas.style.touchAction = 'none';

  canvas.addEventListener('pointerdown', (event) => {
    event.preventDefault();
    activePointerId = event.pointerId;
    lastX = event.clientX;
    lastY = event.clientY;
    if (spin) spin.pause();
    canvas.style.cursor = 'grabbing';
    try { canvas.setPointerCapture(event.pointerId); } catch (_) {}
  });

  canvas.addEventListener('pointermove', (event) => {
    if (event.pointerId !== activePointerId) return;
    const dx = event.clientX - lastX;
    const dy = event.clientY - lastY;
    lastX = event.clientX;
    lastY = event.clientY;

    if (spin) {
      const currentTime = Number(spin.currentTime) || 0;
      spin.currentTime = currentTime + (dx * rotationDuration * .012 / (Math.PI * 2));
    } else {
      fallbackAngle += dx * .6875;
      canvas.style.transform = 'rotate(' + fallbackAngle + 'deg)';
    }

    tiltAngle = Math.max(-.75, Math.min(.25, tiltAngle + dy * .0025));
    canvas.style.rotate = tiltAngle + 'rad';
  });

  const release = (event) => {
    if (event && event.pointerId !== activePointerId) return;
    const pointerId = activePointerId;
    activePointerId = null;
    canvas.style.cursor = 'grab';
    if (spin) spin.play();
    if (event && canvas.hasPointerCapture?.(pointerId)) {
      try { canvas.releasePointerCapture(pointerId); } catch (_) {}
    }
  };

  canvas.addEventListener('pointerup', release);
  canvas.addEventListener('pointercancel', release);
  canvas.addEventListener('lostpointercapture', () => {
    activePointerId = null;
    canvas.style.cursor = 'grab';
    if (spin) spin.play();
  });
})();