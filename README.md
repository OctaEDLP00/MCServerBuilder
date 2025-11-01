# MCServerBuilder — Minecraft Server Creator

Aplicación de escritorio multiplataforma que permite crear servidores de Minecraft con solo unos clics. Diseñada para simplificar el proceso de descarga, configuración y generación del entorno del servidor, sin necesidad de conocimientos técnicos.

---

## 🚀 Características principales

- Selector de versión de **Minecraft** (incluye releases y snapshots opcionales).*
  - URL del manifest oficial: `https://launchermeta.mojang.com/mc/game/version_manifest.json`
  - Checkbox para **incluir snapshots** en la lista.
- Input para el **nombre del servidor** (usado como nombre de carpeta).
- Selector de **ruta de destino** donde se creará el servidor.
- Checkbox para **aceptar el EULA** (requisito indispensable).
- Descarga automática del **server.jar** correspondiente a la versión elegida.
- Generación automática de archivos:
  - `eula.txt`
  - `server.properties`
  - `start.bat` / `start.sh`
- Logs en tiempo real dentro de la interfaz.
- Multiplataforma: Windows, macOS y Linux.
- Preparado para futuras integraciones con **Fabric**, **Forge** u otros modloaders.

---

## UI

![Captura de pantalla de la UI](assets/ui-screenshot.png)

## Inputs

- Dropdown de versiones (con opción de snapshots).
- Input de texto para nombre del servidor (que tambien sera de la carpeta).
- Input de texto para nombre del servidor (que tambien sera de la carpeta).
- Selector para la ruta de destino de la carpeta.
- Checkbox para aceptar el EULA.
- Boton para crear la carpeta del servidor.

---

## Progreso actual

- [x] Interfaz gráfica básica con Avalonia.
- [ ] Descarga y listado de versiones funcional.
- [ ] Generación de archivos y estructura de carpetas.
- [ ] Logs en UI.
- [ ] Detección de Java instalado.
- [ ] Empaquetado para Windows, macOS y Linux.

## Tareas futuras (próximamente)

- [ ] Integración con modloaders (próximamente).
- [ ] Auto-updater (próximamente).
- [ ] Configuración avanzada (próximamente).
- [ ] Tests unitarios y de integración (próximamente).
- [ ] Documentación completa (próximamente).
- [ ] Internacionalización (próximamente).
- [ ] Soporte para plugins/mods (próximamente).
- [ ] Optimización de rendimiento (próximamente).
- [ ] Feedback de usuarios y mejoras (próximamente).

---

## 🧰 Stack recomendado

**Lenguaje:** C# (.NET 8+)
**Framework UI:** Avalonia (MVVM Pattern)
**Build System:** `dotnet build / publish`
**Empaquetado:**
- Windows → `.msix` o `.exe` (NSIS)
- macOS → `.dmg`
- Linux → `.AppImage` o `.deb`

---

## 🧱 Arquitectura del proyecto

```
Assets/
  avalonia-logo.ico
Models/
  .empty
ViewModels/
  MainWindowViewModel.cs
  ViewModelBase.cs
Views/
  MainWindow.axaml
  MainWindow.axaml.cs
App.axaml
App.xaml.cs
app.manisfest
MCServerBuilder.csproj
MCServerBuilder.sln
Program.cs
README.md
ViewLocator.cs
```

---

## ⚙️ Flujo principal de funcionamiento

1. Obtener el **manifest oficial** de versiones de Minecraft.
2. Mostrar lista en el dropdown (filtrar snapshots si está activado).
3. Usuario ingresa nombre del servidor, ruta y acepta el EULA.
4. Descargar el `server.jar` de la versión elegida.
5. Crear carpeta `<ruta>/<nombre-servidor>` con archivos base.
6. Generar `eula.txt` (`eula=true`) y `server.properties`.
7. Crear script `start.bat` / `start.sh` con comando de arranque.
8. Mostrar logs de progreso y permitir abrir la carpeta creada.

---

## 🔐 Consideraciones

- El usuario debe aceptar explícitamente el EULA antes de crear el servidor.
- No se ejecutará automáticamente el servidor salvo confirmación.
- En caso de error en la descarga o creación de archivos, se mostrará el log correspondiente.
- Detecta si Java está instalado; si no, puede descargar una **JRE mínima** opcionalmente.

---

## 🧠 Servicios principales

| Servicio               | Función                                                                               |
| ---------------------- | ------------------------------------------------------------------------------------- |
| `VersionService`       | Descarga y cachea la lista oficial de versiones de Minecraft.                         |
| `DownloadService`      | Maneja la descarga de `server.jar` con control de progreso y reintentos.              |
| `ServerBuilderService` | Crea la estructura de carpetas y archivos (`eula.txt`, `server.properties`, scripts). |
| `JavaService`          | Detecta o descarga una JRE mínima para ejecutar el servidor.                          |
| `LoggerService`        | Gestiona los logs en UI y archivos locales.                                           |
| `SettingsService`      | Guarda configuración de usuario (rutas, historial, opciones).                         |

---

## 🧩 Roadmap

- [x] UI básica con inputs y selectores.
- [x] Servicio de descarga funcional.
- [x] Generación de archivos básicos.
- [ ] Integración de Fabric/Forge installer.
- [ ] Configuración avanzada (RAM, puerto, IP, whitelist).
- [ ] Auto-updater y empaquetado multiplataforma.

---

## 🧑‍💻 Requisitos de desarrollo

- .NET SDK 8 o superior
- Visual Studio 2022 / VS Code
- Git
- Conexión a internet para obtener manifests oficiales
- (Opcional) Java JDK 17+ para pruebas locales

---

## 🛠️ Comandos útiles

```bash
# Compilar el proyecto
dotnet build

# Ejecutar la aplicación
dotnet run --project src/MCServerBuilder.App

# Publicar para Windows
dotnet publish -c Release -r win-x64 --self-contained true

# Publicar para Linux
dotnet publish -c Release -r linux-x64 --self-contained true

# Publicar para macOS
dotnet publish -c Release -r osx-x64 --self-contained true
```

---

## 📜 Licencia

Este proyecto es de código abierto bajo la licencia **MIT**.
No está afiliado ni respaldado por Mojang o Microsoft.

---

© 2025 MCServerBuilder. All rights reserved.
