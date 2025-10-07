[README.md](https://github.com/user-attachments/files/22751715/README.md)
# MvcCrudLogin – CRUD + Login con ASP.NET Core MVC (.NET 8)

---

## Insignias
- .NET 8  
- ASP.NET Core MVC  
- Entity Framework Core (SQL Server)  
- Bootstrap 5  
- Licencia MIT  
- Estado: En desarrollo  

---

## Índice
- [Descripción del Proyecto](#descripción-del-proyecto)
- [Estado del proyecto](#estado-del-proyecto)
- [Demostración de funciones y aplicaciones](#demostración-de-funciones-y-aplicaciones)
- [Acceso al Proyecto](#acceso-al-proyecto)
  - [Requisitos](#requisitos)
  - [Configuración rápida](#configuración-rápida)
  - [Migraciones de base de datos](#migraciones-de-base-de-datos)
  - [Ejecución](#ejecución)
  - [Credenciales de prueba](#credenciales-de-prueba)
- [Tecnologías utilizadas](#tecnologías-utilizadas)
- [Personas Contribuyentes](#personas-contribuyentes)
- [Personas Desarrolladoras del Proyecto](#personas-desarrolladoras-del-proyecto)
- [Licencia](#licencia)

---

## Descripción del Proyecto
**MvcCrudLogin** es una plantilla base que implementa:
- Patrón MVC con ASP.NET Core (.NET 8)
- Autenticación/Autorización con ASP.NET Core Identity
- Operaciones CRUD sobre la entidad `Producto`
- Rutas protegidas: el CRUD requiere autenticación

Objetivo: servir como base para aplicaciones que necesiten login y mantenimiento de datos.

---

## Estado del proyecto
- Login/Logout con Identity: listo  
- CRUD de `Producto`: listo  
- Redirección a Login en rutas protegidas: listo  
- Roles (Admin) y autorización por rol: opcional  
- Pruebas automatizadas: pendiente  
- Despliegue (IIS/Azure/Container): pendiente  

---

## Demostración de funciones y aplicaciones
- Inicio: acceso directo a Login/Registro y al CRUD
- Login/Registro: flujo estándar de Identity
- Productos: listado, creación, edición, detalle y eliminación
- Protección: acceder a `/Productos` redirige a Login si no hay sesión

---

## Acceso al Proyecto

### Requisitos
- .NET SDK 8.x  
- SQL Server (LocalDB o instancia local)  
- Visual Studio 2022 o VS Code (opcional)

### Configuración rápida
1. Clonar el repositorio.
2. Editar `appsettings.json` con una cadena de conexión válida. Ejemplo (LocalDB):
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=MvcCrudLoginDb;Trusted_Connection=True;MultipleActiveResultSets=true"
     },
     "Logging": { "LogLevel": { "Default": "Information", "Microsoft.AspNetCore": "Warning" } },
     "AllowedHosts": "*"
   }
   ```
   Ejemplo SQL Server local:
   ```
   Server=localhost;Database=MvcCrudLoginDb;Trusted_Connection=True;TrustServerCertificate=True
   ```

### Migraciones de base de datos
Con Package Manager Console (Visual Studio):
```
Add-Migration Initial
Update-Database
```
Con CLI:
```bash
dotnet ef migrations add Initial
dotnet ef database update
```

### Ejecución
Visual Studio: ejecutar con perfil http/https.  
CLI:
```bash
dotnet run
```
Aplicación por defecto:
- https://localhost:{puerto}
- http://localhost:{puerto}

### Credenciales de prueba
- Email: `admin@local.test`  
- Contraseña: `Admin123$`

> Cambiar en producción o desactivar el seeding.

---

## Tecnologías utilizadas
- .NET 8  
- ASP.NET Core MVC  
- ASP.NET Core Identity  
- Entity Framework Core (SQL Server)  
- Razor Views / Tag Helpers  
- Bootstrap 5  

---

## Personas Contribuyentes
- Abre issues y PRs con descripciones claras y reproducibles.

---

## Personas Desarrolladoras del Proyecto
- **Mateo Pillajo**

---

## Licencia
Este proyecto se distribuye bajo la **Licencia MIT**.

```
MIT License

Copyright (c) 2025 Mateo Pillajo

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included
in all copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL
THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR
OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE,
ARISING FROM, OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR
OTHER DEALINGS IN THE SOFTWARE.
```
