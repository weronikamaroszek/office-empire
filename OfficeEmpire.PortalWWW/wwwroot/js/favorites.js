
// Wczytuję ulubione produkty z localStorage i generuję ich widok
function loadFavorites() {
    const favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
    const favDiv = document.getElementById('favorites-items');

    // Jeśli lista jest pusta, pokazuję komunikat
    if (favorites.length === 0) {
        favDiv.innerHTML = '<p>No favorite products yet</p>';
        return;
    }

    let html = '';

    // Dla każdego ulubionego produktu tworzę HTML
    favorites.forEach((item, index) => {
        html += `
            <div class="row mb-3 p-3 border">
                <div class="col-md-2">
                    <img src="${item.image}" alt="${item.name}" style="width: 60px;">
                </div>
                <div class="col-md-6">
                    <h5><a href="/Store/ProductDetails/${item.id}" style="text-decoration: none; color: inherit;">${item.name}</a></h5>
                </div>
                <div class="col-md-2">
                    <strong>${item.price.toFixed(2)} $/pc</strong>
                </div>
                <div class="col-md-2">
                    <button onclick="removeFromFavorites(${index})" class="btn btn-sm btn-danger">Remove</button>
                </div>
            </div>
        `;
    });

    // Wstawiam wygenerowany kod do kontenera na stronie
    favDiv.innerHTML = html;
}

// Usuwam dany produkt z ulubionych i aktualizuję widok
function removeFromFavorites(index) {
    let favorites = JSON.parse(localStorage.getItem('favorites') || '[]');
    favorites.splice(index, 1); // Usuwam jeden element na podstawie indeksu
    localStorage.setItem('favorites', JSON.stringify(favorites)); // Zapisuję nową listę
    loadFavorites(); // Odświeżam widok
}

document.addEventListener('DOMContentLoaded', loadFavorites);