# MLG - Prueba técnica Full Stack

Aplicación para la gestión de tiendas, artículos y clientes, con un catálogo de productos, carrito e historial de compras.

## Tecnologías

- Backend: ASP.NET Core (.NET 10) y Entity Framework Core.
- Base de datos: SQL Server.
- Frontend: Angular 20, Angular Material, RxJS y SCSS.
- Autenticación: JWT.

Para el desarrollo utilicé .NET SDK 11.0.101, Node.js 22.20.0 y npm 10.9.3. El backend tiene como destino `net10.0`, por lo que la instalación puede realizarse con el SDK de .NET 10 y el runtime de ASP.NET Core 10.

## Estructura del proyecto

```text
mlg-technical-assessment/
├── backend/
│   ├── MLG.Api/          # Controladores y configuración
│   ├── MLG.Business/     # Servicios, DTO y reglas de negocio
│   ├── MLG.Data/         # DbContext y repositorios
│   ├── MLG.Entities/     # Entidades
│   └── backend.slnx
├── database/
│   ├── 01_schema.sql
│   ├── 02_customer_admin.sql
│   ├── 03_seed.sql
│   └── seed-images/
└── frontend/            # Aplicación Angular
```

### Decisiones de arquitectura

Para el backend retomé mis conocimientos de C# y .NET y consulté la documentación de ASP.NET Core y Entity Framework Core para familiarizarme con sus versiones actuales y definir la implementación.

- **Backend:** seguí la arquitectura por capas solicitada en la prueba, separando los controladores, la lógica de negocio, el acceso a datos y las entidades para facilitar el mantenimiento.
- **Acceso a datos:** utilicé Entity Framework Core, repositorios e inyección de dependencias para reducir el acoplamiento y facilitar cambios y pruebas.
- **DTOs:** separé los contratos de la API de las entidades de base de datos para controlar la información que recibe y devuelve el backend.
- **Frontend:** opté por una arquitectura por funcionalidades con componentes standalone. Cada funcionalidad concentra sus propios componentes, modales, servicios e interfaces, mientras que los elementos reutilizables se mantienen en `shared`. Esto permite realizar cambios, mantenimiento y pruebas de forma más aislada.
- **Rendimiento:** utilicé lazy loading, OnPush y Signals en Angular, además de paginación y filtros desde el servidor, para evitar cargas y actualizaciones innecesarias.

## Instalación

Los comandos de esta sección están preparados para Windows y PowerShell.

### 1. Clonar el repositorio

```powershell
git clone https://github.com/JoseCarlos98/mlg-technical-assessment.git
cd mlg-technical-assessment
```

### 2. Crear la base de datos

Abrir SQL Server Management Studio (SSMS), conectarse a una instancia local con permisos para crear bases de datos y ejecutar los siguientes archivos en este orden:

1. [01_schema.sql](database/01_schema.sql): crea la base de datos `MLG_Assessment` y sus cinco tablas.
2. [02_customer_admin.sql](database/02_customer_admin.sql): agrega el campo `IsAdmin` a la tabla de clientes.
3. [03_seed.sql](database/03_seed.sql): carga cuatro tiendas, tres artículos y seis relaciones entre tiendas y artículos.

El catálogo inicial incluye un artículo sin existencias para probar el filtro de disponibilidad.

> Ejecutar el primer script únicamente en una instalación nueva. Las cuentas de acceso se crean desde la aplicación, como se indica más adelante.

### 3. Copiar las imágenes del catálogo

Las imágenes de ejemplo están en `database/seed-images/`. Desde la raíz del repositorio, ejecutar:

```powershell
$imageDir = Join-Path $env:LOCALAPPDATA "MLG\uploads\products"
New-Item -ItemType Directory -Path $imageDir -Force | Out-Null
Copy-Item database\seed-images\*.jpg -Destination $imageDir
```

El backend guarda las imágenes en esta carpeta local y la base de datos conserva únicamente su ruta. Las imágenes iniciales fueron generadas para la demostración del proyecto.

### 4. Configurar y ejecutar el backend

La cadena de conexión de desarrollo se encuentra en `backend/MLG.Api/appsettings.Development.json` y está configurada para SQL Server local con autenticación de Windows.

```text
Server=localhost;Database=MLG_Assessment;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;
```

Si el proyecto todavía no tiene User Secrets inicializado, ejecutar `dotnet user-secrets init --project backend\MLG.Api` antes de guardar los secretos.

Si se utiliza una instancia diferente, se puede cambiar la conexión mediante User Secrets. Por ejemplo, para una instancia local de SQL Server Express:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\SQLEXPRESS;Database=MLG_Assessment;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;" --project backend\MLG.Api
```

Antes de iniciar la API, se debe configurar la clave JWT. Generar una clave de 32 bytes y guardarla:

```powershell
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$key = [Convert]::ToBase64String($bytes)

dotnet user-secrets set "Jwt:Key" "$key" --project backend\MLG.Api
Remove-Variable key, bytes, rng
```

La clave se conserva fuera del repositorio. El resto de la configuración de JWT está en `appsettings.json`.

Finalmente, desde la raíz del proyecto:

```powershell
dotnet dev-certs https --trust
dotnet build backend\backend.slnx
dotnet run --project backend\MLG.Api --launch-profile https
```

La API quedará disponible en `https://localhost:7149`. El perfil también expone `http://localhost:5225`, con redirección a HTTPS.

### 5. Ejecutar Angular

Abrir otra terminal en la raíz del repositorio:

```powershell
cd frontend
npm ci
npm start -- --port 4201
```

Ingresar a [http://localhost:4201](http://localhost:4201).

La URL de la API se puede consultar en `frontend/src/environments/environment.ts`. Si se cambia algún puerto, revisar también la configuración de CORS en el backend.

## Acceso al sistema

Para probar los módulos de compras y gestión, se pueden crear las cuentas siguientes con el botón **Crear cuenta** del login. Son datos sugeridos para el entorno local; no vienen registrados en la base de datos.

| Campo | Administrador | Cliente |
| --- | --- | --- |
| Nombre | Administrador | María |
| Apellido | MLG | García |
| Dirección | Los Mochis, Sinaloa | Culiacán, Sinaloa |
| Correo | `admin@example.com` | `maria@example.com` |
| Contraseña de prueba | `AdminDemo2026!MLG` | `ClientePrueba2026!` |

El registro inicia sesión automáticamente, así que hay que cerrar sesión antes de crear la segunda cuenta.

Por defecto, todos los usuarios nuevos son clientes normales. Para habilitar la cuenta de administrador, ejecutar en SSMS:

```sql
USE MLG_Assessment;
GO

UPDATE dbo.Customers
SET IsAdmin = 1
WHERE Email = 'admin@example.com';
```

Después, cerrar la sesión actual (si la hay) e iniciar sesión con la cuenta del administrador para obtener el token con los permisos correspondientes.

| Funcionalidad | Invitado | Cliente | Administrador |
| --- | :---: | :---: | :---: |
| Catálogo y carrito | Sí | Sí | Sí |
| Registro | Sí | — | — |
| Confirmar compra y consultar sus compras | No | Sí | Sí |
| Gestión de tiendas, artículos y clientes | No | No | Sí |

## Funcionalidades y decisiones técnicas

- CRUD de tiendas, artículos y clientes. Los artículos pueden asociarse a varias tiendas.
- Catálogo con búsqueda, filtros por tienda y disponibilidad, y paginación desde el servidor.
- Carrito con actualización de cantidades, eliminación de artículos y cálculo del total.
- Compra con validación de existencias. El stock se descuenta mediante actualizaciones condicionadas a la disponibilidad, y los descuentos y el registro de la compra se realizan dentro de una transacción para evitar sobreventas y registros incompletos.
- Registro público e inicio de sesión con JWT. Los permisos se validan en el backend y también se toman en cuenta en las rutas y el menú de Angular. Las cuentas administrativas no se pueden eliminar.
- Carga de imágenes JPG, PNG y WebP de hasta 5 MB. Se valida el encabezado del archivo y se utiliza un nombre único. Al reemplazar o eliminar una imagen, se limpia el archivo anterior; también se eliminan las nuevas cargas rechazadas por reglas de negocio.
- Las búsquedas utilizan debounce y `switchMap` para reducir consultas innecesarias y cancelar solicitudes anteriores.
- Las tablas se actualizan cuando una operación es exitosa. Cancelar un modal o recibir un rechazo del backend no provoca una nueva consulta.

## Pruebas

Para validar la compilación del backend, desde la raíz:

```powershell
dotnet build backend\backend.slnx
```

Para validar la compilación de Angular, desde `frontend/`:

```powershell
npm run build
```

Durante el desarrollo probé manualmente los CRUD, búsquedas y filtros, registros duplicados, relaciones entre tablas, autenticación, permisos, carga y eliminación de imágenes y el flujo de compra. También se verificó la actualización de existencias con compras concurrentes y que cada cliente solo pueda consultar sus propias compras.

Los scripts de SQL Server se ejecutaron en una base de datos nueva para comprobar que la instalación no depende de los datos de mi entorno local. No se incluye una suite automatizada de pruebas de integración.

## Consideraciones

El proyecto está pensado para ejecutarse de forma local. Las imágenes se almacenan en disco, sin dependencias de servicios externos, y no se implementó un mecanismo de recuperación automática de archivos ante una interrupción del servidor.

Los tokens JWT tienen una vigencia de 60 minutos. Si se cambia el rol de una cuenta en SQL Server, se debe volver a iniciar sesión. Para producción sería necesario revisar la revocación de tokens, el almacenamiento de archivos, los certificados y la gestión de secretos.

---

**Autor:** Jose Carlos Lopez Briseño  
**Repositorio:** [JoseCarlos98/mlg-technical-assessment](https://github.com/JoseCarlos98/mlg-technical-assessment)
