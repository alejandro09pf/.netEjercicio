# Product Catalog API - .NET Backend

API REST básica en ASP.NET Core para gestionar un catálogo de productos con operación de carrito de compras.

## Características

- CRUD completo de productos
- Gestión de carrito de compras
- Almacenamiento en memoria (datos de prueba)
- Validaciones de datos
- Documentación Swagger/OpenAPI

## Requisitos

- .NET 8.0 SDK o superior
- Visual Studio 2022 / VS Code / Rider

## Cómo ejecutar

```bash
cd ProductCatalogAPI
dotnet restore
dotnet run
```

La API estará disponible en: `https://localhost:5001` o `http://localhost:5000`

## Endpoints

### Productos
- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto
- `PUT /api/products/{id}` - Actualizar producto
- `DELETE /api/products/{id}` - Eliminar producto

### Carrito
- `GET /api/cart` - Obtener items del carrito
- `POST /api/cart` - Agregar producto al carrito
- `PUT /api/cart/{id}/quantity` - Actualizar cantidad
- `DELETE /api/cart/{id}` - Eliminar item del carrito
- `DELETE /api/cart` - Vaciar carrito
- `GET /api/cart/total` - Obtener total de productos

## Swagger UI

Accede a la documentación interactiva en: `http://localhost:5000/swagger`
