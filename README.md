# Game Project

A browser-based, fantasy combat game built with ASP.NET Core MVC. Players create a character, fight generated enemies, earn gold and experience, and spend them on gear and upgrades that make the next fight easier.



## Table of contents

1. [Concept](#concept)
2. [Features](#features)
3. [Technology stack](#technology-stack)
4. [Architecture](#architecture)
5. [Data model](#data-model)
6. [Validation and security](#validation-and-security)
7. [Seeding](#seeding)
8. [Testing](#testing)
9. [Setup](#setup)
10. [Known limitations](#known-limitations)


## Concept

A currently basic combat game. The core loop is simple:

1. Create a character and pick a class.
2. Fight. Each fight generates an enemy scaled to the player's level and resolves round by round with dice-based damage.
3. Win gold and experience, level up, and spend gold in the shop and on upgrades.
4. Fight stronger enemies.


Costs grow with every level and every upgrade has a maximum level, so progress is steady and gives the players options to improve themselves differently.

## Features

**Accounts and roles**
- Registration and login with ASP.NET Core Identity.
- Two roles, `User` and `Administrator`. New registrations receive `User`.

**Characters**
- Three classes (Basic, Warrior, Rogue), each with its own starting strength and health.
- Rename a character from the details page.
- The details page shows effective stats: base stats plus the best owned item of each type (they are the only ones used in calculations) plus stat upgrades.

**Combat**
- A fight generates an enemy based on the player's level.
- Damage comes from dice rolls (strength decides how many) and base damage from weapons. The enemy's damage is reduced by the player's damage reduction.
- A win gives gold and experience and can level the character up. A defeat lets the character escape with a small gold reward and no experience.
- The full combat log is shown after every fight.

**Shop**
- Items are grouped by type, and the shop only lists items the player does not own yet.
- Paginated list, one purchase per item, with clear messages for not enough gold, already owned and unknown item.

**Item upgrades**
- Owned items have levels and a maximum level, and the cost of the next level grows.
- Search by name and filter by item type, combinable, with pagination that keeps the filters.

**Stat upgrades**
- Permanent upgrades to strength, hitpoints, base damage and damage reduction, each with levels and a cap.

**Administration (Area `Admin`)**
- Administrators can pick any player id from a drop-down.
- The area is protected by the `Administrator` role.
- Due to time limitations that is all it does currently.

**Error handling**
- Custom 404 and 500 pages, with feedback messages (success and error) shown through a shared alerts partial.

## Technology stack

- ASP.NET Core MVC on .NET 8, Razor views with partial views and layouts
- Entity Framework Core with Microsoft SQL Server (Express)
- ASP.NET Core Identity (users and roles)
- Bootstrap for the layout
- xUnit, Moq and the EF Core InMemory provider for tests


## Architecture

The solution is split into class libraries so that the compiler enforces the layering.

| Project | Responsibility |
|---|---|
| `WebProject` (web) | Controllers, Razor views, areas, `Program.cs`, configuration |
| `Services` | Business logic and service interfaces |
| `ViewModels` | Models shaped for the views, kept separate from entities |
| `Data` | Entities, enums, `DbContext`, migrations, seeders and seed files, shared constants |
| `WebProject.Tests` | Unit tests for services and controllers |

References point one way only:

```
Web  ->  Services  ->  ViewModels
 |          |
 +----------+------->  Data
```

Design decisions:

- **Dependency injection everywhere.** Controllers depend on service interfaces, and services receive the `DbContext` through their constructors.
- **Thin controllers.** A controller reads the request, calls one service method and chooses the result. Rules such as pricing, ownership and paging live in services, where they can be tested.
- **View models, not entities, in views.** Services project database rows into view models, so views never see entities.
- **Base values and bonuses are kept apart.** The player row stores base stats, and the effective stats are calculated when needed, so buying, upgrading and later resets cannot leave stored numbers out of sync.
- **Mapping tables with composite keys.** `PlayersItems` and `PlayersStatUpgrades` link a player to a shared definition and hold that player's level.
- **Definitions live in JSON.** Items and upgrades are data files, so balancing the game means editing a file, not code.
- **Post, redirect, get.** Every purchase is a POST that stores a message in `TempData` and redirects, so refreshing the page never repeats the purchase.
- **One price calculation.** The cost shown on a card and the cost charged on purchase come from the same method, so they cannot differ.

## Data model

| Entity | Purpose |
|---|---|
| `ApplicationUser` | Identity user |
| `Player` | One character per user: class, level, experience, gold and base stats |
| `Item` | Shop item definition: type, cost, cost growth, maximum level, primary and secondary stat |
| `StatUpgrade` | Upgrade definition: target stat, cost, cost growth, value per level, maximum level |
| `PlayersItems` | Player to item link with the player's current item level |
| `PlayersStatUpgrades` | Player to upgrade link with the player's current upgrade level |
| `Enemy` | Enemy data holder used by combat |

## Validation and security

- **Server-side and client-side validation** on forms through data annotations and the validation scripts.
- **Anti-forgery tokens** on state-changing POST actions.
- **Authorization:** `[Authorize]` on game actions and `[Authorize(Roles = "Administrator")]` on the admin area. Hiding a link is never the only protection.
- **Parameter tampering:** prices are always read from the database, never from the form, and the player is always taken from the logged-in user. Enum values from the request are checked before use.
- **SQL injection:** all data access goes through EF Core with parameterized queries.
- **XSS:** Razor encodes output by default, so special characters and tags in names are displayed as text.
- **Database-level constraints:** required fields, maximum lengths and composite keys are enforced by the schema as well.
- **Secrets:** the demo admin credentials are the only account data in configuration.

## Seeding

On startup the application applies pending migrations and then seeds the database:

- `Items.json` and `Upgrades.json` (under `Data/DataSeeding/SeedData`) are read and inserted if missing, so a fresh database is playable straight away.
- The `Administrator` and `User` roles are created if missing, together with one demo administrator account.

Seeding is safe to run on every start: existing rows are not duplicated.

## Testing

Unit tests cover the services and the controllers:

- **Services:** buying and upgrading items and upgrades (success, not enough gold, already owned, maximum level, unknown id), shop listing and paging, owned-item search and filter, character creation, equipped stat calculation and combat outcomes.
- **Controllers:** redirects, view results and the success and error messages for the shop, upgrade and player controllers.

Run the tests:

```
right click on the tests library and run tests.
```



## Setup

**Requirements**

- .NET 8 SDK
- SQL Server or SQL Server Express

**Steps**

1. Clone the repository.
2. In `appsettings.json` of the web project, set `ConnectionStrings:DefaultConnection` to your SQL Server instance and apply migrations.
3. Start the application:



run it from Visual Studio or Rider. Seed data is applied on startup.

**Demo accounts**

| Role | Email | Password |
|---|---|---|
| Administrator | [ADD EMAIL] | [ADD PASSWORD] |

These values are read from the `Admin` section of `appsettings.json` and can be changed there. Register a new account to play as a regular `User`.

## Known limitations

- Deleting a character is not implemented yet.
- Unused buttons on some html cards.
- Combat is resolved automatically; there are no per-round player choices.
- The tests use the EF Core in-memory provider, which does not enforce keys or case-insensitive text matching the way SQL Server does.
- Admin role and admin specific view are not well implemented yet.
- Views require improvement.
