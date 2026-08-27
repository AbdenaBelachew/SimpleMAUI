# .NET MAUI POS Application - Cashier Checkout Module

Implementation prepared directly against the supplied take-home assessment.

## Implemented core requirements
1. Product catalog seeded from Section 6:
   - SKU-001 Espresso $2.50 Beverages
   - SKU-002 Croissant $3.25 Bakery
   - SKU-003 Iced Tea $3.00 Beverages
   - SKU-004 Blueberry Muffin $3.75 Bakery
   - SKU-005 Bottled Water $1.50 Beverages
   - SKU-006 Turkey Sandwich $6.95 Food
2. Search and category filter.
3. Add, increase, decrease, remove cart lines.
4. Live subtotal, 8.5% tax, and grand total.
5. Empty-cart state.
6. Cash/Card mock checkout.
7. SQLite persistence for orders and line items.
8. Cart clears only after a successful save.
9. Receipt/confirmation.
10. Order history newest first.
11. MVVM, dependency injection, CommunityToolkit.Mvvm.
12. Unit tests for high-risk cart calculations.
13. Legacy Xamarin.Forms bug note and .NET MAUI port.

## Setup and build
Install the .NET MAUI workload, restore packages, then build or run the Windows target.

    dotnet workload install maui
    dotnet restore
    dotnet build
    dotnet run --project .\MauiPosAssessment.csproj

## Tests
The cart calculation logic is intentionally framework-independent so it can be tested without launching MAUI.

    dotnet test .\MauiPosAssessment.Tests\MauiPosAssessment.Tests.csproj

## Platform
Configured and verified for Windows:

- Target framework: `net10.0-windows10.0.19041.0`
- Minimum Windows version: Windows 10 build 19041
- Development OS used here: Windows 10 build 26200

Android was intentionally left out of the default target because this submission only needs one runnable platform, and the Windows target is the verified path.

## Assumptions
- Tax is 8.5% of subtotal.
- Currency calculations use decimal.
- A completed order receives a generated POS-yyyyMMddHHmmssfff order number.
- Products are seeded once into SQLite.
- Cash/Card checkout is a mock confirmation flow; no payment gateway is integrated.

## Legacy task
The legacy Xamarin.Forms review note is in `LEGACY_BUG_NOTE.md`.
The MAUI port of that snippet is in `Legacy/CartViewModel.Maui.cs`.

## What I would do next
- Add receipt export or a barcode scan simulation as a focused bonus feature.
- Add a GitHub Actions workflow for `dotnet restore`, `dotnet build`, and `dotnet test`.
- Package a zipped self-contained Windows build for final submission.

## AI use disclosure
AI assistance was used during implementation. The candidate should review, test, and understand all submitted code before submitting it.
