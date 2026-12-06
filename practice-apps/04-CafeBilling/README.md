# RoastHouse Café — Counter billing

## Overview

RoastHouse Café handles sized-item orders, cash checkout, product availability, daily sales and owner-controlled drawer close. Open [04-CafeBilling.slnx](04-CafeBilling.slnx) and run the WinForms project on Windows with the .NET 10 Desktop Runtime.

## Workflow

1. Sign in using one of the local practice accounts below.
2. Review the Home dashboard. Start a sale from Home, take cash and issue a receipt, then switch to Day close as Owner to reconcile the drawer.

In Solution Explorer, open [Features → Login → SignIn](04-CafeBilling/Features/Login/SignIn) for the form and sign-in workflow. Open [Features → Home → Overview](04-CafeBilling/Features/Home/Overview) for the dashboard and its load workflow. See the [PRD](PRD.md) for the project scope.

## Demo sign-in

| Role | Username | Password |
| --- | --- | --- |
| Owner | `owner` | `owner123` |
| Barista | `barista` | `cafe123` |

These accounts are for the local practice app.
