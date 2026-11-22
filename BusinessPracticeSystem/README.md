# Business Practice System

This independent .NET 10 Windows Forms application is implementing M1 titles 1–20. Original apps/databases are preserved. Title delivery status is tracked separately from architectural migration.

Prerequisites: Windows x64, .NET 10 SDK/Desktop Runtime, NuGet access on initial restore. New practice data needs no MySQL, SQL Server, ACE or Crystal runtime.

Planned run: dotnet run --project BusinessPracticeSystem/BusinessPracticeSystem/BusinessPracticeSystem.csproj -- --title 1 --workspace demo

Workspace creation is explicit, fixtures are synthetic, and payments are tender arithmetic only. Never point reset at a legacy database. No title is Accepted from scaffolding alone.
