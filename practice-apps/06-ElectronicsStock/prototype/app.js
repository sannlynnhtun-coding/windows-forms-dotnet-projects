$(() => {
  const businessDate = '2026-12-06';
  const dateLabel = new Intl.DateTimeFormat('en-GB', { dateStyle: 'medium', timeZone: 'UTC' });
  const currency = new Intl.NumberFormat('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
  const money = cents => currency.format(cents / 100);
  const displayDate = value => dateLabel.format(new Date(value));
  const element = (tag, value, className) => $('<' + tag + '>').text(value).addClass(className || '');
  const keyFor = (type, value) => type + ':' + value;
  const screenNames = { overview: 'Overview', checkout: 'Checkout', receive: 'Receive stock', lookup: 'Serial lookup', products: 'Products', reports: 'Reports' };
  let products, units, sales, receipts, activity, cart, screen, assignmentSku, editingSku;

  function reset() {
    products = new Map([
      { sku: 'PX1', name: 'Pulse X1', brand: 'Pulse', model: 'X1', category: 'Phones', type: 'IMEI', price: 34900, warranty: 12, stock: 0 },
      { sku: 'ECH-20', name: 'Echo Wireless', brand: 'Echo', model: 'E20', category: 'Audio', type: 'Serial', price: 8900, warranty: 12, stock: 0 },
      { sku: 'NOVA-14', name: 'NovaBook 14', brand: 'Nova', model: 'N14', category: 'Computers', type: 'Serial', price: 74900, warranty: 24, stock: 0 },
      { sku: 'CBL-60', name: 'USB-C Cable', brand: 'TechHub', model: '60W', category: 'Accessories', type: 'None', price: 1200, warranty: 0, stock: 16 },
      { sku: 'GAN-45', name: '45W Wall Charger', brand: 'TechHub', model: 'GaN45', category: 'Accessories', type: 'None', price: 2800, warranty: 0, stock: 9 }
    ].map(product => [product.sku, { ...product, active: true }]));
    units = new Map();
    for (const [sku, values] of [
      ['PX1', ['000000000000011', '000000000000012']],
      ['ECH-20', ['DEMO-E20-01', 'DEMO-E20-02', 'DEMO-E20-03']],
      ['NOVA-14', ['DEMO-N14-01', 'DEMO-N14-02']]
    ]) {
      for (const value of values) addUnit(products.get(sku), value, 'Opening stock');
    }
    sales = [];
    receipts = [];
    activity = [];
    cart = [];
    $('#role').val('Manager');
    $('#catalog-search, #lookup-value, #receive-values').val('');
    $('#category').val('All categories');
    $('#lookup-type').val('IMEI');
    $('#receive-product').val('PX1');
    $('#receive-quantity').val('1');
    $('#lookup-result').empty();
    feedback('#receive-message');
    showScreen('checkout');
  }

  function addUnit(product, value, event) {
    const key = keyFor(product.type, value);
    units.set(key, { sku: product.sku, value, type: product.type, history: [{ event, detail: displayDate(businessDate) }] });
  }

  function showScreen(next, focusHeading = false) {
    if (next === 'lookup' && screen !== 'lookup') $('#lookup-result').empty();
    screen = next === 'products' && $('#role').val() !== 'Manager' ? 'overview' : next;
    $('.screen').prop('hidden', true);
    $('#' + screen).prop('hidden', false);
    $('.nav button').removeAttr('aria-current').filter('[data-screen="' + screen + '"]').attr('aria-current', 'page');
    $('#screen-name').text(screenNames[screen]);
    $('#products-nav').prop('hidden', $('#role').val() !== 'Manager');
    render();
    if (focusHeading) $('#' + screen + ' h1').attr('tabindex', '-1').trigger('focus');
  }

  function feedback(target, message = '', isError = false) {
    $(target).text(message).toggleClass('error', isError);
  }

  function normalize(type, value) {
    const clean = value.trim().toUpperCase();
    if (type === 'IMEI') return /^[0-9]{15}$/.test(clean) ? clean : null;
    return clean && clean.length <= 64 ? clean : null;
  }

  function readMoney(value) {
    const clean = value.trim();
    if (!/^\d{1,7}(\.\d{1,2})?$/.test(clean)) return null;
    const [whole, fraction = ''] = clean.split('.');
    return Number(whole) * 100 + Number(fraction.padEnd(2, '0'));
  }

  function warrantyExpiry(months) {
    const sold = new Date(businessDate);
    const year = sold.getUTCFullYear();
    const month = sold.getUTCMonth() + months;
    const lastDay = new Date(Date.UTC(year, month + 1, 0)).getUTCDate();
    const day = Math.min(sold.getUTCDate(), lastDay);
    return new Date(Date.UTC(year, month, day)).toISOString().slice(0, 10);
  }

  function availableUnits(sku) {
    return Array.from(units.entries()).filter(([, unit]) => unit.sku === sku && !unit.sale);
  }

  function available(product) {
    return product.type === 'None' ? product.stock : availableUnits(product.sku).length;
  }

  function unassigned(sku) {
    const reserved = new Set(cart.map(line => line.key));
    return availableUnits(sku).filter(([key]) => !reserved.has(key));
  }

  function bulkLine(sku) {
    return cart.find(line => line.sku === sku && !line.key);
  }

  function totalDue() {
    return cart.reduce((total, line) => total + line.price * line.quantity, 0);
  }

  function action(label, handler, className = 'secondary') {
    return element('button', label, className).attr('type', 'button').on('click', handler);
  }

  function productText(product) {
    return element('div', '', 'product-text').append(
      element('strong', product.name),
      element('small', product.sku + ' · ' + product.category),
      product.type === 'None' ? null : element('span', product.type, 'tag')
    );
  }

  function renderCatalog() {
    const search = $('#catalog-search').val().trim().toLowerCase();
    const category = $('#category').val();
    const rows = $('#catalog-rows').empty();
    const matches = Array.from(products.values()).filter(product =>
      product.active && (category === 'All categories' || product.category === category)
      && [product.name, product.brand, product.model, product.sku].join(' ').toLowerCase().includes(search)
    );
    $('#catalog-count').text(matches.length + (matches.length === 1 ? ' product' : ' products'));
    for (const product of matches) {
      const stock = available(product);
      const tracked = product.type !== 'None';
      const canAdd = tracked ? unassigned(product.sku).length > 0 : stock > (bulkLine(product.sku)?.quantity || 0);
      const button = action(tracked ? 'Assign device' : 'Add to sale', () => tracked ? openAssignment(product) : addBulk(product))
        .attr('aria-label', (tracked ? 'Assign device for ' : 'Add to sale: ') + product.name).prop('disabled', !canAdd);
      rows.append($('<tr>').append($('<td>').append(productText(product)), element('td', stock, 'stock-count'),
        element('td', money(product.price), 'money'), $('<td>').append(button)));
    }
    if (!matches.length) rows.append($('<tr>').append(element('td', 'No products match these filters.').attr('colspan', '4')));
  }

  function addBulk(product) {
    const line = bulkLine(product.sku);
    if (!product.active || (line?.quantity || 0) >= product.stock) return;
    if (line) line.quantity++;
    else cart.push({ sku: product.sku, price: product.price, quantity: 1 });
    renderCheckout();
    $('#take-payment').trigger('focus');
  }

  function removeLine(line) {
    cart = cart.filter(item => item !== line);
    renderCheckout();
    $('#catalog-search').trigger('focus');
  }

  function renderCheckout() {
    renderCatalog();
    const count = cart.reduce((sum, line) => sum + line.quantity, 0);
    $('#cart-count').text(count + (count === 1 ? ' item' : ' items'));
    const items = $('#cart-items').empty();
    if (!cart.length) {
      items.append(element('div', '', 'empty-cart').append(element('strong', 'No products added'),
        element('p', 'Choose a product to start the sale.')));
    }
    for (const line of cart) {
      const product = products.get(line.sku);
      const unit = units.get(line.key);
      const controls = $('<div class="line-controls">');
      if (!unit) {
        controls.append(action('−', () => {
          if (line.quantity === 1) removeLine(line);
          else {
            line.quantity--;
            renderCheckout();
            $('#take-payment').trigger('focus');
          }
        }).attr('aria-label', 'Decrease quantity for ' + product.name));
        controls.append(action('+', () => addBulk(product)).attr('aria-label', 'Increase quantity for ' + product.name)
          .prop('disabled', line.quantity >= product.stock));
      }
      controls.append(action('Remove', () => removeLine(line), 'text-button')
        .attr('aria-label', 'Remove ' + product.name + (unit ? ' ' + unit.value : '')));
      items.append(element('div', '', 'cart-line').append(
        element('strong', product.name), element('span', money(line.price * line.quantity), 'money'),
        element('span', unit ? unit.type + ' ' + unit.value : 'Quantity ' + line.quantity, 'cart-detail'), controls));
    }
    $('#total').text(money(totalDue()));
    $('#take-payment').prop('disabled', !cart.length);
  }

  function openAssignment(product) {
    assignmentSku = product.sku;
    $('#assign-product').text(product.name + ' · ' + product.type);
    const choices = unassigned(product.sku);
    $('#assign-value').empty().append(choices.map(([key, unit]) => element('option', unit.value).val(key)));
    $('#confirm-assignment').prop('disabled', !choices.length);
    feedback('#assign-message', choices.length ? '' : 'No unassigned devices are available.');
    $('#assign-dialog')[0].showModal();
  }

  $('#assign-form').on('submit', event => {
    event.preventDefault();
    const key = $('#assign-value').val();
    const product = products.get(assignmentSku);
    if (!product.active || !unassigned(product.sku).some(([candidate]) => candidate === key)) {
      feedback('#assign-message', 'That device is no longer available for this sale.', true);
      return;
    }
    cart.push({ sku: product.sku, key, price: product.price, quantity: 1 });
    $('#assign-dialog')[0].close();
    renderCheckout();
    $('#take-payment').trigger('focus');
  });

  function renderReceive() {
    const input = $('#receive-product');
    const active = Array.from(products.values()).filter(product => product.active);
    const previous = input.val();
    input.empty().append(active.map(product => element('option', product.name + ' · ' + product.sku).val(product.sku)));
    if (active.some(product => product.sku === previous)) input.val(previous);
    updateReceiveFields();
    setActivity('#receive-history', receipts.map(receipt => [receipt.product, '+' + receipt.quantity + ' received']),
      'No stock entries in this session.');
  }

  function updateReceiveFields() {
    const product = products.get($('#receive-product').val());
    const tracked = product && product.type !== 'None';
    $('#receive-identifiers').prop('hidden', !tracked);
    $('#receive-quantity-field').prop('hidden', !product || tracked);
    $('#receive-quantity').prop('disabled', !product || tracked);
    $('#receive-values').prop('disabled', !tracked);
    $('#receive-form button[type="submit"]').prop('disabled', !product);
    if (tracked) $('#identifier-help').text(product.type === 'IMEI' ? 'Enter 15 digits per IMEI.' : 'Enter one manufacturer serial per line, up to 64 characters each.');
  }

  $('#receive-form').on('submit', event => {
    event.preventDefault();
    const product = products.get($('#receive-product').val());
    if (!product?.active) return;
    let quantity;
    if (product.type === 'None') {
      quantity = Number($('#receive-quantity').val());
      if (!Number.isSafeInteger(quantity) || quantity < 1 || quantity > 1000000) {
        feedback('#receive-message', 'Enter a whole quantity from 1 to 1,000,000.', true);
        return;
      }
      product.stock += quantity;
    } else {
      const values = $('#receive-values').val().split(/\r?\n/).filter(value => value.trim())
        .map(value => normalize(product.type, value));
      if (!values.length || values.includes(null)) {
        feedback('#receive-message', 'Enter valid ' + product.type + ' identifiers, one per line.', true);
        return;
      }
      const seen = new Set();
      for (const value of values) {
        if (seen.has(value) || units.has(keyFor(product.type, value))) {
          feedback('#receive-message', 'Duplicate identifier ' + value + '. The stock entry was not saved.', true);
          return;
        }
        seen.add(value);
      }
      for (const value of values) addUnit(product, value, 'Received into stock');
      quantity = values.length;
    }
    receipts.unshift({ product: product.name, sku: product.sku, quantity });
    activity.unshift(['Received ' + product.name, '+' + quantity + ' units']);
    $('#receive-values').val('');
    $('#receive-quantity').val('1');
    renderReceive();
    feedback('#receive-message', 'Received ' + quantity + (quantity === 1 ? ' unit.' : ' units.')
      + ' ' + available(product) + ' available for ' + product.name + '.');
  });

  function cashState() {
    const input = $('#cash').val().trim();
    const cash = readMoney(input);
    const total = totalDue();
    $('#payment-due').text(money(total));
    $('#change').text(money(cash === null ? 0 : Math.max(0, cash - total)));
    $('#confirm-payment').prop('disabled', !cart.length || cash === null || cash < total);
    if (!input) feedback('#payment-message');
    else if (cash === null) feedback('#payment-message', 'Enter a cash amount with up to two decimal places.', true);
    else if (cash < total) feedback('#payment-message', 'Cash is short by ' + money(total - cash) + '.', true);
    else feedback('#payment-message');
    return cash;
  }

  function reviewCart() {
    let changed = false;
    cart = cart.filter(line => {
      const product = products.get(line.sku);
      const unit = units.get(line.key);
      const valid = product?.active && (line.key ? unit?.sku === line.sku && !unit.sale : product.stock >= line.quantity);
      if (!valid || line.price !== product.price) changed = true;
      if (valid) line.price = product.price;
      return valid;
    });
    return changed;
  }

  function detailList(rows) {
    return element('dl', '', 'detail-grid').append(rows.map(([label, value]) =>
      $('<div>').append(element('dt', label), element('dd', value))));
  }

  $('#payment-form').on('submit', event => {
    event.preventDefault();
    if (!$('#payment-dialog')[0].open || !cart.length) return;
    if (reviewCart()) {
      $('#payment-dialog')[0].close();
      renderCheckout();
      $('#cart-count').append(document.createTextNode(' · Stock or prices changed. Review the updated sale.'));
      $('#catalog-search').trigger('focus');
      return;
    }
    const cash = cashState();
    const total = totalDue();
    if (cash === null || cash < total) return;
    const id = 'TH-' + String(sales.length + 1).padStart(3, '0');
    const lines = cart.map(line => {
      const product = products.get(line.sku);
      const unit = units.get(line.key);
      const expiry = product.warranty ? warrantyExpiry(product.warranty) : '';
      if (unit) {
        unit.sale = { id, product: product.name, date: businessDate, warranty: product.warranty, expiry };
        unit.history.push({ event: 'Sold', detail: id + ' · ' + displayDate(businessDate) });
      } else product.stock -= line.quantity;
      return { product: product.name, value: unit?.value, quantity: line.quantity, price: line.price, expiry };
    });
    sales.unshift({ id, total, cash, lines });
    activity.unshift(['Receipt ' + id, money(total)]);
    cart = [];
    $('#payment-dialog')[0].close();
    renderCheckout();
    $('#receipt-detail').empty().append(detailList([
      ['Receipt', id],
      ...lines.map(line => [line.product + ' × ' + line.quantity, money(line.price * line.quantity)]),
      ['Amount paid', money(total)], ['Cash received', money(cash)], ['Change due', money(cash - total)]
    ]));
    $('#receipt-dialog')[0].showModal();
  });

  $('#lookup-form').on('submit', event => {
    event.preventDefault();
    const type = $('#lookup-type').val();
    const value = normalize(type, $('#lookup-value').val());
    const result = $('#lookup-result').empty();
    const unit = units.get(keyFor(type, value));
    if (!unit) {
      result.append(element('p', value ? 'No unit matches that identifier.' : 'Enter a valid ' + type + ' identifier.', 'feedback error'));
      return;
    }
    const sale = unit.sale;
    const product = sale?.product || products.get(unit.sku).name;
    const details = [[type, unit.value], ['SKU', unit.sku]];
    if (sale) {
      details.push(['Receipt', sale.id], ['Sale date', displayDate(sale.date)],
        ['Warranty', sale.warranty ? sale.warranty + ' months' : 'No warranty'],
        ...(sale.expiry ? [
          ['Warranty status', businessDate < sale.expiry ? 'Active' : 'Expired'],
          ['Covered through', displayDate(new Date(sale.expiry).getTime() - 86400000)],
          ['Expires on', displayDate(sale.expiry)]
        ] : []));
    }
    const panel = element('section', '', 'panel').append(element('div', '', 'panel-head').append(
      element('h2', product), element('span', sale ? 'Sold' : 'Available', 'tag ' + (sale ? 'sold' : 'available'))),
    detailList(details), element('div', '', 'panel-head').append(element('h2', 'Serial history')), $('<ul class="activity" id="serial-history">'));
    result.append(panel);
    setActivity('#serial-history', unit.history.map(item => [item.event, item.detail]), '');
  });

  function renderProducts() {
    const rows = $('#product-rows').empty();
    for (const product of products.values()) {
      const button = action('Edit', () => openProduct(product)).attr('aria-label', 'Edit ' + product.name);
      rows.append($('<tr>').append($('<td>').append(productText(product)), element('td', product.type),
        element('td', product.warranty ? product.warranty + ' mo' : '—'), element('td', money(product.price), 'money'),
        element('td', product.active ? 'Active' : 'Inactive'), $('<td>').append(button)));
    }
  }

  function openProduct(product) {
    if ($('#role').val() !== 'Manager') return;
    editingSku = product?.sku;
    const hasHistory = product && (product.stock || receipts.some(entry => entry.sku === product.sku)
      || Array.from(units.values()).some(unit => unit.sku === product.sku));
    $('#product-heading').text(product ? 'Edit product' : 'Add product');
    $('#product-form')[0].reset();
    if (product) {
      for (const field of ['name', 'sku', 'brand', 'model', 'category', 'type', 'warranty']) $('#product-' + field).val(product[field]);
      $('#product-price').val((product.price / 100).toFixed(2));
      $('#product-active').prop('checked', product.active);
    } else {
      $('#product-warranty').val('0');
    }
    $('#product-type').prop('disabled', Boolean(hasHistory));
    $('#product-sku').prop('readOnly', Boolean(product));
    feedback('#product-message');
    $('#product-dialog')[0].showModal();
  }

  $('#product-form').on('submit', event => {
    event.preventDefault();
    if ($('#role').val() !== 'Manager') return;
    const oldProduct = products.get(editingSku);
    const name = $('#product-name').val().trim();
    const brand = $('#product-brand').val().trim();
    const model = $('#product-model').val().trim();
    const sku = oldProduct?.sku || $('#product-sku').val().trim().toUpperCase();
    const price = readMoney($('#product-price').val());
    const warranty = Number($('#product-warranty').val());
    if (!name || !brand || !model || !/^[A-Z0-9-]+$/.test(sku) || price === null
        || !Number.isInteger(warranty) || warranty < 0 || warranty > 120) {
      feedback('#product-message', 'Check the product details, price and warranty term.', true);
      return;
    }
    if (!oldProduct && products.has(sku)) {
      feedback('#product-message', 'That SKU already exists.', true);
      return;
    }
    products.set(sku, { sku, name, brand, model, price, warranty, category: $('#product-category').val(),
      type: $('#product-type').val(), active: $('#product-active').is(':checked'), stock: oldProduct?.stock || 0 });
    $('#product-dialog')[0].close();
    renderProducts();
    $('#new-product').trigger('focus');
  });

  function setActivity(target, rows, empty) {
    const list = $(target).empty();
    if (!rows.length) list.append(element('li', empty));
    for (const [name, detail] of rows) list.append($('<li>').append(element('strong', name), element('span', detail)));
  }

  function renderSummary() {
    const stock = Array.from(products.values());
    const gross = sales.reduce((sum, sale) => sum + sale.total, 0);
    const metrics = [['Net cash sales', money(gross)], ['Cash receipts', sales.length],
      ['Units available', stock.reduce((sum, product) => sum + available(product), 0)]];
    const target = screen === 'overview' ? '#overview-metrics' : '#report-metrics';
    $(target).empty().append(metrics.map(([label, value]) => element('div', '', 'metric')
      .append(element('span', label), element('strong', value))));
    if (screen === 'overview') {
      setActivity('#overview-activity', activity, 'No activity in this session.');
    } else {
      $('#stock-rows').empty().append(stock.map(product => $('<tr>').append(
        element('td', product.name + ' · ' + product.sku), element('td', available(product), 'stock-count'))));
      setActivity('#report-receipts', sales.map(sale => [sale.id, money(sale.total)]), 'No sales in this session.');
    }
  }

  function render() {
    switch (screen) {
      case 'checkout': renderCheckout(); break;
      case 'receive': renderReceive(); break;
      case 'products': renderProducts(); break;
      case 'overview':
      case 'reports': renderSummary(); break;
    }
  }

  $('.nav button').on('click', event => showScreen(event.currentTarget.dataset.screen, true));
  $('#role').on('change', () => showScreen(screen));
  $('#catalog-search').on('input', renderCatalog);
  $('#category').on('change', renderCatalog);
  $('#receive-product').on('change', () => {
    $('#receive-values').val('');
    $('#receive-quantity').val('1');
    feedback('#receive-message');
    updateReceiveFields();
  });
  $('#lookup-type').on('change', () => $('#lookup-result').empty());
  $('#take-payment').on('click', () => {
    $('#cash').val('');
    cashState();
    $('#payment-dialog')[0].showModal();
  });
  $('#cash').on('input', cashState);
  $('#new-product').on('click', () => openProduct());
  $('[data-close]').on('click', event => event.currentTarget.closest('dialog').close());
  $('#receipt-dialog').on('close', () => $('#catalog-search').trigger('focus'));
  $('#reset-preview').on('click', reset);
  reset();
});
