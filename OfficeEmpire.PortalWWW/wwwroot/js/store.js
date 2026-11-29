// ==========================================
// FUNKCJE ULUBIONYCH - FAVORITES
// ==========================================


function toggleFavorite(btn) {

    // Szukam danych produktu w karcie
    const productCard = btn.closest('.product-card');
    const productId = parseInt(productCard.querySelector('.buy-btn').getAttribute('onclick').match(/\d+/)[0]);
    const productName = productCard.querySelector('.product-name a').textContent;
    const productPrice = parseFloat(productCard.querySelector('.price-value').textContent);
    const productImage = productCard.querySelector('.product-image img')?.src || '';

    // Przełączam klasę aktywności serduszka
    btn.classList.toggle('active');
    const icon = btn.querySelector('i');

    // Wczytuję ulubione z localStorage
    let favorites = JSON.parse(localStorage.getItem('favorites') || '[]');

    if (btn.classList.contains('active')) {

        // Dodaję do ulubionych
        icon.classList.replace('bi-heart', 'bi-heart-fill');

        const product = {
            id: productId,
            name: productName,
            price: productPrice,
            image: productImage
        };

        // Dodaję tylko jeśli jeszcze nie ma
        if (!favorites.find(item => item.id === productId)) {
            favorites.push(product);
        }
    } else {
        // Usuwam z ulubionych
        icon.classList.replace('bi-heart-fill', 'bi-heart');
        favorites = favorites.filter(item => item.id !== productId);
    }

    // Zapisuję zaktualizowaną listę
    localStorage.setItem('favorites', JSON.stringify(favorites));
    updateFavoritesCounter();
}

function updateFavoritesCounter() {
    const favorites = JSON.parse(localStorage.getItem('favorites') || '[]');

    const countSpan = document.getElementById('favorites-count');
    if (countSpan) {
        countSpan.textContent = favorites.length;
    }
}

function loadFavoriteStates() {
    const favorites = JSON.parse(localStorage.getItem('favorites') || '[]');

    // Przechodzę po wszystkich produktach i sprawdzam, czy są ulubione
    document.querySelectorAll('.product-card').forEach(card => {
        const productId = parseInt(card.querySelector('.buy-btn').getAttribute('onclick').match(/\d+/)[0]);
        const favoriteBtn = card.querySelector('.favorite-btn');
        const icon = favoriteBtn.querySelector('i');

        // Jeśli produkt jest w ulubionych, ustawiam czerwone serduszko
        if (favorites.find(item => item.id === productId)) {
            favoriteBtn.classList.add('active');
            icon.classList.replace('bi-heart', 'bi-heart-fill');
        }
    });
}

// ==========================================
// FUNKCJE KOSZYKA - CART
// ==========================================

function updateQuantity(btn, change) {
    const input = btn.parentElement.querySelector('.quantity-input');
    let value = parseInt(input.value) + change;
    if (value < 1) value = 1;
    input.value = value;
}

function addToCartFromIndex(productId, button) {
    const productCard = button.closest('.product-card');
    const productName = productCard.querySelector('.product-name a').textContent;
    const productPrice = parseFloat(productCard.querySelector('.price-value').textContent);
    const productImage = productCard.querySelector('.product-image img')?.src || '';
    const quantity = parseInt(productCard.querySelector('.quantity-input').value);

    const product = {
        id: productId,
        name: productName,
        price: productPrice,
        image: productImage
    };

    let cart = JSON.parse(localStorage.getItem('cart') || '[]');

    const existingItem = cart.find(item => item.id === productId);
    if (existingItem) {
        existingItem.quantity += quantity;
    } else {
        cart.push({ ...product, quantity: quantity });
    }

    localStorage.setItem('cart', JSON.stringify(cart));
    updateCartCounter();
    alert('Added to cart!');
}

function updateCartCounter() {
    const cart = JSON.parse(localStorage.getItem('cart') || '[]');
    const totalItems = cart.reduce((sum, item) => sum + item.quantity, 0);

    // Znajduje przycisk Cart w dowolnym layoutcie
    const cartBtn = document.querySelector('a[href="/Store/Cart"] strong');
    if (cartBtn) {
        cartBtn.textContent = totalItems > 0 ? `Cart (${totalItems})` : 'Cart';
    }

    // Alternatywny selektor jeśli pierwszy nie działa
    const cartSpan = document.querySelector('a[href="/Store/Cart"] span strong');
    if (cartSpan) {
        cartSpan.textContent = totalItems > 0 ? `Cart (${totalItems})` : 'Cart';
    }
}



// ==========================================
// PROMOCJE
// ==========================================
function addToCartFromPromotions(productId, button) {
    const productCard = button.closest('.product-card');
    const productName = productCard.querySelector('.product-name a').textContent;
    const quantity = parseInt(productCard.querySelector('.quantity-input').value);

    // Sprawdzam czy to promocyjna cena (czerwona)
    const discountedPrice = productCard.querySelector('.price-value.text-danger');
    let productPrice, finalProductName;

    if (discountedPrice) {
        // Produkt z aktywną promocją
        productPrice = parseFloat(discountedPrice.textContent);
        const badge = productCard.querySelector('.product-badge').textContent;
        finalProductName = `${productName} (${badge})`;
    } else {
        // Produkt bez promocji lub z przyszłą promocją
        productPrice = parseFloat(productCard.querySelector('.price-value').textContent);
        finalProductName = productName;
    }

    const productImage = productCard.querySelector('.product-image img')?.src || '';

    const product = {
        id: productId,
        name: finalProductName,
        price: productPrice,
        image: productImage
    };

    let cart = JSON.parse(localStorage.getItem('cart') || '[]');

    const existingItem = cart.find(item => item.id === productId && item.name === finalProductName);
    if (existingItem) {
        existingItem.quantity += quantity;
    } else {
        cart.push({ ...product, quantity: quantity });
    }

    localStorage.setItem('cart', JSON.stringify(cart));
    updateCartCounter();

    if (discountedPrice) {
        alert('Added to cart with promotional price!');
    } else {
        alert('Added to cart!');
    }
}


// ==========================================
// INICJALIZACJA PO ZAŁADOWANIU STRONY
// ==========================================

document.addEventListener('DOMContentLoaded', function () {
    updateCartCounter();
    updateFavoritesCounter();
    loadFavoriteStates();

    console.log('Store.js loaded successfully');
});