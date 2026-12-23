# Mini PideYa — ASP.NET Core MVC (.NET 10) + EF Core SQLite

Implementación de **Mini PideYa** (sistema de pedidos de cafetería universitaria) correspondiente a la **Tarea 5 — Unidad 6 (Construcción e implementación del software)**.

La solución utiliza el formato moderno `.slnx` de **.NET 10**, arquitectura limpia en **4 proyectos**, **Entity Framework Core 10 con SQLite** (mapeo con Fluent API y migraciones), validación de formularios en cliente y servidor (`ModelState`), protección anti-overposting mediante ViewModels, autenticación por cookie con carné estudiantil (`User.Identity.Name`) y patrón **PRG** (*Post → Redirect → Get*).

---

## Estructura de la solución (`PideYa.slnx`)

```text
PideYa.slnx
├─ Dockerfile                              # Build multi-etapa (.NET 10 SDK → ASP.NET 10)
├─ dotnet-tools.json                       # Manifiesto local con dotnet-ef 10.0.16
├─ README.md                               # Guía de ejecución y trazabilidad HU-01 / HU-05
├─ docs/
│  ├─ Mini_PideYa_Diagramas_UML.pdf        # PDF entregable con los 3 diagramas UML
│  ├─ diagramas_pdf.html                   # Plantilla fuente del PDF
│  └─ diagramas/
│     ├─ 01_diagrama_clases_mvc.svg        # Diagrama de clases MVC (UML 2.5)
│     ├─ 02_diagrama_componentes.svg       # Diagrama de componentes (4 proyectos)
│     └─ 03_diagrama_despliegue.svg        # Diagrama de despliegue (nodos y artefactos)
└─ src/
   ├─ PideYa.Domain/                       # Entidades ricas en C# puro (sin EF Core)
   │  ├─ EstadoPedido.cs                   # Enum: Pendiente, Pagado, Listo, Entregado
   │  ├─ Producto.cs                       # Entidad Producto (decimal para dinero)
   │  ├─ LineaPedido.cs                    # Entidad LineaPedido con Subtotal()
   │  └─ Pedido.cs                         # Entidad Pedido: Total(), AgregarLinea(), MarcarPagado(), MarcarListo()
   ├─ PideYa.Application/                  # Casos de uso e interfaces (sin EF Core)
   │  ├─ Interfaces/
   │  │  ├─ IMenuService.cs
   │  │  ├─ IPedidoService.cs
   │  │  ├─ IPedidoRepository.cs
   │  │  └─ IProductoRepository.cs
   │  └─ Services/
   │     ├─ MenuService.cs
   │     └─ PedidoService.cs
   ├─ PideYa.Infrastructure/               # Persistencia con EF Core 10 + SQLite
   │  ├─ Migrations/                       # Migración inicial (20261223183246_Inicial)
   │  ├─ Persistence/
   │  │  ├─ PideYaDb.cs                    # DbContext con mapeo Fluent API
   │  │  └─ PideYaSeed.cs                  # Migración automática y datos iniciales
   │  └─ Repositories/
   │     ├─ PedidoRepositoryEf.cs
   │     └─ ProductoRepositoryEf.cs
   └─ PideYa.Web/                          # Capa de presentación ASP.NET Core MVC
      ├─ Controllers/
      │  ├─ CuentaController.cs            # Inicio/cierre de sesión por carné (Cookie Auth)
      │  ├─ HomeController.cs              # Redirección a Menú y manejo de errores
      │  ├─ MenuController.cs              # Catálogo de productos activos
      │  └─ PedidosController.cs           # Acciones [Authorize] para HU-01 y HU-05
      ├─ Models/                           # ViewModels de entrada y salida
      │  ├─ AgregarLineaVm.cs
      │  ├─ CrearPedidoVm.cs
      │  ├─ DetallePedidoVm.cs
      │  ├─ IngresarVm.cs
      │  ├─ MisPedidosItemVm.cs
      │  └─ ProductoItemVm.cs
      ├─ Views/
      │  ├─ Cuenta/Ingresar.cshtml
      │  ├─ Menu/Index.cshtml · Detalle.cshtml
      │  ├─ Pedidos/Crear.cshtml · Detalle.cshtml · MisPedidos.cshtml
      │  └─ Shared/_Layout.cshtml · _ValidationScriptsPartial.cshtml
      ├─ appsettings.json                  # ConnectionStrings:PideYa = "Data Source=pideya.db"
      └─ Program.cs                        # Registro DI (Scoped), Auth, EF Core SQLite y rutas
```

### Referencias entre proyectos (`.csproj`)

Cada dependencia del diagrama de componentes coincide con una `<ProjectReference>` real:

| Proyecto | Referencias de proyecto | Paquetes NuGet |
| --- | --- | --- |
| `PideYa.Domain` | *(Ninguna — núcleo puro)* | *(Ninguno)* |
| `PideYa.Application` | `PideYa.Domain` | *(Ninguno)* |
| `PideYa.Infrastructure` | `PideYa.Application`, `PideYa.Domain` | `Microsoft.EntityFrameworkCore.Sqlite` (10.0.*) |
| `PideYa.Web` | `PideYa.Application`, `PideYa.Infrastructure` | `Microsoft.EntityFrameworkCore.Design` (10.0.*) |

---

## Cómo ejecutar el proyecto

### Requisitos previos
- **.NET 10 SDK** (`dotnet --version` debe reportar `10.0.x`)

### 1. Restaurar herramientas y compilar
```powershell
dotnet tool restore
dotnet build PideYa.slnx
```

### 2. (Opcional) Aplicar migraciones manualmente con EF Core
Al iniciar `PideYa.Web`, `PideYaSeed.InicializarAsync` ejecuta automáticamente `db.Database.MigrateAsync()` y carga datos semilla en `pideya.db`. Si deseas ejecutar las migraciones de forma explícita:

```powershell
dotnet ef database update --project src/PideYa.Infrastructure --startup-project src/PideYa.Web
```

### 3. Ejecutar la aplicación web
```powershell
dotnet run --project src/PideYa.Web
```

Abre en tu navegador la URL mostrada en consola (por ejemplo, `http://localhost:5xxx` o `https://localhost:7xxx`).

### 4. Probar las historias de usuario (carnés de prueba)
Al hacer clic en **Ingresar** (o al acceder a **Armar pedido** / **Mis pedidos**), puedes usar cualquiera de estos carnés de prueba o ingresar uno propio:

- **`202300123`**: cuenta con 3 pedidos de ejemplo cargados para el día de hoy en distintos estados (`Listo`, `Pagado`, `Pendiente`) para verificar inmediatamente el orden del más reciente al más antiguo y la alerta **`¡Pasa a recoger!`** en el pedido `Listo`.
- **`202400999`**: cuenta sin pedidos hoy, ideal para verificar el mensaje amable (`Aún no tienes pedidos hoy.`) y crear el primer pedido desde cero.

### 5. (Opcional) Ejecutar en contenedor Docker
```powershell
docker build -t pideya-web .
docker run -p 8080:8080 pideya-web
```

---

## Historias de usuario implementadas

### HU-01 — Armar pedido
> *Como estudiante, quiero seleccionar productos del menú con su cantidad y confirmar mi pedido, para que quede registrado en cafetería.*

- **Validación en cliente y servidor**: `CrearPedidoVm` y `AgregarLineaVm` usan DataAnnotations (`[Required]`, `[Range(1, 10)]`), `_ValidationScriptsPartial` en Razor y verificación obligatoria de `ModelState.IsValid` en `PedidosController`.
- **Protección contra overposting**: los formularios reciben únicamente `CrearPedidoVm` / `AgregarLineaVm` (nunca la entidad `Pedido`, protegiendo `Estado` y `PrecioUnitario`).
- **Reglas de negocio en el dominio**: `Pedido.AgregarLinea(Producto, int)` valida que el producto esté activo, que la cantidad esté entre 1 y 10, que el pedido esté `Pendiente` y fija el `PrecioUnitario` desde el catálogo.
- **Patrón PRG (*Post → Redirect → Get*)**: tras un `POST /Pedidos/Crear` o `POST /Pedidos/AgregarLinea` válido (con `[ValidateAntiForgeryToken]`), el controlador redirige con HTTP `302` hacia `GET /Pedidos/Detalle/{id}` evitando pedidos duplicados al recargar.

### HU-05 — Mis pedidos
> *Como estudiante, quiero ver mis pedidos de hoy con su estado y total, para saber cuándo recogerlos.*

- **Aislamiento por sesión**: filtra exclusivamente por el carné autenticado (`User.Identity.Name`) y la fecha de hoy (`DateTime.Today`).
- **Ordenamiento**: del pedido más reciente al más antiguo (`OrderByDescending(p => p.Fecha)`).
- **Indicador visual de retiro**: si el pedido está en estado `Listo` (`PuedeRecoger == true`), resalta la tarjeta en verde y muestra **`¡Pasa a recoger!`**.
- **Estado vacío**: si el estudiante no tiene pedidos hoy, muestra el mensaje amable *«Aún no tienes pedidos hoy.»* con enlace directo a armar un pedido.

---

## Tabla de trazabilidad por historia

### Trazabilidad de punta a punta — HU-01 (Armar pedido)

| Elemento | Implementación en Mini PideYa |
| --- | --- |
| **Historia de usuario** | HU-01: Armar un pedido seleccionando producto(s) activo(s) y cantidad (1–10) con validación y PRG. |
| **URL y verbo HTTP** | `GET /Menu` · `GET /Pedidos/Crear` · `POST /Pedidos/Crear` → `302` → `GET /Pedidos/Detalle/{id}` · `POST /Pedidos/AgregarLinea` → `302` → `GET /Pedidos/Detalle/{id}` |
| **Controlador y acción** | `MenuController.Index()` · `PedidosController.Crear(int?)` · `PedidosController.Crear(CrearPedidoVm)` (`[HttpPost]`, `[ValidateAntiForgeryToken]`) · `PedidosController.Detalle(int)` · `PedidosController.AgregarLinea(AgregarLineaVm)` |
| **Modelo de entrada / vista** | Entrada: `CrearPedidoVm { ProductoId, Cantidad }`, `AgregarLineaVm { PedidoId, ProductoId, Cantidad }`. Vista: `ProductoItemVm`, `DetallePedidoVm`, `DetalleLineaVm`. |
| **Vista Razor** | `Views/Menu/Index.cshtml`, `Views/Pedidos/Crear.cshtml` (tag helpers `asp-for`, `asp-items`, `asp-validation-for`, `_ValidationScriptsPartial`), `Views/Pedidos/Detalle.cshtml` |
| **Servicio e interfaces** | `IMenuService` → `MenuService`; `IPedidoService` → `PedidoService` (`CrearAsync`, `AgregarLineaAsync`, `BuscarAsync`); `IProductoRepository` → `ProductoRepositoryEf`; `IPedidoRepository` → `PedidoRepositoryEf` |
| **Entidad de dominio y reglas** | `Pedido.AgregarLinea(producto, cantidad)` (exige producto activo, cantidad 1..10 y estado `Pendiente`), `LineaPedido.Subtotal()`, `Pedido.Total()` |
| **Persistencia (EF Core)** | `PideYaDb` (tablas `Productos`, `Pedidos`, `LineasPedido`, `HasPrecision(10, 2)`, `OnDelete(Cascade)`) sobre SQLite `pideya.db` |
| **Componentes que toca** | `PideYa.Web` → `PideYa.Application` → `PideYa.Domain` ← `PideYa.Infrastructure` → `SQLite (pideya.db)` |
| **Nodo y artefactos** | Navegador (`HTML/CSS/JS`) —`«HTTPS»`→ Host Local / Contenedor Docker `.NET 10` (`PideYa.Web.dll` + 3 DLL, `appsettings.json`, `wwwroot/`) —`EF Core`→ `pideya.db` |

### Trazabilidad de punta a punta — HU-05 (Mis pedidos)

| Elemento | Implementación en Mini PideYa |
| --- | --- |
| **Historia de usuario** | HU-05: Consultar los pedidos de hoy del estudiante autenticado, con estado, total y aviso `¡Pasa a recoger!` si está `Listo`. |
| **URL y verbo HTTP** | `GET /Cuenta/Ingresar` · `POST /Cuenta/Ingresar` → `302` → `GET /Pedidos/MisPedidos` · `GET /Pedidos/Detalle/{id}` |
| **Controlador y acción** | `CuentaController.Ingresar(IngresarVm)` (emite cookie `PideYa.Auth` con `ClaimTypes.Name`) · `PedidosController.MisPedidos()` (`[Authorize]`, lee `User.Identity!.Name!`) |
| **Modelo de entrada / vista** | Entrada: `IngresarVm { Carne, ReturnUrl }`. Vista: `List<MisPedidosItemVm>` (`PedidoId`, `Fecha`, `Estado`, `Total`, `PuedeRecoger`, `CantidadArticulos`). |
| **Vista Razor** | `Views/Cuenta/Ingresar.cshtml`, `Views/Pedidos/MisPedidos.cshtml` (orden descendente, tarjeta verde + `<strong>¡Pasa a recoger!</strong>` si `PuedeRecoger`, mensaje amable si `Model.Count == 0`) |
| **Servicio e interfaces** | `IPedidoService.DelDiaAsync(carne)` → `PedidoService` → `IPedidoRepository.DelDiaPorCarneAsync(carne, DateTime.Today)` → `PedidoRepositoryEf` |
| **Entidad de dominio y reglas** | `Pedido.Total()`, `Pedido.Estado` (`EstadoPedido.Listo`), protección de pertenencia por `Carne` |
| **Persistencia (EF Core)** | Consulta LINQ en `PedidoRepositoryEf` con `.Include(p => p.Lineas).ThenInclude(l => l.Producto)` filtrando por `Carne` y rango de fecha de hoy sobre `pideya.db` |
| **Componentes que toca** | `PideYa.Web` → `PideYa.Application` → `PideYa.Domain` ← `PideYa.Infrastructure` → `SQLite (pideya.db)` |
| **Nodo y artefactos** | Navegador (`Cookie PideYa.Auth`) —`«HTTPS»`→ Host Local / Contenedor Docker `.NET 10` (`PideYa.Web.dll` + 3 DLL, `appsettings.json`, `wwwroot/`) —`EF Core`→ `pideya.db` |

---

## Diagramas UML

Los tres diagramas UML consistentes con el código se encuentran compilados en el entregable PDF y también disponibles como fuentes vectoriales `.svg`:

- **PDF entregable (3 diagramas):** [`docs/Mini_PideYa_Diagramas_UML.pdf`](docs/Mini_PideYa_Diagramas_UML.pdf)
- **Diagrama de Clases MVC:** [`docs/diagramas/01_diagrama_clases_mvc.svg`](docs/diagramas/01_diagrama_clases_mvc.svg)
- **Diagrama de Componentes:** [`docs/diagramas/02_diagrama_componentes.svg`](docs/diagramas/02_diagrama_componentes.svg)
- **Diagrama de Despliegue:** [`docs/diagramas/03_diagrama_despliegue.svg`](docs/diagramas/03_diagrama_despliegue.svg)
