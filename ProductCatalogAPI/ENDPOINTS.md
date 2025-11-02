# API Endpoints Documentation

## Base URL
```
http://localhost:5000/api
```

---

## Products API

### 1. Get All Products
```http
GET /api/products
```

**Response:**
```json
[
  {
    "id": 1,
    "nombre": "Laptop Dell XPS 15"
  },
  {
    "id": 2,
    "nombre": "Mouse Logitech MX Master"
  }
]
```

---

### 2. Get Product by ID
```http
GET /api/products/{id}
```

**Parameters:**
- `id` (path) - ID del producto

**Response (200):**
```json
{
  "id": 1,
  "nombre": "Laptop Dell XPS 15"
}
```

**Response (404):**
```json
{
  "message": "Producto con ID 1 no encontrado"
}
```

---

### 3. Create Product
```http
POST /api/products
```

**Request Body:**
```json
{
  "id": 6,
  "nombre": "Nuevo Producto"
}
```

**Validations:**
- `id`: Debe ser mayor a 0 y único
- `nombre`: Requerido, no puede estar vacío

**Response (201):**
```json
{
  "id": 6,
  "nombre": "Nuevo Producto"
}
```

**Response (400):**
```json
{
  "message": "Ya existe un producto con el ID 6"
}
```

---

### 4. Update Product
```http
PUT /api/products/{id}
```

**Parameters:**
- `id` (path) - ID del producto a actualizar

**Request Body:**
```json
{
  "id": 1,
  "nombre": "Laptop Dell XPS 15 - Actualizado"
}
```

**Response (200):**
```json
{
  "id": 1,
  "nombre": "Laptop Dell XPS 15 - Actualizado"
}
```

---

### 5. Delete Product
```http
DELETE /api/products/{id}
```

**Parameters:**
- `id` (path) - ID del producto a eliminar

**Response (204):** No Content

**Response (404):**
```json
{
  "message": "Producto con ID 1 no encontrado"
}
```

---

## Cart API

### 1. Get Cart Items
```http
GET /api/cart
```

**Response:**
```json
[
  {
    "product": {
      "id": 1,
      "nombre": "Laptop Dell XPS 15"
    },
    "cantidad": 2
  },
  {
    "product": {
      "id": 3,
      "nombre": "Teclado Mecánico Corsair"
    },
    "cantidad": 1
  }
]
```

---

### 2. Add to Cart
```http
POST /api/cart
```

**Request Body:**
```json
{
  "productId": 1,
  "nombre": "Laptop Dell XPS 15"
}
```

**Validations:**
- `productId`: Debe ser mayor a 0
- `nombre`: Requerido, no puede estar vacío

**Response (200):**
```json
{
  "item": {
    "product": {
      "id": 1,
      "nombre": "Laptop Dell XPS 15"
    },
    "cantidad": 1
  },
  "message": "Producto agregado al carrito"
}
```

Si el producto ya existe:
```json
{
  "item": {
    "product": {
      "id": 1,
      "nombre": "Laptop Dell XPS 15"
    },
    "cantidad": 2
  },
  "message": "Cantidad incrementada. Ahora tienes 2 unidades"
}
```

---

### 3. Update Quantity
```http
PUT /api/cart/{id}/quantity
```

**Parameters:**
- `id` (path) - ID del producto

**Request Body:**
```json
{
  "cantidad": 5
}
```

**Validations:**
- `cantidad`: Debe ser al menos 1

**Response (200):**
```json
{
  "product": {
    "id": 1,
    "nombre": "Laptop Dell XPS 15"
  },
  "cantidad": 5
}
```

---

### 4. Increase Quantity
```http
POST /api/cart/{id}/increase
```

**Parameters:**
- `id` (path) - ID del producto

**Response (200):**
```json
{
  "product": {
    "id": 1,
    "nombre": "Laptop Dell XPS 15"
  },
  "cantidad": 3
}
```

---

### 5. Decrease Quantity
```http
POST /api/cart/{id}/decrease
```

**Parameters:**
- `id` (path) - ID del producto

**Note:** La cantidad mínima es 1. No se puede decrementar por debajo de ese valor.

**Response (200):**
```json
{
  "product": {
    "id": 1,
    "nombre": "Laptop Dell XPS 15"
  },
  "cantidad": 2
}
```

---

### 6. Remove from Cart
```http
DELETE /api/cart/{id}
```

**Parameters:**
- `id` (path) - ID del producto a eliminar

**Response (204):** No Content

**Response (404):**
```json
{
  "message": "Producto con ID 1 no encontrado en el carrito"
}
```

---

### 7. Clear Cart
```http
DELETE /api/cart
```

**Response (204):** No Content

---

### 8. Get Cart Total
```http
GET /api/cart/total
```

**Response:**
```json
{
  "total": 5,
  "isEmpty": false,
  "itemCount": 2
}
```

**Fields:**
- `total`: Suma total de cantidades de todos los productos
- `isEmpty`: true si el carrito está vacío
- `itemCount`: Número de productos distintos en el carrito

---

## Testing with cURL

### Ejemplos de prueba:

**Obtener todos los productos:**
```bash
curl http://localhost:5000/api/products
```

**Crear un producto:**
```bash
curl -X POST http://localhost:5000/api/products \
  -H "Content-Type: application/json" \
  -d '{"id": 10, "nombre": "Producto de Prueba"}'
```

**Agregar al carrito:**
```bash
curl -X POST http://localhost:5000/api/cart \
  -H "Content-Type: application/json" \
  -d '{"productId": 1, "nombre": "Laptop Dell XPS 15"}'
```

**Incrementar cantidad:**
```bash
curl -X POST http://localhost:5000/api/cart/1/increase
```

**Ver total del carrito:**
```bash
curl http://localhost:5000/api/cart/total
```

---

## Error Responses

Todos los endpoints pueden retornar los siguientes errores comunes:

**400 Bad Request:**
```json
{
  "message": "Descripción del error de validación"
}
```

**404 Not Found:**
```json
{
  "message": "Recurso no encontrado"
}
```

**500 Internal Server Error:**
```json
{
  "message": "Error interno del servidor"
}
```
