# EShopMicroservices

E-commerce backend built with ASP.NET Core 8 following a microservices architecture.

## Overview

- **Microservices architecture** - each service is independently deployable and owns its own data
- **Vertical Slice Architecture** - features are organized as self-contained Endpoint + Handler pairs
- **CQRS with MediatR** - commands and queries separated through shared BuildingBlocks abstractions
- **Minimal APIs with Carter** - lightweight, modular HTTP endpoints
- **Containerized with Docker** - multi-stage Dockerfile for optimized production images

## Tech stack

- .NET 8 / ASP.NET Core
- Carter 8
- MediatR 12
- Mapster 7
- Docker

## Solution structure

```
src/
├── BuildingBlocks/
│   └── BuildingBlocks/        Shared CQRS abstractions (ICommand, IQuery, ICommandHandler, IQueryHandler)
└── Services/
    └── Catalog/
        └── Catalog.API/       Product catalog microservice
            ├── Models/        Product entity
            └── Products/      Feature slices (Create, Get, Update, Delete products)
```

## Catalog.API

The Catalog service manages the product catalog. Each operation is implemented as a Carter endpoint with a MediatR handler:

- List all products
- Get a product by id
- Get products by category
- Create a product
- Update a product
- Delete a product

## Getting started

### Prerequisites

- .NET 8 SDK
- Docker Desktop (for the containerized run)

### Run locally

```bash
dotnet run --project src/Services/Catalog/Catalog.API
```

### Run with Docker

```bash
docker build -f src/Services/Catalog/Catalog.API/Dockerfile -t catalog-api src
docker run -p 8080:8080 catalog-api
```

## Roadmap

- Basket, Discount and Ordering services
- Marten/PostgreSQL persistence per service
- RabbitMQ event bus for async communication between services
- YARP API Gateway
- Docker Compose orchestration

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
