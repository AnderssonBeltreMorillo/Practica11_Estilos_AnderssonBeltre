<div align="center">

# 🎨 Práctica 11 — Estilos y Temas con ResourceDictionary (.NET MAUI)

**Diseño consistente multiplataforma con `ResourceDictionary` global y local, herencia de estilos (`BasedOn`), temas Claro/Oscuro (`AppThemeBinding`) y estilos implícitos**

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-Multiplatform-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/dotnet/maui/)
[![XAML](https://img.shields.io/badge/XAML-ResourceDictionary-0C54C2?style=for-the-badge&logo=xaml&logoColor=white)](https://learn.microsoft.com/dotnet/maui/fundamentals/resource-dictionaries)
[![C#](https://img.shields.io/badge/C%23-13-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Android](https://img.shields.io/badge/Android-API%2033-3DDC84?style=for-the-badge&logo=android&logoColor=black)](https://developer.android.com/)
[![ITLA](https://img.shields.io/badge/ITLA-Desarrollo%20de%20Software-0A2E6E?style=for-the-badge)](https://itla.edu.do/)

[Arquitectura](#-jerarquía-de-recursos-y-temas) • [Flujo de Temas](#-detección-de-tema-y-navegación) • [Componentes](#-componentes-implementados) • [Estructura](#-estructura-del-proyecto) • [Ejecución](#-instalación-y-ejecución)

</div>

---

## 📋 Descripción

Aplicación móvil desarrollada en **.NET MAUI (.NET 9.0)** para la asignatura **Introducción al Desarrollo de Aplicaciones Móviles (ITLA)**.

Demuestra la gestión profesional de estilos y temas mediante `ResourceDictionary` global (`App.xaml`) y local (`MainPage.xaml`), soporte automático para **modo Claro y Oscuro** con `AppThemeBinding`, herencia de estilos con `BasedOn`, detección del tema del sistema y un **bonus** con estilos implícitos aplicados automáticamente en `DemoPage`.

---

## 🧭 Jerarquía de Recursos y Temas

```mermaid
flowchart TD
    APP[App.xaml<br/>ResourceDictionary Global] --> COL[Paletas Light / Dark<br/>+ Valores Numéricos]
    APP --> EXP[Estilos Explícitos<br/>BasedOn: BaseLabelStyle, Cards, Botones, Entry]
    APP --> IMP[Estilo Implícito - Bonus<br/>TargetType='Frame' sin x:Key]

    COL -->|AppThemeBinding| MP[MainPage.xaml<br/>Temas + Paleta + Tipografía + Formulario]
    EXP -->|StaticResource| MP
    LOC[ContentPage.Resources<br/>HighlightLabelStyle Local] --> MP

    COL -->|AppThemeBinding| DP[DemoPage.xaml<br/>3 Frames con estilo automático]
    IMP -->|Aplicación automática| DP
```

---

## ⚡ Detección de Tema y Navegación

```mermaid
sequenceDiagram
    actor Usuario
    participant SHELL as AppShell (TabBar)
    participant MP as MainPage.xaml(.cs)
    participant SYS as Sistema Operativo
    participant DP as DemoPage.xaml

    Usuario->>SHELL: Abre la app (Pestaña "Temas")
    SHELL->>MP: Carga MainPage con tema activo
    Usuario->>SYS: Cambia entre Modo Claro / Modo Oscuro
    SYS-->>MP: AppThemeBinding actualiza colores automáticamente
    Usuario->>MP: Presiona "Detectar Tema del Sistema"
    MP->>MP: UpdateThemeLabel() lee Application.Current.RequestedTheme
    Usuario->>SHELL: Cambia a pestaña "Bonus Implícito"
    SHELL->>DP: Renderiza 3 Frames con CornerRadius=15 y HasShadow=True
```

---

## 🧩 Componentes Implementados

| Archivo | Elementos clave | Responsabilidad |
| :--- | :--- | :--- |
| **`App.xaml`** | Colores `Light`/`Dark`, valores numéricos, estilos globales (`BaseLabelStyle`, `TitleStyle`, `SubtitleStyle`, `CaptionStyle`, `PrimaryButtonStyle`, `SecondaryButtonStyle`, `StandardEntryStyle`, `CardStyle`) y estilo implícito de `Frame` | Centraliza la paleta adaptativa, la jerarquía de estilos con `BasedOn` y el estilo implícito sin `x:Key`. |
| **`AppShell.xaml`** | `TabBar` con rutas `MainPage` y `DemoPage` | Permite alternar entre la vista principal de temas y la demostración del bonus de estilos implícitos. |
| **`MainPage.xaml`** | `ContentPage.Resources` (`HighlightLabelStyle`) + 5 tarjetas (`Frame`) | Muestra el estilo local, detector de tema, paleta de colores, escalas tipográficas, botones y formulario. |
| **`MainPage.xaml.cs`** | `OnDetectThemeClicked()`, `UpdateThemeLabel()` | Consulta `Application.Current.RequestedTheme` y actualiza el estado en pantalla. |
| **`DemoPage.xaml`** | 3 `Frame` sin atributo `Style` | Demuestra la aplicación automática del estilo implícito definido en `App.xaml`. |

---

## 📁 Estructura del Proyecto

```text
Practica11_Estilos_AnderssonBeltre/
├── Platforms/                  # Configuración nativa (Android, iOS, MacCatalyst, Windows)
├── Properties/                 # Configuración de perfiles de ejecución
├── Resources/                  # Fuentes, íconos y recursos base
├── App.xaml(.cs)               # ResourceDictionary global, estilos y estilo implícito
├── AppShell.xaml(.cs)          # Navegación TabBar (Temas / Bonus Implícito)
├── MainPage.xaml(.cs)          # Vista de estilos, estilo local y detección de tema
├── DemoPage.xaml(.cs)          # Vista Bonus de estilos implícitos
├── GlobalXmlns.cs              # Espacios de nombres XAML globales
└── MauiProgram.cs              # Configuración de la aplicación MAUI
```

---

## 🚀 Instalación y Ejecución

### Requisitos
* **Visual Studio 2022** con la carga de trabajo **.NET Multi-platform App UI (.NET MAUI)**.
* **.NET 9.0 SDK**.
* Emulador Android (probado en **Pixel 5 — Android 13.0 / API 33**) o dispositivo físico.

### Pasos
1. Clonar el repositorio:
   ```bash
   git clone [https://github.com/AnderssonBeltreMorillo/Practica11_Estilos_AnderssonBeltre.git](https://github.com/AnderssonBeltreMorillo/Practica11_Estilos_AnderssonBeltre.git)
   cd Practica11_Estilos_AnderssonBeltre
   ```
2. Abrir `Practica11_Estilos_AnderssonBeltre.sln` en **Visual Studio 2022**.
3. Compilar (`Ctrl + Shift + B`).
4. Seleccionar el emulador **Pixel 5 - API 33** y ejecutar con **`F5`**.

---

## 👨‍💻 Autor

**Andersson Hipólito Beltre Morillo** — Matrícula `2021-0853`  
*Instituto Tecnológico de Las Américas (ITLA) • Profesor: Michael Grullon*

[![GitHub](https://img.shields.io/badge/GitHub-AnderssonBeltreMorillo-181717?style=flat-square&logo=github)](https://github.com/AnderssonBeltreMorillo)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Andersson%20Beltre-0A66C2?style=flat-square&logo=linkedin)](https://www.linkedin.com/in/andersson-hipolito-beltre-morillo-b55212285)
````[cite: 3, 17, 19, 20, 21, 22, 24, 25, 26]

Cuando estés listo para el **Parcial 3**, súbeme el PDF o los requisitos.