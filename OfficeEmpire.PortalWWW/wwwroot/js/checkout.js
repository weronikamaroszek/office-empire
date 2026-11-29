
// Po załadowaniu strony uruchamiam ładowanie podsumowania zamówienia
document.addEventListener('DOMContentLoaded', function () {
    loadOrderSummary();
});

// Ładuję dane koszyka i tworzę podsumowanie zamówienia
function loadOrderSummary() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');

    // Jeśli koszyk jest pusty, przekierowuję użytkownika do widoku koszyka
    if (cart.length === 0) {
        window.location.href = '/Store/Cart';
        return;
    }

    const summaryDiv = document.getElementById('order-summary');
    let html = '';
    let total = 0;

    // Dla każdego produktu obliczam sumę i buduję HTML
    cart.forEach(item => {
        const itemTotal = item.price * item.quantity;
        total += itemTotal;

        html += `
            <div class="d-flex justify-content-between mb-2">
                <div>
                    <div class="fw-bold">${item.name}</div>
                    <small class="text-muted">Qty: ${item.quantity}</small>
                </div>
                <div>$${itemTotal.toFixed(2)}</div>
            </div>
        `;
    });

    // Wstawiam podsumowanie do kontenera HTML
    summaryDiv.innerHTML = html;

    // Ustawiam łączną kwotę zamówienia
    document.getElementById('total-price').textContent = '$' + total.toFixed(2);

    // Przypisuję dane koszyka i kwotę do ukrytych pól formularza
    document.querySelector('input[name="CartItemsJson"]').value = JSON.stringify(cart);
    document.querySelector('input[name="TotalAmount"]').value = total.toFixed(2);
}