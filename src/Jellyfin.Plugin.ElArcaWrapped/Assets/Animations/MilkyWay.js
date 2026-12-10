(function () {
  const wrap = document.querySelector('.constellation-galaxy-stage');
  const canvas = wrap?.querySelector('.constellation-galaxy-canvas');
  if (!canvas || !wrap) return;
  const ctx = canvas.getContext('2d');
  if (!ctx) return;

  const W = canvas.width;
  const H = canvas.height;
  const cx = W / 2;
  const cy = H / 2;

  let seed = 314159;
  function rand() {
    seed = (seed * 1664525 + 1013904223) % 4294967296;
    return seed / 4294967296;
  }

  // Nube de estrellas y polvo estelar distribuida de forma continua y realista
  const stars = [];
  const totalStars = window.matchMedia('(max-width: 680px)').matches ? 1500 : 2300;

  for (let i = 0; i < totalStars; i++) {
    const u = Math.pow(rand(), 0.55);
    const radiusDist = u * 270;
    const armCount = 4;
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

    stars.push({
      radiusDist,
      baseAngle,
      size,
      color: `rgba(${r}, ${g}, ${b}, ${alpha.toFixed(2)})`,
      speedFactor: 0.72 - u * 0.24
    });
  }

  let angle = 0;
  let angularVelocity = 0.42;
  let tiltAngle = -0.26;
  let isDragging = false;
  let lastPointerX = 0;
  let lastPointerY = 0;
  let last = performance.now();
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  let inView = true;
  if (typeof IntersectionObserver !== 'undefined') {
    const observer = new IntersectionObserver(entries => {
      inView = entries[0]?.isIntersecting ?? true;
    }, { threshold: 0.02 });
    observer.observe(wrap);
  }
  document.addEventListener('visibilitychange', () => { last = performance.now(); });

  wrap.addEventListener('pointerdown', function (e) {
    isDragging = true;
    lastPointerX = e.clientX;
    lastPointerY = e.clientY;
    wrap.style.cursor = 'grabbing';
    try { wrap.setPointerCapture(e.pointerId); } catch (_) {}
  });

  wrap.addEventListener('pointermove', function (e) {
    if (!isDragging) return;
    const dx = e.clientX - lastPointerX;
    const dy = e.clientY - lastPointerY;
    lastPointerX = e.clientX;
    lastPointerY = e.clientY;

    // Giro horizontal/circular con arrastre y ajuste sutil de inclinación con movimiento vertical
    const deltaAngle = dx * 0.012;
    angle += deltaAngle;
    angularVelocity = angularVelocity * 0.5 + (dx * 0.06) * 0.5;
    tiltAngle = Math.max(-0.75, Math.min(0.25, tiltAngle + dy * 0.0025));
  });

  function releasePointer(e) {
    if (!isDragging) return;
    isDragging = false;
    wrap.style.cursor = 'grab';
    if (e && wrap.hasPointerCapture && wrap.hasPointerCapture(e.pointerId)) {
      try { wrap.releasePointerCapture(e.pointerId); } catch (_) {}
    }
  }

  wrap.addEventListener('pointerup', releasePointer);
  wrap.addEventListener('pointercancel', releasePointer);
  wrap.addEventListener('lostpointercapture', () => { isDragging = false; wrap.style.cursor = 'grab'; });

  function frame(now) {
    const dt = Math.min(0.05, (now - last) / 1000);
    last = now;

    if (!isDragging && !reducedMotion) {
      // Recupera la rotación lenta tras el arrastre manual.
      angularVelocity += (0.42 - angularVelocity) * Math.min(1, dt * 2.5);
      angle += dt * angularVelocity;
    }
    if (document.hidden || !inView) {
      last = now;
      requestAnimationFrame(frame);
      return;
    }

    ctx.clearRect(0, 0, W, H);

    const tiltCos = Math.cos(tiltAngle);
    const tiltSin = Math.sin(tiltAngle);
    const squashY = 0.42;

    ctx.save();
    ctx.translate(cx, cy);
    ctx.rotate(tiltAngle);
    ctx.scale(1, squashY);

    // 1. Luz posterior cian ampliada, más clara hacia blanco y con mayor glow
    ctx.save();
    ctx.shadowColor = 'rgba(180, 242, 255, 0.85)';
    ctx.shadowBlur = 34;

    const cyanBackGlow = ctx.createRadialGradient(-16, 8, 12, 0, 0, 315);
    cyanBackGlow.addColorStop(0, 'rgba(232, 252, 255, 0.52)');
    cyanBackGlow.addColorStop(0.32, 'rgba(145, 232, 255, 0.34)');
    cyanBackGlow.addColorStop(0.66, 'rgba(72, 196, 245, 0.16)');
    cyanBackGlow.addColorStop(0.9, 'rgba(32, 130, 200, 0.06)');
    cyanBackGlow.addColorStop(1, 'rgba(0, 0, 0, 0)');

    ctx.fillStyle = cyanBackGlow;
    ctx.beginPath();
    ctx.arc(0, 0, 315, 0, Math.PI * 2);
    ctx.fill();
    ctx.restore();

    // 2. Luz posterior morada ampliada (envuelve el núcleo por detrás)
    const purpleBackGlow = ctx.createRadialGradient(14, -8, 16, 0, 0, 295);
    purpleBackGlow.addColorStop(0, 'rgba(162, 82, 242, 0.36)');
    purpleBackGlow.addColorStop(0.48, 'rgba(122, 48, 205, 0.20)');
    purpleBackGlow.addColorStop(0.80, 'rgba(82, 28, 155, 0.08)');
    purpleBackGlow.addColorStop(1, 'rgba(0, 0, 0, 0)');

    ctx.fillStyle = purpleBackGlow;
    ctx.beginPath();
    ctx.arc(0, 0, 295, 0, Math.PI * 2);
    ctx.fill();

    // 3. Luz central principal blanco amarillenta
    const bulgeGrad = ctx.createRadialGradient(0, 0, 2, 0, 0, 145);
    bulgeGrad.addColorStop(0, 'rgba(255, 251, 232, 0.95)');
    bulgeGrad.addColorStop(0.32, 'rgba(250, 226, 175, 0.42)');
    bulgeGrad.addColorStop(0.75, 'rgba(220, 195, 145, 0.12)');
    bulgeGrad.addColorStop(1, 'rgba(0, 0, 0, 0)');

    ctx.fillStyle = bulgeGrad;
    ctx.beginPath();
    ctx.arc(0, 0, 145, 0, Math.PI * 2);
    ctx.fill();

    ctx.restore();

    // Dibujar estrellas rotando sobre el eje del disco
    for (let i = 0; i < stars.length; i++) {
      const s = stars[i];
      const a = s.baseAngle + angle * s.speedFactor;
      const lx = Math.cos(a) * s.radiusDist;
      const ly = Math.sin(a) * s.radiusDist * squashY;

      const rx = lx * tiltCos - ly * tiltSin;
      const ry = lx * tiltSin + ly * tiltCos;

      ctx.fillStyle = s.color;
      ctx.beginPath();
      ctx.arc(cx + rx, cy + ry, s.size, 0, Math.PI * 2);
      ctx.fill();
    }

    requestAnimationFrame(frame);
  }

  requestAnimationFrame(frame);
})();