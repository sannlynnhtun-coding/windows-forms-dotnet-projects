$(() => {
  const screens = {
    overview: 'Overview', receive: 'Receive goods', transfer: 'Transfer stock', issue: 'Issue stock',
    count: 'Cycle count', stock: 'Stock by location', history: 'Movement history', products: 'Products', locations: 'Locations'
  };
  const movementTypes = {
    receive: { entry: 'New goods receipt', label: 'Receipt', post: 'Post receipt', description: 'Receive goods directly or record a purchase order reference.' },
    transfer: { entry: 'New stock transfer', label: 'Transfer', post: 'Post transfer', description: 'Put away stock from the receiving dock or move units between bins.' },
    issue: { entry: 'New stock issue', label: 'Issue', post: 'Post issue', description: 'Issue stock from a bin and attach the dispatch order reference.' },
    count: { entry: 'Count adjustment', label: 'Cycle count', post: 'Post adjustment', description: 'Enter the units actually counted and record the reason for any discrepancy.' }
  };
  const managerScreens = ['count', 'products', 'locations'];
  const maxQuantity = 1000000;
  const number = new Intl.NumberFormat('en-US');
  const format = value => number.format(value);
  const signed = value => (value > 0 ? '+' : '') + format(value);
  const element = (tag, value, className = '') => $('<' + tag + '>').text(value).addClass(className);
  const row = (...cells) => $('<tr>').append(cells);
  const cell = (value, className = '') => element('td', value, className);
  const itemCell = (name, subtitle, className = '') => $('<td>').append(
    element('strong', name, className), element('small', subtitle));
  const role = () => $('#preview-role').val();
  const isManager = () => role() === 'Manager';
  const stockKey = (sku, location) => sku + ':' + location;
  let products, locations, balances, movements, screen, reviewed, editing;

  function reset() {
    products = new Map([
      ['SEAL-48', { name: 'Packing Tape', threshold: 12 }],
      ['WRAP-50', { name: 'Stretch Wrap', threshold: 12 }],
      ['LABEL-100', { name: 'Shipping Labels', threshold: 10 }],
      ['TOTE-32', { name: 'Stackable Tote', threshold: 8 }],
      ['GLOVE-M', { name: 'Handling Gloves', threshold: 8 }]
    ].map(([code, record]) => [code, { ...record, code, active: true }]));
    locations = new Map([
      ['A-01', 'Aisle A · Rack 01'], ['B-04', 'Aisle B · Rack 04'], ['C-02', 'Aisle C · Rack 02'],
      ['RCV-01', 'Receiving dock']
    ].map(([code, name]) => [code, { code, name, active: true }]));
    balances = new Map([
      ['SEAL-48:A-01', 12], ['SEAL-48:B-04', 8], ['WRAP-50:A-01', 14], ['WRAP-50:B-04', 32],
      ['LABEL-100:A-01', 7], ['TOTE-32:C-02', 18], ['GLOVE-M:B-04', 22]
    ]);
    movements = [];
    reviewed = null;
    editing = null;
    $('#preview-role').val('Manager');
    $('#stock-search, #history-search, #history-kind, #stock-location').val('');
    show('overview');
  }

  function show(next, focusHeading = false) {
    screen = managerScreens.includes(next) && !isManager() ? 'overview' : next;
    const view = movementTypes[screen] ? 'movement' : ['products', 'locations'].includes(screen) ? 'master' : screen;
    $('.view').prop('hidden', true);
    $('#' + view).prop('hidden', false);
    $('nav [data-manager]').prop('hidden', !isManager());
    $('nav button').removeAttr('aria-current').filter('[data-screen="' + screen + '"]').attr('aria-current', 'page');
    $('#current-screen').text(screens[screen]);

    switch (view) {
      case 'overview': renderOverview(); break;
      case 'movement': openMovement(); break;
      case 'stock': renderStock(); break;
      case 'history': renderHistory(); break;
      case 'master': renderMaster(); break;
    }

    if (focusHeading) $('#' + view + ' h1').attr('tabindex', '-1').trigger('focus');
  }

  function feedback(selector, message = '', isError = false) {
    $(selector).text(message).toggleClass('error', isError);
  }

  function whole(value) {
    const clean = value.trim();
    if (!/^[0-9]{1,7}$/.test(clean)) return null;
    const result = Number(clean);
    return result <= maxQuantity ? result : null;
  }

  function available(sku, location) {
    return balances.get(stockKey(sku, location)) || 0;
  }

  function warehouseQuantity(sku) {
    return Array.from(locations.keys()).reduce((sum, location) => sum + available(sku, location), 0);
  }

  function emptyRow(columns, message) {
    return row(element('td', message, 'empty').attr('colspan', columns));
  }

  function stockRows() {
    return Array.from(balances.entries()).flatMap(([key, quantity]) => {
      if (quantity <= 0) return [];
      const [sku, bin] = key.split(':');
      return [{ product: products.get(sku), location: locations.get(bin), quantity }];
    }).sort((left, right) => left.location.code.localeCompare(right.location.code)
      || left.product.name.localeCompare(right.product.name));
  }

  function renderBalanceRows(data, target, status = false) {
    const body = $(target).empty();
    for (const { product, location, quantity } of data) {
      const low = warehouseQuantity(product.code) <= product.threshold;
      body.append(row(
        itemCell(location.code, location.name, 'bin'),
        itemCell(product.name, product.code),
        cell(format(quantity), 'number'),
        status ? $('<td>').append(element('span', low ? 'Low stock' : 'In stock', low ? 'tag warn' : 'tag')) : null
      ));
    }
    if (!data.length) body.append(emptyRow(status ? 4 : 3, 'No positive balances match this view.'));
  }

  function movementQuantity(item) {
    if (item.kind === 'transfer') return format(item.quantity);
    return signed(item.kind === 'issue' ? -item.quantity : item.quantity);
  }

  function renderOverview() {
    const activeProducts = Array.from(products.values()).filter(product => product.active);
    const activeLocations = Array.from(locations.values()).filter(location => location.active);
    const low = activeProducts.map(product => ({ product, quantity: warehouseQuantity(product.code) }))
      .filter(({ product, quantity }) => quantity <= product.threshold)
      .sort((left, right) => left.quantity - right.quantity || left.product.name.localeCompare(right.product.name));
    const figures = [
      ['Units on hand', Array.from(balances.values()).reduce((sum, qty) => sum + qty, 0)],
      ['Active products', activeProducts.length],
      ['Active locations', activeLocations.length],
      ['Low-stock SKUs', low.length]
    ];

    $('#metrics').empty().append(figures.map(([label, value], index) => $('<div class="metric">')
      .toggleClass('attention', index === 3 && value > 0)
      .append(element('span', label), element('strong', format(value)))));
    renderBalanceRows(stockRows().slice(0, 5), '#overview-balances');

    const lowList = $('#low-stock').empty();
    if (!low.length) lowList.append(element('li', 'All active products are above their reorder thresholds.', 'empty'));
    for (const { product, quantity } of low.slice(0, 5)) {
      lowList.append($('<li>').append(
        $('<div>').append(element('strong', product.name), element('small', product.code + ' · Threshold ' + format(product.threshold))),
        element('span', format(quantity) + ' pcs', 'tag warn')
      ));
    }

    const recent = $('#recent-movements').empty();
    if (!movements.length) {
      recent.append(element('p', 'No movements posted in this session.', 'empty'));
      return;
    }

    const list = $('<ul class="recent-list">');
    for (const item of movements.slice(0, 5)) {
      const route = [item.from, item.to].filter(Boolean).join(' → ');
      list.append($('<li>').append(
        $('<div>').append(element('strong', movementTypes[item.kind].label + ' · ' + item.product),
          element('small', item.id + ' · ' + route)),
        element('span', movementQuantity(item) + ' pcs', 'recent-quantity')
      ));
    }
    recent.append(list);
  }

  function fillSelect(target, choices, pick) {
    const select = $(target).empty();
    for (const [code, label] of choices) select.append(element('option', label).val(code));
    if (choices.some(([code]) => code === pick)) select.val(pick);
  }

  function openMovement() {
    const type = movementTypes[screen];
    const activeProducts = Array.from(products.values()).filter(product => product.active);
    const activeLocations = Array.from(locations.values()).filter(location => location.active)
      .map(location => [location.code, location.code + ' · ' + location.name]);
    fillSelect('#move-product', activeProducts.map(product => [product.code, product.name + ' · ' + product.code]), 'SEAL-48');
    fillSelect('#move-from', activeLocations, screen === 'transfer' ? 'RCV-01' : 'A-01');
    fillSelect('#move-to', activeLocations, screen === 'receive' ? 'RCV-01' : 'A-01');

    $('#movement-title').text(screens[screen]);
    $('#movement-description').text(type.description);
    $('#movement-form-title').text(type.entry);
    $('#from-label').text(screen === 'count' ? 'Location' : 'From location');
    $('#quantity-label').text(screen === 'count' ? 'Observed count' : 'Quantity');
    $('#from-field').prop('hidden', screen === 'receive');
    $('#to-field').prop('hidden', screen === 'issue' || screen === 'count');
    $('#receipt-type-field').prop('hidden', screen !== 'receive');
    $('#reference-field').prop('hidden', screen === 'count');
    $('#reason-field').prop('hidden', screen !== 'count');
    $('#receipt-type').val('Purchase order');
    $('#move-quantity, #count-reason, #move-reference').val('');
    $('#review-movement').text(screen === 'count' ? 'Review adjustment' : 'Review movement')
      .prop('disabled', !activeProducts.length || !activeLocations.length);
    feedback('#move-feedback');
    if (!activeProducts.length || !activeLocations.length)
      feedback('#move-feedback', 'Activate a product and a location before posting a movement.', true);
    updateReference();
    renderPreview();
  }

  function updateReference() {
    const purchaseOrder = screen === 'receive' && $('#receipt-type').val() === 'Purchase order';
    const label = screen === 'issue' ? 'Order reference' : purchaseOrder ? 'Purchase order reference' : 'Reference (optional)';
    $('#reference-label').text(label);
    $('#move-reference').attr('placeholder', screen === 'issue' ? 'SO-2081' : purchaseOrder ? 'PO-1048' : '');
  }

  function readDraft() {
    return {
      kind: screen, sku: $('#move-product').val(),
      from: screen === 'receive' ? null : $('#move-from').val(),
      to: ['receive', 'transfer'].includes(screen) ? $('#move-to').val() : null,
      quantity: whole($('#move-quantity').val()), reference: screen === 'count' ? '' : $('#move-reference').val().trim(),
      reason: screen === 'count' ? $('#count-reason').val().trim() : '',
      purchaseOrder: screen === 'receive' && $('#receipt-type').val() === 'Purchase order'
    };
  }

  function validate(draft) {
    if (draft.kind === 'count' && !isManager()) return 'A Manager must post count adjustments.';
    if (!products.get(draft.sku)?.active) return 'Choose an active product.';
    if ((draft.kind !== 'receive' && !locations.get(draft.from)?.active) ||
        (['receive', 'transfer'].includes(draft.kind) && !locations.get(draft.to)?.active)) return 'Choose an active location.';
    if (draft.quantity === null || (draft.kind !== 'count' && draft.quantity < 1))
      return draft.kind === 'count' ? 'Enter a whole count from 0 to 1,000,000.' : 'Enter a whole quantity from 1 to 1,000,000.';
    if (draft.from && draft.from === draft.to) return 'Choose a different destination location.';
    if ((draft.kind === 'issue' || draft.purchaseOrder) && !draft.reference) return 'Enter the required reference.';
    if (draft.kind === 'count') {
      if (draft.quantity === available(draft.sku, draft.from)) return 'The count matches on-hand stock. No adjustment is needed.';
      if (!draft.reason) return 'Enter the reason for the count adjustment.';
    }
    if ((draft.kind === 'transfer' || draft.kind === 'issue') && draft.quantity > available(draft.sku, draft.from))
      return 'Only ' + format(available(draft.sku, draft.from)) + ' units are available at ' + draft.from + '.';
    return '';
  }

  function changes(draft) {
    const { kind, quantity, sku, from, to } = draft;
    const base = location => available(sku, location);
    const update = (location, delta) => ({ location, before: base(location), after: base(location) + delta });
    if (kind === 'count') return [update(from, quantity - base(from))];
    const result = [];
    if (from) result.push(update(from, -quantity));
    if (to) result.push(update(to, quantity));
    return result;
  }

  function renderPreview() {
    const draft = readDraft();
    const rows = $('#preview-balances').empty();
    const product = products.get(draft.sku);
    $('#preview-product').text(product ? product.name + ' · ' + product.code : 'Choose a product to see its balance.');
    const planned = draft.quantity === null || (draft.kind !== 'count' && draft.quantity < 1) ? [] : changes(draft);
    for (const location of new Set([draft.from, draft.to].filter(Boolean))) {
      const current = available(draft.sku, location);
      const next = planned.find(change => change.location === location);
      const valid = next && next.after >= 0 && draft.from !== draft.to;
      rows.append(row(itemCell(location, locations.get(location).name, 'bin'), cell(format(current), 'number'),
        cell(valid ? format(next.after) : '—', 'number')));
    }
    if (!rows.children().length) rows.append(emptyRow(3, 'No location selected.'));
  }

  function detailPair(label, value) {
    return $('<div>').append(element('dt', label), element('dd', value));
  }

  $('#movement-form').on('submit', event => {
    event.preventDefault();
    const draft = readDraft();
    const error = validate(draft);
    if (error) {
      feedback('#move-feedback', error, true);
      return;
    }

    reviewed = { draft, updated: changes(draft) };
    const type = movementTypes[screen];
    $('#review-title').text('Review ' + type.label.toLowerCase());
    $('#review-product').text(products.get(draft.sku).name + ' · ' + draft.sku);
    const details = reviewed.updated.map(change => detailPair(change.location,
      format(change.before) + ' → ' + format(change.after) + ' pcs'));
    if (draft.reference) details.push(detailPair('Reference', draft.reference));
    if (draft.reason) details.push(detailPair('Reason', draft.reason));
    $('#review-detail').empty().append(details);
    $('#post-movement').text(type.post);
    feedback('#move-feedback');
    feedback('#post-feedback');
    $('#movement-dialog')[0].showModal();
  });

  $('#post-form').on('submit', event => {
    event.preventDefault();
    if (!reviewed || !$('#movement-dialog')[0].open) return;
    const { draft, updated } = reviewed;
    const error = validate(draft);
    if (error || updated.some(change => available(draft.sku, change.location) !== change.before)) {
      feedback('#post-feedback', error || 'Balances changed. Go back and review the updated movement.', true);
      return;
    }

    reviewed = null;
    const id = 'MV-' + String(movements.length + 1).padStart(3, '0');
    for (const change of updated) balances.set(stockKey(draft.sku, change.location), change.after);
    const quantity = draft.kind === 'count' ? updated[0].after - updated[0].before : draft.quantity;
    movements.unshift({ ...draft, id, updated, quantity, operator: role(), product: products.get(draft.sku).name });
    $('#movement-dialog')[0].close();
    $('#move-quantity, #move-reference, #count-reason').val('');
    renderPreview();
    feedback('#move-feedback', movementTypes[draft.kind].label + ' ' + id + ' posted. ' +
      updated.map(change => change.location + ' now has ' + format(change.after) + ' pcs').join(' · ') + '.');
  });

  function renderStock() {
    const filter = $('#stock-location').val() || '';
    fillSelect('#stock-location', [['', 'All locations'], ...Array.from(locations.values())
      .map(location => [location.code, location.code + ' · ' + location.name])], filter);
    const search = $('#stock-search').val().trim().toLowerCase();
    const visible = stockRows().filter(({ product, location }) =>
      (!filter || location.code === filter) && (product.name + ' ' + product.code).toLowerCase().includes(search));
    const quantity = visible.reduce((sum, entry) => sum + entry.quantity, 0);
    $('#stock-summary').text(format(quantity) + ' units across ' + visible.length + (visible.length === 1 ? ' balance' : ' balances'));
    renderBalanceRows(visible, '#stock-rows', true);
  }

  function renderHistory() {
    const search = $('#history-search').val().trim().toLowerCase();
    const kind = $('#history-kind').val();
    const entries = movements.filter(item => (!kind || kind === item.kind) &&
      [item.id, item.product, item.sku, item.reference, item.reason, item.from, item.to].join(' ').toLowerCase().includes(search));
    $('#history-summary').text(entries.length + (entries.length === 1 ? ' posted movement' : ' posted movements'));
    const body = $('#history-rows').empty();

    for (const item of entries) {
      const legs = $('<td>').append(item.updated.map(change =>
        element('small', change.location + ' · ' + format(change.before) + ' → ' + format(change.after), 'bin')));
      body.append(row(itemCell(movementTypes[item.kind].label, item.id + ' · 06 Dec 2026'), itemCell(item.product, item.sku),
        legs, cell(movementQuantity(item), 'number'), cell(item.reference || item.reason || '—'), cell(item.operator)));
    }
    if (!entries.length) body.append(emptyRow(6, 'No movements match this view.'));
  }

  function managingProducts() {
    return screen === 'products';
  }

  function linkedStock(code) {
    if (managingProducts()) return warehouseQuantity(code);
    return Array.from(products.keys()).reduce((sum, sku) => sum + available(sku, code), 0);
  }

  function renderMaster() {
    const productView = managingProducts();
    const kind = productView ? 'product' : 'location';
    const records = productView ? products : locations;
    $('#master-title').text(screens[screen]);
    $('#master-description').text(productView ? 'Maintain stock codes, descriptions and low-stock thresholds.' :
      'Maintain the warehouse dock and storage bins used in stock movements.');
    $('#master-table-title').text(productView ? 'Product catalog' : 'Location directory');
    $('#add-record').text('Add ' + kind);
    const columns = productView ? ['SKU', 'Product', 'Low-stock threshold', 'On hand', 'Status', 'Action'] :
      ['Location', 'Description', 'On hand', 'Status', 'Action'];
    $('#master-head').empty().append(row(...columns.map(label => element('th', label).attr('scope', 'col'))));
    const body = $('#master-rows').empty();

    for (const record of records.values()) {
      const action = element('button', 'Edit', 'secondary').attr({ type: 'button', 'aria-label': 'Edit ' + record.code })
        .on('click', () => openEditor(record));
      body.append(row(cell(record.code, 'bin'), cell(record.name), productView ? cell(format(record.threshold)) : null,
        cell(format(linkedStock(record.code))), $('<td>').append(element('span', record.active ? 'Active' : 'Inactive',
          record.active ? 'tag' : 'tag inactive')), $('<td>').append(action)));
    }
  }

  function openEditor(record) {
    if (!isManager()) return;
    editing = record?.code || null;
    const productView = managingProducts();
    const kind = productView ? 'product' : 'location';
    $('#edit-title').text((editing ? 'Edit ' : 'Add ') + kind);
    $('#edit-code-label').text(productView ? 'SKU' : 'Location code');
    $('#edit-name-label').text(productView ? 'Product name' : 'Location description');
    $('#edit-code').val(record?.code || '').prop('readOnly', Boolean(editing));
    $('#edit-name').val(record?.name || '');
    $('#edit-threshold').val(record?.threshold ?? 0);
    $('#threshold-field').prop('hidden', !productView);
    $('#edit-active').prop('checked', record?.active ?? true);
    $('#save-record').text('Save ' + kind);
    feedback('#edit-feedback');
    $('#master-dialog')[0].showModal();
  }

  $('#master-form').on('submit', event => {
    event.preventDefault();
    if (!isManager() || !$('#master-dialog')[0].open) return;
    const productView = managingProducts();
    const records = productView ? products : locations;
    const code = editing || $('#edit-code').val().trim().toUpperCase();
    const name = $('#edit-name').val().trim();
    const active = $('#edit-active').is(':checked');
    const threshold = productView ? whole($('#edit-threshold').val()) : 0;

    if (!/^[A-Z0-9][A-Z0-9-]{0,17}$/.test(code) || !name || threshold === null) {
      feedback('#edit-feedback', 'Enter a code, a description and a valid whole-number threshold where applicable.', true);
      return;
    }
    if (!editing && records.has(code)) {
      feedback('#edit-feedback', 'This code already exists.', true);
      return;
    }
    if (!active && linkedStock(code) > 0) {
      feedback('#edit-feedback', 'Move or issue the remaining stock before deactivating this record.', true);
      return;
    }

    records.set(code, { code, name, active, threshold });
    $('#master-dialog')[0].close();
    renderMaster();
    $('#add-record').trigger('focus');
  });

  $('nav [data-screen]').on('click', event => show(event.currentTarget.dataset.screen, true));
  $('[data-open]').on('click', event => show(event.currentTarget.dataset.open, true));
  $('#preview-role').on('change', () => show(screen));
  $('#movement-form').on('input change', 'input, select, textarea', () => {
    feedback('#move-feedback');
    updateReference();
    renderPreview();
  });
  $('#stock-search').on('input', renderStock);
  $('#stock-location').on('change', renderStock);
  $('#history-search').on('input', renderHistory);
  $('#history-kind').on('change', renderHistory);
  $('#add-record').on('click', () => openEditor());
  $('[data-close]').on('click', event => event.currentTarget.closest('dialog').close());
  $('#movement-dialog').on('close', () => { reviewed = null; });
  $('#reset-demo').on('click', () => { reset(); $('#overview-title').attr('tabindex', '-1').trigger('focus'); });
  reset();
});
