# Funcionalidad: pantalla de bienvenida de TecniGo

## Estado
Implementada con MVVM; verificación de la interfaz en ejecución pendiente.

## Problema y actores
Los usuarios nuevos y recurrentes necesitan una primera impresión clara de TecniGo y opciones separadas para comenzar a usar el servicio o iniciar sesión.

## Objetivos
- Presentar en español el mensaje de soporte para servicios del hogar de TecniGo.
- Mostrar una ilustración Lottie original, incluida localmente y sin depender de la red.
- Usar glifos de la fuente de iconos Fluent para los iconos de la interfaz y no usar emojis.
- Ofrecer acciones visibles para comenzar e iniciar sesión.

## Fuera de alcance
- Registro, autenticación y navegación posterior; sus pantallas y contratos de API requieren especificaciones independientes.

## Escenarios de usuario y criterios de aceptación
1. Dado que se inicia la aplicación, cuando aparece la pantalla de bienvenida, sigue el diseño proporcionado: fondo con degradado de azul pálido a blanco, marca TecniGo con «Go» en azul, etiqueta de soporte 24/7, mensaje de verificación con escudo, título, texto complementario y ambas acciones principales.
2. Dada la pantalla visible, una ilustración Lottie incluida en la aplicación se repite sin acceso a la red y coincide con la composición de referencia proporcionada: una tarjeta de solicitud de servicio, insignia de verificación, técnico, portátil de soporte e indicador de herramientas, todo centrado y sin recortes.
3. Dado que el usuario selecciona cualquiera de las acciones antes de que exista su flujo de destino, la aplicación explica que estará disponible próximamente y permanece en la pantalla de bienvenida.
4. Dado que la pantalla se muestra en tamaños de ventana compatibles, el texto y las acciones permanecen visibles y accesibles, con contraste legible.

## Contratos de API y datos
- No se requieren llamadas a la API ni datos persistidos.
- Recurso de animación: archivo JSON de Lottie local incluido como recurso MAUI.

## Reglas de negocio y tratamiento de errores
- La pantalla de bienvenida es la pantalla inicial de la aplicación.
- Si falla la carga de Lottie, se informa en la salida de depuración; el fallo no debe ocultarse como si la animación se hubiera cargado correctamente.
- Las acciones para comenzar e iniciar sesión no deben dar a entender que el registro o la autenticación se completaron.
- Las acciones de bienvenida se exponen como comandos del modelo de vista; la vista solo los enlaza y representa.

## Seguridad y privacidad
La pantalla no realiza solicitudes de red ni contiene datos personales.

## Dependencias y preguntas abiertas
- Agregar los flujos de registro e inicio de sesión en funcionalidades especificadas por separado.
- Paquete de animación móvil: MPowerKit.Lottie.
- Alternativa de animación para Windows: SkiaSharp.Extended.UI.Maui, ya que MPowerKit.Lottie documenta compatibilidad con Android, iOS y Mac Catalyst, pero no con Windows.
- Paquete de fuente de iconos: IconFont.Maui.FluentIcons.
- Referencia de uso de fuentes de iconos: https://blog.verslu.is/maui/icon-fonts-dotnet-maui/
- Referencia de configuración de Lottie: https://es.askxammy.com/animaciones-con-lottie-en-net-maui/
- Referencia de MPowerKit.Lottie: https://github.com/MPowerKit/Lottie

## Notas de implementación y trazabilidad
| Criterio de aceptación | Implementación | Verificación |
| --- | --- | --- |
| 1-4 | `TecniGo.Fronted/Features/Welcome/Views/WelcomePage.xaml(.cs)`, `Features/Welcome/ViewModels/WelcomeViewModel.cs`, `Services/Presentation/IUserDialogService.cs`, `Services/Presentation/MauiUserDialogService.cs`, `Resources/Raw/welcome-support.json` e `IconFont.Maui.FluentIcons` | Compilaciones de API y MAUI para Android aprobadas; verificación de interfaz en ejecución pendiente. La compilación para Windows está bloqueada por archivos faltantes en la caché local de paquetes NuGet. |
