// Ждём полной загрузки DOM
document.addEventListener('DOMContentLoaded', function () {

    // ===== DROPDOWN МЕНЮ ПОЛЬЗОВАТЕЛЯ =====
    var dropdownBtn = document.getElementById('dropdownBtn');
    var dropdownMenu = document.getElementById('userDropdown');

    if (dropdownBtn && dropdownMenu) {
        // Открыть/закрыть при клике на кнопку
        dropdownBtn.addEventListener('click', function (event) {
            event.stopPropagation(); // Останавливаем всплытие
            dropdownMenu.classList.toggle('show');
        });

        // Закрыть при клике вне меню
        document.addEventListener('click', function (event) {
            if (!dropdownBtn.contains(event.target) && !dropdownMenu.contains(event.target)) {
                dropdownMenu.classList.remove('show');
            }
        });
    }

    // ===== ДИНАМИЧЕСКИЙ ПОИСК И ФИЛЬТРАЦИЯ =====
    var searchInput = document.getElementById('searchInput');
    var categoryFilter = document.getElementById('categoryFilter');
    var cards = document.querySelectorAll('.product-card');

    if (searchInput || categoryFilter) {
        function filterProducts() {
            var searchText = searchInput ? searchInput.value.toLowerCase().trim() : '';
            var selectedCategory = categoryFilter ? categoryFilter.value : 'all';

            cards.forEach(function (card) {
                var name = card.getAttribute('data-name');
                var category = card.getAttribute('data-category');

                var matchesSearch = !searchText || name.includes(searchText);
                var matchesCategory = selectedCategory === 'all' || category === selectedCategory;

                card.style.display = (matchesSearch && matchesCategory) ? 'block' : 'none';
            });
        }

        if (searchInput) searchInput.addEventListener('input', filterProducts);
        if (categoryFilter) categoryFilter.addEventListener('change', filterProducts);
    }

    // ===== ВАЛИДАЦИЯ ЧИСЛОВЫХ ПОЛЕЙ =====
    var qtyInputs = document.querySelectorAll('.qty-input');
    qtyInputs.forEach(function (input) {
        input.addEventListener('input', function () {
            this.value = this.value.replace(/[^0-9]/g, '');
        });
    });
});