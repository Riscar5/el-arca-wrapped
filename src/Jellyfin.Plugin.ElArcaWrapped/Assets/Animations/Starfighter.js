(() => {
  const stage = document.querySelector('.neon-ship-stage');
  const canvas = stage?.querySelector('.neon-ship-canvas');
  if (!stage || !canvas) return;
  const ctx = canvas.getContext('2d');
  if (!ctx) return;

  let width = 1, height = 1, dpr = 1, yaw = .55, pitch = .28;
  let dragging = false, lastX = 0, lastY = 0, lastTime = performance.now(), visible = true;
  const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
  const vertices = [], mainEdges = [], detailEdges = [];
  const vertex = (x,y,z) => (vertices.push([x,y,z]), vertices.length - 1);
  const edge = (a,b,detail=false) => (detail ? detailEdges : mainEdges).push([a,b]);
  const line = (x1,y1,z1,x2,y2,z2,detail=false) => edge(vertex(x1,y1,z1),vertex(x2,y2,z2),detail);

  function orientedBox(cx,cy,cz,length,thickness,depth,angle,detail=false) {
    const c=Math.cos(angle), s=Math.sin(angle), base=vertices.length;
    for (const [x,y,z] of [[-length/2,-thickness/2,-depth/2],[length/2,-thickness/2,-depth/2],[length/2,thickness/2,-depth/2],[-length/2,thickness/2,-depth/2],[-length/2,-thickness/2,depth/2],[length/2,-thickness/2,depth/2],[length/2,thickness/2,depth/2],[-length/2,thickness/2,depth/2]]) {
      vertices.push([cx+x*c-y*s,cy+x*s+y*c,cz+z]);
    }
    for (const [a,b] of [[0,1],[1,2],[2,3],[3,0],[4,5],[5,6],[6,7],[7,4],[0,4],[1,5],[2,6],[3,7]]) edge(base+a,base+b,detail);
  }

  // Fuselage: broad rear, narrow pointed nose, cockpit and dorsal spine.
  const rings=[];
  for (const [z,rx,ry] of [[-1.6,.30,.23],[-.9,.27,.2],[-.15,.18,.14],[.8,.12,.095],[1.75,.055,.05],[2.25,.012,.012]]) {
    const ring=[];
    for (let i=0;i<8;i++){const a=i*Math.PI/4;ring.push(vertex(Math.cos(a)*rx,Math.sin(a)*ry,z));}
    rings.push(ring);
  }
  rings.forEach((ring,r)=>{for(let i=0;i<8;i++){edge(ring[i],ring[(i+1)%8]);if(r<rings.length-1)edge(ring[i],rings[r+1][i],i%2===0);}});
  orientedBox(0,-.045,-.45,.52,.25,1.55,0);
  // Canopy and central mechanical detail.
  line(-.15,.19,-.25,0,.37,.45,true); line(0,.37,.45,.15,.19,-.25,true);
  line(-.15,.19,-.25,.15,.19,-.25,true); line(0,.37,.45,0,.19,.95,true);
  orientedBox(0,.23,-.72,.24,.22,.38,Math.PI/2,true);

  // Four swept wings form the unmistakable X silhouette; each carries a cannon.
  for (const sx of [-1,1]) for (const sy of [-1,1]) {
    const angle=Math.atan2(sy*.74,sx*1.42);
    const cx=sx*1.18, cy=sy*.61, cz=-.42;
    orientedBox(cx,cy,cz,2.38,.42,.075,angle);
    const ca=Math.cos(angle), sa=Math.sin(angle);
    const point=(u,v,z)=>[cx+u*ca-v*sa,cy+u*sa+v*ca,z];
    const p1=point(-1.06,0,cz+.045), p2=point(1.05,0,cz+.045);
    line(p1[0],p1[1],p1[2],p2[0],p2[1],p2[2],true);
    for(const u of [-.7,-.15,.4,.92]) {
      const a=point(u,-.19,cz+.05), b=point(u,.19,cz+.05);
      line(a[0],a[1],a[2],b[0],b[1],b[2],true);
    }
    const engine=point(-.54,0,-.72);
    orientedBox(engine[0],engine[1],engine[2],.54,.3,.62,angle);
    const tip=point(1.23,0,cz);
    line(tip[0],tip[1],tip[2]-.65,tip[0],tip[1],tip[2]+.82);
    line(tip[0]-.055,tip[1]-.055,tip[2]+.5,tip[0]+.055,tip[1]+.055,tip[2]+.5,true);
  }

  function resize(){
    const rect=stage.getBoundingClientRect();
    width=Math.max(1,Math.floor(rect.width||stage.clientWidth||480));
    height=Math.max(1,Math.floor(rect.height||stage.clientHeight||340));
    dpr=Math.min(window.devicePixelRatio||1,2);
    canvas.width=Math.floor(width*dpr); canvas.height=Math.floor(height*dpr);
    ctx.setTransform(dpr,0,0,dpr,0,0);
  }
  resize();
  window.addEventListener('resize',resize,{passive:true});
  if(typeof ResizeObserver!=='undefined') new ResizeObserver(resize).observe(stage);

  canvas.addEventListener('pointerdown',e=>{dragging=true;lastX=e.clientX;lastY=e.clientY;canvas.style.cursor='grabbing';try{canvas.setPointerCapture(e.pointerId);}catch(_){}});
  const release=e=>{dragging=false;canvas.style.cursor='grab';if(e&&canvas.hasPointerCapture?.(e.pointerId)){try{canvas.releasePointerCapture(e.pointerId);}catch(_){}}};
  canvas.addEventListener('pointerup',release); canvas.addEventListener('pointercancel',release);
  canvas.addEventListener('lostpointercapture',()=>{dragging=false;canvas.style.cursor='grab';});
  canvas.addEventListener('pointermove',e=>{if(!dragging)return;const dx=e.clientX-lastX,dy=e.clientY-lastY;lastX=e.clientX;lastY=e.clientY;yaw+=dx*.009;pitch=Math.max(-1.05,Math.min(1.05,pitch+dy*.009));});
  if(typeof IntersectionObserver!=='undefined') new IntersectionObserver(entries=>{visible=entries[0]?.isIntersecting??true;lastTime=performance.now();},{threshold:.02}).observe(stage);

  function project(x,y,z){
    const cy=Math.cos(yaw),sy=Math.sin(yaw),cx=Math.cos(pitch),sx=Math.sin(pitch);
    const rx=x*cy+z*sy, rz=-x*sy+z*cy, ry=y*cx-rz*sx, depth=6.3+y*sx+rz*cx;
    if(depth<.5)return null;
    const scale=Math.min(width,height)*.58/depth;
    return {x:width/2+rx*scale,y:height/2-ry*scale};
  }
  function draw(edges,style,lineWidth){
    ctx.strokeStyle=style;ctx.lineWidth=lineWidth;ctx.beginPath();
    for(const [a,b] of edges){const p=projected[a],q=projected[b];if(p&&q){ctx.moveTo(p.x,p.y);ctx.lineTo(q.x,q.y);}}
    ctx.stroke();
  }
  let projected=[];
  function render(now){
    const dt=Math.min(.05,(now-lastTime)/1000);lastTime=now;
    if(document.hidden||!visible){requestAnimationFrame(render);return;}
    if(!dragging&&!reducedMotion)yaw+=dt*.42;
    ctx.clearRect(0,0,width,height);
    const halo=ctx.createRadialGradient(width*.5,height*.52,2,width*.5,height*.52,Math.min(width,height)*.48);
    halo.addColorStop(0,'rgba(87,220,255,.13)');halo.addColorStop(.55,'rgba(165,83,255,.08)');halo.addColorStop(1,'rgba(255,70,190,0)');
    ctx.save();ctx.globalCompositeOperation='screen';ctx.fillStyle=halo;ctx.fillRect(0,0,width,height);ctx.restore();
    projected=vertices.map(v=>project(v[0],v[1],v[2]));
    ctx.lineCap='round';ctx.lineJoin='round';
    ctx.save();ctx.globalCompositeOperation='screen';ctx.shadowColor='rgba(99,244,255,.72)';ctx.shadowBlur=14;draw(mainEdges,'rgba(99,244,255,.16)',10);ctx.shadowBlur=7;draw(mainEdges,'rgba(255,77,184,.25)',4.4);ctx.shadowColor='rgba(99,244,255,.82)';ctx.shadowBlur=4;draw(mainEdges,'rgba(220,250,255,.96)',1.35);ctx.shadowBlur=2;draw(detailEdges,'rgba(230,246,255,.8)',.8);ctx.restore();
    requestAnimationFrame(render);
  }
  requestAnimationFrame(render);
})();