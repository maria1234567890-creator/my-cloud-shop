const searchInput = document.querySelector("#catalog-search");
const categorySelect = document.querySelector("#catalog-category");
const resetButton = document.querySelector("#catalog-reset");
const emptyMessage = document.querySelector("#catalog-empty");
const catalogGrid = document.querySelector(".catalog-grid");

function createProductCard(product) {
  const card = document.createElement("article");
  card.className = "product-card";

  const categoryEl = document.createElement("span");
  categoryEl.className = "product-category";
  categoryEl.textContent = product.category;

  const titleEl = document.createElement("h2");
  titleEl.className = "product-title";
  titleEl.textContent = product.title;

  const descEl = document.createElement("p");
  descEl.className = "product-desc";
  descEl.textContent = product.description;

  const priceEl = document.createElement("p");
  priceEl.className = "product-price";
  priceEl.textContent = product.price.toLocaleString("ru-RU") + " ₽";

  const statusEl = document.createElement("p");
  statusEl.className = "product-status";
  if (product.inStock) {
    statusEl.textContent = "В наличии";
    statusEl.classList.add("is-available");
  } else {
    statusEl.textContent = "Нет в наличии";
    statusEl.classList.add("is-out");
  }

  const btnEl = document.createElement("button");
  btnEl.className = "product-btn";
  btnEl.type = "button";
  if (product.inStock) {
    btnEl.textContent = "В корзину";
  } else {
    btnEl.textContent = "Нет в наличии";
    btnEl.disabled = true;
  }

  card.append(categoryEl, titleEl, descEl, priceEl, statusEl, btnEl);
  return card;
}

function renderCatalog(items, container) {
  if (!container) return;
  container.innerHTML = "";
  items.forEach(item => container.append(createProductCard(item)));
}

async function updateCatalog() {
  const query = searchInput.value.trim();
  const category = categorySelect.value;

  const params = new URLSearchParams();
  if (category && category !== "") params.append("category", category);
  if (query) params.append("search", query);

  const url = "/api/products" + (params.toString() ? "?" + params.toString() : "");

  try {
    const response = await fetch(url);
    if (!response.ok) throw new Error("Ошибка сети");
    
    const items = await response.json();
    renderCatalog(items, catalogGrid);

    if (emptyMessage) {
      emptyMessage.style.display = items.length === 0 ? "block" : "none";
    }
  } catch (error) {
    console.error("Ошибка при загрузке каталога:", error);
  }
}

searchInput.addEventListener("input", updateCatalog);
categorySelect.addEventListener("change", updateCatalog);

if (resetButton) {
  resetButton.addEventListener("click", () => {
    searchInput.value = "";
    categorySelect.value = "";
    updateCatalog();
  });
}

updateCatalog();