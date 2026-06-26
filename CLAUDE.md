# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ITISystem is an ASP.NET Core MVC application (`net10.0`, `Microsoft.NET.Sdk.Web`) that manages an
institute's Departments, Instructors, Trainees, Courses, and course results (`CrsResult`). It is
coursework (ITI 9-month track, day02), so expect learning-style patterns and some unused/legacy code.

## Commands

```powershell
dotnet build                         # build
dotnet run                           # run on http://localhost:5203 (ASPNETCORE_ENVIRONMENT=Development)

# EF Core migrations (requires "dotnet tool install --global dotnet-ef" once)
dotnet ef migrations add <Name>      # create a migration after changing entities/AppDbContext
dotnet ef database update            # apply migrations to the LocalDB database
dotnet ef migrations remove          # drop the last (unapplied) migration
```

There is no test project, no linter config, and no CI. Client-side libraries (Bootstrap 5) are
managed by LibMan (`libman.json`) and restored by Visual Studio, not by `dotnet`.

## Database

- SQL Server **LocalDB** (`(localdb)\MSSQLLocalDB`, catalog `ITISystem`); connection string lives in
  `appsettings.json` under `ConnectionStrings:DefaultConnection`.
- Code-first via EF Core 10. `Data/AppDbContext.cs` is the single context; all `DbSet`s live there.
- Every entity uses a `Guid` primary key generated **server-side** via `NEWSEQUENTIALID()`, configured
  in `AppDbContext.OnModelCreating`. Do not assign IDs in code — let the DB populate them on save.

## Architecture

Standard MVC layering, all in one project:

- **Models/** — EF entities (`Department`, `Instructor`, `Trainee`, `Course`, `CrsResult`). Relationships:
  Department 1—* Instructor/Trainee/Course; Instructor *—* Course (the `manyToMany` migration dropped the
  old `Instructor.CourseId` FK in favor of the collection navigations); Course/Trainee *—* via `CrsResult`.
- **Models/ViewModels/** — request/response shapes for the views. Controllers **manually map** between
  ViewModels and entities (no AutoMapper); e.g. `addNewCoursesViewModel.corsName` → `Course.Name`. When
  adding fields, update both the ViewModel and the mapping in the relevant controller action.
- **Controllers/** — inject `AppDbContext` directly (no service/repository layer); query with EF
  `.Include(...)` for navigation properties. POST actions map a ViewModel to an entity, `SaveChanges()`,
  then `RedirectToAction`. `Models/InstructorBL.cs` is dead legacy code (in-memory list, not registered in DI).
- **Models/ValidationAttributes/** — custom `ValidationAttribute`s applied to ViewModel properties:
  - `[Unique]` and `[LessThanDegree]` are **coupled to `addNewCoursesViewModel`** — they cast
    `validationContext.ObjectInstance` to that type, so they only work on that ViewModel. `[Unique]`
    resolves `AppDbContext` via `validationContext.GetRequiredService<AppDbContext>()` to check course-name
    uniqueness *per department*.
  - `[DividedByThree]` is reusable. A `[Remote]` client-validation equivalent (`CourseController.checkHours`)
    exists but is commented out; validation is server-side via `ModelState.IsValid`.

## Conventions & gotchas

- DI: register services in `Program.cs`; `AppDbContext` is the only registered service besides MVC.
- Reference types on entities are non-nullable but unannotated despite `<Nullable>enable</Nullable>` — expect
  nullable-reference warnings; this is intentional for the coursework, not something to "fix" wholesale.
- Some source files contain Arabic comments (notes-to-self); leave them unless asked.
- Razor views live under `Views/<Controller>/<Action>.cshtml`; shared layout is `Views/Shared/_Layout.cshtml`
  (an alternate `_myLayout.cshtml` also exists). Global `@using`/tag-helper imports are in `Views/_ViewImports.cshtml`.
- This directory is **not** a git repository.
