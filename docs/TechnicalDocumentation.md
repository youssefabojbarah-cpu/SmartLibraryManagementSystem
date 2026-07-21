# Smart Library Management System
## Technical Documentation

> **Platform:** .NET 10 Console Application
> **Architecture:** Clean Architecture + OOP + SOLID Principles
> **Persistence:** SQL Server via ADO.NET (Microsoft.Data.SqlClient)
> **Author:** [Youssef Ahmed]

---

## Table of Contents

1. [Project Overview](#1-project-overview)
2. [Architecture Overview](#2-architecture-overview)
3. [Layer Breakdown](#3-layer-breakdown)
4. [Domain Entities](#4-domain-entities)
5. [Repository Interfaces](#5-repository-interfaces-application-layer)
6. [Services](#6-services-application-layer)
7. [Database Schema](#7-database-schema)
8. [SQL Repositories (Infrastructure)](#8-sql-repositories-infrastructure-layer)
9. [Presentation & UI](#9-presentation--ui-layer)
10. [Data Flow](#10-data-flow)
11. [OOP Principles Applied](#11-oop-principles-applied)
12. [SOLID Principles Applied](#12-solid-principles-applied)
13. [Known Limitations & Future Improvements](#13-known-limitations--future-improvements)

---

## 1. Project Overview

The **Smart Library Management System** is a console-based application for managing a library's core operations: books, users, categories, and borrowing records. Data is persisted in **SQL Server**, accessed directly through **ADO.NET** (no ORM).

### Key Features

| Feature | Description |
|---|---|
| Book Management | Add, remove, and search books |
| User Management | Register users with roles (Admin / Member) |
| Category Management | Organize books into named categories |
| Borrow & Return | Track borrow records; enforced transactionally at the database level |
| SQL Server Persistence | Data stored in a relational database with FK/CHECK constraints |
| Input Validation | Domain-level guards on all entities |

---

## 2. Architecture Overview

The project follows **Clean Architecture** (Onion Architecture), structured into 4 independent layers:

```
┌──────────────────────────────────────────────────┐
│               Presentation Layer                 │
│         (Console UI, Menus, Program.cs)          │
├──────────────────────────────────────────────────┤
│              Application Layer                   │
│        (Services, Repository Interfaces)         │
├──────────────────────────────────────────────────┤
│             Infrastructure Layer                 │
│   (SQL Repositories, SqlConnectionFactory)        │
├──────────────────────────────────────────────────┤
│                Domain Layer                      │
│           (Entities, Enums — pure C#)            │
└──────────────────────────────────────────────────┘
```

### Dependency Rule

Dependencies flow **inward only**:

- `Presentation` → `Application` → `Domain`
- `Infrastructure` → `Application` → `Domain`
- `Domain` has **zero dependencies** on any other layer

### Project Structure

```
SmartLibraryManagementSystem/
├── SmartLibraryManagementSystem.Domain/
│   ├── Entities/
│   │   ├── Book.cs
│   │   ├── User.cs
│   │   ├── BorrowRecord.cs
│   │   └── Category.cs
│   └── Enums/
│       └── UserRole.cs
│
├── SmartLibraryManagementSystem.Application/
│   ├── Interfaces/
│   │   ├── IBookRepository.cs
│   │   ├── IUserRepository.cs
│   │   ├── ICategoryRepository.cs
│   │   └── IBorrowRepository.cs
│   └── Services/
│       ├── BookService.cs
│       ├── UserService.cs
│       ├── CategoryService.cs
│       └── BorrowService.cs
│
├── SmartLibraryManagementSystem.Infrastructure/
│   ├── Database/
│   │   └── SqlConnectionFactory.cs
│   └── Repositories/
│       ├── BookRepository.cs
│       ├── UserRepository.cs
│       ├── CategoryRepository.cs
│       └── BorrowRepository.cs
│
├── SmartLibraryManagementSystem.Presentation/
│   ├── Menus/
│   │   ├── MainMenu.cs
│   │   ├── BookMenu.cs
│   │   ├── UserMenu.cs
│   │   ├── CategoryMenu.cs
│   │   └── BorrowMenu.cs
│   ├── UI/
│   │   └── ConsoleUI.cs
│   └── Program.cs
│
└── Database/
    ├── 01_CreateDatabase.sql
    ├── 02_CreateTables.sql
    ├── 03_Constraints.sql
    └── 04_SeedData.sql
```

---

## 3. Layer Breakdown

### 3.1 Domain Layer

The innermost layer. Contains the core business logic and rules with **no external dependencies**. All entities use **private setters** and expose behavior through methods — enforcing encapsulation. Entities validate their own state in constructors; invalid data is rejected before the object is even created.

### 3.2 Application Layer

Contains:
- **Interfaces** (`IBookRepository`, `IUserRepository`, etc.) — abstractions that Infrastructure must implement
- **Services** (`BookService`, `UserService`, etc.) — orchestrate business use cases

Services depend only on interfaces, never on concrete implementations. This is what allowed the underlying storage to be swapped from JSON files to SQL Server with **zero changes to any Service class**.

### 3.3 Infrastructure Layer

Implements the repository interfaces defined in Application using **raw ADO.NET** (`Microsoft.Data.SqlClient`) — no Entity Framework, no ORM. Handles:
- Opening/closing `SqlConnection` objects per operation
- Building parameterized `SqlCommand`s (protection against SQL injection)
- Reading rows via `SqlDataReader` and mapping them to Domain entities
- Wrapping multi-step operations (e.g. borrowing) in `SqlTransaction`

**`SqlConnectionFactory`** centralizes connection creation so the connection string exists in exactly one configurable place, and every repository asks the factory for a fresh `SqlConnection` rather than constructing one itself.

### 3.4 Presentation Layer

Handles all user interaction:
- `Program.cs` — manual dependency injection (composition root)
- `ConsoleUI.cs` — reusable UI helpers (header, error, success, pause)
- Menu classes — each entity has its own menu with CRUD operations

---

## 4. Domain Entities

### 4.1 `Book`

Represents a physical book in the library. Tracks both total and available quantity, and carries a `CategoryId` foreign key to match the relational schema.

| Property | Type | Access | Description |
|---|---|---|---|
| `Id` | `int` | `get` | Assigned by SQL Server (`IDENTITY`) |
| `Title` | `string` | `private set` | Book title |
| `Author` | `string` | `private set` | Author name |
| `ISBN` | `string` | `private set` | Unique identifier (`UNIQUE` constraint) |
| `PublishedYear` | `int` | `private set` | Must be between 1900 and current year |
| `Quantity` | `int` | `private set` | Total copies (`CHECK >= 0`) |
| `AvailableQuantity` | `int` | `private set` | Currently available copies (`CHECK` ≤ `Quantity`) |
| `CategoryId` | `int` | `private set` | Foreign key to `Categories` |

### 4.2 `User`

Represents a library member or administrator.

| Property | Type | Access | Description |
|---|---|---|---|
| `Id` | `int` | `get` | Assigned by SQL Server |
| `Name` | `string` | `private set` | Full name |
| `Email` | `string` | `private set` | Unique (`UNIQUE` constraint) |
| `PhoneNumber` | `string` | `private set` | Unique, minimum 10 digits |
| `Role` | `UserRole` | `private set` | `Admin` or `Member` (`CHECK IN (1,2)`) |

### 4.3 `BorrowRecord`

Tracks a single borrowing transaction between a user and a book.

| Property | Type | Description |
|---|---|---|
| `Id` | `int` | Assigned by SQL Server |
| `UserId` | `int` | Foreign key to `Users` |
| `BookId` | `int` | Foreign key to `Books` |
| `BorrowDate` | `DateTime` | Defaults to `SYSDATETIME()` at the database level |
| `ReturnDate` | `DateTime?` | Null until the book is returned |

### 4.4 `Category`

A grouping label for books (e.g., "Science Fiction", "History").

| Property | Type | Description |
|---|---|---|
| `Id` | `int` | Assigned by SQL Server |
| `Name` | `string` | Required, unique |
| `Description` | `string?` | Optional |

### 4.5 `UserRole` Enum

```csharp
public enum UserRole
{
    Admin  = 1,
    Member = 2
}
```

---

## 5. Repository Interfaces (Application Layer)

The interfaces themselves are **unchanged** from the JSON version — this is the entire point of the Repository Pattern. Only the Infrastructure-side implementation changed.

### `IBookRepository`
```csharp
void Add(Book book);
void Remove(int id);
Book? GetById(int id);
Book? GetByISBN(string isbn);
IReadOnlyCollection<Book> GetAll();
```

### `IUserRepository`, `ICategoryRepository`, `IBorrowRepository`
Follow the same shape: `Add`, `Remove`, `GetById`, `GetAll`, plus entity-specific lookups.

---

## 6. Services (Application Layer)

Services contain the **use case logic** and are completely unaware that the underlying storage is now SQL Server rather than JSON. They still depend only on the interfaces from section 5.

| Service | Dependency | Notes |
|---|---|---|
| `BookService` | `IBookRepository` | Duplicate ISBN check before `Add` |
| `UserService` | `IUserRepository` | Duplicate email check before `Add` |
| `CategoryService` | `ICategoryRepository` | Duplicate name check before `Add` |
| `BorrowService` | `IBorrowRepository`, `IBookRepository`, `IUserRepository` | Coordinates availability checks and returns |

---

## 7. Database Schema

**Scripts:** `Database/01_CreateDatabase.sql` → `04_SeedData.sql` (run in order).

### Tables

```sql
CREATE TABLE Categories
(
    CategoryId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    Description NVARCHAR(500) NULL
);

CREATE TABLE Users
(
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    PhoneNumber NVARCHAR(20) NOT NULL,
    Email NVARCHAR(255) NOT NULL,
    Role TINYINT NOT NULL
);

CREATE TABLE Books
(
    BookId INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    PublishedYear INT NOT NULL,
    Quantity INT NOT NULL,
    AvailableQuantity INT NOT NULL,
    CategoryId INT NOT NULL
);

CREATE TABLE BorrowRecords
(
    BorrowRecordId INT IDENTITY(1,1) PRIMARY KEY,
    BorrowDate DATETIME2 NOT NULL,
    ReturnDate DATETIME2 NULL,
    UserId INT NOT NULL,
    BookId INT NOT NULL
);
```

### Constraints (`03_Constraints.sql`)

| Constraint | Purpose |
|---|---|
| `FK_Books_Categories` | `Books.CategoryId` → `Categories.CategoryId` |
| `FK_BorrowRecords_Books` / `FK_BorrowRecords_Users` | Referential integrity for borrow records |
| `UQ_Users_Email`, `UQ_Users_PhoneNumber` | Uniqueness enforced at the DB level, not just in Services |
| `UQ_Books_ISBN`, `UQ_Categories_Name` | Same |
| `CK_Books_Quantity`, `CK_Books_AvailableQuantity` | Quantities cannot go negative |
| `CK_Books_AvailableQuantity_LessThanOrEqual_Quantity` | Available copies can never exceed total copies |
| `CK_Books_PublishedYear` | Between 1900 and the current year |
| `CK_Users_Role` | Only `1` (Admin) or `2` (Member) allowed |
| `DF_BorrowRecords_BorrowDate` | Defaults to `SYSDATETIME()` if not supplied |

This mirrors the validation already done in the Domain layer — the database is a second line of defense, not a replacement for it.

---

## 8. SQL Repositories (Infrastructure Layer)

All repositories follow the same internal pattern:

```
Constructor → receives SqlConnectionFactory (injected)
Each method → opens a fresh SqlConnection → builds a parameterized SqlCommand → executes → maps rows to Domain entities
```

### 8.1 `SqlConnectionFactory`

```csharp
public class SqlConnectionFactory
{
    readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
        => _connectionString = connectionString;

    public SqlConnection CreateConnection()
        => new SqlConnection(_connectionString);
}
```

Every repository is given this factory through its constructor instead of holding a connection string itself — this keeps the connection string in a single configurable place (`Program.cs`).

### 8.2 `BookRepository`

- Uses `SqlCommand.Parameters.Add(name, SqlDbType, size)` everywhere — never string concatenation — which prevents SQL injection.
- `GetAll()` / `GetById()` / `GetByISBN()` all use `SqlDataReader.GetOrdinal(...)` once per column, then `reader.GetInt32(...)` / `GetString(...)` for typed, allocation-light reads.
- A private static `MapBook(...)` helper centralizes the row → `Book` mapping so it isn't duplicated across `GetAll`, `GetById`, and `GetByISBN`.

### 8.3 `UserRepository`, `CategoryRepository`

Follow the exact same shape as `BookRepository`: parameterized commands, `SqlDataReader` mapping, one connection per method call.

### 8.4 `BorrowRepository`

The most complex repository, because borrowing a book is **not a single statement** — it must (a) decrement `Books.AvailableQuantity` and (b) insert a row into `BorrowRecords`, and both must succeed or both must fail together.

```csharp
using SqlConnection connection = _connectionFactory.CreateConnection();
connection.Open();
using SqlTransaction transaction = connection.BeginTransaction();

try
{
    // 1. UPDATE Books SET AvailableQuantity = AvailableQuantity - 1
    //    WHERE BookId = @BookId AND AvailableQuantity > 0
    //    -> if 0 rows affected, the book had no available copies
    //
    // 2. INSERT INTO BorrowRecords (...)
    //
    transaction.Commit();
}
catch
{
    transaction.Rollback();
    throw;
}
```

This is a real use of **ADO.NET transactions** (`SqlTransaction`) to guarantee that a book's availability count and its borrow record never drift out of sync — even under concurrent access.

---

## 9. Presentation & UI Layer

### 9.1 `ConsoleUI` (Static Helper)

| Method | Description |
|---|---|
| `ShowHeader()` | Clears screen, prints app title |
| `ShowOption(string number, string text)` | Prints a menu option line |
| `ShowError(string message)` | Prints error message |
| `ShowSuccess(string message)` | Prints success message |
| `Pause()` | Waits for any key press |

### 9.2 `MainMenu`

Receives all sub-menus via constructor injection and routes user choices in a `while(true)` loop:

```
[1] Books      → BookMenu.Run()
[2] Users      → UserMenu.Run()
[3] Categories → CategoryMenu.Run()
[4] Borrowing  → BorrowMenu.Run()
[0] Exit
```

### 9.3 `Program.cs` — Composition Root

```csharp
string connectionString =
    "Server=.;Database=SmartLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

SqlConnectionFactory connectionFactory = new SqlConnectionFactory(connectionString);

IBookRepository bookRepository     = new BookRepository(connectionFactory);
IUserRepository userRepository     = new UserRepository(connectionFactory);
ICategoryRepository categoryRepo   = new CategoryRepository(connectionFactory);
IBorrowRepository borrowRepository = new BorrowRepository(connectionFactory);

BookService bookService         = new BookService(bookRepository);
UserService userService         = new UserService(userRepository);
CategoryService categoryService = new CategoryService(categoryRepo);
BorrowService borrowService     = new BorrowService(borrowRepository, bookRepository, userRepository);

BookMenu bookMenu     = new BookMenu(bookService, categoryService);
UserMenu userMenu     = new UserMenu(userService);
CategoryMenu catMenu  = new CategoryMenu(categoryService);
BorrowMenu borrowMenu = new BorrowMenu(borrowService);

MainMenu mainMenu = new MainMenu(bookMenu, userMenu, catMenu, borrowMenu);
mainMenu.Run();
```

This is the **only** file in the entire solution that changed to switch persistence — every `Json*Repository` was replaced with a `Sql*Repository` here, and nothing in `Application` or `Presentation.Menus` was touched.

---

## 10. Data Flow

### Adding a Book (End-to-End)

```
User types input in BookMenu
    ↓
BookMenu creates: new Book(title, author, isbn, category, qty, year)
    ↓ (Domain validates in constructor, throws on bad input)
BookMenu calls: bookService.AddBook(book)
    ↓
BookService checks: _bookRepository.GetByISBN(book.ISBN) — duplicate check
    ↓
BookService calls: _bookRepository.Add(book)
    ↓
BookRepository: opens SqlConnection, runs parameterized INSERT via SqlCommand
    ↓
SQL Server: enforces UQ_Books_ISBN, CK_Books_Quantity, CK_Books_PublishedYear
```

### Borrowing a Book

```
User provides: userId, bookId
BorrowMenu calls: borrowService.AddBorrowRecord(userId, bookId)
    ↓
BorrowService delegates to: _borrowRepository.Add(borrowRecord)
    ↓
BorrowRepository opens a SqlTransaction:
    1. UPDATE Books SET AvailableQuantity -= 1 WHERE BookId = @BookId AND AvailableQuantity > 0
       → 0 rows affected means "not available" → throw, transaction rolled back
    2. INSERT INTO BorrowRecords (ReturnDate, UserId, BookId) VALUES (NULL, @UserId, @BookId)
    3. transaction.Commit()
```

---

## 11. OOP Principles Applied

| Principle | How It's Applied |
|---|---|
| **Encapsulation** | All entity properties use `private set`. State can only change through validated methods. |
| **Abstraction** | Repository interfaces hide storage details. Services interact with `IBookRepository`, not `BookRepository`. |
| **Inheritance** | Not used directly; consistent interface contracts establish clear behavioral contracts instead. |
| **Polymorphism** | `IBookRepository`, `IUserRepository`, etc. are injected polymorphically — the SQL implementation is a drop-in replacement for the previous JSON one. |

---

## 12. SOLID Principles Applied

### S — Single Responsibility Principle
- `Book` → only knows book business rules
- `BookService` → only orchestrates book use cases
- `BookRepository` → only handles book persistence (SQL)
- `SqlConnectionFactory` → only creates connections
- `ConsoleUI` → only handles console display helpers

### O — Open/Closed Principle
Switching storage backends required **zero changes** to `Domain`, `Application`, or `Presentation.Menus` — only new classes were added in `Infrastructure`, and one file (`Program.cs`) was rewired.

### L — Liskov Substitution Principle
`BookRepository` fully satisfies the `IBookRepository` contract, exactly as `JsonBookRepository` did before it. Anything that accepts `IBookRepository` works correctly regardless of which implementation is injected.

### I — Interface Segregation Principle
Each repository interface is specific to its entity rather than one large `IRepository`. `BorrowMenu` only depends on `BorrowService`, which only depends on the repositories it actually needs.

### D — Dependency Inversion Principle
High-level modules (Services) depend on abstractions (interfaces), never on `Microsoft.Data.SqlClient` types directly. All ADO.NET-specific code (`SqlConnection`, `SqlCommand`, `SqlDataReader`, `SqlTransaction`) is confined to `Infrastructure`. Wiring is done exclusively in `Program.cs`.

---

## 13. Known Limitations & Future Improvements

| Area | Current State | Suggested Improvement |
|---|---|---|
| **Connection lifetime** | A new `SqlConnection` is opened per repository call | Fine for a console app at this scale; consider pooling awareness for higher load |
| **Async I/O** | All ADO.NET calls are synchronous (`ExecuteNonQuery`, `ExecuteReader`) | Migrate to `ExecuteNonQueryAsync` / `ExecuteReaderAsync` for a UI or web context |
| **Search** | Linear/filtered SQL scans without indexes beyond PK/UQ | Add explicit indexes if search performance matters at scale |
| **Mapping** | Manual `reader.GetOrdinal` + `MapBook` per repository | Fine for learning ADO.NET directly; Dapper or EF Core would remove this boilerplate later |
| **Borrow duplicate check** | No check if a user already has the same book borrowed and unreturned | Add an active-borrow check before allowing a new borrow |
| **DI Container** | Manual wiring in `Program.cs` | Use `Microsoft.Extensions.DependencyInjection` |
| **Input Validation** | Done in Menus (basic) + DB constraints | Centralize with a `Validator` class |
| **Logging** | None | Add structured logging (Serilog, etc.) |
| **Testing** | No unit tests | Services are interface-based — easily unit testable with mocked repositories |
