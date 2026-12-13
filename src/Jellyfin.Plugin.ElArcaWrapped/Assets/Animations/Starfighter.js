(() => {
  const stage = document.querySelector('.neon-ship-stage');
  const canvas = stage?.querySelector('.neon-ship-canvas');
  if (!stage || !canvas) return;

  const ctx = canvas.getContext('2d', { alpha: true });
  if (!ctx) return;

  let width = 1;
  let height = 1;
  let dpr = 1;
  let yaw = 0.62;
  let pitch = 0.24;
  let zoom = 1.7; // 70% larger than the original default ship scale.
  let dragging = false;
  let activePointerId = null;
  const activePointers = new Map();
  let pinchStart = null;
  let lastX = 0;
  let lastY = 0;
  let lastFrame = performance.now();
  let lastRenderedFrame = 0;
  let visible = true;
  let yawVelocity = 0.42;
  let pitchVelocity = 0;
  let rafId = 0;
  let haloGradient = null;
  let cosYaw = Math.cos(yaw);
  let sinYaw = Math.sin(yaw);
  let cosPitch = Math.cos(pitch);
  let sinPitch = Math.sin(pitch);

  const AUTO_ROTATION_SPEED = 0.42;
  const TARGET_FPS = 30;
  const MIN_ZOOM = 0.65;
  const MAX_ZOOM = 3.2;
  const MIN_FRAME_INTERVAL = 1000 / TARGET_FPS;
  const clamp = (value, min, max) => Math.max(min, Math.min(max, value));
  const vertices = [];
  const mainEdges = [];
  const detailEdges = [];

  const addVertex = (x, y, z) => {
    vertices.push([x, y, z]);
    return vertices.length - 1;
  };
  const addEdge = (a, b, detail = false) => (detail ? detailEdges : mainEdges).push([a, b]);
  const addLine = (a, b, detail = false) => addEdge(addVertex(...a), addVertex(...b), detail);

  function addBox(cx, cy, cz, sx, sy, sz, angle = 0, detail = false) {
    const c = Math.cos(angle);
    const s = Math.sin(angle);
    const base = vertices.length;
    const points = [
      [-sx / 2, -sy / 2, -sz / 2], [sx / 2, -sy / 2, -sz / 2],
      [sx / 2, sy / 2, -sz / 2], [-sx / 2, sy / 2, -sz / 2],
      [-sx / 2, -sy / 2, sz / 2], [sx / 2, -sy / 2, sz / 2],
      [sx / 2, sy / 2, sz / 2], [-sx / 2, sy / 2, sz / 2]
    ];
    points.forEach(([x, y, z]) => vertices.push([
      cx + x * c - y * s,
      cy + x * s + y * c,
      cz + z
    ]));
    for (const [a, b] of [
      [0,1],[1,2],[2,3],[3,0],[4,5],[5,6],[6,7],[7,4],
      [0,4],[1,5],[2,6],[3,7]
    ]) addEdge(base + a, base + b, detail);
  }

  const fuselageRings = [];
  for (const [z, rx, ry] of [[-1.6,.30,.23],[-.9,.27,.20],[-.15,.18,.14],[.8,.12,.095],[1.75,.055,.05],[2.25,.012,.012]]) {
    const ring = [];
    for (let i = 0; i < 10; i++) {
      const a = i * Math.PI * 2 / 10;
      ring.push(addVertex(Math.cos(a) * rx, Math.sin(a) * ry, z));
    }
    fuselageRings.push(ring);
  }
  fuselageRings.forEach((ring, r) => {
    for (let i = 0; i < ring.length; i++) {
      addEdge(ring[i], ring[(i + 1) % ring.length]);
      if (r < fuselageRings.length - 1) addEdge(ring[i], fuselageRings[r + 1][i], i % 2 === 0);
    }
  });
  addBox(0, -.045, -.45, .52, .25, 1.55);
  addLine([-.15,.19,-.25],[0,.37,.45],true);
  addLine([0,.37,.45],[.15,.19,-.25],true);
  addLine([-.15,.19,-.25],[.15,.19,-.25],true);
  addLine([0,.37,.45],[0,.19,.95],true);
  addBox(0,.23,-.72,.24,.22,.38,Math.PI/2,true);

  for (const sx of [-1, 1]) {
    for (const sy of [-1, 1]) {
      const angle = Math.atan2(sy * .74, sx * 1.42);
      const wingX = sx * 1.18;
      const wingY = sy * .61;
      const cz = -.42;
      addBox(wingX, wingY, cz, 2.38, .42, .075, angle);
      const c = Math.cos(angle);
      const s = Math.sin(angle);
      const point = (u, v, z) => [wingX + u * c - v * s, wingY + u * s + v * c, z];
      addLine(point(-1.06,0,cz+.045), point(1.05,0,cz+.045), true);
      for (const u of [-.7,-.15,.4,.92]) {
        addLine(point(u,-.19,cz+.05), point(u,.19,cz+.05), true);
      }
      const engine = point(-.54,0,-.72);
      addBox(engine[0],engine[1],engine[2],.54,.3,.62,angle);
      const tip = point(1.23,0,cz);
      addLine([tip[0],tip[1],tip[2]-.65],[tip[0],tip[1],tip[2]+.82]);
      addLine([tip[0]-.055,tip[1]-.055,tip[2]+.5],[tip[0]+.055,tip[1]+.055,tip[2]+.5],true);
    }
  }

  function resize() {
    const rect = stage.getBoundingClientRect();
    width = Math.max(1, Math.floor(rect.width || stage.clientWidth || 420));
    height = Math.max(1, Math.floor(rect.height || stage.clientHeight || 320));
    dpr = Math.min(window.devicePixelRatio || 1, 1.25);

    const pixelWidth = Math.max(1, Math.floor(width * dpr));
    const pixelHeight = Math.max(1, Math.floor(height * dpr));
    if (canvas.width !== pixelWidth || canvas.height !== pixelHeight) {
      canvas.width = pixelWidth;
      canvas.height = pixelHeight;
    }
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);

    const radius = Math.min(width, height) * 0.48;
    haloGradient = ctx.createRadialGradient(width * 0.5, height * 0.52, 2, width * 0.5, height * 0.52, radius);
    haloGradient.addColorStop(0, 'rgba(87,220,255,.13)');
    haloGradient.addColorStop(.55, 'rgba(165,83,255,.08)');
    haloGradient.addColorStop(1, 'rgba(255,70,190,0)');
  }

  resize();
  stage.classList.add('is-enhanced');
  window.addEventListener('resize', resize, { passive: true });
  if (typeof ResizeObserver !== 'undefined') new ResizeObserver(resize).observe(stage);

  const pointerDistance = (a, b) => Math.hypot(a.x - b.x, a.y - b.y);

  canvas.addEventListener('wheel', (event) => {
    event.preventDefault();
    const scale = event.deltaMode === 1 ? .075 : .00125;
    zoom = clamp(zoom * Math.exp(-event.deltaY * scale), MIN_ZOOM, MAX_ZOOM);
  }, { passive: false });

  canvas.addEventListener('pointerdown', (event) => {
    event.preventDefault();
    activePointers.set(event.pointerId, { x: event.clientX, y: event.clientY });
    try { canvas.setPointerCapture(event.pointerId); } catch (_) {}

    if (activePointers.size >= 2) {
      const points = Array.from(activePointers.values()).slice(0, 2);
      dragging = false;
      activePointerId = null;
      pinchStart = {
        distance: Math.max(1, pointerDistance(points[0], points[1])),
        zoom
      };
      canvas.style.cursor = 'zoom-in';
      return;
    }

    dragging = true;
    activePointerId = event.pointerId;
    lastX = event.clientX;
    lastY = event.clientY;
    yawVelocity = 0;
    pitchVelocity = 0;
    canvas.style.cursor = 'grabbing';
  });

  canvas.addEventListener('pointermove', (event) => {
    if (!activePointers.has(event.pointerId)) return;
    activePointers.set(event.pointerId, { x: event.clientX, y: event.clientY });

    if (pinchStart && activePointers.size >= 2) {
      const points = Array.from(activePointers.values()).slice(0, 2);
      const distance = Math.max(1, pointerDistance(points[0], points[1]));
      zoom = clamp(pinchStart.zoom * (distance / pinchStart.distance), MIN_ZOOM, MAX_ZOOM);
      return;
    }

    if (!dragging || event.pointerId !== activePointerId) return;
    const dx = event.clientX - lastX;
    const dy = event.clientY - lastY;
    lastX = event.clientX;
    lastY = event.clientY;
    yaw += dx * .009;
    pitch = clamp(pitch + dy * .009, -1.05, 1.05);
    yawVelocity = clamp(dx * .06, -2, 2);
    pitchVelocity = clamp(dy * .035, -1.5, 1.5);
  });

  const release = (event) => {
    if (event) {
      activePointers.delete(event.pointerId);
      if (canvas.hasPointerCapture?.(event.pointerId)) {
        try { canvas.releasePointerCapture(event.pointerId); } catch (_) {}
      }
    }

    if (pinchStart) {
      pinchStart = null;
      dragging = false;
      activePointerId = null;
      canvas.style.cursor = 'grab';
      return;
    }

    if (!dragging || (event && event.pointerId !== activePointerId)) return;
    dragging = false;
    activePointerId = null;
    canvas.style.cursor = 'grab';
  };
  canvas.addEventListener('pointerup', release);
  canvas.addEventListener('pointercancel', release);
  canvas.addEventListener('lostpointercapture', (event) => {
    activePointers.delete(event.pointerId);
    pinchStart = null;
    dragging = false;
    activePointerId = null;
    canvas.style.cursor = 'grab';
  });

  function updateProjectionBasis() {
    cosYaw = Math.cos(yaw);
    sinYaw = Math.sin(yaw);
    cosPitch = Math.cos(pitch);
    sinPitch = Math.sin(pitch);
  }

  function project(x, y, z) {
    const rx = x * cosYaw + z * sinYaw;
    const rz = -x * sinYaw + z * cosYaw;
    const ry = y * cosPitch - rz * sinPitch;
    const depth = 6.3 + y * sinPitch + rz * cosPitch;
    if (depth <= .45) return null;
    const scale = Math.min(width, height) * .58 * zoom / depth;
    return { x: width / 2 + rx * scale, y: height / 2 - ry * scale };
  }

  const projected = new Array(vertices.length);
  function draw(edges, stroke, lineWidth) {
    ctx.strokeStyle = stroke;
    ctx.lineWidth = lineWidth;
    ctx.beginPath();
    for (let i = 0; i < edges.length; i++) {
      const edge = edges[i];
      const p = projected[edge[0]];
      const q = projected[edge[1]];
      if (p && q) {
        ctx.moveTo(p.x, p.y);
        ctx.lineTo(q.x, q.y);
      }
    }
    ctx.stroke();
  }

  function stopLoop() {
    if (rafId) cancelAnimationFrame(rafId);
    rafId = 0;
  }

  function frame(now) {
    rafId = 0;
    if (document.hidden || !visible) return;

    if (lastRenderedFrame && now - lastRenderedFrame < MIN_FRAME_INTERVAL) {
      rafId = requestAnimationFrame(frame);
      return;
    }

    const dt = Math.min(.05, Math.max(0, (now - lastFrame) / 1000));
    lastFrame = now;
    lastRenderedFrame = now;

    if (!dragging) {
      yawVelocity += (AUTO_ROTATION_SPEED - yawVelocity) * Math.min(1, dt * 1.8);
      pitchVelocity *= Math.pow(.08, dt);
      yaw += yawVelocity * dt;
      pitch = clamp(pitch + pitchVelocity * dt, -1.05, 1.05);
    }

    updateProjectionBasis();
    for (let i = 0; i < vertices.length; i++) {
      const v = vertices[i];
      projected[i] = project(v[0], v[1], v[2]);
    }

    ctx.clearRect(0, 0, width, height);
    ctx.fillStyle = haloGradient;
    ctx.globalCompositeOperation = 'screen';
    ctx.fillRect(0, 0, width, height);

    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    ctx.globalCompositeOperation = 'screen';

    // Three inexpensive strokes replace four shadowBlur passes.
    draw(mainEdges, 'rgba(70,220,255,.14)', 7);
    draw(mainEdges, 'rgba(220,250,255,.96)', 1.35);
    draw(detailEdges, 'rgba(230,246,255,.8)', .8);

    ctx.globalCompositeOperation = 'source-over';
    rafId = requestAnimationFrame(frame);
  }

  function startLoop() {
    if (!rafId && !document.hidden && visible) {
      lastFrame = performance.now();
      lastRenderedFrame = 0;
      rafId = requestAnimationFrame(frame);
    }
  }

  if (typeof IntersectionObserver !== 'undefined') {
    new IntersectionObserver((entries) => {
      visible = entries[0]?.isIntersecting ?? true;
      if (visible) startLoop();
      else stopLoop();
    }, { threshold: .02 }).observe(stage);
  }

  document.addEventListener('visibilitychange', () => {
    if (document.hidden) stopLoop();
    else startLoop();
  });

  canvas.style.cursor = 'grab';
  canvas.style.touchAction = 'none';
  startLoop();
})();