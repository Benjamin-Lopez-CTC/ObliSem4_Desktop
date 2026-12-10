# Memorias — Web de Escritorio (`ObliSem4Desktop`)

Cliente web de escritorio de **Memorias** construido con **Blazor Web App (Interactive Server)** en **.NET 10** y **Tailwind CSS v4**, siguiendo el sistema de diseño *Swiss Precision* (modo claro y oscuro sincronizado con la API).

---

## 1. Requisitos previos

- [.NET 10 SDK](https://dotnet.microsoft.com/)
- [Node.js](https://nodejs.org/) (LTS v20+ con `npm`, requerido para instalar y compilar **Tailwind CSS v4**)
- **`ObliSem4Api`** en ejecución con el perfil **HTTPS** (`https://localhost:7287`)

---

## 2. Configuración e instalación (paso a paso)

### Paso 1: Confiar en el certificado HTTPS de desarrollo de .NET (una sola vez por PC)
Como Blazor Interactive Server realiza las llamadas HTTP desde el servidor .NET hacia `https://localhost:7287/`, es obligatorio confiar en el certificado local de desarrollo para evitar errores de validación SSL:

```powershell
dotnet dev-certs https --trust
```

### Paso 2: Asegurarse de tener la API corriendo en modo HTTPS
En otra terminal, dentro de `ObliSem4Api/ObliSem4Api/`:

```powershell
dotnet run --launch-profile https
```
*(Verificá que escuche en `https://localhost:7287`).*

### Paso 3: Clonar e ingresar a la carpeta del proyecto Blazor
> **Importante:** Dentro del repositorio existe la subcarpeta `ObliSem4Desktop/` que contiene tanto `ObliSem4Desktop.csproj` como `package.json` (Tailwind CSS v4). Ejecutá los comandos dentro de esa subcarpeta:

```powershell
git clone <URL_DEL_REPOSITORIO_DESKTOP>
cd ObliSem4Desktop/ObliSem4Desktop
```

### Paso 4: Instalar paquetes de Tailwind CSS v4 y compilar estilos
Instalación de dependencias de Node (`tailwindcss` y `@tailwindcss/cli`) y generación de `wwwroot/app.css` a partir de `Styles/app.css`:

```powershell
npm install
npm run css:build
```

> **Nota para Windows PowerShell:** Si PowerShell bloquea `npm` con el error *"running scripts is disabled on this system"*, ejecutá `cmd /c "npm install && npm run css:build"` o habilitá scripts para tu usuario con:
> ```powershell
> Set-ExecutionPolicy -Scope CurrentUser -ExecutionPolicy RemoteSigned
> ```

*(Opcional durante desarrollo)* Si vas a editar clases de Tailwind en archivos `.razor`, podés dejar corriendo en una terminal aparte:
```powershell
npm run css:watch
```

### Paso 5: Restaurar paquetes .NET y ejecutar la aplicación web
Desde `ObliSem4Desktop/ObliSem4Desktop/`:

```powershell
dotnet restore
dotnet run --launch-profile https
```

La aplicación web se abrirá en:
- **HTTPS:** `https://localhost:7019`
- **HTTP:** `http://localhost:5021`

---

## 3. Configuración de la URL de la API

La URL base del backend está centralizada en un único lugar dentro de `ObliSem4Desktop/ObliSem4Desktop/Program.cs` (línea 11):

```csharp
var apiUrl = new Uri("https://localhost:7287/");
```

---

## 4. Notas importantes de uso

- **Exclusivo para escritorio:** Por requerimiento de diseño, en pantallas angostas o móviles la interfaz principal se oculta automáticamente y muestra un aviso en español indicando utilizar un navegador de escritorio o la aplicación móvil.
- **Cuentas de prueba precargadas** (disponibles tras correr `dotnet ef database update` en la API):

| Email | Contraseña | Rol | Tema inicial |
|---|---|---|---|
| `usuario1@email.com` | `Usuario123` | `User` | Claro (`light`) |
| `usuario2@email.com` | `Usuario123` | `User` | Oscuro (`dark`) |
| `admin1@email.com` | `Admin1234` | `Admin` | Claro (`light`) |
