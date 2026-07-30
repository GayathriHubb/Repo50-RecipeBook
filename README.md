# RecipeBook (Recipe Book DB)

A simple Windows Forms recipe manager that stores recipes (name, category, ingredients, process) in a local MDF database and provides Add / Update / Delete operations via a DataGridView-backed UI.

## Status
- Desktop WinForms application targeting .NET Framework 4.8.
- Entry point: `Program.cs` → launches `Form1Recipes` (RecipeBook UI).
- The project file (`RecipeBook.csproj`) references an MDF database (`Recipes.mdf`) which the app ships as content.

## Key features
- Create, read, update and delete recipes.
- Fields per recipe: `RecipeName`, `Category`, `Ingredients`, `Process`.
- Simple single-window UI (textboxes + DataGridView + Add / Update / Delete / Reset buttons).
- Includes application icon and embedded resources (`RecipeBook.ico`, `.resx`).

## Stack
- **Language(s):** C# (primary)
- **Framework / runtime:** .NET Framework 4.8 (Windows Forms)
- **Notable parts:** WinForms UI, local SQL Server Express user DB (MDF file included as project content)

## Repository structure (top-level)
```
LICENSE
README.md                (this file)
Program.cs               (app entry point; Application.Run(new Form1Recipes()))
RecipeBook.cs            (Form logic: load/display/add/update/delete recipes)
RecipeBook.Designer.cs   (WinForms designer-generated UI layout)
RecipeBook.resx          (embedded resources)
RecipeBook.csproj        (project file; build settings, referenced files & content)
Resources/
  RecipeBook.ico         (application icon)
  Empty                  (placeholder file)
```

## Files referenced in the project
`RecipeBook.csproj` lists the following source files (these must exist to build/run):
- `Models/Recipe.cs`
- `Repositories/IRecipeRepository.cs`
- `Repositories/RecipeRepository.cs`
- `Services/RecipeService.cs`

It also lists `Recipes.mdf` and `Recipes_log.ldf` as Content files that are copied to output on build/run.

The main form (`RecipeBook.cs`) instantiates `RecipeService` and `RecipeRepository` and calls methods such as `GetAllRecipes()`, `AddRecipe(...)`, `UpdateRecipe(...)`, and `DeleteRecipe(...)`. The UI maps recipe fields to textboxes and uses a `DataGridView` to display rows.

## How it fits together
- `Program.cs` boots the WinForms app and shows `Form1Recipes`.
- `Form1Recipes` (RecipeBook.cs + Designer) contains UI and event handlers: load, add, update, delete, reset.
- `RecipeService` and `RecipeRepository` (referenced by the project file and used by the form) encapsulate validation and persistence logic and must be present for compilation and runtime.
- The `Recipes.mdf` file (project content) is used as the local data store and is copied to output on build/run.

## How to run (shortest path)
Prerequisites
- Windows OS
- Visual Studio (2019/2022) or any MSBuild-capable environment that supports .NET Framework 4.8
- SQL Server Express LocalDB or a compatible runtime if you want to attach/open the MDF manually (Visual Studio typically handles LocalDB MDFs when the project is configured that way)

Steps
1. Clone the repository:
   `git clone https://github.com/GayathriHubb/Repo50-RecipeBook.git`
2. Open the project in Visual Studio:
   - Double-click `RecipeBook.csproj` (or open the folder and choose Open Project/Solution).
3. Build and run:
   - In Visual Studio: Build → Start Debugging (F5) or Start Without Debugging (Ctrl+F5).
   - Or from the command line (requires MSBuild):
     `msbuild RecipeBook.csproj /p:Configuration=Debug`
     then run the produced `.exe` from `bin\Debug\`

## Notes and troubleshooting
- Missing source files referenced by the project: `RecipeBook.csproj` references `Models/Recipe.cs`, `Repositories/RecipeRepository.cs`, and `Services/RecipeService.cs`. The main form depends on these types. If you get compile errors about missing files or types, add those source files or update the `.csproj`.
- Database file: `RecipeBook.csproj` lists `Recipes.mdf` and `Recipes_log.ldf` as Content and copies them to output. If the MDF is missing or you prefer a fresh DB, create a new LocalDB MDF or change persistence to another provider (e.g., SQLite) and update the repository accordingly.
- Platform: This application is Windows-specific (WinForms) and requires .NET Framework — it will not run on Linux/macOS without porting.

## Suggested next steps (for maintainers / contributors)
- Add the missing source files (Models, Repositories, Services) if they are not yet present.
- Add a Visual Studio solution file (`.sln`) for easier opening in Visual Studio.
- Add build/run troubleshooting steps showing how to attach the MDF in Visual Studio LocalDB and common build/run errors.
- Consider adding unit tests for `RecipeService` validation logic and a small DB migration/seed script.

## License
See `LICENSE` at repository root.

## Try asking
- Where are `Models/Recipe.cs`, `Repositories/RecipeRepository.cs` and `Services/RecipeService.cs`? The project file references them but the source files may not be present — should they be added or is the project file out of date?
- How is `Recipes.mdf` created or seeded? Is there an SQL schema or script in the repo to recreate the DB if needed (check `App.config` for connection strings)?
- Can we include a `.sln` file and a simple troubleshooting section showing how to attach the MDF in Visual Studio LocalDB and common build/run errors?
