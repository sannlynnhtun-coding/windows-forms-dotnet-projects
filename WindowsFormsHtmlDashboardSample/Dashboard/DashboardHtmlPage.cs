namespace WindowsFormsHtmlDashboardSample.Dashboard
{
    public static class DashboardHtmlPage
    {
        private const string DataMarker = "__DASHBOARD_JSON__";

        public static string Render(string dashboardJson)
        {
            return Template.Replace(DataMarker, dashboardJson);
        }

        private const string Template = @"<!doctype html>
<html lang=""en"">
<head>
  <meta charset=""utf-8"">
  <meta http-equiv=""X-UA-Compatible"" content=""IE=edge"">
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"">
  <title>POS Dashboard</title>
  <script src=""highcharts.js""></script>
  <style>
    :root {
      --ink: #20201d;
      --muted: #6f6a60;
      --paper: #f1ede4;
      --panel: #fffaf1;
      --line: #d8ccb8;
      --teal: #04766f;
      --brass: #b87522;
      --berry: #a92f56;
      --moss: #607d34;
      --shadow: 0 18px 40px rgba(48, 38, 20, 0.12);
    }

    * { box-sizing: border-box; }
    html, body { min-height: 100%; }
    body {
      margin: 0;
      color: var(--ink);
      font-family: ""Bahnschrift"", ""Aptos"", ""Segoe UI"", sans-serif;
      background:
        linear-gradient(90deg, rgba(32, 32, 29, 0.035) 1px, transparent 1px),
        linear-gradient(180deg, rgba(32, 32, 29, 0.035) 1px, transparent 1px),
        var(--paper);
      background-size: 34px 34px;
    }

    button { font: inherit; }
    h1, h2, p { margin: 0; }

    .topbar {
      min-height: 84px;
      padding: 18px 26px;
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 18px;
      color: #fff7e8;
      background:
        linear-gradient(135deg, rgba(4, 118, 111, 0.24), transparent 34%),
        linear-gradient(90deg, #24231f, #343024);
      border-bottom: 4px solid var(--brass);
    }

    .brand { display: flex; align-items: center; gap: 14px; min-width: 0; }
    .brand-mark {
      width: 54px;
      height: 54px;
      display: grid;
      place-items: center;
      color: #211b10;
      background: #f4dfb6;
      border: 2px solid #f5c865;
      border-radius: 8px;
      font-weight: 800;
    }

    h1 { font-size: 25px; line-height: 1.05; }
    .brand p { margin-top: 5px; color: #d7cbb5; font-size: 13px; }
    .actions { display: flex; align-items: center; justify-content: flex-end; flex-wrap: wrap; gap: 10px; }
    .actions time { color: #f3e7d1; font-size: 13px; white-space: nowrap; }

    .pill {
      height: 34px;
      display: inline-flex;
      align-items: center;
      gap: 8px;
      padding: 0 12px;
      color: #dff7ef;
      background: rgba(4, 118, 111, 0.22);
      border: 1px solid rgba(216, 240, 236, 0.35);
      border-radius: 8px;
      font-size: 13px;
    }

    .dot {
      width: 9px;
      height: 9px;
      background: #61e6b5;
      border-radius: 50%;
      box-shadow: 0 0 0 4px rgba(97, 230, 181, 0.16);
    }

    .icon-button {
      width: 38px;
      height: 38px;
      display: inline-grid;
      place-items: center;
      color: #fff7e8;
      background: rgba(255, 250, 241, 0.08);
      border: 1px solid rgba(255, 250, 241, 0.28);
      border-radius: 8px;
      cursor: pointer;
      font-size: 20px;
      line-height: 1;
    }

    .icon-button.primary {
      color: #23190c;
      background: #f4dfb6;
      border-color: #f2c35c;
      font-weight: 800;
    }

    .grid {
      width: min(1660px, 100%);
      margin: 0 auto;
      padding: 22px;
      display: grid;
      grid-template-columns: repeat(12, minmax(0, 1fr));
      gap: 16px;
    }

    .kpis { grid-column: 1 / -1; display: grid; grid-template-columns: repeat(5, minmax(150px, 1fr)); gap: 14px; }
    .kpi, .panel {
      min-width: 0;
      background: rgba(255, 250, 241, 0.94);
      border: 1px solid var(--line);
      border-radius: 8px;
      box-shadow: var(--shadow);
    }

    .kpi { min-height: 112px; padding: 17px 18px 15px; border-left: 5px solid var(--ink); }
    .kpi:nth-child(2) { border-left-color: var(--teal); }
    .kpi:nth-child(3) { border-left-color: var(--brass); }
    .kpi:nth-child(4) { border-left-color: var(--berry); }
    .kpi:nth-child(5) { border-left-color: var(--moss); }
    .kpi span:first-child { display: block; color: var(--muted); font-size: 12px; font-weight: 700; text-transform: uppercase; }
    .kpi strong { display: block; margin-top: 8px; font-size: 30px; line-height: 1.08; white-space: nowrap; }

    .delta { display: inline-block; margin-top: 10px; padding: 4px 8px; border-radius: 999px; font-size: 12px; font-weight: 800; }
    .positive { color: #0b5d3f; background: #dff3e5; }
    .negative { color: #8a2440; background: #f6d8df; }
    .neutral { color: #5e5649; background: #ebe2d4; }

    .panel { padding: 18px; }
    .revenue { grid-column: span 7; grid-row: span 2; }
    .category { grid-column: span 5; grid-row: span 2; }
    .small { grid-column: span 4; }
    .recent { grid-column: span 8; }
    .stock { grid-column: span 4; }
    .heading { min-height: 44px; display: flex; align-items: flex-start; justify-content: space-between; gap: 12px; margin-bottom: 12px; }
    .eyebrow { display: block; color: var(--berry); font-size: 11px; font-weight: 800; text-transform: uppercase; }
    h2 { margin-top: 3px; font-size: 19px; line-height: 1.15; }
    .note { color: var(--muted); font-size: 12px; text-align: right; }
    .chart { width: 100%; min-height: 260px; }
    .chart-large { min-height: 426px; }
    .table-wrap { overflow-x: auto; }
    table { width: 100%; min-width: 680px; border-collapse: collapse; }
    th, td { padding: 11px 10px; border-bottom: 1px solid #eadfcc; text-align: left; font-size: 13px; white-space: nowrap; }
    th { color: #766b5a; background: #f8f1e2; font-size: 11px; font-weight: 800; text-transform: uppercase; }
    th:last-child, td:last-child { text-align: right; }

    .stock-list { display: grid; gap: 10px; }
    .stock-row {
      display: grid;
      grid-template-columns: 1fr auto;
      align-items: center;
      gap: 10px;
      padding: 11px 12px;
      background: #fbf3e5;
      border: 1px solid #eadcc4;
      border-left: 5px solid var(--berry);
      border-radius: 8px;
    }

    .stock-row strong { display: block; font-size: 14px; line-height: 1.2; }
    .stock-row span { color: var(--muted); font-size: 12px; }
    .stock-count { min-width: 58px; color: #74203a; font-size: 18px; font-weight: 800; text-align: right; }
    .empty { color: var(--muted); padding: 16px; border: 1px dashed #b7a98d; border-radius: 8px; }

    @media (max-width: 1160px) {
      .topbar { align-items: flex-start; flex-direction: column; }
      .actions { justify-content: flex-start; }
      .kpis { grid-template-columns: repeat(2, minmax(0, 1fr)); }
      .revenue, .category, .small, .recent, .stock { grid-column: 1 / -1; }
    }

    @media (max-width: 640px) {
      .topbar { padding: 16px; }
      .grid { padding: 14px; gap: 12px; }
      .kpis { grid-template-columns: 1fr; }
      .kpi strong { font-size: 27px; }
      .panel { padding: 14px; }
      .heading { align-items: flex-start; flex-direction: column; }
      .note { text-align: left; }
    }
  </style>
</head>
<body>
  <header class=""topbar"">
    <div class=""brand"">
      <div class=""brand-mark"">POS</div>
      <div>
        <h1>Counter Pulse</h1>
        <p>Store 014 / Terminal cluster / static HTML generated by C#</p>
      </div>
    </div>
    <div class=""actions"">
      <div class=""pill""><span class=""dot""></span><span>Memory DB to JSON</span></div>
      <time id=""generatedAt""></time>
      <button id=""recordSaleButton"" class=""icon-button primary"" type=""button"" title=""Record sample sale"">+</button>
      <button id=""resetDemoButton"" class=""icon-button"" type=""button"" title=""Reset demo data"">&#8634;</button>
    </div>
  </header>

  <main class=""grid"">
    <section class=""kpis"">
      <article class=""kpi""><span>Net sales</span><strong id=""todaySales"">$0</strong><span id=""salesChange"" class=""delta neutral"">0%</span></article>
      <article class=""kpi""><span>Transactions</span><strong id=""transactions"">0</strong><span id=""transactionsChange"" class=""delta neutral"">0%</span></article>
      <article class=""kpi""><span>Average ticket</span><strong id=""averageTicket"">$0</strong><span id=""averageTicketChange"" class=""delta neutral"">0%</span></article>
      <article class=""kpi""><span>Gross margin</span><strong id=""grossMargin"">0%</strong><span id=""grossMarginChange"" class=""delta neutral"">0%</span></article>
      <article class=""kpi""><span>Items / low stock</span><strong><span id=""itemsSold"">0</span> / <span id=""lowStockCount"">0</span></strong><span class=""delta neutral"">live</span></article>
    </section>

    <section class=""panel revenue""><div class=""heading""><div><span class=""eyebrow"">Today</span><h2>Sales velocity</h2></div><span class=""note"">hourly net sales + transaction count</span></div><div id=""revenueChart"" class=""chart chart-large""></div></section>
    <section class=""panel category""><div class=""heading""><div><span class=""eyebrow"">Basket</span><h2>Category split</h2></div></div><div id=""categoryChart"" class=""chart""></div></section>
    <section class=""panel small""><div class=""heading""><div><span class=""eyebrow"">Tender</span><h2>Payment mix</h2></div></div><div id=""paymentChart"" class=""chart""></div></section>
    <section class=""panel small""><div class=""heading""><div><span class=""eyebrow"">Seven days</span><h2>Trading rhythm</h2></div></div><div id=""weekChart"" class=""chart""></div></section>
    <section class=""panel small""><div class=""heading""><div><span class=""eyebrow"">Shelf winners</span><h2>Top products</h2></div></div><div id=""productChart"" class=""chart""></div></section>

    <section class=""panel recent"">
      <div class=""heading""><div><span class=""eyebrow"">Register tape</span><h2>Recent orders</h2></div></div>
      <div class=""table-wrap"">
        <table>
          <thead><tr><th>Ticket</th><th>Time</th><th>Cashier</th><th>Tender</th><th>Items</th><th>Total</th></tr></thead>
          <tbody id=""recentSalesBody""></tbody>
        </table>
      </div>
    </section>

    <section class=""panel stock""><div class=""heading""><div><span class=""eyebrow"">Back counter</span><h2>Stock watch</h2></div></div><div id=""inventoryAlerts"" class=""stock-list""></div></section>
  </main>

  <script>
    window.DASHBOARD_DATA = __DASHBOARD_JSON__;

    (function () {
      var money = new Intl.NumberFormat(""en-US"", { style: ""currency"", currency: ""USD"" });
      var count = new Intl.NumberFormat(""en-US"");
      var colors = [""#04766f"", ""#b87522"", ""#a92f56"", ""#607d34"", ""#dc9b2d"", ""#c05f3b""];

      function byId(id) { return document.getElementById(id); }
      function text(id, value) { byId(id).textContent = value; }
      function cash(value) { return money.format(Number(value || 0)); }
      function pct(value) { return Number(value || 0).toFixed(1) + ""%""; }
      function names(points) { return (points || []).map(function (point) { return point.Name; }); }
      function values(points) { return (points || []).map(function (point) { return Number(point.Value || 0); }); }

      function delta(id, value) {
        var node = byId(id);
        var numeric = Number(value || 0);
        node.className = ""delta "" + (numeric > 0 ? ""positive"" : numeric < 0 ? ""negative"" : ""neutral"");
        node.textContent = (numeric > 0 ? ""+"" : """") + pct(numeric);
      }

      function post(command) {
        if (window.CefSharp && typeof window.CefSharp.PostMessage === ""function"") {
          window.CefSharp.PostMessage(command);
        }
      }

      function configureHighcharts() {
        Highcharts.setOptions({
          colors: colors,
          credits: { enabled: false },
          title: { text: null },
          chart: { backgroundColor: ""transparent"", style: { fontFamily: ""Bahnschrift, Aptos, Segoe UI, sans-serif"" } },
          xAxis: { lineColor: ""#d8ccb8"", tickColor: ""#d8ccb8"", labels: { style: { color: ""#6f6a60"" } } },
          yAxis: { gridLineColor: ""#eadfcc"", title: { text: null }, labels: { style: { color: ""#6f6a60"" } } },
          tooltip: { borderColor: ""#d8ccb8"", backgroundColor: ""#fffaf1"", style: { color: ""#20201d"" } }
        });
      }

      function renderCharts(data) {
        Highcharts.chart(""revenueChart"", {
          chart: { type: ""areaspline"", spacing: [8, 8, 8, 0] },
          xAxis: { categories: names(data.HourlySales) },
          yAxis: [{ labels: { formatter: function () { return ""$"" + Highcharts.numberFormat(this.value, 0); } } }, { opposite: true, gridLineWidth: 0 }],
          tooltip: { shared: true },
          plotOptions: { areaspline: { fillOpacity: 0.18, marker: { radius: 3 } }, spline: { marker: { radius: 3 } } },
          series: [
            { name: ""Net sales"", data: values(data.HourlySales), color: ""#04766f"", tooltip: { valuePrefix: ""$"" } },
            { name: ""Transactions"", data: values(data.HourlyTransactions), type: ""spline"", yAxis: 1, color: ""#a92f56"" }
          ]
        });

        Highcharts.chart(""categoryChart"", {
          chart: { type: ""pie"", spacing: [4, 0, 4, 0] },
          tooltip: { pointFormat: ""<b>${point.y:.2f}</b>"" },
          plotOptions: { pie: { innerSize: ""62%"", borderWidth: 0, dataLabels: { distance: 18, style: { color: ""#20201d"", textOutline: ""none"", fontSize: ""11px"" } } } },
          series: [{ name: ""Sales"", data: (data.CategorySales || []).map(function (point) { return { name: point.Name, y: Number(point.Value || 0) }; }) }]
        });

        Highcharts.chart(""paymentChart"", {
          chart: { type: ""column"", spacing: [8, 4, 4, 0] },
          xAxis: { categories: names(data.PaymentMix) },
          yAxis: { labels: { formatter: function () { return ""$"" + Highcharts.numberFormat(this.value, 0); } } },
          plotOptions: { column: { borderRadius: 5, pointPadding: 0.08, groupPadding: 0.12 } },
          series: [{ name: ""Tender total"", data: values(data.PaymentMix), showInLegend: false, color: ""#b87522"" }]
        });

        Highcharts.chart(""weekChart"", {
          chart: { type: ""column"", spacing: [8, 4, 4, 0] },
          xAxis: { categories: names(data.WeekSales) },
          yAxis: { labels: { formatter: function () { return ""$"" + Highcharts.numberFormat(this.value, 0); } } },
          plotOptions: { column: { borderRadius: 5, colorByPoint: true } },
          series: [{ name: ""Daily sales"", data: values(data.WeekSales), showInLegend: false }]
        });

        Highcharts.chart(""productChart"", {
          chart: { type: ""bar"", spacing: [8, 4, 4, 0] },
          xAxis: { categories: (data.TopProducts || []).map(function (product) { return product.Name; }) },
          yAxis: { labels: { formatter: function () { return ""$"" + Highcharts.numberFormat(this.value, 0); } } },
          plotOptions: { bar: { borderRadius: 5, color: ""#607d34"" } },
          series: [{ name: ""Revenue"", data: (data.TopProducts || []).map(function (product) { return Number(product.Revenue || 0); }), showInLegend: false }]
        });
      }

      function renderTables(data) {
        byId(""recentSalesBody"").innerHTML = (data.RecentSales || []).map(function (sale) {
          return ""<tr><td>"" + sale.Number + ""</td><td>"" + sale.Time + ""</td><td>"" + sale.Cashier + ""</td><td>"" + sale.PaymentMethod + ""</td><td>"" + count.format(sale.Items || 0) + ""</td><td>"" + cash(sale.Total) + ""</td></tr>"";
        }).join("""");

        var alerts = data.InventoryAlerts || [];
        byId(""inventoryAlerts"").innerHTML = alerts.length
          ? alerts.map(function (item) {
              return ""<div class='stock-row'><div><strong>"" + item.Product + ""</strong><span>"" + item.Category + "" / reorder at "" + item.ReorderLevel + ""</span></div><div class='stock-count'>"" + count.format(item.OnHand || 0) + ""</div></div>"";
            }).join("""")
          : ""<div class='empty'>Stock levels are clean.</div>"";
      }

      function render(data) {
        var summary = data.Summary || {};
        text(""generatedAt"", data.GeneratedAt || """");
        text(""todaySales"", cash(summary.TodaySales));
        text(""transactions"", count.format(summary.Transactions || 0));
        text(""averageTicket"", cash(summary.AverageTicket));
        text(""grossMargin"", pct(summary.GrossMargin));
        text(""itemsSold"", count.format(summary.ItemsSold || 0));
        text(""lowStockCount"", count.format(summary.LowStockCount || 0));
        delta(""salesChange"", summary.SalesChange);
        delta(""transactionsChange"", summary.TransactionsChange);
        delta(""averageTicketChange"", summary.AverageTicketChange);
        delta(""grossMarginChange"", summary.GrossMarginChange);
        configureHighcharts();
        renderCharts(data);
        renderTables(data);
      }

      document.addEventListener(""DOMContentLoaded"", function () {
        byId(""recordSaleButton"").addEventListener(""click"", function () { post(""record-sale""); });
        byId(""resetDemoButton"").addEventListener(""click"", function () { post(""reset-demo""); });
        render(window.DASHBOARD_DATA);
      });
    })();
  </script>
</body>
</html>";
    }
}
