const API_BASE = "/api/items";
const METADATA_BASE = "/api/metadata";
const IMAGES_BASE = "/api/images";

const createForm = document.getElementById("create-form");
const createError = document.getElementById("create-error");
const itemsTableBody = document.getElementById("items-table-body");
const refreshButton = document.getElementById("refresh-button");

const listSection = document.getElementById("list-section");
const createSection = document.getElementById("create-section");
const detailSection = document.getElementById("detail-section");
const detailFields = document.getElementById("detail-fields");
const detailOwnership = document.getElementById("detail-ownership");
const closeDetailButton = document.getElementById("close-detail-button");

const ownershipRows = document.getElementById("ownership-rows");
const addOwnershipRowButton = document.getElementById("add-ownership-row");

let people = [];

function populateSelect(select, values) {
  for (const value of values) {
    const option = document.createElement("option");
    option.value = value;
    option.textContent = value;
    select.appendChild(option);
  }
}

async function loadEnumOptions() {
  const response = await fetch(`${METADATA_BASE}/enums`);
  if (!response.ok) {
    throw new Error(`Failed to load enum metadata (${response.status})`);
  }

  const data = await response.json();
  populateSelect(document.getElementById("field-container"), data.containers);
  populateSelect(document.getElementById("field-rarity"), data.rarities);
  people = data.people;
}

function addOwnershipRow() {
  const row = document.createElement("div");
  row.className = "ownership-row";
  row.innerHTML = `
    <select class="ownership-person"></select>
    <input type="number" class="ownership-quantity" min="0" value="1" />
    <label><input type="checkbox" class="ownership-owned" checked /> Currently owned</label>
    <button type="button" class="remove-ownership-row">Remove</button>
  `;

  populateSelect(row.querySelector(".ownership-person"), people);
  row.querySelector(".remove-ownership-row").addEventListener("click", () => row.remove());

  ownershipRows.appendChild(row);
}

function collectOwnershipRows() {
  return Array.from(ownershipRows.querySelectorAll(".ownership-row")).map((row) => ({
    name: row.querySelector(".ownership-person").value,
    quantity: Number(row.querySelector(".ownership-quantity").value),
    currentlyOwned: row.querySelector(".ownership-owned").checked,
  }));
}

async function uploadImage(file) {
  const formData = new FormData();
  formData.append("file", file);

  // No Content-Type header here - the browser sets the multipart boundary itself.
  const response = await fetch(IMAGES_BASE, {
    method: "POST",
    body: formData,
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || `Failed to upload image (${response.status})`);
  }

  const data = await response.json();
  return data.path;
}

async function loadItems() {
  const response = await fetch(API_BASE);
  if (!response.ok) {
    throw new Error(`Failed to load items (${response.status})`);
  }

  const items = await response.json();
  itemsTableBody.innerHTML = "";

  for (const item of items) {
    const row = document.createElement("tr");
    row.innerHTML = `
      <td>${item.picture ? `<img class="thumb" src="${item.picture}" alt="${item.name}" />` : ""}</td>
      <td>${item.name}</td>
      <td>${item.nickname}</td>
      <td>${item.container}</td>
      <td>${item.rarity}</td>
      <td>${item.series}</td>
    `;
    row.addEventListener("click", () => viewItem(item.id));
    itemsTableBody.appendChild(row);
  }
}

async function viewItem(id) {
  const response = await fetch(`${API_BASE}/${encodeURIComponent(id)}`);
  if (!response.ok) {
    throw new Error(`Failed to load item (${response.status})`);
  }

  const item = await response.json();

  detailFields.innerHTML = `
    <dt>Id</dt><dd>${item.id}</dd>
    ${item.picture ? `<dt>Picture</dt><dd><img class="detail-image" src="${item.picture}" alt="${item.name}" /></dd>` : ""}
    <dt>Name</dt><dd>${item.name}</dd>
    <dt>Nickname</dt><dd>${item.nickname}</dd>
    <dt>Container</dt><dd>${item.container}</dd>
    <dt>Rarity</dt><dd>${item.rarity}</dd>
    <dt>Series</dt><dd>${item.series}</dd>
  `;

  detailOwnership.innerHTML = "";
  if (item.owned.length === 0) {
    detailOwnership.innerHTML = "<li>No ownership records.</li>";
  } else {
    for (const ownership of item.owned) {
      const li = document.createElement("li");
      li.textContent = `${ownership.name}: ${ownership.quantity} (${ownership.currentlyOwned ? "currently owned" : "not currently owned"})`;
      detailOwnership.appendChild(li);
    }
  }

  listSection.hidden = true;
  createSection.hidden = true;
  detailSection.hidden = false;
}

function showList() {
  detailSection.hidden = true;
  listSection.hidden = false;
  createSection.hidden = false;
}

async function handleCreateSubmit(event) {
  event.preventDefault();
  createError.textContent = "";

  let picturePath = "";
  const pictureFile = document.getElementById("field-picture").files[0];
  if (pictureFile) {
    try {
      picturePath = await uploadImage(pictureFile);
    } catch (error) {
      createError.textContent = error.message;
      return;
    }
  }

  const item = {
    name: document.getElementById("field-name").value,
    nickname: document.getElementById("field-nickname").value,
    container: document.getElementById("field-container").value,
    rarity: document.getElementById("field-rarity").value,
    series: Number(document.getElementById("field-series").value),
    picture: picturePath,
    owned: collectOwnershipRows(),
  };

  const response = await fetch(API_BASE, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(item),
  });

  if (!response.ok) {
    const message = await response.text();
    createError.textContent = message || `Failed to create item (${response.status})`;
    return;
  }

  createForm.reset();
  ownershipRows.innerHTML = "";
  await loadItems();
}

createForm.addEventListener("submit", handleCreateSubmit);
refreshButton.addEventListener("click", loadItems);
closeDetailButton.addEventListener("click", showList);
addOwnershipRowButton.addEventListener("click", addOwnershipRow);

loadEnumOptions();
loadItems();
