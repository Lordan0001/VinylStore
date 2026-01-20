# VinylStore

VinylStore is a training project of an online vinyl record store, implemented using microservice architecture and Clean Architecture principles.

## Architecture

The project consists of the following services:

- **IdentityService**

  - Implemented following Clean Architecture principles.
  - Uses ASP.NET Core Identity for authentication and authorization.
  - Layers:
    - API — controllers and endpoints.
    - BusinessLogic — business rules and services.
    - DataAccess — database access.
  - Provides user registration, login, role and user management.

- **OrderService**

  - Implemented using CQRS.
  - Uses Mediator for handling commands and queries.
  - Layers:
    - API — endpoints for order management.
    - Application — commands, queries, handlers.
    - Domain — entities and business rules.
    - Infrastructure — data access and integrations.
  - Supports creating, updating, and retrieving orders.

- **ProductService**

  - Implemented following Clean Architecture principles.
  - Focused on a clean, full implementation.
  - Layers:
    - API — endpoints for product catalog operations.
    - Application — use cases, DTOs, validation.
    - Domain — entities and domain rules.
    - Infrastructure — persistence and external integrations.
  - Supports product listing, details, and catalog management.

- **OcelotGateway**

  - API Gateway for routing requests to microservices.
  - Provides route configuration and load balancing.

## Service Communication

- All microservices communicate asynchronously via **RabbitMQ**.
- Event-driven messaging ensures loose coupling and scalability.

### Typical flows

- **IdentityService**

  - Publishes user-related events (e.g., user created).
  - Sends shortened user information (minimal identity data) directly to **OrderService** for order association.

- **ProductService**

  - Publishes order-related events (e.g., order assembled).
  - Sends the order object formed by the user directly to **OrderService** for processing.

- **OrderService**
  - Consumes events only.
  - Handles incoming user identity data from IdentityService and order data from ProductService.

## Technologies

- C# / .NET 10
- ASP.NET Core Web API
- ASP.NET Core Identity
- CQRS + Mediator
- RabbitMQ
- Ocelot
- Docker, Docker Compose
- Nginx
- FluentValidation
- Mapster
