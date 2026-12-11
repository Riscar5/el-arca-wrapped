(() => {
  const wrap = document.querySelector('.constellation-galaxy-stage');
  const canvas = wrap?.querySelector('.constellation-galaxy-canvas');
  if (!canvas || !wrap) return;

  const ctx = canvas.getContext('2d', { alpha: true });
  if (!ctx) return;

  const W = canvas.width;
  const H = canvas.height;
  const cx = W / 2;
  const cy = H / 2;
  const squashY = 0.42;
  const bandCount = 4;
  const bandSpeeds = Array.from({ length: bandCount }, (_, i) => 0.72 - ((i + 0.5) / bandCount) * 0.24);
  const starLayers = [];
  const starsByBand = Array.from({ length: bandCount }, () => []);

  // Build the star field once. Each radial band is cached in its own bitmap,
  // so animation only composites a handful of images instead of drawing 2,300 dots.
  let seed = 314159;
  function rand() {
    seed = (seed * 1664525 + 1013904223) % 4294967296;
    return seed / 4294967296;
  }

  const armCount = 4;
  const totalStars = window.matchMedia('(max-width: 680px)').matches ? 1500 : 2300;
  for (let i = 0; i < totalStars; i++) {
    const u = Math.pow(rand(), 0.55);
    const radiusDist = u * 270;
    const armIndex = Math.floor(rand() * armCount);
    const armAngle = (armIndex / armCount) * Math.PI * 2;
    const baseAngle = armAngle + u * 5.15 + (rand() - 0.5) * 0.82;
    const isBright = rand() < 0.05;
    const size = isBright ? 1.35 + rand() * 0.9 : 0.45 + rand() * 0.85;
    const coreFactor = Math.max(0, 1 - u * 1.6);
    const r = Math.round(225 + coreFactor * 30);
    const g = Math.round(230 + coreFactor * 18);
    const b = Math.round(248 - coreFactor * 26);
    const alpha = isBright
      ? 0.65 + rand() * 0.35
      : Math.max(0.14, (1 - u * 0.65) * (0.25 + rand() * 0.55));

    const band = Math.min(bandCount - 1, Math.floor(u * bandCount));
    starsByBand[band].push({
      x: cx + Math.cos(baseAngle) * radiusDist,
      y: cy + Math.sin(baseAngle) * radiusDist * squashY,
      size,
      color: 'rgba(' + r + ', ' + g + ', ' + b + ', ' + alpha.toFixed(2) + ')'
    });
  }

  // Static luminous core and coloured haze.
  const glowLayer = document.createElement('canvas');
  glowLayer.width = W;
  glowLayer.height = H;
  const glow = glowLayer.getContext('2d');
  if (!glow) return;

  glow.save();
  glow.translate(cx, cy);
  glow.scale(1, squashY);

  glow.save();
  glow.shadowColor = 'rgba(180, 242, 255, 0.85)';
  glow.shadowBlur = 34;
  const cyanBackGlow = glow.createRadialGradient(-16, 8, 12, 0, 0, 315);
  cyanBackGlow.addColorStop(0, 'rgba(232, 252, 255, 0.52)');
  cyanBackGlow.addColorStop(0.32, 'rgba(145, 232, 255, 0.34)');
  cyanBackGlow.addColorStop(0.66, 'rgba(72, 196, 245, 0.16)');
  cyanBackGlow.addColorStop(0.9, 'rgba(32, 130, 200, 0.06)');
  cyanBackGlow.addColorStop(1, 'rgba(0, 0, 0, 0)');
  glow.fillStyle = cyanBackGlow;
  glow.beginPath();
  glow.arc(0, 0, 315, 0, Math.PI * 2);
  glow.fill();
  glow.restore();

  const purpleBackGlow = glow.createRadialGradient(14, -8, 16, 0, 0, 295);
  purpleBackGlow.addColorStop(0, 'rgba(162, 82, 242, 0.36)');
  purpleBackGlow.addColorStop(0.48, 'rgba(122, 48, 205, 0.20)');
  purpleBackGlow.addColorStop(0.80, 'rgba(82, 28, 155, 0.08)');
  purpleBackGlow.addColorStop(1, 'rgba(0, 0, 0, 0)');
  glow.fillStyle = purpleBackGlow;
  glow.beginPath();
  glow.arc(0, 0, 295, 0, Math.PI * 2);
  glow.fill();

  const bulgeGrad = glow.createRadialGradient(0, 0, 2, 0, 0, 145);
  bulgeGrad.addColorStop(0, 'rgba(255, 251, 232, 0.95)');
  bulgeGrad.addColorStop(0.32, 'rgba(250, 226, 175, 0.42)');
  bulgeGrad.addColorStop(0.75, 'rgba(220, 195, 145, 0.12)');
  bulgeGrad.addColorStop(1, 'rgba(0, 0, 0, 0)');
  glow.fillStyle = bulgeGrad;
  glow.beginPath();
  glow.arc(0, 0, 145, 0, Math.PI * 2);
  glow.fill();
  glow.restore();

  for (let band = 0; band < bandCount; band++) {
    const layer = document.createElement('canvas');
    layer.width = W;
    layer.height = H;
    const layerCtx = layer.getContext('2d');
    if (!layerCtx) return;

    for (const star of starsByBand[band]) {
      layerCtx.fillStyle = star.color;
      layerCtx.beginPath();
      layerCtx.arc(star.x, star.y, star.size, 0, Math.PI * 2);
      layerCtx.fill();
    }
    starLayers.push(layer);
  }

  let angle = 0;
  let angularVelocity = 0.42;
  let tiltAngle = -0.26;
  let isDragging = false;
  let activePointerId = null;
  let lastPointerX = 0;
  let lastPointerY = 0;
  let lastFrame = performance.now();
  let inView = true;
  let rafId = 0;

  function stopLoop() {
    if (rafId) cancelAnimationFrame(rafId);
    rafId = 0;
  }

  function draw() {
    ctx.setTransform(1, 0, 0, 1, 0, 0);
    ctx.clearRect(0, 0, W, H);
    ctx.save();
    ctx.translate(cx, cy);
    ctx.rotate(tiltAngle);
    ctx.drawImage(glowLayer, -cx, -cy);

    for (let band = 0; band < bandCount; band++) {
      ctx.save();
      ctx.rotate(angle * bandSpeeds[band]);
      ctx.drawImage(starLayers[band], -cx, -cy);
      ctx.restore();
    }
    ctx.restore();
  }

  function frame(now) {
    rafId = 0;
    if (document.hidden || !inView) return;

    const dt = Math.min(0.05, Math.max(0, (now - lastFrame) / 1000));
    lastFrame = now;

    if (!isDragging) {
      angularVelocity += (0.42 - angularVelocity) * Math.min(1, dt * 2.5);
      angle += dt * angularVelocity;
    }

    draw();
    rafId = requestAnimationFrame(frame);
  }

  function startLoop() {
    if (!rafId && !document.hidden && inView) {
      lastFrame = performance.now();
      rafId = requestAnimationFrame(frame);
    }
  }

  canvas.addEventListener('pointerdown', (event) => {
    event.preventDefault();
    isDragging = true;
    activePointerId = event.pointerId;
    lastPointerX = event.clientX;
    lastPointerY = event.clientY;
    canvas.style.cursor = 'grabbing';
    try { canvas.setPointerCapture(event.pointerId); } catch (_) {}
  });

  canvas.addEventListener('pointermove', (event) => {
    if (!isDragging || event.pointerId !== activePointerId) return;
    const dx = event.clientX - lastPointerX;
    const dy = event.clientY - lastPointerY;
    lastPointerX = event.clientX;
    lastPointerY = event.clientY;

    angle += dx * 0.012;
    angularVelocity = Math.max(-1.5, Math.min(1.5, angularVelocity * 0.5 + (dx * 0.06) * 0.5));
    tiltAngle = Math.max(-0.75, Math.min(0.25, tiltAngle + dy * 0.0025));
  });

  function releasePointer(event) {
    if (!isDragging || (event && event.pointerId !== activePointerId)) return;
    isDragging = false;
    const pointerId = activePointerId;
    activePointerId = null;
    canvas.style.cursor = 'grab';
    if (event && typeof canvas.hasPointerCapture === 'function' && canvas.hasPointerCapture(pointerId)) {
      try { canvas.releasePointerCapture(pointerId); } catch (_) {}
    }
  }

  canvas.addEventListener('pointerup', releasePointer);
  canvas.addEventListener('pointercancel', releasePointer);
  canvas.addEventListener('lostpointercapture', () => {
    isDragging = false;
    activePointerId = null;
    canvas.style.cursor = 'grab';
  });

  if (typeof IntersectionObserver !== 'undefined') {
    new IntersectionObserver((entries) => {
      inView = entries[0]?.isIntersecting ?? true;
      if (inView) startLoop();
      else stopLoop();
    }, { threshold: 0.02 }).observe(wrap);
  }

  document.addEventListener('visibilitychange', () => {
    if (document.hidden) stopLoop();
    else startLoop();
  });

  canvas.style.cursor = 'grab';
  canvas.style.touchAction = 'none';
  draw();
  startLoop();
})();