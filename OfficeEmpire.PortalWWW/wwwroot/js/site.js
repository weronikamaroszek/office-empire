// Uruchamiam kod po załadowaniu drzewa DOM
document.addEventListener("DOMContentLoaded", function () {

    // Pobieram referencje do przełączników w nagłówku i stopce
    const headerSwitch = document.getElementById("accountTypeSwitch");
    const footerSwitch = document.getElementById("footerAccountSwitch");

    // Sprawdzam, czy oba przełączniki istnieją na stronie
    if (headerSwitch && footerSwitch) {

        // Tworzę funkcję, która synchronizuje stan przełączników
        function syncSwitches(source, target) {
            target.checked = source.checked;
            // Ustawiam stan docelowego przełącznika na taki sam jak źródła
        }

        // Gdy zmienię stan przełącznika w nagłówku, aktualizuję przełącznik w stopce
        headerSwitch.addEventListener("change", function () {
            syncSwitches(headerSwitch, footerSwitch);
        });

        // Gdy zmienię stan przełącznika w stopce, aktualizuję przełącznik w nagłówku
        footerSwitch.addEventListener("change", function () {
            syncSwitches(footerSwitch, headerSwitch);
        });
    }
});