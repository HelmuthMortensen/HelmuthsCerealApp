# Copilot Instructions

## Project Guidelines
- For this cerealApp project, use ASP.NET Core MVC (not Razor Pages or Blazor).
- Manage the PostgreSQL schema with EF Core migrations so the project can create and evolve the database schema.

## Data Import Instructions
- When importing cereal CSV data into the Cereal database, convert numeric -1 sentinel values to 0.

## Manual Cereal Creation
- Validate values against the dataset: manufacturer codes A/G/K/N/P/Q/R with their labels, type cold/hot, vitamins only 0/25/100, shelf only 1/2/3, and valid nonnegative nutritional/serving values. 
- When validation fails, show wwwroot-served no.jpg from the project's files folder.

## Method Overloading
- When showing overloaded methods, explicitly clarify that the same method name is valid because the parameter signatures differ. Specify whether the old method should be replaced or retained.

