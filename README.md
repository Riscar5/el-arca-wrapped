# El Arca Wrapped

**Stable release: 0.4.0.0** · Jellyfin Server 12.4 · .NET 10

El Arca Wrapped turns the playback history of each Jellyfin user into an annual visual recap. An administrator selects a user and year, previews the report and exports a self-contained HTML file that can be opened offline or shared.

## What's included in 0.4.0.0

- Four distinct visual presets: **Neon**, **Aura**, **Constellation** and **Hyperloop**.
- A global default preset and an independent preset override for each generated report. Presets are not tied to calendar years.
- Animated hero compositions, with mouse and touch interaction where supported.
- Optimized canvas rendering and visibility-aware animation to reduce unnecessary work when animated elements are off screen.
- Monthly activity visualizations, rankings, genres, records and the existing annual statistics.
- Standalone HTML export with embedded styles, scripts, fonts and available artwork.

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

Add this repository once in **Dashboard → Plugins → Repositories**:

Name: El Arca Wrapped

Manifest URL:
https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json

Then open **Dashboard → Plugins → Catalog**, refresh the catalog if needed, select **El Arca Wrapped 0.4.0.0**, install and restart Jellyfin.

The release workflow publishes the package and updates the manifest automatically. Existing plugin configuration is stored by Jellyfin and is not included in the ZIP. Keep a backup before major updates.

## Configure and generate a report

1. Open **Dashboard → Plugins → El Arca Wrapped → Settings**.
2. Enter the Jellystat base URL reachable from inside the Jellyfin container.
3. Enter the dedicated Jellystat API key.
4. Use **Probar conexión** and save the settings after it succeeds.
5. Select the Jellyfin user and report year.
6. Choose the global default visual preset in the plugin configuration. A report can override it without changing the global default; the preset is independent of the report year.
7. Preview the report and export its standalone HTML.

The Jellystat token and the Jellyfin API key used by Jellystat are different credentials. This plugin needs the **Jellystat API key**.

## Report limitations

- Reports can only include playback history retained and synchronized by Jellystat.
- The report processes the activity rows returned by Jellystat; it does not merge them into assumed viewing sessions.
- Activity start time is estimated from Jellystat's recorded activity timestamp and playback duration.
- Completion is an estimate based on the current Jellyfin runtime; it is not a definitive completion flag from Jellystat.
- Metadata and artwork come from the current Jellyfin library. Deleted or unresolved media may have incomplete details or be omitted when its type cannot be established.
- Calendar grouping currently uses UTC.

## Roadmap

### 0.5.0 — Interactive stories
A story-led presentation with guided chapters, horizontal navigation where it improves the experience, progress feedback, keyboard/touch controls and data-driven transitions. The detailed report and offline HTML export remain available.

### Later
Timezone configuration and multi-year comparisons may be considered separately, when source-history coverage is reliable and comparable.

## Development and validation

The GitHub Actions build restores, compiles, runs automated tests and creates a validation package. A CI pass does not replace visual testing in a real browser or installation testing on a Jellyfin server.

- Project plan: docs/PROJECT_PLAN.md
- Live-server verification and rollback: docs/REAL_SERVER_VALIDATION.md
- Plugin repository and release process: docs/PLUGIN_REPOSITORY.md

## License and independence

El Arca Wrapped is an independent community project. It is not an official Jellyfin or Jellystat product and is not affiliated with either project.

---

# El Arca Wrapped — información en español

**Versión estable: 0.4.0.0** · Jellyfin Server 12.4 · .NET 10

El Arca Wrapped convierte el historial de reproducción de cada usuario de Jellyfin en un resumen visual anual. El administrador selecciona un usuario y un año, previsualiza el informe y exporta un HTML independiente que puede abrirse sin conexión o compartirse.

### Novedades de la 0.4.0.0

- Cuatro diseños visuales: **Neon**, **Aura**, **Constellation** e **Hyperloop**.
- Un preset predeterminado global y la posibilidad de elegir otro para cada informe, sin asociarlo al año.
- Cabeceras animadas e interacción con ratón y pantalla táctil donde está disponible.
- Renderizado Canvas optimizado y pausa de animaciones fuera de pantalla.
- Gráficos mensuales, clasificaciones, géneros, récords y estadísticas anuales.
- Exportación HTML autónoma con estilos, scripts, fuentes y carátulas disponibles integrados.

### Arquitectura y privacidad

Jellystat proporciona el historial mediante su API HTTP y Jellyfin aporta usuarios, biblioteca, metadatos y carátulas. El plugin no mantiene una base de datos propia, no accede directamente a PostgreSQL y no captura eventos de reproducción. Las peticiones a Jellystat son de solo lectura y utilizan la cabecera X-API-Token.

### Instalación

En **Panel de administración → Complementos → Repositorios**, añade:

- Nombre: El Arca Wrapped
- URL del manifiesto: https://raw.githubusercontent.com/Riscar5/el-arca-wrapped/main/manifest.json

Después actualiza el catálogo, instala **El Arca Wrapped 0.4.0.0** y reinicia Jellyfin.

### Configuración

Introduce la URL de Jellystat accesible desde el contenedor Jellyfin y una clave API de Jellystat dedicada. Comprueba la conexión, guarda, elige usuario y año, selecciona el preset global y genera la vista previa. Cada informe puede utilizar un preset diferente sin modificar el predeterminado global.

### Limitaciones de los datos

El informe depende del historial que Jellystat conserve y sincronice. La hora de inicio se estima a partir de la fecha de actividad y la duración registrada; la finalización también es una estimación basada en la duración actual del elemento en Jellyfin. Los datos de calendario se agrupan en UTC. Los contenidos eliminados o no resolubles pueden carecer de metadatos o carátula.

### Próxima versión: 0.5.0

La siguiente etapa se centrará en historias interactivas: capítulos visuales, navegación horizontal cuando aporte valor, progreso, controles táctiles y de teclado y transiciones basadas en estadísticas reales. Se conservarán el informe detallado y la exportación HTML sin conexión.

**Generated with Jellyfin Wrapped.**
