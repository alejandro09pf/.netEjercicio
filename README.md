# Product Catalog API - .NET Backend

API REST básica en ASP.NET Core para gestionar un catálogo de productos.

## Características

- CRUD completo de productos
- Entity Framework Core 9.0 con InMemoryDatabase
- Almacenamiento en memoria (datos de prueba)
- Validaciones de datos
- Documentación Swagger/OpenAPI interactiva
- Dockerizado para deployment fácil

## Requisitos

- Docker (recomendado)
- O .NET 9.0 SDK

## Ejecución con Docker (Recomendado)

### Construir y ejecutar

```bash
docker build -t product-catalog-api .
docker run -p 5000:5000 product-catalog-api
```

La API estará disponible en: `http://localhost:5000`

### Acceder a Swagger UI

Una vez iniciado el contenedor, accede a la documentación interactiva:

```
http://localhost:5000
```

## Ejecución sin Docker

```bash
cd ProductCatalogAPI
dotnet restore
dotnet run
```

## Endpoints Principales

### Productos
- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto
- `PUT /api/products/{id}` - Actualizar producto
- `DELETE /api/products/{id}` - Eliminar producto

## Datos de Prueba

La API incluye 5 productos de ejemplo:
1. Laptop Dell XPS 15
2. Mouse Logitech MX Master
3. Teclado Mecánico Corsair
4. Monitor Samsung 27"
5. Webcam Logitech C920

## Estructura del Proyecto

```
ProductCatalogAPI/
├── Controllers/       # Controladores de la API
├── Data/             # DbContext y configuración de EF Core
├── Models/           # Modelos de datos
├── Services/         # Lógica de negocio
├── Properties/       # Configuración de launch settings
├── Program.cs        # Punto de entrada de la aplicación
└── appsettings.json  # Configuración de la aplicación
```

## Tecnologías

- .NET 9.0
- ASP.NET Core Web API
- Entity Framework Core 9.0 (InMemoryDatabase)
- Swagger/OpenAPI
- Docker
