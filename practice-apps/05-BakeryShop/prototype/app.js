"use strict";

$(() => {
  const demoStock = [
    { id: 1, name: "Sourdough loaf", category: "Bread", price: 550, shelf: "Best within 3 days", stock: 8, active: true },
    { id: 2, name: "Butter croissant", category: "Pastry", price: 325, shelf: "Best the same day", stock: 12, active: true },
    { id: 3, name: "Milk bread", category: "Bread", price: 425, shelf: "Best within 2 days", stock: 6, active: true },
    { id: 4, name: "Cinnamon bun", category: "Pastry", price: 375, shelf: "Best the same day", stock: 3, active: true },
    { id: 5, name: "Lemon tea cake", category: "Cake", price: 625, shelf: "Best within 3 days", stock: 5, active: true },
    { id: 6, name: "Chocolate tart", category: "Cake", price: 575, shelf: "Keep chilled", stock: 0, active: true }
  ];
  const demoIngredients = [
    { id: 1, name: "Bread flour", unit: "g", stock: 8000, low: 2000 },
    { id: 2, name: "Butter", unit: "g", stock: 3500, low: 800 },
    { id: 3, name: "Whole milk", unit: "mL", stock: 4200, low: 1000 }
  ];
  const money = new Intl.NumberFormat("en", { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const units = new Intl.NumberFormat("en");
  let state;
  let page;
  let category;
  let closePreview;
  const cashDialog = $("#cash-dialog")[0];
  const closeDialog = $("#close-dialog")[0];

  const amount = (minor) => money.format(minor / 100);
  const signed = (minor) => (minor > 0 ? "+" : minor < 0 ? "−" : "") + amount(Math.abs(minor));
  const onHand = (item) => units.format(item.stock);
  const owner = () => $("#role").val() === "owner";
  const operator = () => owner() ? "Owner" : "Baker";
  const cashTotal = () => state.sales.reduce((sum, sale) => sum + sale.total, 0);
  const cartTotal = () => [...state.cart.values()].reduce((sum, line) => sum + line.qty * line.price, 0);
  const product = (id) => state.products.find((item) => item.id === Number(id));
  const ingredient = () => state.ingredients.find((item) => item.id === Number($("#ingredient").val()));

  function readAmount(selector) {
    const text = $(selector).val().trim();
    if (!/^\d{1,8}(?:\.\d{1,2})?$/.test(text)) return null;
    const [whole, fraction = ""] = text.split(".");
    return Number(whole) * 100 + Number(fraction.padEnd(2, "0"));
  }

  function readQuantity(selector) {
    const value = Number($(selector).val());
    return Number.isInteger(value) && value >= 1 && value <= 1_000_000 ? value : null;
  }

  function status(selector, message, error = false) {
    $(selector).text(message).toggleClass("error", error);
  }

  function table(selector, columns, rows, empty) {
    const target = $(selector).empty();
    if (!rows.length) {
      $("<p>", { class: "empty", text: empty }).appendTo(target);
      return;
    }
    const wrap = $("<div>", { class: "table-wrap" }).appendTo(target);
    const grid = $("<table>", { class: "data-table" }).appendTo(wrap);
    const header = $("<tr>").appendTo($("<thead>").appendTo(grid));
    columns.forEach((column) => $("<th>", { text: column, scope: "col" }).appendTo(header));
    const body = $("<tbody>").appendTo(grid);
    rows.forEach((cells) => {
      const row = $("<tr>").appendTo(body);
      cells.forEach((cell) => {
        const element = $("<td>").appendTo(row);
        if (typeof cell === "string") element.text(cell);
        else element.append(cell);
      });
    });
  }

  function fillOptions(selector, items) {
    const select = $(selector);
    const previous = select.val();
    select.empty();
    items.forEach((item) => $("<option>", { value: item.id, text: item.name }).appendTo(select));
    if (items.some((item) => String(item.id) === previous)) select.val(previous);
  }

  function renderCatalog() {
    const target = $("#catalog").empty();
    const search = $("#search").val().trim().toLowerCase();
    const visible = state.products.filter((item) => item.active
      && (category === "All" || item.category === category)
      && item.name.toLowerCase().includes(search));
    if (!visible.length) $("<p>", { class: "empty", text: "No matching goods." }).appendTo(target);
    visible.forEach((item) => {
      const reserved = state.cart.get(item.id)?.qty ?? 0;
      const inventory = item.stock === 0 ? "Sold out" : item.stock <= 3 ? `Low stock · ${onHand(item)} left` : `${onHand(item)} on hand`;
      const card = $("<button>", {
        type: "button", class: "product", "data-add": item.id,
        "aria-label": `Add ${item.name}, ${amount(item.price)}`,
        disabled: Boolean(state.close) || reserved >= item.stock
      }).appendTo(target);
      $("<span>", { class: "product-title", text: item.name }).appendTo(card);
      $("<span>", { class: "product-detail", text: inventory }).appendTo(card);
      const footer = $("<span>", { class: "product-price" }).appendTo(card);
      $("<strong>", { text: amount(item.price) }).appendTo(footer);
      $("<span>", { class: "add-mark", text: "+", "aria-hidden": "true" }).appendTo(footer);
    });
  }

  function renderCart() {
    const target = $("#cart").empty();
    const count = [...state.cart.values()].reduce((sum, line) => sum + line.qty, 0);
    $("#cart-count").text(`${count} ${count === 1 ? "item" : "items"}`);
    $("#cart-total").text(amount(cartTotal()));
    $("#review-payment").prop("disabled", !count || Boolean(state.close));
    if (!count) $("<p>", { class: "empty", text: "Select a bakery item to start a sale." }).appendTo(target);
    state.cart.forEach((line, id) => {
      const item = product(id);
      const row = $("<div>", { class: "sale-line" }).appendTo(target);
      const heading = $("<div>", { class: "sale-line-header" }).appendTo(row);
      $("<strong>", { text: line.name }).appendTo(heading);
      $("<span>", { text: amount(line.qty * line.price) }).appendTo(heading);
      const controls = $("<div>", { class: "sale-line-actions" }).appendTo(row);
      $("<button>", { type: "button", class: "step", "data-adjust": id, "data-delta": -1, "aria-label": `Remove one ${line.name}`, text: "−" }).appendTo(controls);
      $("<span>", { class: "quantity", text: line.qty }).appendTo(controls);
      $("<button>", {
        type: "button", class: "step", "data-adjust": id, "data-delta": 1,
        "aria-label": `Add one ${line.name}`, text: "+",
        disabled: Boolean(state.close) || !item.active || line.qty >= item.stock
      }).appendTo(controls);
    });
  }

  function stockAndReports() {
    fillOptions("#bake-product", state.products);
    fillOptions("#waste-product", state.products);
    fillOptions("#ingredient", state.ingredients);
    $("#ingredient-label").text(`Quantity (${ingredient().unit})`);
    table("#finished-stock", ["Product", "Shelf life", "On hand"],
      state.products.map((item) => [item.name, item.shelf, onHand(item)]), "No finished goods.");
    table("#ingredient-stock", ["Ingredient", "On hand"],
      state.ingredients.map((item) => [item.name, `${onHand(item)} ${item.unit}`]), "No ingredients.");
    const production = state.events.filter((entry) => entry.kind === "Production");
    const cells = (entry) => [entry.kind, entry.detail, entry.by];
    table("#production-log", ["Product", "Units", "Recorded by"],
      production.slice().reverse().map((entry) => [entry.name, units.format(entry.qty), entry.by]), "No production recorded today.");
    table("#report-log", ["Movement", "Details", "Recorded by"],
      state.events.slice().reverse().map(cells), "No activity recorded today.");
    table("#recent-activity", ["Movement", "Details", "Recorded by"],
      state.events.slice(-4).reverse().map(cells), "No activity recorded today.");
    const lowGoods = state.products.filter((item) => item.active && item.stock <= 3).map((item) => [item.name, onHand(item)]);
    const lowIngredients = state.ingredients.filter((item) => item.stock <= item.low).map((item) => [item.name, `${onHand(item)} ${item.unit}`]);
    table("#low-stock", ["Item", "On hand"], [...lowGoods, ...lowIngredients], "No low-stock items.");
    const metrics = [
      ["Settled sales", amount(cashTotal())],
      ["Receipts", units.format(state.sales.length)],
      ["Baked units", units.format(production.reduce((sum, entry) => sum + entry.qty, 0))],
      ["Waste units", units.format(state.events.filter((entry) => entry.kind === "Waste").reduce((sum, entry) => sum + entry.qty, 0))]
    ];
    const groups = $("#overview-totals, #report-totals").empty();
    groups.each((_, group) => metrics.forEach(([label, value]) => {
      const stat = $("<p>", { class: "metric", text: label }).appendTo(group);
      $("<strong>", { text: value }).appendTo(stat);
    }));
    table("#product-list", ["Product", "Price", "Status", "Edit"],
      state.products.map((item) => [
        item.name, amount(item.price), item.active ? "Available" : "Paused",
        $("<button>", { type: "button", class: "secondary", "data-edit": item.id, text: "Edit", "aria-label": `Edit ${item.name}` })
      ]), "No products.");
  }

  function updateDrawer() {
    const expected = state.close?.expected ?? cashTotal();
    const counted = state.close?.counted ?? readAmount("#counted");
    $("#expected").text(amount(expected));
    $("#variance").text(counted === null ? "—" : signed(counted - expected));
    $("#review-close").prop("disabled", !owner() || counted === null || Boolean(state.close));
    $("#drawer-chip").text(state.close ? "Closed" : "Open");
    if (state.close) $("#counted").val((counted / 100).toFixed(2));
    $("#counted").prop("disabled", Boolean(state.close));
    $("#drawer-status").text(state.close
      ? `Closed by ${state.close.by}. Sales are locked for this date.`
      : "Closing locks new sales for this date.");
  }

  function render() {
    $("#shop-state").text(state.close ? "Drawer closed" : "Drawer open");
    $("#locked-notice").prop("hidden", !state.close);
    renderCatalog();
    renderCart();
    stockAndReports();
    updateDrawer();
  }

  function showScreen(name, focus = true) {
    if (!owner() && ["products", "close"].includes(name)) name = "counter";
    page = name;
    $(".screen").prop("hidden", true);
    const screen = $(`#screen-${name}`).prop("hidden", false);
    $(".workspace button").removeAttr("aria-current");
    $(`.workspace [data-screen="${name}"]`).attr("aria-current", "page");
    if (focus) screen.find("h1").attr("tabindex", "-1").trigger("focus");
  }

  function changeCart(item, delta) {
    if (!item || (delta > 0 && (state.close || !item.active))) return;
    const previous = state.cart.get(item.id);
    const qty = (previous?.qty ?? 0) + delta;
    if (delta > 0 && qty > item.stock) {
      status("#sale-status", "Only the on-hand quantity is available.", true);
      return;
    }
    if (qty <= 0) state.cart.delete(item.id);
    else state.cart.set(item.id, { name: previous?.name ?? item.name, price: previous?.price ?? item.price, qty });
    status("#sale-status", "");
    renderCart();
    renderCatalog();
  }

  function refreshStaleCart() {
    let updated = false;
    for (const [id, line] of state.cart) {
      const item = product(id);
      if (!item.active || item.stock === 0) {
        state.cart.delete(id);
        updated = true;
      } else if (item.price !== line.price || item.name !== line.name || item.stock < line.qty) {
        state.cart.set(id, { name: item.name, price: item.price, qty: Math.min(item.stock, line.qty) });
        updated = true;
      }
    }
    if (updated) {
      renderCart();
      renderCatalog();
      status("#sale-status", "Prices or stock changed. Review the refreshed sale before continuing.", true);
    }
    return updated;
  }

  function updateTender() {
    const tender = readAmount("#tender");
    const total = cartTotal();
    $("#complete-sale").prop("disabled", tender === null || tender < total || !total || Boolean(state.close));
    if (tender === null) status("#change", "Enter cash received to two decimal places.");
    else if (tender < total) status("#change", `Cash shortfall ${amount(total - tender)}`, true);
    else status("#change", `Change ${amount(tender - total)}`);
  }

  function record(kind, detail, name, qty) {
    state.events.push({ kind, detail, name, qty, by: operator() });
    render();
  }

  function editProduct(item) {
    $("#product-form")[0].reset();
    $("#product-id").val(item?.id ?? "");
    $("#product-form-heading").text(item ? "Edit product" : "New product");
    if (item) {
      $("#product-name").val(item.name);
      $("#product-category").val(item.category);
      $("#product-price").val((item.price / 100).toFixed(2));
      $("#product-shelf").val(item.shelf);
      $("#product-active").prop("checked", item.active);
    }
    status("#product-status", "");
  }

  function reset() {
    state = {
      products: demoStock.map((item) => ({ ...item })),
      ingredients: demoIngredients.map((item) => ({ ...item })),
      events: [], sales: [], close: null, cart: new Map()
    };
    closePreview = null;
    category = "All";
    $("form").each((_, form) => form.reset());
    $("#role").val("owner");
    $("[data-owner]").prop("hidden", false);
    $("#search").val("");
    $(".filter").attr("aria-pressed", "false").filter('[data-category="All"]').attr("aria-pressed", "true");
    $(".status").empty().removeClass("error");
    editProduct();
    render();
    showScreen("counter", false);
  }

  $(document).on("click", "[data-screen]", (event) => {
    event.preventDefault();
    showScreen(event.currentTarget.dataset.screen);
  });
  $("#role").on("change", () => {
    $("[data-owner]").prop("hidden", !owner());
    showScreen(page, false);
    updateDrawer();
  });
  $("#reset-demo").on("click", reset);
  $("#search").on("input", renderCatalog);
  $(".filters").on("click", "[data-category]", (event) => {
    category = event.currentTarget.dataset.category;
    $(".filter").attr("aria-pressed", "false");
    $(event.currentTarget).attr("aria-pressed", "true");
    renderCatalog();
  });
  $("#catalog").on("click", "[data-add]", (event) => {
    const id = event.currentTarget.dataset.add;
    changeCart(product(id), 1);
    const next = $(`[data-add="${id}"]:enabled`)[0] ?? $("#review-payment:enabled")[0] ?? $("#search")[0];
    next.focus();
  });
  $("#cart").on("click", "[data-adjust]", (event) => {
    const { adjust, delta } = event.currentTarget.dataset;
    changeCart(product(adjust), Number(delta));
    const button = $(`[data-adjust="${adjust}"][data-delta="${delta}"]:enabled`)[0];
    (button ?? $("#search")[0]).focus();
  });
  $(document).on("click", "[data-dismiss]", (event) => document.getElementById(event.currentTarget.dataset.dismiss).close());
  $("#review-payment").on("click", () => {
    if (state.close || refreshStaleCart() || state.cart.size === 0) return;
    $("#cash-form").prop("hidden", false);
    $("#receipt").prop("hidden", true);
    $("#cash-due").text(amount(cartTotal()));
    $("#tender").val("");
    updateTender();
    cashDialog.showModal();
    $("#tender").trigger("focus");
  });
  $("#tender").on("input", updateTender);
  $("#cash-form").on("submit", (event) => {
    event.preventDefault();
    const tender = readAmount("#tender");
    if (state.close || refreshStaleCart()) {
      cashDialog.close();
      return;
    }
    const total = cartTotal();
    if (!total || tender === null || tender < total) return;
    const receipt = `GC-${String(state.sales.length + 1).padStart(3, "0")}`;
    const lines = [...state.cart].map(([id, line]) => {
      product(id).stock -= line.qty;
      return { ...line };
    });
    state.sales.push({ receipt, total, tender, lines });
    state.cart.clear();
    record("Sale", `${receipt} · ${amount(total)}`);
    $("#receipt-number").text(`Receipt ${receipt}`);
    table("#receipt-lines", ["Item", "Quantity", "Amount"],
      lines.map((line) => [line.name, units.format(line.qty), amount(line.qty * line.price)]));
    table("#receipt-details", ["Payment", "Amount"], [
      ["Total", amount(total)], ["Cash received", amount(tender)], ["Change", amount(tender - total)]
    ]);
    $("#cash-form").prop("hidden", true);
    $("#receipt").prop("hidden", false);
    $("#receipt-heading").trigger("focus");
  });

  $("#production-form").on("submit", (event) => {
    event.preventDefault();
    const item = product($("#bake-product").val());
    const qty = readQuantity("#bake-quantity");
    if (!item || qty === null) return;
    item.stock += qty;
    record("Production", `+${units.format(qty)} ${item.name}`, item.name, qty);
    $("#bake-quantity").val("");
    status("#production-status", `Recorded ${units.format(qty)}. ${onHand(item)} on hand.`);
  });
  $("#waste-form").on("submit", (event) => {
    event.preventDefault();
    const item = product($("#waste-product").val());
    const qty = readQuantity("#waste-quantity");
    const reason = $("#waste-reason").val().trim();
    if (!item || qty === null || !reason) {
      status("#waste-status", "Enter a whole quantity and a waste reason.", true);
      return;
    }
    if (qty > item.stock) {
      status("#waste-status", `Only ${onHand(item)} available to record as waste.`, true);
      return;
    }
    item.stock -= qty;
    record("Waste", `−${units.format(qty)} ${item.name} · ${reason}`, item.name, qty);
    $("#waste-quantity, #waste-reason").val("");
    status("#waste-status", `Waste recorded. ${onHand(item)} on hand.`);
  });
  $("#ingredient").on("change", () => $("#ingredient-label").text(`Quantity (${ingredient().unit})`));
  $("#ingredient-form").on("submit", (event) => {
    event.preventDefault();
    const item = ingredient();
    const qty = readQuantity("#ingredient-quantity");
    const usage = $("#ingredient-action").val() === "usage";
    if (!item || qty === null) return;
    if (usage && qty > item.stock) {
      status("#ingredient-status", `Only ${onHand(item)} ${item.unit} available.`, true);
      return;
    }
    item.stock += usage ? -qty : qty;
    record(usage ? "Ingredient used" : "Ingredient received", `${usage ? "−" : "+"}${units.format(qty)} ${item.unit} ${item.name}`);
    $("#ingredient-quantity").val("");
    status("#ingredient-status", `Movement recorded. ${onHand(item)} ${item.unit} on hand.`);
  });
  $("#new-product").on("click", () => { editProduct(); $("#product-name").trigger("focus"); });
  $("#product-list").on("click", "[data-edit]", (event) => { editProduct(product(event.currentTarget.dataset.edit)); $("#product-name").trigger("focus"); });
  $("#product-form").on("submit", (event) => {
    event.preventDefault();
    if (!owner()) return;
    const name = $("#product-name").val().trim();
    const shelf = $("#product-shelf").val().trim();
    const price = readAmount("#product-price");
    const current = product($("#product-id").val());
    if (!name || !shelf || price === null || price === 0) {
      status("#product-status", "Enter a name, shelf-life note, and a positive two-decimal price.", true);
      return;
    }
    if (state.products.some((item) => item.id !== current?.id && item.name.toLowerCase() === name.toLowerCase())) {
      status("#product-status", "A product already uses that name.", true);
      return;
    }
    const changes = { name, shelf, price, category: $("#product-category").val(), active: $("#product-active").prop("checked") };
    const item = current ?? { id: Math.max(...state.products.map((entry) => entry.id)) + 1, stock: 0 };
    Object.assign(item, changes);
    if (!current) state.products.push(item);
    editProduct(item);
    render();
    status("#product-status", `${name} saved.`);
  });
  $("#counted").on("input", updateDrawer);
  $("#drawer-form").on("submit", (event) => {
    event.preventDefault();
    const counted = readAmount("#counted");
    if (!owner() || state.close || counted === null) return;
    const expected = cashTotal();
    closePreview = { counted, expected };
    $("#close-summary").text(`Counted ${amount(counted)} against expected ${amount(expected)}. Difference ${signed(counted - expected)}.`);
    closeDialog.showModal();
  });
  $("#confirm-close").on("submit", (event) => {
    event.preventDefault();
    if (!owner() || state.close || !closePreview) return;
    if (closePreview.expected !== cashTotal()) {
      closeDialog.close();
      updateDrawer();
      $("#drawer-status").text("Sales changed. Review the refreshed totals and confirm again.");
      return;
    }
    state.close = { ...closePreview, by: operator() };
    state.cart.clear();
    record("Drawer closed", `Counted ${amount(state.close.counted)} · Difference ${signed(state.close.counted - state.close.expected)}`);
    closeDialog.close();
    $("#close-heading").attr("tabindex", "-1").trigger("focus");
  });

  reset();
});
