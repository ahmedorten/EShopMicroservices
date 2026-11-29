# EShopMicroservices

E-commerce backend built with ASP.NET Core 8 following a microservices architecture. Each service is independently deployable, exposes minimal HTTP APIs with Carter, follows CQRS with MediatR, and owns its own PostgreSQL database through Marten.

## Architecture

```mermaid
flowchart LR
    Client([Client]) -->|HTTP| Catalog[Catalog.API]
    Client -->|HTTP| Basket[Basket.API]
    Catalog --> CatalogDB[(CatalogDb<br/>PostgreSQL)]
    Basket --> BasketDB[(BasketDb<br/>PostgreSQL)]
    Catalog -.-> BB[BuildingBlocks<br/>CQRS abstractions]
    Basket -.-> BB
```

- **Microservices architecture** - each service is independently deployable and owns its own data (database-per-service)
- **Vertical Slice Architecture** - features are organized as self-contained Endpoint + Handler pairs
- **CQRS with MediatR** - commands and queries separated through shared BuildingBlocks abstractions
- **Minimal APIs with Carter** - lightweight, modular HTTP endpoints
- **Marten over PostgreSQL** - document-style persistence on top of PostgreSQL
- **Containerized with Docker** - multi-stage Dockerfiles and Docker Compose orchestration

## Tech stack

- .NET 8 / ASP.NET Core
- Carter 8
- MediatR 12
- Mapster 7
- Marten 7 (PostgreSQL)
- Docker / Docker Compose

## Services

| Service | Responsibility | Database | Port (compose) |
| --- | --- | --- | --- |
| Catalog.API | Product catalog CRUD | CatalogDb (PostgreSQL) | 6000 |
| Basket.API | Shopping basket per user | BasketDb (PostgreSQL) | 6001 |

### Catalog.API endpoints

- `GET /products` - list all products
- `GET /products/{id}` - get a product by id
- `GET /products/category/{category}` - get products by category
- `POST /products` - create a product
- `PUT /products` - update a product
- `DELETE /products/{id}` - delete a product

The catalog seeds itself with 25 sample products across 8 categories (smart phones, laptops, tablets, headphones, smart watches, cameras, gaming and accessories) on the first run against an empty database - see `Data/CatalogInitialData.cs`.

### Basket.API endpoints

- `GET /basket/{userName}` - get a user's basket
- `POST /basket` - create or update a basket
- `DELETE /basket/{userName}` - delete a user's basket

## Solution structure

```
src/
├── BuildingBlocks/
│   └── BuildingBlocks/            Shared CQRS abstractions (ICommand, IQuery, ICommandHandler, IQueryHandler)
└── Services/
    ├── Catalog/
    │   └── Catalog.API/           Product catalog microservice
    │       ├── Models/            Product entity
    │       ├── Products/          Feature slices (Create, Get, Update, Delete products)
    │       └── Data/              Marten seed data for development
    └── Basket/
        └── Basket.API/            Shopping basket microservice
            ├── Models/            ShoppingCart, ShoppingCartItem
            └── Basket/            Feature slices (Get, Store, Delete basket)
```

## Getting started

### Prerequisites

- .NET 8 SDK
- Docker Desktop

### Run everything with Docker Compose

```bash
docker compose up --build
```

This starts PostgreSQL for both services, then Catalog.API on http://localhost:6000 and Basket.API on http://localhost:6001.

### Run a single service locally

```bash
# PostgreSQL for the catalog
docker run -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=CatalogDb -p 5432:5432 postgres

dotnet run --project src/Services/Catalog/Catalog.API
```

## Roadmap

- Discount.API (gRPC) and Ordering.API services
- RabbitMQ event bus for async communication between services
- YARP API Gateway
- FluentValidation pipeline behaviors in BuildingBlocks
- Redis caching for the basket

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
