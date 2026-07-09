# Retail Order API

A RESTful ASP.NET Core Web API built using **Clean Architecture**, **Entity Framework Core**, and **SQL Server**. The API demonstrates a layered architecture using the **Controller → Service → Repository** pattern and provides CRUD operations for Customers and Orders.

The main purpose of this code is to demonstrate how **EF Power Tools** can be used to autogenerate entities and dbcontext from an existing SQL Server database.

---

# Features

- Clean Architecture
- Repository Pattern
- Service Layer
- Entity Framework Core
- SQL Server
- Dependency Injection
- Global Exception Handling
- Swagger / OpenAPI
- Asynchronous programming with async/await

---

# Architecture

The application follows a layered architecture that separates responsibilities between the API, business logic, and data access.

```
                +----------------------+
                |      HTTP Client     |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |      Controller      |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |       Service        |
                |----------------------|
                | Business Rules       |
                | Validation           |
                | Calculations         |
                | Exception Handling   |
                +----------+-----------+
                           |
                           v
                +----------------------+
                |     Repository       |
                +----------+-----------+
                           |
                           v
                +----------------------+
                | Entity Framework Core|
                +----------+-----------+
                           |
                           v
                +----------------------+
                |      SQL Server      |
                +----------------------+
```

---

# Request Pipeline

Every request flows through the following pipeline:

```
HTTP Request
      │
      ▼
Controller
      │
      ▼
Service
      │
      ▼
Repository
      │
      ▼
Entity Framework Core
      │
      ▼
SQL Server
      │
      ▼
HTTP Response
```

## Layer Responsibilities

### Controllers

- Receive HTTP requests
- Validate request models
- Call the appropriate service
- Return HTTP responses

### Services

- Business logic
- Validation
- Order calculations
- Product validation
- Customer validation
- Throw custom exceptions

### Repositories

- Data access only
- Entity Framework Core queries
- No business logic

---

# Technologies

- ASP.NET Core 9
- C#
- Entity Framework Core
- SQL Server
- Swagger / OpenAPI
- Dependency Injection
- Clean Architecture

---

# Database

The application uses **Microsoft SQL Server**.

## Schema

```
Customers
    │
    └──────────────┐
                   │
                Orders
                   │
                   │
             OrderItems
                   │
                   │
                Products
                   │
                   │
              Categories
```

## Tables

| Table | Description |
|--------|-------------|
| Customers | Stores customer information |
| Orders | Stores customer orders |
| OrderItems | Stores products purchased in an order |
| Products | Stores available products |
| Categories | Stores product categories |

## Relationships

- Customer (1) → (*) Orders
- Order (1) → (*) OrderItems
- Product (1) → (*) OrderItems
- Category (1) → (*) Products

---

# Entity Framework

The domain entity classes were **database-first generated** using:

- **EF Core Power Tools**
- **EF Core Power Pack**

These tools generated the entity models directly from the SQL Server database schema, providing strongly typed entity classes that are used by Entity Framework Core.

---

# Project Structure

```
src
│
├── Api
│   ├── Controllers
│   ├── Middleware
│   └── Program.cs
│
├── Application
│   ├── Exceptions
│   ├── Interfaces
│   ├── Models
│   └── Services
│
├── Domain
│   └── Entities
│
└── Infrastructure
    ├── Persistence
    └── Repositories
```

---

# Exception Handling

The API uses global exception handling middleware to convert application exceptions into HTTP responses.

| Exception | HTTP Status |
|-----------|------------:|
| ValidationException | 400 Bad Request |
| UnauthorizedException | 401 Unauthorized |
| ForbiddenException | 403 Forbidden |
| NotFoundException | 404 Not Found |
| ConflictException | 409 Conflict |
| Exception | 500 Internal Server Error |

Errors are returned using the **RFC 7807 ProblemDetails** standard.

---

# API Endpoints

## Customers

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/customers` | Get all customers |
| GET | `/api/customers/{id}` | Get customer by Id |
| POST | `/api/customers` | Create customer |
| PUT | `/api/customers/{id}` | Update customer |
| DELETE | `/api/customers/{id}` | Delete customer |

---

## Orders

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/orders` | Get all orders |
| GET | `/api/orders/{id}` | Get order by Id |
| GET | `/api/orders/customer/{customerId}` | Get all orders for a customer |
| POST | `/api/orders` | Create order |
| PUT | `/api/orders/{id}` | Update order |
| DELETE | `/api/orders/{id}` | Delete order |

---

## Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/products` | Get all products |
| GET | `/api/products/{id}` | Get product by Id |
| GET | `/api/products/category/{categoryId}` | Get products by category |

---

## Categories

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/categories` | Get all categories |
| GET | `/api/categories/{id}` | Get category by Id |

---

# Order Processing

When an order is created or updated, the service layer performs the following steps:

1. Validates that the customer exists.
2. Validates that each requested product exists.
3. Retrieves the latest product price from SQL Server.
4. Calculates each line item's total.
5. Calculates the order total.
6. Persists the order and its line items.

This ensures that pricing is always calculated by the server and cannot be manipulated by clients.

---

# Dependency Injection

Repositories and services are registered using the built-in ASP.NET Core dependency injection container.

```
Controller
      │
      ▼
IOrderService
      │
      ▼
OrderService
      │
      ▼
IOrderRepository
      │
      ▼
OrderRepository
```

---

# Design Decisions

- Clean Architecture to separate application concerns.
- Controller → Service → Repository request pipeline.
- Repository layer responsible only for data access.
- Service layer responsible for business logic and validation.
- Entity Framework Core used as the ORM.
- SQL Server used as the persistence layer.
- Domain entities generated using EF Core Power Tools and EF Core Power Pack.
- Global exception handling middleware provides consistent error responses.
- ProblemDetails responses conform to RFC 7807.
- Order totals and line totals are calculated server-side.
- Asynchronous programming used throughout the application.

---

# Future Enhancements

- JWT Authentication
- Role-based Authorization
- Paging and Filtering
- Product CRUD
- Category CRUD
- Unit Tests
- Integration Tests
- Docker Support
- CI/CD Pipeline
- Health Checks
- Serilog / Structured Logging
- API Versioning