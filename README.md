
---

# 📌 ASP.NET MVC Persons & Countries Management System

A layered **ASP.NET Core MVC** application built with strong software engineering practices including **Clean Architecture principles**, **Repository Pattern**, **DTO separation**, and **Test-Driven Development (TDD)**.

The project demonstrates how to design a maintainable and scalable backend using **Entity Framework Core**, **Dependency Injection**, and comprehensive unit testing with **xUnit**, **FluentAssertions**, and **AutoFixture**.

---

## 🚀 Key Features

* ASP.NET Core MVC architecture
* Clear separation between:

  * Data Access Layer
  * Service Layer
  * Presentation Layer
* Repository Pattern for abstraction and maintainability
* DTO-based communication between layers
* Fully asynchronous database operations
* Excel file upload support for data initialization
* Comprehensive unit testing strategy
* Dependency Injection across the application
* SQL Server production database
* Mocked database testing environment

---

## 🧱 Architecture Overview

```
Presentation Layer (Controllers + Views)
            │
            ▼
Service Layer (Business Logic, Validation)
            │
            ▼
Repository / Data Access Layer
            │
            ▼
Entity Framework Core + SQL Server
```

### Architectural Principles

* Separation of Concerns
* Dependency Injection
* Testability First (TDD)
* DTO Mapping between layers
* Loose Coupling via Interfaces

---

## ⚙️ Technology Stack

### Backend

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server

### Design Patterns & Practices

* MVC Pattern
* Repository Pattern
* DTO Pattern
* Dependency Injection
* Test Driven Development (TDD)
* Layered Architecture

### Testing Tools

* xUnit
* FluentAssertions
* AutoFixture
* EntityFrameworkCoreMock.Moq

### Utilities

* EPPlus (Excel processing)

---

## 📂 Project Structure

```
/Entities
/ServiceContracts
/Services
/DataAccess
/Controllers
/Views
/Tests
```

### Layer Responsibilities

#### Entities

* Database models
* EF Core configurations

#### ServiceContracts

* Service interfaces
* DTO definitions

#### Services

* Business logic
* Validation
* Data orchestration

#### DataAccess

* ApplicationDbContext
* Repository implementations

#### Tests

* Unit tests
* Mock database setup
* Assertion logic

---

## 🧠 Core Services

### 👤 PersonService

Handles all person-related operations:

* Add Person
* Update Person
* Delete Person
* Get Person by ID
* Get All Persons
* Filtering and searching

#### Responsibilities

* DTO validation
* Mapping between DTOs and Entities
* Database interaction via EF Core
* Business rule enforcement

#### Key Concepts Demonstrated

* Async EF Core usage
* Input validation
* Partial updates
* Filtering logic
* DTO conversion patterns

---

### 🌍 CountriesService

Responsible for country management:

* Add Country
* Retrieve Countries
* Fetch Country by ID
* Bulk Upload Countries from Excel

#### Responsibilities

* Duplicate prevention
* Excel file processing
* Bulk data initialization
* DTO conversion

---

## 🧪 Testing Strategy

This project follows **Test Driven Development (TDD)** principles.

### Testing Stack

* **xUnit** – Test framework
* **FluentAssertions** – Readable assertions
* **AutoFixture** – Test data generation
* **EntityFrameworkCoreMock.Moq** – Mock database context

### Testing Approach

* Service-level testing
* Repository mocking
* DTO validation tests
* Edge case testing
* Asynchronous method testing

---

## 🔄 Dependency Injection

All services and database contexts are injected using ASP.NET Core's built-in DI container.

Benefits:

* Loose coupling
* Easy testing
* Improved scalability
* Cleaner architecture

---

## 🗄️ Database Strategy

### Production

* SQL Server
* Entity Framework Core Migrations

### Testing

* Mocked EF Core database using:

  * EntityFrameworkCoreMock.Moq

---

## 📥 Data Initialization

* Excel-based bulk import implemented via **EPPlus**
* Used for rapid country data seeding

---

## 📈 Design Goals

* Maintainable service-based architecture
* Testable business logic
* Scalable database interactions
* Strong separation of concerns
* Readable and expressive tests

---

## 🛠️ Future Improvements

* Introduce CQRS pattern
* Implement MediatR
* Add API versioning
* Introduce caching layer
* Pagination and advanced filtering
* Integration tests
* Logging and monitoring layer

---

## 🤝 Contribution

This project is structured for extensibility.
New services, DTOs, and repositories can be added without modifying existing layers.

---

## 📄 License

This project is intended for educational and architectural demonstration purposes.

---
