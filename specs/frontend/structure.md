# Estructura actual del frontend TecniGo

## Proyecto

El proyecto MAUI se encuentra físicamente en `TecniGo.Fronted/`. Se conserva ese nombre para coincidir con la solución y el archivo de proyecto existentes.

## Árbol actual

El árbol refleja los archivos y carpetas presentes en el proyecto. Los archivos C# de cero bytes se marcan como `[vacío]`; las carpetas generadas `bin/` y `obj/` se omiten.

```text
TecniGo.Fronted/
├── .gitignore
├── App.xaml
├── App.xaml.cs
├── AppShell.xaml
├── AppShell.xaml.cs
├── MauiProgram.cs
├── TecniGo.Fronted.csproj
├── Properties/
│   └── launchSettings.json
├── Core/
│   ├── Base/
│   │   └── BaseViewModel.cs [vacío]
│   ├── Constants/
│   │   ├── ApiConstants.cs [vacío]
│   │   └── AppConstants.cs [vacío]
│   ├── Helpers/
│   │   ├── ImageHelper.cs [vacío]
│   │   └── ValidationHelper.cs [vacío]
│   └── Navigation/
│       └── RouteNames.cs [vacío]
├── Features/
│   ├── Auth/
│   │   ├── Models/
│   │   │   ├── LoginRequest.cs [vacío]
│   │   │   ├── LoginResponse.cs [vacío]
│   │   │   └── RegisterRequest.cs [vacío]
│   │   ├── ViewModels/
│   │   │   ├── LoginViewModel.cs [vacío]
│   │   │   ├── RegisterClientViewModel.cs [vacío]
│   │   │   └── RegisterTechnicianViewModel.cs [vacío]
│   │   └── Views/
│   │       ├── LoginPage.xaml
│   │       ├── RegisterClientPage.xaml
│   │       └── RegisterTechnicianPage.xaml
│   ├── Categories/
│   │   ├── Models/
│   │   │   └── CategoryDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── CategoriesViewModel.cs [vacío]
│   │   └── Views/
│   │       └── CategoriesPage.xaml
│   ├── Chat/
│   │   ├── Models/
│   │   │   └── MessageDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── ChatViewModel.cs [vacío]
│   │   └── Views/
│   │       └── ChatPage.xaml
│   ├── ClientDashboard/
│   │   ├── Models/
│   │   │   └── ClientDashboardResponse.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── ClientDashboardViewModel.cs
│   │   └── Views/
│   │       ├── ClientDashboardPage.xaml
│   │       └── ClientDashboardPage.xaml.cs
│   ├── Proposals/
│   │   ├── Models/
│   │   │   └── ProposalDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   ├── ProposalDetailViewModel.cs [vacío]
│   │   │   └── ProposalsViewModel.cs [vacío]
│   │   └── Views/
│   │       ├── ProposalDetailPage.xaml
│   │       └── ProposalsPage.xaml
│   ├── Requests/
│   │   ├── Models/
│   │   │   ├── CreateRequestDto.cs [vacío]
│   │   │   └── RequestDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   ├── CreateRequestViewModel.cs [vacío]
│   │   │   ├── MyRequestsViewModel.cs [vacío]
│   │   │   └── RequestDetailViewModel.cs [vacío]
│   │   └── Views/
│   │       ├── CreateRequestPage.xaml
│   │       ├── MyRequestsPage.xaml
│   │       └── RequestDetailPage.xaml
│   ├── Reviews/
│   │   ├── Models/
│   │   │   └── ReviewDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── CreateReviewViewModel.cs [vacío]
│   │   └── Views/
│   │       └── CreateReviewPage.xaml
│   ├── TechnicianDashboard/
│   │   ├── Models/
│   │   │   └── TechnicianDashboardResponse.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── TechnicianDashboardViewModel.cs [vacío]
│   │   └── Views/
│   │       └── TechnicianDashboardPage.xaml
│   ├── Technicians/
│   │   ├── Models/
│   │   │   └── TechnicianDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── TechnicianProfileViewModel.cs [vacío]
│   │   └── Views/
│   │       └── TechnicianProfilePage.xaml
│   ├── Tracking/
│   │   ├── Models/
│   │   │   └── LocationDto.cs [vacío]
│   │   ├── ViewModels/
│   │   │   └── TrackingViewModel.cs [vacío]
│   │   └── Views/
│   │       └── TrackingPage.xaml
│   └── Welcome/
│       ├── ViewModels/
│       │   └── WelcomeViewModel.cs
│       └── Views/
│           ├── WelcomePage.xaml
│           └── WelcomePage.xaml.cs
├── Platforms/
│   ├── Android/
│   │   ├── Resources/
│   │   │   └── values/
│   │   │       └── colors.xml
│   │   ├── AndroidManifest.xml
│   │   ├── MainActivity.cs
│   │   └── MainApplication.cs
│   ├── iOS/
│   │   ├── Resources/
│   │   │   └── PrivacyInfo.xcprivacy
│   │   ├── AppDelegate.cs
│   │   ├── Info.plist
│   │   ├── Program.cs
│   │   └── SceneDelegate.cs
│   ├── MacCatalyst/
│   │   ├── AppDelegate.cs
│   │   ├── Entitlements.plist
│   │   ├── Info.plist
│   │   ├── Program.cs
│   │   └── SceneDelegate.cs
│   └── Windows/
│       ├── App.xaml
│       ├── App.xaml.cs
│       ├── Package.appxmanifest
│       └── app.manifest
├── Resources/
│   ├── AppIcon/
│   │   └── appicon.svg
│   ├── Fonts/
│   │   ├── OpenSans-Regular.ttf
│   │   └── OpenSans-Semibold.ttf
│   ├── Images/ [vacía]
│   ├── Raw/
│   │   ├── Animations/ [vacía]
│   │   ├── AboutAssets.txt
│   │   ├── tecnigo-logo.json
│   │   └── welcome-support.json
│   ├── Splash/
│   │   └── splash.svg
│   └── Styles/
│       ├── Colors.xaml
│       └── Styles.xaml
├── Services/
│   ├── Api/
│   │   ├── ApiClient.cs [vacío]
│   │   └── ApiException.cs [vacío]
│   ├── Authentication/
│   │   ├── AuthService.cs [vacío]
│   │   └── TokenStorageService.cs [vacío]
│   ├── Connectivity/
│   │   └── ConnectivityService.cs [vacío]
│   ├── Location/
│   │   └── LocationService.cs [vacío]
│   ├── Media/
│   │   └── PhotoService.cs [vacío]
│   ├── Presentation/
│   │   ├── IUserDialogService.cs
│   │   └── MauiUserDialogService.cs
│   └── Realtime/
│       ├── ChatService.cs [vacío]
│       └── TrackingService.cs [vacío]
└── Shared/
    ├── Components/
    │   ├── CategoryCard.xaml
    │   ├── CustomButton.xaml
    │   ├── EmptyStateView.xaml
    │   ├── LoadingView.xaml
    │   └── TechnicianCard.xaml
    ├── Converters/
    │   ├── BoolToColorConverter.cs [vacío]
    │   └── StatusToColorConverter.cs [vacío]
    └── Styles/
        ├── Colors.xaml
        ├── Styles.xaml
        └── Templates.xaml
```

## Convenciones por capa

- `Core/`: constantes, navegación, modelo de vista base y helpers compartidos.
- `Features/<Feature>/Views/`: páginas MAUI de la funcionalidad.
- `Features/<Feature>/ViewModels/`: estado y comandos de cada pantalla.
- `Features/<Feature>/Models/`: modelos y DTO propios de cada funcionalidad. `Welcome` todavía no tiene esta carpeta.
- `Shared/`: componentes reutilizables, convertidores y diccionarios de recursos compartidos.
- `Services/`: clientes API, autenticación, tiempo real, ubicación, medios, conectividad e integraciones de presentación.
- `Resources/`: iconos, fuentes, imágenes, animaciones, pantalla de inicio y estilos requeridos por MAUI.
- `Platforms/`: Android e iOS son los destinos móviles del proyecto.

## Estado y alcance

- La pantalla de bienvenida es la funcionalidad frontend implementada; su comportamiento se especifica en [welcome-onboarding.md](features/welcome-onboarding.md).
- El dashboard de cliente presenta contenido demostrativo; su alcance se especifica en [client-dashboard.md](features/client-dashboard.md).
- Los archivos C# marcados `[vacío]` son marcadores estructurales sin implementación.
- Las carpetas y archivos de las demás funcionalidades no implican que sus pantallas, modelos o servicios estén implementados.
- Se conservan `Resources/Styles/` y `Shared/Styles/`; ambas carpetas existen actualmente.
- El proyecto declara los destinos móviles `net11.0-android` y `net11.0-ios` (iOS se agrega fuera de Linux).
- `Platforms/MacCatalyst/` y `Platforms/Windows/` se conservan como andamiaje heredado, pero no son destinos compilados.
