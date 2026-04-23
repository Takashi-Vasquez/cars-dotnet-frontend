# Cars Frontend - ASP.NET Core MVC + Bulma

## 📌 Descripción

Frontend desarrollado en **ASP.NET Core MVC** que consume una API REST para la gestión de autos (CRUD).  
El proyecto está desacoplado del backend y utiliza **HttpClient** para la comunicación con la API.

---

## ⚙️ Tecnologías utilizadas

- ASP.NET Core MVC
- Razor Views
- Bulma CSS
- HttpClient
- JavaScript (modular)
- jQuery (validaciones client-side)
- DataAnnotations (validaciones server-side)

---

## 🧱 Arquitectura del proyecto

El frontend está separado del backend API y organizado en capas:

- Controllers (MVC)
- Services (consumo API)
- ViewModels
- Views (Razor)
- wwwroot (JS / CSS)

---

## 🌐 Configuración de la API (por ambiente)

La URL base de la API se configura en los archivos de configuración:

### 📁 appsettings.Development.json

```json
{
  "ApiSettings": {
    "BaseUrl": "https://localhost:5001/api"
  }
}
```

## ▶️ Instrucciones para ejecutar el proyecto

### 1. Requisitos previos

Asegúrate de tener instalado:

- .NET SDK 8 o superior  
- Visual Studio 2022 o Visual Studio Code  
- Backend API en ejecución  

---

### 2. Levantar el Backend API (OBLIGATORIO)

Antes de iniciar el frontend, debes levantar la API:

```bash id="run2"
dotnet run