# El Arca Wrapped

**Stable release: 0.5.0.13** · Jellyfin Server 12.4 · .NET 10

El Arca Wrapped turns each Jellyfin user's playback history into an annual, story-driven visual recap. An administrator selects a user and year, previews the experience and exports a self-contained HTML report that can be opened offline or shared.

## What's included in 0.5.0.13

- **Interactive story mode:** a horizontal sequence of chapters with progress feedback and keyboard, pointer, trackpad and touch navigation.
- **Independent reading inside each chapter:** vertical scrolling stays within the active story instead of changing chapters.
- **Full detailed report:** available separately from the story experience, with a clear way to return to the stories.
- **Four visual presets:** **Neon**, **Aura**, **Constellation** and **Hyperloop**.
- A global default preset and an independent override for each report. Presets are not tied to calendar years.
- Theme-specific animated compositions and visualizations, with performance and reduced-motion considerations.
- Standalone HTML export with embedded styles, scripts, fonts and available artwork for offline use.
- Exported report filenames use the format `ElArcaWrapped_User_Year.html`; Unicode letters in user names are preserved.
- Correct display of the selected Jellyfin user and responsive layout for long user names.
- Autonomous rotation of the Milky Way scene in the **Constellation** theme, with manual interaction retained.

## Data architecture and privacy

- **Jellystat is the playback-history source.** The plugin reads a user's history through Jellystat's HTTP API.
- **Jellyfin supplies the library context.** The plugin resolves media against the current library to obtain media type, runtime, genres, production year and artwork.
- **No plugin-owned database.** The plugin does not create SQLite files, connect directly to PostgreSQL, subscribe to playback events, or write to Jellyfin or Jellystat databases.
- Jellystat requests are read-only and use the X-API-Token authentication header. The API key is not embedded in exported reports.
- Reports are user-scoped and admin-only. The selected Jellyfin user is cross-checked against the user ID in each history row.

## Requirements

- Jellyfin Server **12.4.0** (target ABI 12.4.0.0).
- .NET 10 runtime as required by the plugin package.
- Jellystat installed, accessible from the Jellyfin server, and containing playback history.
- A dedicated Jellystat API key.

## Install from the Jellyfin plugin repository

Add this repository in **Dashboard → Plugins → Repositories**:

Name: El Arca Wrapped

Manifest URL:
https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json

Then open **Dashboard → Plugins → Catalog**, refresh the catalog and install the latest stable **El Arca Wrapped** version. Restart Jellyfin when installation finishes.

The release workflow publishes the package and updates the manifest. Existing plugin configuration is stored by Jellyfin and is not included in the ZIP. Keep a backup before major updates.

## Configure and generate a report

1. Open **Dashboard → Plugins → El Arca Wrapped → Settings**.
2. Enter the Jellystat base URL reachable from inside the Jellyfin container.
3. Enter the dedicated Jellystat API key.
4. Use **Probar conexión** and save the settings after it succeeds.
5. Select the Jellyfin user and report year.
6. Choose the global default visual preset. A report can override it without changing the global default; the preset is independent of the report year.
7. Preview the stories, open the detailed report when needed, and export the standalone HTML.

The Jellystat token and the Jellyfin API key used by Jellystat are different credentials. This plugin needs the **Jellystat API key**.

## Report limitations

- Reports can only include playback history retained and synchronized by Jellystat.
- The report processes the activity rows returned by Jellystat; it does not merge them into assumed viewing sessions.
- Activity start time is estimated from Jellystat's recorded activity timestamp and playback duration.
- Completion is an estimate based on the current Jellyfin runtime; it is not a definitive completion flag from Jellystat.
- Metadata and artwork come from the current Jellyfin library. Deleted or unresolved media may have incomplete details or be omitted when its type cannot be established.
- Calendar grouping currently uses UTC.

## Future improvements

Timezone configuration and multi-year comparisons may be considered separately, when source-history coverage is reliable and comparable.

## Development and validation

The GitHub Actions build restores, compiles, runs automated tests and creates a validation package. A CI pass does not replace visual testing in a real browser or installation testing on a Jellyfin server.

- Project plan: `docs/PROJECT_PLAN.md`
- Live-server verification and rollback: `docs/REAL_SERVER_VALIDATION.md`
- Plugin repository and release process: `docs/PLUGIN_REPOSITORY.md`

## License and independence

El Arca Wrapped is an independent community project. It is not an official Jellyfin or Jellystat product and is not affiliated with either project.

---

# El Arca Wrapped — información en español

**Versión estable: 0.5.0.13** · Jellyfin Server 12.4 · .NET 10

El Arca Wrapped convierte el historial de reproducción de cada usuario de Jellyfin en un resumen visual anual con formato de historias interactivas. El administrador selecciona un usuario y un año, puede recorrer las historias, consultar el informe detallado y exportarlo como un HTML autónomo que se puede abrir sin conexión o compartir.

## Novedades de la versión 0.5.0.13

- **Historias interactivas:** capítulos en navegación horizontal, con indicador de progreso y controles de teclado, ratón, trackpad y pantalla táctil.
- **Lectura vertical independiente:** cada capítulo puede tener su propio desplazamiento vertical sin cambiar accidentalmente de historia.
- **Informe detallado:** se mantiene como una vista independiente, accesible desde las historias y con opción para regresar a ellas.
- **Cuatro diseños visuales:** **Neon**, **Aura**, **Constellation** e **Hyperloop**.
- Un preset predeterminado global y la posibilidad de elegir otro para cada informe, sin asociarlo al año.
- Composiciones y gráficos animados propios de cada tema, con mejoras de rendimiento y consideración de las preferencias de movimiento reducido.
- Exportación HTML autónoma con estilos, scripts, fuentes y carátulas disponibles integrados para su uso sin conexión.
- Los archivos exportados siguen el formato `ElArcaWrapped_Usuario_Año.html` y conservan las letras Unicode de los nombres.
- Corregida la identificación visual del usuario seleccionado y mejorada la adaptación de nombres largos en la portada.
- La Vía Láctea del tema **Constellation** gira automáticamente y mantiene la interacción manual.

## Arquitectura y privacidad

Jellystat proporciona el historial mediante su API HTTP y Jellyfin aporta usuarios, biblioteca, metadatos y carátulas. El plugin no mantiene una base de datos propia, no accede directamente a PostgreSQL y no captura eventos de reproducción. Las peticiones a Jellystat son de solo lectura y utilizan la cabecera X-API-Token. La clave API no se incluye en los informes exportados.

## Requisitos

- Jellyfin Server **12.4.0** (ABI 12.4.0.0).
- Runtime .NET 10, según los requisitos del paquete.
- Jellystat instalado, accesible desde el servidor Jellyfin y con historial de reproducción.
- Una clave API de Jellystat dedicada.

## Instalación desde el repositorio de complementos de Jellyfin

En **Panel de administración → Complementos → Repositorios**, añade:

- Nombre: El Arca Wrapped
- URL del manifiesto: https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json

Después, abre **Panel de administración → Complementos → Catálogo**, actualiza el catálogo e instala la última versión estable de **El Arca Wrapped**. Reinicia Jellyfin al terminar.

El flujo de publicación genera el paquete y actualiza el manifiesto. La configuración existente se conserva en Jellyfin y no se incluye en el ZIP. Conviene realizar una copia de seguridad antes de las actualizaciones importantes.

## Configuración y generación de informes

1. Abre **Panel de administración → Complementos → El Arca Wrapped → Configuración**.
2. Introduce la URL base de Jellystat accesible desde el contenedor Jellyfin.
3. Introduce una clave API dedicada de Jellystat.
4. Pulsa **Probar conexión** y guarda la configuración cuando la prueba termine correctamente.
5. Selecciona el usuario de Jellyfin y el año del informe.
6. Elige el preset visual predeterminado. Cada informe puede utilizar otro sin modificar el valor global y sin depender del año.
7. Previsualiza las historias, abre el informe detallado cuando lo necesites y exporta el HTML autónomo.

El token de Jellystat y la clave API de Jellyfin que utiliza Jellystat son credenciales distintas. Este plugin necesita la **clave API de Jellystat**.

## Limitaciones de los datos

- El informe depende del historial que Jellystat conserve y sincronice.
- Se procesan las filas de actividad devueltas por Jellystat; no se fusionan para inventar sesiones de visionado.
- La hora de inicio se estima a partir de la fecha de actividad y la duración registrada.
- La finalización es una estimación basada en la duración actual del elemento en Jellyfin; no es un indicador definitivo de Jellystat.
- Los metadatos y las carátulas proceden de la biblioteca actual de Jellyfin. Los contenidos eliminados o no resolubles pueden carecer de información y omitirse si no se puede determinar su tipo.
- Los datos de calendario se agrupan en UTC.

## Mejoras futuras

La configuración de zona horaria y las comparativas entre varios años podrán estudiarse por separado cuando la cobertura del historial de origen sea suficientemente fiable y comparable.

## Desarrollo y validación

GitHub Actions restaura dependencias, compila, ejecuta las pruebas automatizadas y genera un paquete de validación. Superar CI no sustituye las pruebas visuales en un navegador real ni la instalación de prueba en un servidor Jellyfin.

- Plan del proyecto: `docs/PROJECT_PLAN.md`
- Verificación en servidor real y reversión: `docs/REAL_SERVER_VALIDATION.md`
- Repositorio de complementos y proceso de publicación: `docs/PLUGIN_REPOSITORY.md`

## Licencia e independencia

El Arca Wrapped es un proyecto independiente de la comunidad. No es un producto oficial de Jellyfin ni de Jellystat y no está afiliado a ninguno de los dos proyectos.

**Generated with Jellyfin Wrapped.**
