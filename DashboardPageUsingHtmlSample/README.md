# Dashboard Page Using HTML Sample

This sample is a .NET 10 Windows Forms POS-style dashboard. It uses:

- CefSharp WinForms for the Chromium-based web view
- A local `Vendor\highcharts.js` copy for chart rendering
- A C# in-memory POS data store for sales, products, tender mix, and stock alerts
- A C# HTML template that is written to `dashboard.html` beside the EXE

## Build

Open `DashboardPageUsingHtmlSample.slnx` in Visual Studio and press F5 with `Debug | x64` selected. To build from PowerShell, run the command below.

```powershell
dotnet build .\DashboardPageUsingHtmlSample.slnx -c Debug
```

## Run

```powershell
.\bin\x64\Debug\net10.0-windows\win-x64\DashboardPageUsingHtmlSample.exe
```

The WinForms host reads the in-memory database, converts the dashboard snapshot to JSON, injects it into the C# HTML/JavaScript template, and writes/replaces `dashboard.html` in the EXE folder. CefSharp loads that generated static file. `Vendor\highcharts.js` is copied to the same EXE folder as `highcharts.js`, so the charts do not depend on CefSharp loading the Highcharts CDN.

Check Highcharts licensing before using this commercially.

The original project was imported from [windows-forms-html-dashboard-sample at 19786f7](https://github.com/sannlynnhtun-coding/windows-forms-html-dashboard-sample/tree/19786f74ac559c474ff25a629d5b3d581e95628e).
