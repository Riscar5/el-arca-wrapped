(() => {
  // MonthlyChartInteraction: let touch taps trigger the same short pulse as mouse hover.
  const timers = new WeakMap();
  const pulseDuration = 900;

  document.addEventListener('pointerdown', (event) => {
    const item = event.target.closest?.('[data-month-item]');
    if (!item || event.pointerType === 'mouse') return;

    item.classList.remove('month-touch-active');
    // Restart the CSS animation if the user taps the same month more than once.
    void item.getBoundingClientRect();
    item.classList.add('month-touch-active');

    const existing = timers.get(item);
    if (existing) window.clearTimeout(existing);
    const timer = window.setTimeout(() => {
      item.classList.remove('month-touch-active');
      timers.delete(item);
    }, pulseDuration);
    timers.set(item, timer);
  }, { passive: true });

  document.addEventListener('pointercancel', (event) => {
    const item = event.target.closest?.('[data-month-item]');
    if (!item) return;
    const timer = timers.get(item);
    if (timer) window.clearTimeout(timer);
    item.classList.remove('month-touch-active');
    timers.delete(item);
  }, { passive: true });
})();
