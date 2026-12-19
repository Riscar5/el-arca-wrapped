(() => {
  // Pause CSS/Web Animations whenever a hero or story is outside the viewport.
  // This also works for future horizontally-scrolling story tracks.
  if (typeof IntersectionObserver === 'undefined') return;

  const targets = document.querySelectorAll('.hero, .story, .story-chapter');
  if (!targets.length) return;

  const observer = new IntersectionObserver((entries) => {
    for (const entry of entries) {
      const animations = entry.target.getAnimations({ subtree: true });
      for (const animation of animations) {
        // The Milky Way runs on its own lightweight compositor animation.
        // Do not let nested hero/story visibility observations freeze it.
        if (animation.effect?.target?.matches?.('.constellation-galaxy-orbit')
          || animation.effect?.target?.closest?.('.constellation-galaxy-stage')) continue;

        if (entry.isIntersecting) {
          if (animation.playState === 'paused') animation.play();
        } else if (animation.playState === 'running') {
          animation.pause();
        }
      }
    }
  }, { threshold: 0.01 });

  targets.forEach((target) => observer.observe(target));
})();