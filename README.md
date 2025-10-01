# 📋 TaskManager

Aplicación de ejemplo con **ASP.NET Core Web API + Blazor Server** para la gestión de tareas.  
Permite **crear, listar, completar y eliminar tareas**.  

---

## 🚀 Tecnologías
- .NET 8
- ASP.NET Core Web API
- Entity Framework Core (InMemory)
- Blazor Server
- Swagger para documentación de la API

---

## ⚙️ Estructura del proyecto

```
TaskManager/
│
├── TaskManager.Api/      # Backend (API REST con EF InMemory)
│   ├── Controllers/      # Controladores (ej. TasksController)
│   ├── Data/             # DbContext
│   ├── Models/           # Entidades
│   └── Services/         # Lógica de negocio
│
└── TaskManager.Web/      # Frontend (Blazor Server)
    ├── Pages/            # Páginas Razor (ej. Tasks.razor)
    ├── Shared/           # Layouts, NavMenu
    └── Program.cs        # Configuración
```

---

## 🔧 Instalación y ejecución

1. **Clonar el repositorio**
   ```bash
   git clone https://github.com/usuario/taskmanager.git
   cd TaskManager
   ```

2. **Restaurar dependencias**
   ```bash
   dotnet restore
   ```

3. **Levantar la API**
   ```bash
   cd TaskManager.Api
   dotnet run
   ```
   - Estará disponible en:  
     👉 http://localhost:5237  
   - Documentación Swagger:  
     👉 http://localhost:5237/swagger

4. **Levantar el frontend**
   ```bash
   cd ../TaskManager.Web
   dotnet run
   ```
   - Accede en el navegador:  
     👉 https://localhost:5001

---

## 📌 Endpoints principales (API)

- `GET    /tasks` → listar tareas  
- `POST   /tasks` → crear nueva tarea  
  ```json
  { "title": "Comprar café" }
  ```
- `PUT    /tasks/{id}/complete` → marcar tarea como completada  
- `DELETE /tasks/{id}` → eliminar tarea

---

## 🖥️ Funcionalidad del Frontend (Blazor)

- Vista `/tasks` con:
  - Formulario para crear nuevas tareas  
  - Listado de tareas actuales  
  - Botón para marcar completadas  
  - Botón para eliminar  

El frontend se conecta a la API vía `HttpClient`.

---

## ✅ Notas

- La base de datos es **InMemory**, así que las tareas se pierden al reiniciar la aplicación.  
- Proyecto configurado con **CORS** para permitir comunicación local (`http://localhost:5237` ↔ `https://localhost:5001`).  
