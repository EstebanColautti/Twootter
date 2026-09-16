# Twootter

A small social posting web app inspired by X/Twitter, built with ASP.NET Core MVC.

## Features

- User registration and authentication with ASP.NET Core Identity
- Public feed showing the latest posts
- Authenticated users can create posts
- Users can edit their own posts within a short time window
- SQLite persistence with Entity Framework Core

## Tech Stack

`C#` · `ASP.NET Core MVC` · `Razor Pages` · `Entity Framework Core` · `SQLite` · `ASP.NET Core Identity`

## Project Structure

- `Controllers/` — application flow and post actions
- `Models/` — application data models
- `Data/` — Entity Framework database context
- `Views/` — Razor views for the feed and post forms
- `Areas/Identity/` — authentication UI

## Run Locally

```bash
dotnet restore
dotnet run --project Twootter/Twootter.csproj
```
