# StockPilot

Inventory management demo built with ASP.NET Core MVC, .NET 10, EF Core and SQL Server.

## Planned demo capabilities
- Product catalogue with SKU, category, price and reorder level
- Stock-in and stock-out transactions
- Low-stock alerts and inventory search
- Transaction history and inventory summary
- EF Core persistence, validation and service-layer separation

## Local setup
Install the .NET 10 SDK and SQL Server LocalDB. Restore packages, create an EF Core migration, update the database, then run the web project.

This is a portfolio demonstration, not production inventory software. Add authentication, authorization, concurrency safeguards, automated tests and monitoring before real deployment. Use fictional data only.
