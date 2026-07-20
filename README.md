# MiApp — Sistema distribuido: E-Commerce + PaymentService

Trabajo Final Integrador — Backend (Optativa II) · Prof. Nicolás Ortiz
Alumna: Sara Chanampa

Sistema distribuido simple: el **e-commerce** (sistema principal) se comunica por HTTP con un
**PaymentService** independiente usando `HttpClient` vía `IHttpClientFactory`.

> **Estructura del repo:** es **un solo repositorio con dos carpetas**:
> - Raíz (`MiApp.sln` + `src/`) → e-commerce
> - `MiApp.PaymentService/` → segundo servicio, con su propia solución

## Opción elegida: 1 — PaymentService

**Regla de negocio (explícita, vive en `Payment.Process()` en el Domain del servicio):**
- Monto **menor a 100.000** → `Approved`
- Monto **mayor o igual a 100.000** → `Rejected`
- Monto ≤ 0 → excepción de dominio (400)

Cada pago procesado genera un `transactionId` con formato `TX-XXXXXXXX` y queda guardado
(consultable en `GET /api/payments`).

**Persistencia del PaymentService:** en memoria (`ConcurrentDictionary` registrado como
Singleton), como permite la consigna para servicios simples. Los pagos se conservan mientras
el servicio esté levantado.

## Puertos y configuración

| Servicio | URL | Solución |
|---|---|---|
| E-commerce API | `http://localhost:5100` | `MiApp.sln` |
| PaymentService | `http://localhost:5200` | `MiApp.PaymentService/MiApp.PaymentService.sln` |

La URL del PaymentService **no está hardcodeada**: el e-commerce la lee de
`appsettings.json` → `"Services": { "Payment": "http://localhost:5200" }`, y el typed client
se registra con `AddHttpClient<IPaymentClient, PaymentClient>` con **timeout de 10 segundos**
(ver `InfrastructureServiceExtensions.cs`).

## Cómo levantar los dos servicios

Terminal 1 — PaymentService (levantarlo primero):
```bash
cd MiApp.PaymentService/src/PaymentService.Api
dotnet run
# Swagger en http://localhost:5200
```

Terminal 2 — E-commerce:
```bash
cd src/MiApp.WebApi
dotnet run
# Swagger en http://localhost:5100
```

Al arrancar, el e-commerce aplica las migraciones de EF Core automáticamente y hace **seed
del usuario Admin** (creable en runtime, como pide la consigna).

## Usuario Admin de prueba

| Email | Password | Rol |
|---|---|---|
| `admin@miapp.com` | `Admin123!` | Admin |

- `POST /api/auth/register` siempre crea usuarios con rol `User`.
- `POST /api/auth/make-admin` promueve a Admin, pero está protegido con
  `[Authorize(Roles="Admin")]`: solo un Admin puede crear otros Admin.
  El primer Admin existe gracias al seed.

## Flujo completo end-to-end (con Swagger)

1. **PaymentService arriba** (`http://localhost:5200`).
2. En el e-commerce (`http://localhost:5100`):
   1. `POST /api/auth/login` con el Admin de prueba → copiar el `token`.
   2. Botón **Authorize** en Swagger → pegar el token.
   3. `POST /api/products` → crear un producto (ej. price `45000`, stock `10`).
   4. `POST /api/orders` → crear la orden con ese producto (queda `Pending`).
   5. `PUT /api/orders/{id}` con `{ "action": "Confirm" }`:
      - El e-commerce envía `{ orderId, amount }` a `POST /api/payments/process` del PaymentService.
      - Si el total es **< 100.000** → respuesta `Approved` → la orden queda **`Paid`**.
      - Si el total es **≥ 100.000** → respuesta `Rejected` → la orden queda **`PaymentRejected`**.
   6. `GET /api/orders/{id}` → verificar el estado final.
3. En el PaymentService: `GET /api/payments` → ver el pago registrado con su `transactionId`.

### Contrato de la comunicación (DTOs propios, System.Text.Json)

```jsonc
// Request (e-commerce -> PaymentService)
POST /api/payments/process
{ "orderId": "a1b2...", "amount": 45000 }

// Response
{ "status": "Approved", "transactionId": "TX-9F3C21AB" }
```

No se exponen entidades de dominio por HTTP: el e-commerce usa `PaymentRequestDto` /
`PaymentResponseDto` (en `PaymentClient`) y el servicio responde con `ProcessPaymentResponse`.

### Camino de fallo (resiliencia)

Si el PaymentService está **caído o tarda más de 10 segundos** (timeout del HttpClient),
el handler captura `HttpRequestException` / `TaskCanceledException`:
- **No se guarda nada**: la orden queda `Pending` en la base.
- El cliente recibe un mensaje claro: *"El servicio de pagos no está disponible en este
  momento. La orden sigue Pending; reintentá la confirmación más tarde."*
- Se puede reintentar la confirmación cuando el servicio vuelva.

Para probarlo: apagar el PaymentService y confirmar una orden.

### Decisión sobre JWT entre servicios

La llamada e-commerce → PaymentService va **sin token**: el PaymentService es un servicio
interno que solo recibe tráfico del e-commerce dentro de la misma red local; el usuario final
nunca lo llama directo. El e-commerce sí mantiene Login/Register, JWT y roles en todos sus
endpoints. (La consigna permite ambas opciones si se explica la decisión.)

## Arquitectura (ambos proyectos)

Clean Architecture con la misma estructura en los dos servicios:

```
Domain          ← entidades, Value Objects, excepciones de dominio, interfaces de repositorios
Application     ← Commands/Queries + Handlers (MediatR), validadores, DTOs, IPaymentClient
Infrastructure  ← EF Core / repositorio en memoria, UnitOfWork, JWT, PaymentClient (HttpClient)
Api / WebApi    ← Controllers, middleware de excepciones, Program.cs
```

Regla de dependencia: **Domain no depende de nada; Application no depende de Infrastructure.**
Por eso las interfaces de repositorios y `IUnitOfWork` viven en `MiApp.Domain/Interfaces` y
se implementan en Infrastructure (inversión de dependencias).

Puntos que se corrigieron respecto de la entrega anterior:
- **Interfaces de repositorios movidas de Application a Domain** (`MiApp.Domain.Interfaces`).
- **`IUnitOfWork` usado en los Handlers**: los repositorios ya no llaman a `SaveChanges`;
  cada handler agrupa sus cambios y persiste una sola vez (una transacción por caso de uso).
- **Value Objects en uso**: `Email` en `User` y `Money` en `Order.Total` /
  `OrderItem.UnitPrice` (con conversiones de EF Core hacia las mismas columnas).
- **Class1.cs eliminados** (los tres).
- **Auth con CQRS + MediatR**: `LoginCommand`, `RegisterCommand` y `MakeAdminCommand` con sus
  handlers reales (se eliminaron los UseCases sueltos, que no cumplían el requisito).
- **Paquetes de EF Core unificados en la versión 8.0.11.**

## Nota sobre la base de datos

Si ya tenías un `miapp.db` de una versión anterior, borralo antes de correr
(`src/MiApp.WebApi/miapp.db`). Al arrancar se regenera con las migraciones + el seed del Admin.
