const cartButtons = document.querySelectorAll<HTMLButtonElement>(".add-to-cart");
const cartCount = document.querySelector<HTMLElement>("#cart-count");
const cartButton = document.querySelector<HTMLElement>("#cart-button");
let itemsInCart = 0;
cartButtons.forEach((button) => button.addEventListener("click", () => { itemsInCart += 1; if (cartCount) { cartCount.textContent = String(itemsInCart); cartCount.classList.remove("hidden"); } cartButton?.classList.add("cart-pop"); }));
