// Dodaję produkt do koszyka
function addToCart() {
    // Pobieram ilość z pola typu number
    const quantity = document.querySelector('input[type="number"]').value;

    // Pobieram dane produktu z atrybutów data-
    const productContainer = document.querySelector('[data-product-id]');
    const product = {
        id: parseInt(productContainer.dataset.productId),
        name: productContainer.dataset.productName,
        price: parseFloat(productContainer.dataset.productPrice),
        image: productContainer.dataset.productImage
    };

    // Wczytuję aktualny koszyk z localStorage
    let cart = JSON.parse(localStorage.getItem('cart') || '[]');


    // Sprawdzam, czy produkt już jest w koszyku
    const existingItem = cart.find(item => item.id === product.id);
    if (existingItem) {
        // Jeśli tak, zwiększam jego ilość
        existingItem.quantity += parseInt(quantity);
    } else {
        // Jeśli nie, dodaję go jako nowy wpis
        cart.push({ ...product, quantity: parseInt(quantity) });
    }

    // Zapisuję zmieniony koszyk do localStorage
    localStorage.setItem('cart', JSON.stringify(cart));

    // Aktualizuję licznik produktów w koszyku
    updateCartCounter();
    alert('Product added to cart!');
}

// Liczę łączną ilość produktów i aktualizuję licznik w nagłówku
function updateCartCounter() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);

    const cartBtn = document.querySelector('a[href="/Store/Cart"] span strong');
    if (cartBtn) {
        cartBtn.textContent = `Cart (${totalItems})`;
    }
}
// Po załadowaniu strony od razu aktualizuję licznik koszyka
document.addEventListener('DOMContentLoaded', updateCartCounter);