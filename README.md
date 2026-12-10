# Reparteme

Sistema de inventario para gestionar la distribucion de productos. Permite registrar categorias, productos y movimientos de entrada/salida con reporte de consumo en tiempo real.

Esta version incluye **inicio de sesion** y un proyecto de **pruebas automatizadas con Selenium**.


## Stack Tecnologico

- **Backend:** ASP.NET Core Web API (.NET 10)
- **Base de datos:** SQLite + Entity Framework Core
- **Frontend:** HTML + Tailwind CSS + JavaScript vanilla
- **Arquitectura:** Clean Architecture (3 capas)
- **Autenticacion:** contrasenas hasheadas con BCrypt
- **Pruebas:** Selenium WebDriver + NUnit + ExtentReports


## Estructura del proyecto

```
backend/
  Reparteme.Dominio/         → Entidades, enums e interfaces
  Reparteme.infraestructura/ → DbContext, repositorios y seed de datos
  Reparteme.Api/             → Controllers, DTOs y frontend (wwwroot)
    wwwroot/
      login.html             → Pantalla de inicio de sesion
      index.html             → Pagina principal
      categorias.html        → CRUD de categorias
      productos.html         → CRUD de productos
      movimientos.html       → Registro de entradas y salidas
      estadisticas.html      → Estadisticas del mes (graficas)
      reporte.html           → Reporte de consumo
      css/styles.css         → Estilos personalizados
      js/                    → Logica del frontend separada por modulo
      img/                   → Logo e imagenes
  Reparteme.Pruebas/         → Pruebas automatizadas con Selenium y NUnit
```


## Arquitectura

El proyecto sigue el patron de **Clean Architecture** dividido en 3 capas:

| Capa | Proyecto | Responsabilidad |
|------|----------|-----------------|
| Dominio | `Reparteme.Dominio` | Entidades (`Categoria`, `Producto`, `MovimientoInventario`, `Usuario`), enums (`TipoMovimiento`) e interfaces de repositorio |
| Infraestructura | `Reparteme.infraestructura` | Implementacion de repositorios, `AppDbContext`, configuraciones de EF Core y seed de datos iniciales |
| API | `Reparteme.Api` | Controllers REST, DTOs de request/response, `Program.cs` y frontend estatico en `wwwroot/` |

La comunicacion entre capas es unidireccional: **API → Infraestructura → Dominio**. El dominio no depende de ninguna otra capa.


## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Google Chrome (solo para correr las pruebas automatizadas)


## Como ejecutar

1. Clonar el repositorio:
   ```bash
   git clone https://github.com/StephReynosoDev/reparteme-selenium.git
   cd reparteme-selenium
   ```

2. Ir a la carpeta del proyecto API:
   ```bash
   cd backend/Reparteme.Api
   ```

3. Ejecutar la aplicacion:
   ```bash
   dotnet run
   ```

4. Abrir en el navegador:
   ```
   http://localhost:5119
   ```

No requiere configuracion adicional. La base de datos SQLite se crea automaticamente al iniciar y el seed agrega usuarios, categorias y productos de ejemplo si la base esta vacia.


## Inicio de sesion

Al abrir la aplicacion se muestra la pantalla de login. Si se intenta entrar a cualquier pagina sin haber iniciado sesion, el sistema redirige al login.

Usuarios de prueba creados por el seed:

| Usuario | Contrasena | Estado |
|---------|------------|--------|
| `admin` | `Admin123` | Activo |
| `inactivo` | `Admin123` | Desactivado (no puede iniciar sesion) |

Las contrasenas se guardan **hasheadas con BCrypt**, nunca en texto plano. La clave de los usuarios de prueba se define en `appsettings.json` (`UsuarioPrueba:Clave`), no en el codigo.


## Funcionalidades

### Autenticacion
- Inicio de sesion con usuario y contrasena
- Contrasenas hasheadas con BCrypt
- Validacion de campos vacios y credenciales incorrectas
- Bloqueo de usuarios desactivados
- Guardia de sesion: protege las paginas y redirige al login
- Cerrar sesion

### Categorias
- Crear, editar y eliminar categorias
- Buscar categorias por nombre
- Estado activa/inactiva con indicador visual

### Productos
- Crear, editar y eliminar productos
- Buscar productos por nombre
- Foto del producto mediante URL
- Validacion de nombres duplicados
- Asociacion a categoria

### Movimientos de Inventario
- Registrar entradas y salidas de productos
- Validacion de stock: no permite salidas mayores al stock disponible
- Validacion de cantidad: solo valores entre 1 y 999,999
- Historial con fecha y hora de cada movimiento

### Reporte de Consumo
- Vista general de todos los productos
- Total de entradas y salidas por producto
- Stock actual con indicador visual de stock negativo

### Manejo de Errores
- Notificaciones toast de exito (verde) y error (rojo)
- Modal de confirmacion personalizado para eliminaciones
- Validaciones en frontend y backend


## Endpoints de la API

| Metodo | Ruta | Descripcion |
|--------|------|-------------|
| POST | `/api/auth/login` | Iniciar sesion |
| GET | `/api/categorias` | Listar todas las categorias |
| POST | `/api/categorias` | Crear categoria |
| PUT | `/api/categorias/{id}` | Actualizar categoria |
| DELETE | `/api/categorias/{id}` | Eliminar categoria |
| GET | `/api/productos` | Listar todos los productos |
| POST | `/api/productos` | Crear producto |
| PUT | `/api/productos/{id}` | Actualizar producto |
| DELETE | `/api/productos/{id}` | Eliminar producto |
| GET | `/api/movimientos` | Listar todos los movimientos |
| POST | `/api/movimientos` | Registrar movimiento |
| GET | `/api/reporte/consumo` | Obtener reporte de consumo |
| GET | `/api/reporte/estadisticas-mes` | Totales de entradas y salidas del mes y los 5 productos mas solicitados |


## Pruebas automatizadas (Selenium)

El proyecto `Reparteme.Pruebas` contiene **20 pruebas automatizadas de interfaz** con Selenium WebDriver y NUnit. Cubren el login, el CRUD de productos y las estadisticas del mes, con los tres tipos de prueba en cada flujo: **camino feliz, prueba negativa y prueba de limites**.

Al ejecutarlas se genera automaticamente un **reporte HTML** (ExtentReports) y una **captura de pantalla por cada prueba**.

### Historias cubiertas

| Historia | Camino feliz | Prueba negativa | Prueba de limites |
|----------|--------------|-----------------|-------------------|
| Iniciar sesion | Credenciales correctas | Contrasena incorrecta | Campos vacios |
| Crear producto | Datos validos | Nombre duplicado | Cantidad maxima (999,999) |
| Buscar producto | Nombre existente | Nombre inexistente | Busqueda vacia (muestra todos) |
| Editar producto | Cambiar cantidad | Nombre vacio (no guarda) | Cantidad minima (0) |
| Eliminar producto | Confirmar elimina | Cancelar no elimina | El conteo disminuye en uno |
| Estadisticas del mes | Muestra totales y productos | Sin sesion redirige al login | Maximo 5 productos, ordenados de mayor a menor |
| Detalle desde la grafica | Clic en una barra abre el reporte con el producto resaltado | - | Cada porcion del pastel apunta al reporte |

### Como ejecutar las pruebas

Requisito: tener Google Chrome instalado.

1. En una terminal, levantar la aplicacion (debe quedar corriendo):
   ```bash
   cd backend/Reparteme.Api
   dotnet run
   ```

2. En otra terminal, correr las pruebas:
   ```bash
   cd backend/Reparteme.Pruebas
   dotnet test
   ```

El reporte queda en:
```
backend/Reparteme.Pruebas/Reporte/reporte.html
```
y las capturas en `backend/Reparteme.Pruebas/Reporte/capturas/`.

Se abre haciendo doble clic sobre el archivo reporte html o arrastrandolo al navegador (es un
archivo local, no una URL del servidor). Las capturas de cada escenario quedan en
`backend/Reparteme.Pruebas/Reporte/capturas/`.


## Control de versiones

<<<<<<< Updated upstream
El codigo base se mantiene en la rama `main`. El proyecto de pruebas automatizadas se desarrollo en la rama `feature/pruebas-selenium` y se integro a `main` mediante un Pull Request, usando merge commit para conservar el historial.
=======
El repositorio usa tres ramas permanentes que representan los ambientes del proyecto:

| Rama | Proposito |
|------|-----------|
| `develop` | Integracion del desarrollo |
| `qa` | Pruebas y control de calidad |
| `main` | Version estable y entregable |

El trabajo se desarrolla en ramas `feature/` y se promueve de ambiente en ambiente mediante Pull Requests, en este orden:

1. `feature/*` → `develop`
2. `develop` → `qa`
3. `qa` → `main`

Todos los merges se hacen con **merge commit** para conservar el historial completo, y las ramas no se eliminan despues del merge.
>>>>>>> Stashed changes


## Autor

<<<<<<< Updated upstream
**Stephen Reynoso** 
=======
**Stephen Reynoso**
>>>>>>> Stashed changes
- GitHub: [@StephReynosoDev](https://github.com/StephReynosoDev)