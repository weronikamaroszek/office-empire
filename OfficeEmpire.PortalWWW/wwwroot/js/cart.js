// Funkcja ładująca zawartość koszyka z localStorage i aktualizująca interfejs
function loadCart() {
    // Pobram koszyk z localStorage lub pustej tablicy, jeśli nie istnieje
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    const cartDiv = document.getElementById('cart-items');
    const totalDiv = document.getElementById('cart-total');
    const checkoutBtn = document.getElementById('checkout-btn');

    // Jeśli koszyk jest pusty, pokazuje stosowny komunikat i ukrywam przycisk checkout
    if (cart.length === 0) {
        cartDiv.innerHTML = '<p>Your cart is empty</p>';
        totalDiv.innerHTML = '';
        checkoutBtn.style.display = 'none';
        return;
    }

    // Pokażę przycisk "checkout", bo koszyk zawiera produkty
    checkoutBtn.style.display = 'block';

    let html = '';
    let total = 0;

    // Przejdę po wszystkich produktach w koszyku i zbuduję ich widok
    cart.forEach((item, index) => {
        total += item.price * item.quantity;
        html += `
            <div class="row mb-3 p-3 border align-items-center">
                <div class="col-md-2">
                    <img src="${item.image}" alt="${item.name}" style="width: 60px; height: 60px; object-fit: contain;">
                </div>
                <div class="col-md-4">
                    <h5>${item.name}</h5>
                    <small class="text-muted">1-2 days</small>
                </div>
                <div class="col-md-2">
                    <input type="number" value="${item.quantity}" min="1"
                           onchange="updateItem(${index}, this.value)"
                           class="form-control" style="width: 80px;">
                </div>
                <div class="col-md-2 text-end">
                    <strong>${(item.price * item.quantity).toFixed(2)} $</strong>
                </div>
                <div class="col-md-2 text-end">
                    <button onclick="removeItem(${index})" class="btn btn-sm btn-danger">Remove</button>
                </div>
            </div>
        `;
    });

    // Wstawiam produkty do kontenera
    cartDiv.innerHTML = html;

    // Wyświetlam całkowitą cenę
    totalDiv.innerHTML = `
        <div class="mt-4 p-3 bg-light">
            <h4>Total: ${total.toFixed(2)} $</h4>
        </div>
    `;
}

// Aktualizuję ilość danego produktu
function updateItem(index, newQuantity) {
    let cart = JSON.parse(localStorage.getItem('cart') || '[]');
    // Jeśli ilość jest mniejsza lub równa 0, usuwam produkt
    if (newQuantity <= 0) {
        cart.splice(index, 1);
    } else {
        cart[index].quantity = parseInt(newQuantity);
    }
    // Zapisuję nową wersję koszyka i odświeżam widok
    localStorage.setItem('cart', JSON.stringify(cart));
    loadCart();
    updateCartCounter();
}

// Usuwam produkt z koszyka
function removeItem(index) {
    let cart = JSON.parse(localStorage.getItem('cart') || '[]');
    cart.splice(index, 1);
    localStorage.setItem('cart', JSON.stringify(cart));
    loadCart();
    updateCartCounter();
}

// Aktualizuję licznik produktów w nagłówku strony
function updateCartCounter() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);

    const cartBtn = document.querySelector('a[href="/Store/Cart"] span strong');
    if (cartBtn) {
        cartBtn.textContent = `Cart (${totalItems})`;
    }
}

// Przechodzę do etapu składania zamówienia
function goToCheckout() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    if (cart.length === 0) {
        alert('Cart is empty!');
        return;
    }

    // Tworzę formularz z danymi koszyka i go wysyłam
    const form = document.createElement('form');
    form.method = 'POST';
    form.action = '/Store/StartCheckout';

    const cartInput = document.createElement('input');
    cartInput.type = 'hidden';
    cartInput.name = 'cartData';
    cartInput.value = JSON.stringify(cart);

    form.appendChild(cartInput);
    document.body.appendChild(form);
    form.submit();
}
// Po załadowaniu strony od razu ładuję koszyk
document.addEventListener('DOMContentLoaded', loadCart);