(() => {
  const cartCount = document.querySelector('#cart-count'); const cartButton = document.querySelector('#cart-button'); let itemsInCart = 0;
  document.querySelectorAll('.add-to-cart').forEach((button) => button.addEventListener('click', () => { itemsInCart += 1; if (cartCount) { cartCount.textContent = String(itemsInCart); cartCount.classList.remove('hidden'); } if (cartButton) { cartButton.classList.remove('cart-pop'); void cartButton.offsetWidth; cartButton.classList.add('cart-pop'); } const originalText = button.textContent; button.textContent = 'Đã thêm'; window.setTimeout(() => { button.textContent = originalText; }, 1200); }));
  const search = document.querySelector('#product-search'); const cards = document.querySelectorAll('.product-card'); const noResults = document.querySelector('#no-results'); let category = 'all';
  const filter = () => { const query = (search?.value || '').trim().toLocaleLowerCase('vi'); let matches = 0; cards.forEach((card) => { const nameMatch = (card.dataset.name || '').toLocaleLowerCase('vi').includes(query); const badge = card.querySelector('span')?.textContent?.trim() || ''; const categoryMatch = category === 'all' || badge === category; const isMatch = nameMatch && categoryMatch; card.classList.toggle('hidden', !isMatch); if (isMatch) matches += 1; }); if (noResults) noResults.classList.toggle('hidden', matches !== 0); };
  if (search) search.addEventListener('input', filter);
  document.querySelectorAll('.category-filter').forEach((button) => button.addEventListener('click', () => { category = button.dataset.category || 'all'; document.querySelector('#san-pham')?.scrollIntoView({ behavior: 'smooth', block: 'start' }); filter(); }));
  document.querySelectorAll('.product-card, article:has(form[action*="AddProduct"])').forEach((card) => card.addEventListener('click', (event) => {
    if (event.target.closest('button, form, input, a')) return;
    const id = card.querySelector('input[name="productId"]')?.value;
    if (id) window.location.href = `/Products/Details/${id}`;
  }));
})();
