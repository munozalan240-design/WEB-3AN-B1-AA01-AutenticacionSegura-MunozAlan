# Módulo integral de autenticación y seguridad — AA01

**Instituto Superior Tecnológico Cordillera** · Carrera de Desarrollo de Software
**Asignatura:** Programación Web I · **Actividad:** AA01 – Actividad Autónoma (Primer bimestre)
**Estudiante:** Alan Muñoz
**Caso de estudio:** Mantenimiento Automotriz (taller mecánico / concesionario)

Módulo de identidad para el sistema web de un taller automotriz: registro, inicio y cierre de sesión, recuperación de cuenta mediante **correo electrónico real**, gestión de perfil y autorización por roles (**Cliente** y **Administrador**).

---

## 1. Tecnologías

| Componente | Tecnología |
|---|---|
| Framework | ASP.NET Core MVC (.NET 10) |
| Base de datos | SQL Server |
| ORM | Entity Framework Core 10 (Code First + migraciones) |
| Identidad y seguridad | ASP.NET Core Identity (PasswordHasher PBKDF2, tokens, lockout, cookies) |
| Correo | SMTP de Gmail (`System.Net.Mail.SmtpClient`) con contraseña de aplicación |
| Interfaz | Razor Views + Bootstrap |

---

## 2. Arquitectura de tres capas

La separación es lógica, por carpetas. Los controladores **no** contienen reglas de negocio ni consultas a la base de datos: solo reciben la petición, validan el `ModelState` y llaman a un servicio.

```
(raíz del repositorio)
├── README.md
├── AutenticacionSegura.slnx
└── AutenticacionSegura/            → proyecto ASP.NET Core MVC
├── Controllers/          → PRESENTACIÓN: controladores delgados
│   ├── CuentaController.cs          (registro, login, logout, recuperación)
│   ├── PerfilController.cs          (ver perfil, cambiar contraseña)
│   ├── AdministracionController.cs  (panel admin, solo rol Administrador)
│   └── AreaPersonalController.cs    (área protegida)
├── Views/                → PRESENTACIÓN: vistas Razor
├── Models/               → PRESENTACIÓN: modelos de vista con validaciones
├── Servicios/            → NEGOCIO: reglas y casos de uso
│   ├── IServicioCuenta / ServicioCuenta
│   ├── IServicioPerfil / ServicioPerfil
│   ├── IServicioAdministracion / ServicioAdministracion
│   ├── IServicioCorreo / ServicioCorreoSmtp   (equivale al IEmailService)
│   ├── ConfiguracionCorreo
│   └── ErroresIdentityEspanol
├── Datos/                → DATOS: persistencia
│   ├── ContextoBD.cs                (IdentityDbContext, tablas en español)
│   ├── Usuario.cs                   (IdentityUser + NombreCompleto, Activo, FechaRegistro)
│   └── InicializadorBD.cs           (seeding de roles y administrador inicial)
├── Migrations/           → migraciones de EF Core
├── BaseDeDatos/
│   └── script_AA01.sql              (script SQL idempotente generado desde las migraciones)
└── Program.cs            → configuración de Identity, cookies, servicios y seguridad
```

---

## 3. Requisitos previos

- Visual Studio 2026 (o compatible con .NET 10) con la carga de trabajo **ASP.NET y desarrollo web**
- SDK de **.NET 10**
- **SQL Server** (Developer, Express o LocalDB) y SQL Server Management Studio
- Una cuenta de **Gmail** con verificación en 2 pasos activada, para crear una *contraseña de aplicación*

---

## 4. Configuración e instalación

### 4.1 Clonar el repositorio
```bash
git clone https://github.com/munozalan240-design/WEB-3AN-B1-AA01-AutenticacionSegura-MunozAlan.git
```
Abrir el archivo `AutenticacionSegura.slnx` en Visual Studio.

### 4.2 Cadena de conexión
En `appsettings.json` ajustar el nombre del servidor SQL según el equipo:
```json
"ConnectionStrings": {
  "ConexionBD": "Server=NOMBRE_DEL_SERVIDOR;Database=AA01_AutenticacionSegura;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```
Ejemplos de servidor: `localhost`, `.\SQLEXPRESS`, `(localdb)\mssqllocaldb` o el nombre del equipo.
La cadena usa autenticación de Windows, por lo que **no contiene contraseñas**.

### 4.3 Secretos (User Secrets) — NO se suben al repositorio
Los datos sensibles (credenciales SMTP y administrador inicial) **no están** en el código ni en `appsettings.json`. Se configuran en **User Secrets**:

En Visual Studio: clic derecho en el proyecto → **Administrar secretos de usuario** y colocar:
```json
{
  "AdminInicial": {
    "Correo": "admin@tallerautomotriz.com",
    "Contrasena": "<CONTRASEÑA_SEGURA_DEL_ADMIN>"
  },
  "Correo": {
    "Usuario": "<TU_CORREO>@gmail.com",
    "Contrasena": "<CONTRASEÑA_DE_APLICACION_DE_16_CARACTERES>"
  }
}
```
O por consola, en la carpeta del proyecto:
```bash
dotnet user-secrets set "AdminInicial:Correo" "admin@tallerautomotriz.com"
dotnet user-secrets set "AdminInicial:Contrasena" "<CONTRASEÑA_SEGURA_DEL_ADMIN>"
dotnet user-secrets set "Correo:Usuario" "<TU_CORREO>@gmail.com"
dotnet user-secrets set "Correo:Contrasena" "<CONTRASEÑA_DE_APLICACION>"
```

**Cómo obtener la contraseña de aplicación de Gmail:**
1. Activar la *Verificación en 2 pasos* en la cuenta de Google.
2. Ir a <https://myaccount.google.com/apppasswords>, crear una con el nombre `AA01` y copiar los 16 caracteres sin espacios.

La parte **no secreta** de la configuración de correo sí está en `appsettings.json`:
```json
"Correo": {
  "Servidor": "smtp.gmail.com",
  "Puerto": 587,
  "NombreRemitente": "Taller Automotriz"
}
```

### 4.4 Crear la base de datos
**Opción A: migraciones (recomendada).** En la *Consola del Administrador de paquetes*:
```powershell
Update-Database
```
**Opción B: script SQL.** Crear en SSMS la base `AA01_AutenticacionSegura` y ejecutar `AutenticacionSegura/BaseDeDatos/script_AA01.sql`.

### 4.5 Ejecutar
Presionar **F5** en Visual Studio. Al iniciar, la aplicación ejecuta el *seeding*:
- crea los roles **Cliente** y **Administrador** si no existen;
- crea el **administrador inicial** con los datos de User Secrets si todavía no existe.

---

## 5. Usuarios ficticios de prueba

| Rol | Correo | Contraseña | Cómo se crea |
|---|---|---|---|
| Administrador | `admin@tallerautomotriz.com` | La definida en User Secrets (`AdminInicial:Contrasena`) | Seeding automático al iniciar |
| Cliente | `cliente1@prueba.com` | `Cliente#2026` (ejemplo) | Desde **Registrarse** |
| Cliente | Un correo real de prueba del evaluador | La que elija | Desde **Registrarse** (para probar la recuperación por correo) |

> Son cuentas ficticias de prueba. El registro público **siempre** asigna el rol Cliente; nunca Administrador.

---

## 6. Funcionalidades

| Funcionalidad | Detalle |
|---|---|
| Registro | Nombre, correo y contraseña con confirmación. Correo único. Todo usuario nuevo recibe el rol **Cliente**. |
| Inicio de sesión | Correo y contraseña, mensaje genérico ante errores, opción **Recordarme**. |
| Cierre de sesión | POST con antiforgery; invalida la cookie. |
| Bloqueo | 5 intentos fallidos → cuenta bloqueada **5 minutos**. |
| Recuperación de cuenta | "¿Olvidaste tu contraseña?" envía un **correo real** con enlace y token que **vence en 30 minutos** y queda **invalidado al usarse**. |
| Perfil | Ver datos propios y cambiar la contraseña indicando la actual. |
| Administración | Listar usuarios, cambiar rol, habilitar o deshabilitar cuentas. Se impide quitar privilegios o deshabilitar al **último administrador activo** y que un admin se deshabilite a sí mismo. |
| Control de acceso | `[Authorize]` y `[Authorize(Roles = "Administrador")]` en el servidor. Sin permisos → página **Acceso denegado**. |

### Roles y permisos

| Acción | Cliente | Administrador |
|---|---|---|
| Registrarse, iniciar/cerrar sesión y recuperar cuenta | Sí | Sí |
| Consultar perfil y cambiar contraseña | Solo propia | Solo propia |
| Acceder al área personal | Sí | Sí |
| Listar usuarios y modificar roles | No | Sí |
| Habilitar o deshabilitar cuentas | No | Sí |
| Acceder a páginas administrativas | No | Sí |

---

## 7. Configuración de seguridad

| Aspecto | Implementación |
|---|---|
| Contraseñas | `PasswordHasher` de ASP.NET Core Identity (**PBKDF2 con sal e iteraciones**). No se guardan contraseñas legibles, ni cifrado reversible, ni SHA-256 directo. En la columna `PasswordHash` se ve un valor que empieza con `AQAAAA…`. |
| Política de contraseña | Mínimo 8 caracteres, con mayúscula, minúscula, número y símbolo. |
| Validación | Validación en servidor (`ModelState` + DataAnnotations) y en cliente (jQuery Validation). |
| Antiforgery | Filtro global `AutoValidateAntiforgeryTokenAttribute` en todos los POST. |
| Cookie | Nombre `AA01.Sesion`, `HttpOnly = true`, `SecurePolicy = Always` (solo HTTPS), `SameSite = Lax`. |
| Revalidación de sesión | `SecurityStampValidator` cada **1 minuto**: si el admin deshabilita una cuenta o cambia su rol, la sesión de ese usuario se invalida en 1 minuto como máximo. |
| Tokens de recuperación | Generados por Identity (`DataProtectorTokenProvider`), vigencia de 30 minutos, de un solo uso: al restablecer cambia el `SecurityStamp` y el token anterior deja de ser válido. |
| Enumeración de usuarios | La recuperación muestra siempre el mismo mensaje, exista o no el correo. El login muestra un error genérico. |
| Secretos | User Secrets en desarrollo y variables de entorno en producción. Nunca en GitHub ni en `appsettings.json`. |

---

## 8. Cookie de sesión vs. cookie persistente ("Recordarme")

| | Sin marcar "Recordarme" | Marcando "Recordarme" |
|---|---|---|
| Tipo de cookie | **Cookie de sesión**: sin fecha de expiración | **Cookie persistente**: con fecha de expiración |
| Duración | Mientras dure la sesión del navegador | **7 días** (`ExpireTimeSpan`), renovable con `SlidingExpiration` |
| Al cerrar el navegador | Normalmente se pierde la sesión | Se conserva hasta su vencimiento |

- **Actualizar la página / abrir otra pestaña** del mismo perfil: la sesión se mantiene, porque la cookie se comparte en todo el perfil del navegador.
- **Ventana de incógnito**: no comparte cookies con la navegación normal, por lo que pide iniciar sesión de nuevo.
- **Cerrar sesión** elimina la cookie, aunque sea persistente, y ya no se puede acceder sin autenticarse.
- **Nota:** algunos navegadores (Chrome, Edge) tienen la opción *"Continuar donde lo dejaste"* y pueden restaurar también las cookies de sesión al reabrir. Por eso el comportamiento al cerrar completamente el navegador puede variar.

---

## 9. Desarrollo local vs. despliegue público

| | Local (desarrollo) | Público (producción) |
|---|---|---|
| URL | `https://localhost:7241` | Dominio real, por ejemplo `https://taller.ejemplo.com` |
| Enlace del correo de recuperación | Apunta a `localhost`: **solo funciona en el equipo donde corre la aplicación** | Apunta al dominio público: funciona desde cualquier dispositivo |
| Secretos | User Secrets (`secrets.json` en el perfil del usuario de Windows) | Variables de entorno o un gestor de secretos (por ejemplo, Azure Key Vault) |
| Certificado HTTPS | Certificado de desarrollo de .NET | Certificado válido (por ejemplo, Let's Encrypt) |
| Base de datos | SQL Server local | SQL Server en un servidor o en la nube |

Para la evidencia, el correo de recuperación se abre **en el mismo equipo** donde se ejecuta la aplicación.

---

## 10. Casos de prueba

| N.º | Prueba | Resultado esperado |
|---|---|---|
| 1 | Registrar Cliente válido | Usuario creado en SQL Server con rol Cliente |
| 2 | Correo duplicado o contraseña inválida | Registro rechazado con validación |
| 3 | Login válido y logout | Entra al área autorizada; tras cerrar sesión no accede sin autenticarse |
| 4 | Contraseña incorrecta repetida | Error genérico y bloqueo temporal (5 intentos → 5 min) |
| 5 | Solicitar recuperación por correo real | Llega al buzón un mensaje con enlace funcional y token con vencimiento |
| 6 | Restablecer con token válido | Permite crear una nueva contraseña e iniciar sesión con ella |
| 7 | Token inválido, vencido o reutilizado | Restablecimiento rechazado |
| 8 | Cliente entra a `/Administracion` | Acceso denegado desde el servidor |
| 9 | Administrador cambia rol o estado | Los cambios se guardan y se aplican |
| 10 | Cliente intenta asignarse Administrador | Operación rechazada (Acceso denegado) |
| 11 | Cambio con contraseña actual errónea | No se modifica la contraseña |
| 12 | Actualizar página y abrir otra pestaña | Se conserva la autenticación |
| 13 | Abrir ventana de incógnito | No hereda la sesión; pide iniciar sesión |
| 14 | "Recordarme" y cerrar sesión | La cookie persistente respeta la caducidad; logout impide el acceso |

---

## 11. Consultas útiles (SSMS)

```sql
-- Usuarios con su rol
SELECT u.NombreCompleto, u.Email, r.Name AS Rol, u.Activo, u.FechaRegistro
FROM Usuarios u
LEFT JOIN UsuariosRoles ur ON ur.UserId = u.Id
LEFT JOIN Roles r ON r.Id = ur.RoleId;

-- Verificar que las contraseñas están con hash
SELECT Email, PasswordHash FROM Usuarios;

-- Intentos fallidos y bloqueo
SELECT Email, AccessFailedCount, LockoutEnd FROM Usuarios;
```

---

## 12. Fuentes consultadas

- Microsoft Learn — *Introducción a Identity en ASP.NET Core*: <https://learn.microsoft.com/aspnet/core/security/authentication/identity>
- Microsoft Learn — *Configurar ASP.NET Core Identity* (contraseñas, bloqueo, cookies): <https://learn.microsoft.com/aspnet/core/security/authentication/identity-configuration>
- Microsoft Learn — *Confirmación de cuenta y recuperación de contraseña*: <https://learn.microsoft.com/aspnet/core/security/authentication/accconfirm>
- Microsoft Learn — *Autorización basada en roles*: <https://learn.microsoft.com/aspnet/core/security/authorization/roles>
- Microsoft Learn — *Almacenamiento seguro de secretos de aplicación en desarrollo (User Secrets)*: <https://learn.microsoft.com/aspnet/core/security/app-secrets>
- Microsoft Learn — *Prevención de ataques XSRF/CSRF*: <https://learn.microsoft.com/aspnet/core/security/anti-request-forgery>
- Microsoft Learn — *Migraciones de EF Core*: <https://learn.microsoft.com/ef/core/managing-schemas/migrations/>
- Google — *Iniciar sesión con contraseñas de aplicación*: <https://support.google.com/accounts/answer/185833>
- OWASP — *Authentication Cheat Sheet* y *Forgot Password Cheat Sheet*: <https://cheatsheetseries.owasp.org/>
