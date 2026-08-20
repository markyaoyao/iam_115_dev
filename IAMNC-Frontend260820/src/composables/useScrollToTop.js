/**
 * 捲動指定元素到最上方
 *
 * @param {Object}
 * @param {HTMLElement} [el] - 直接傳 DOM
 * @param {string} [selector] - CSS selector（例如 '.detail-content'）
 * @param {Object} [options] - ScrollToOptions
 *
 * scrollToTop({ el: myRef.value })
 * scrollToTop({ selector: '.detail-content' })
 * scrollToTop({ selector: '.detail-content', options: { behavior: 'smooth' } })
 */
export function scrollToTop({ el, selector, options } = {}) {
  let target = el;

  if (!target && selector) {
    target = document.querySelector(selector);
  }

  if (!target) return;

  target.scrollTo({
    top: 0,
    behavior: 'auto',
    ...(options || {})
  });
}
