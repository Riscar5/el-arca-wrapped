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
  let dragging = false;
  let lastX = 0;
  let lastY = 0;
  let lastFrame = performance.now();
  let visible = true;
  let yawVelocity = 0.42;
  let pitchVelocity = 0;

  const AUTO_ROTATION_SPEED = 0.42; // radians/second, around the ship's Y axis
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

  // Central fuselage, nose and cockpit.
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

  // Four swept wings and their edge details: X silhouette.
  for (const sx of [-1, 1]) {
    for (const sy of [-1, 1]) {
      const angle = Math.atan2(sy * .74, sx * 1.42);
      const cx = sx * 1.18;
      const cy = sy * .61;
      const cz = -.42;
      addBox(cx, cy, cz, 2.38, .42, .075, angle);
      const c = Math.cos(angle);
      const s = Math.sin(angle);
      const point = (u, v, z) => [cx + u * c - v * s, cy + u * s + v * c, z];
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
    dpr = Math.min(window.devicePixelRatio || 1, 2);
    canvas.width = Math.floor(width * dpr);
    canvas.height = Math.floor(height * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
  }
  resize();
  window.addEventListener('resize', resize, { passive: true });
  if (typeof ResizeObserver !== 'undefined') new ResizeObserver(resize).observe(stage);

  canvas.addEventListener('pointerdown', (event) => {
    event.preventDefault();
    dragging = true;
    lastX = event.clientX;
    lastY = event.clientY;
    yawVelocity = 0;
    pitchVelocity = 0;
    canvas.style.cursor = 'grabbing';
    try { canvas.setPointerCapture(event.pointerId); } catch (_) {}
  });
  canvas.addEventListener('pointermove', (event) => {
    if (!dragging) return;
    const dx = event.clientX - lastX;
    const dy = event.clientY - lastY;
    lastX = event.clientX;
    lastY = event.clientY;
    yaw += dx * .009;      // Horizontal drag rotates around Y.
    pitch = clamp(pitch + dy * .009, -1.05, 1.05);
    yawVelocity = dx * .06;
    pitchVelocity = dy * .035;
  });
  const release = (event) => {
    if (!dragging) return;
    dragging = false;
    canvas.style.cursor = 'grab';
    if (event && canvas.hasPointerCapture?.(event.pointerId)) {
      try { canvas.releasePointerCapture(event.pointerId); } catch (_) {}
    }
  };
  canvas.addEventListener('pointerup', release);
  canvas.addEventListener('pointercancel', release);
  canvas.addEventListener('lostpointercapture', () => {
    dragging = false;
    canvas.style.cursor = 'grab';
  });

  if (typeof IntersectionObserver !== 'undefined') {
    new IntersectionObserver((entries) => {
      visible = entries[0]?.isIntersecting ?? true;
      lastFrame = performance.now();
    }, { threshold: .02 }).observe(stage);
  }

  let projected = [];
  function project(x, y, z) {
    const cy = Math.cos(yaw), sy = Math.sin(yaw);
    const cx = Math.cos(pitch), sx = Math.sin(pitch);
    const rx = x * cy + z * sy;
    const rz = -x * sy + z * cy;
    const ry = y * cx - rz * sx;
    const depth = 6.3 + y * sx + rz * cx;
    if (depth <= .45) return null;
    const scale = Math.min(width, height) * .58 / depth;
    return { x: width / 2 + rx * scale, y: height / 2 - ry * scale };
  }
  function draw(edges, stroke, lineWidth) {
    ctx.strokeStyle = stroke;
    ctx.lineWidth = lineWidth;
    ctx.beginPath();
    for (const [a, b] of edges) {
      const p = projected[a];
      const q = projected[b];
      if (p && q) { ctx.moveTo(p.x, p.y); ctx.lineTo(q.x, q.y); }
    }
    ctx.stroke();
  }

  function frame(now) {
    const dt = Math.min(.05, Math.max(0, (now - lastFrame) / 1000));
    lastFrame = now;
    if (document.hidden || !visible) {
      requestAnimationFrame(frame);
      return;
    }

    if (!dragging) {
      yawVelocity += (AUTO_ROTATION_SPEED - yawVelocity) * Math.min(1, dt * 1.8);
      pitchVelocity *= Math.pow(.08, dt);
      yaw += yawVelocity * dt;
      pitch = clamp(pitch + pitchVelocity * dt, -1.05, 1.05);
    }

    ctx.clearRect(0, 0, width, height);
    const halo = ctx.createRadialGradient(width*.5,height*.52,2,width*.5,height*.52,Math.min(width,height)*.48);
    halo.addColorStop(0,'rgba(87,220,255,.13)');
    halo.addColorStop(.55,'rgba(165,83,255,.08)');
    halo.addColorStop(1,'rgba(255,70,190,0)');
    ctx.save();
    ctx.globalCompositeOperation = 'screen';
    ctx.fillStyle = halo;
    ctx.fillRect(0,0,width,height);
    ctx.restore();

    projected = vertices.map(([x,y,z]) => project(x,y,z));
    ctx.lineCap = 'round';
    ctx.lineJoin = 'round';
    ctx.save();
    ctx.globalCompositeOperation = 'screen';
    ctx.shadowColor = 'rgba(99,244,255,.72)';
    ctx.shadowBlur = 14;
    draw(mainEdges,'rgba(99,244,255,.16)',10);
    ctx.shadowBlur = 7;
    draw(mainEdges,'rgba(255,77,184,.25)',4.4);
    ctx.shadowColor = 'rgba(99,244,255,.82)';
    ctx.shadowBlur = 4;
    draw(mainEdges,'rgba(220,250,255,.96)',1.35);
    ctx.shadowBlur = 2;
    draw(detailEdges,'rgba(230,246,255,.8)',.8);
    ctx.restore();

    requestAnimationFrame(frame);
  }

  canvas.style.cursor = 'grab';
  requestAnimationFrame(frame);
})();
