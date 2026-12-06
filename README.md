# Jellyfin Wrapped — El Arca Wrapped

**Turn your Jellyfin viewing history into a personalised yearly experience.**

Jellyfin Wrapped is a Jellyfin plugin that transforms your playback history into a visual report with statistics, viewing habits, favourite movies and series, and personalised highlights for each user.

It uses **Jellystat to retrieve playback history** and **Jellyfin to obtain library information and media metadata**. The result is an individual HTML report that you can preview, download, keep or share.

> **Project status:** Early development. Version 0.2.0.0 has been tested on a real Jellyfin server. New statistics, visual improvements and animated storytelling are planned for upcoming versions.

---

## ✨ Features

### Available in the current validated version

- **Personalised reports:** Generate a separate report for each Jellyfin user.
- **Year selection:** Choose the year whose viewing activity you want to explore.
- **Playback statistics:** Retrieve viewing activity from Jellystat.
- **Movie and series information:** Use Jellyfin's library and metadata to identify and display media.
- **Media artwork:** Display posters and thumbnails when the corresponding metadata is available.
- **Deleted media history:** Previously recorded playback activity can remain visible even after the media has been removed from the Jellyfin library, although some metadata or artwork may no longer be available.
- **HTML export:** Preview and download an individual report as an HTML file.

### Planned improvements

The project is evolving towards a more immersive, cinematic experience inspired by modern annual music and entertainment summaries.

Planned features include:

- More detailed statistics, rankings and personal records.
- Expanded information about movies, series, genres and viewing habits.
- Animated charts, counters and visual transitions.
- A hybrid presentation combining an interactive story with a detailed report.
- Custom server branding, including an optional server logo in the report header.
- Improved visual identity and a branded report footer.
- Historical comparisons between years when enough data is available.

These improvements are part of the roadmap and should not be considered available until included in a published release.

---

## 🧩 How it works

Jellyfin Wrapped uses two information sources:

| Source | Responsibility |
|---|---|
| **Jellystat API** | Provides the recorded playback history. |
| **Jellyfin** | Provides users, library information and media metadata/artwork. |

The plugin communicates with Jellystat through its API using the `X-API-Token` authentication header.

Jellyfin Wrapped does **not** create its own playback database, does not connect directly to Jellystat's PostgreSQL database and does not replace Jellystat's history collection. It reads the activity already recorded by Jellystat.

### Important note about playback records

The current implementation processes the activity records returned by Jellystat. It does not automatically merge records into assumed viewing sessions. Where a playback start time is needed, it is estimated from the recorded activity date and playback duration.

Consequently, activity records should not always be interpreted as unique, complete viewing sessions.

---

## 📋 Requirements

- Jellyfin Server **12.4.0** (the current validated build targets this version).
- Jellystat installed and accessible from the Jellyfin server.
- Jellystat API token.
- Playback history available in Jellystat.
- Network connectivity between Jellyfin and Jellystat.

The amount of information available in a report depends on the history collected by Jellystat and the metadata still accessible through Jellyfin.

---

## ⚙️ Installation

1. Download the plugin package for the desired version from the project's releases.
2. Extract the plugin files into a dedicated folder in Jellyfin's plugins directory.
3. Restart Jellyfin Server.
4. Open the Jellyfin Dashboard and go to **Plugins → El Arca Wrapped**.
5. Configure the Jellystat connection.

Always keep a backup of your Jellyfin configuration before replacing an existing plugin installation.

---

## 🔧 Configuration

Open:

**Jellyfin Dashboard → Plugins → El Arca Wrapped**

Configure the following:

| Setting | Description |
|---|---|
| Jellystat Base URL | The address of your Jellystat instance, for example `http://YOUR_SERVER:3000/`. |
| Jellystat API Key | The API token used by Jellyfin Wrapped to authenticate with Jellystat. |
| User | The Jellyfin user for whom the report will be generated. |
| Year | The reporting year. |

Use the connection test to check that Jellyfin Wrapped can communicate with Jellystat. Save the settings, select a user and year, and generate the preview.

### API keys: important distinction

There are two different API credentials:

- **Jellyfin API key:** Used by Jellystat to communicate with Jellyfin.
- **Jellystat API token:** Used by Jellyfin Wrapped to communicate with Jellystat.

They are not interchangeable. The Jellystat token belongs in the Jellystat API Key field of this plugin.

---

## 🔐 Privacy and data handling

Jellyfin Wrapped is designed to work with your own Jellyfin and Jellystat server.

- Playback history is read from Jellystat through its API.
- Media information is obtained from Jellyfin.
- The plugin does not maintain a separate playback database.
- The plugin does not connect directly to Jellystat's PostgreSQL database.
- The plugin does not collect playback events independently.
- Reports are generated for the selected Jellyfin user.

HTML reports contain personal viewing information. Take care when sharing them publicly.

---

## 🗺️ Roadmap

| Version | Planned focus |
|---|---|
| **0.2.x** | Initial working version: Jellystat history, per-user reports and HTML export. |
| **0.3.x** | Expanded statistics, rankings, records and improved reporting. |
| **0.4.x** | Cinematic redesign, story-based presentation and richer visualisations. |
| **0.5.x** | Animations, transitions and interaction improvements. |
| **0.6.x** | Historical comparisons and multi-year trends. |

The roadmap may change as development and real-server testing progress.

---

## 🤝 Contributing and feedback

Feedback, bug reports and suggestions are welcome.

Useful information when reporting an issue includes:

- Jellyfin Server version.
- Jellystat version.
- Plugin version.
- A description of the problem.
- Relevant logs, with API keys, passwords and other private information removed.

Testing on different Jellyfin installations is especially valuable.

---

## ⚠️ Disclaimer

Jellyfin Wrapped is an independent community project. It is not an official Jellyfin or Jellystat product and is not affiliated with either project.

**Generated with Jellyfin Wrapped.**

---

# Versión en español

# Jellyfin Wrapped — El Arca Wrapped

**Convierte tu historial de Jellyfin en una experiencia audiovisual personalizada de todo el año.**

Jellyfin Wrapped es un complemento para Jellyfin que transforma el historial de reproducción en un informe visual con estadísticas, hábitos de visionado, películas y series favoritas y resúmenes personalizados para cada usuario.

Utiliza **Jellystat para obtener el historial de reproducciones** y **Jellyfin para consultar la información de la biblioteca y los metadatos de los contenidos**. El resultado es un informe HTML individual que puedes previsualizar, descargar, conservar o compartir.

> **Estado del proyecto:** En desarrollo inicial. La versión 0.2.0.0 ha sido probada en un servidor Jellyfin real. Las nuevas estadísticas, mejoras visuales y experiencias animadas están previstas para próximas versiones.

---

## ✨ Características

### Disponibles en la versión validada actual

- **Informes personalizados:** Genera un informe independiente para cada usuario de Jellyfin.
- **Selección de año:** Elige el año cuya actividad quieres consultar.
- **Estadísticas de reproducción:** Obtiene los registros de actividad de Jellystat.
- **Información de películas y series:** Utiliza la biblioteca y los metadatos de Jellyfin para identificar y mostrar los contenidos.
- **Carátulas e imágenes:** Muestra pósteres y miniaturas cuando los metadatos correspondientes están disponibles.
- **Historial de contenidos eliminados:** La actividad registrada puede seguir apareciendo aunque el contenido haya sido eliminado de la biblioteca de Jellyfin, aunque puede faltar información o su carátula.
- **Exportación HTML:** Permite previsualizar y descargar un informe individual en formato HTML.

### Mejoras previstas

El proyecto evoluciona hacia una experiencia más inmersiva y cinematográfica, inspirada en los resúmenes anuales modernos de música y entretenimiento.

Entre las mejoras previstas se encuentran:

- Estadísticas más completas, clasificaciones y récords personales.
- Más información sobre películas, series, géneros y hábitos de visionado.
- Gráficos animados, contadores y transiciones visuales.
- Presentación híbrida que combine una historia visual interactiva con un informe detallado.
- Personalización de la identidad del servidor, incluyendo un logo propio en la cabecera del informe.
- Mejoras en la identidad visual y un pie de informe con la marca del complemento.
- Comparativas entre años cuando exista suficiente historial.

Estas mejoras forman parte de la hoja de ruta y no deben considerarse disponibles hasta que se incluyan en una versión publicada.

---

## 🧩 Cómo funciona

Jellyfin Wrapped utiliza dos fuentes de información:

| Fuente | Función |
|---|---|
| **API de Jellystat** | Proporciona el historial de reproducciones registrado. |
| **Jellyfin** | Proporciona los usuarios, la información de la biblioteca y los metadatos e imágenes de los contenidos. |

El complemento se comunica con Jellystat a través de su API y utiliza la cabecera de autenticación `X-API-Token`.

Jellyfin Wrapped **no crea una base de datos propia para el historial**, no se conecta directamente a la base de datos PostgreSQL de Jellystat y no sustituye la recopilación de actividad de Jellystat. Simplemente consulta los registros que Jellystat ya ha almacenado.

### Importante sobre los registros de reproducción

La implementación actual procesa los registros de actividad que devuelve Jellystat. No combina automáticamente varios registros para crear sesiones de visionado supuestas. Cuando necesita calcular una hora de inicio, la estima utilizando la fecha registrada de actividad y la duración de reproducción.

Por tanto, los registros de actividad no siempre deben interpretarse como sesiones únicas y completas de visionado.

---

## 📋 Requisitos

- Jellyfin Server **12.4.0** (la versión validada actualmente tiene como destino esta versión).
- Jellystat instalado y accesible desde el servidor Jellyfin.
- Token de API de Jellystat.
- Historial de reproducciones disponible en Jellystat.
- Conectividad de red entre Jellyfin y Jellystat.

La cantidad de información disponible en los informes dependerá del historial recopilado por Jellystat y de los metadatos que sigan estando disponibles en Jellyfin.

---

## ⚙️ Instalación

1. Descarga el paquete del complemento correspondiente a la versión que quieras instalar desde las publicaciones del proyecto.
2. Extrae los archivos del complemento en una carpeta propia dentro del directorio de plugins de Jellyfin.
3. Reinicia Jellyfin Server.
4. Abre el panel de administración de Jellyfin y accede a **Complementos → El Arca Wrapped**.
5. Configura la conexión con Jellystat.

Antes de sustituir una instalación existente, conserva siempre una copia de seguridad de la configuración de Jellyfin.

---

## 🔧 Configuración

Accede a:

**Panel de administración de Jellyfin → Complementos → El Arca Wrapped**

Configura los siguientes campos:

| Campo | Descripción |
|---|---|
| URL base de Jellystat | Dirección de tu instancia de Jellystat, por ejemplo `http://TU_SERVIDOR:3000/`. |
| API Key de Jellystat | Token de API utilizado por Jellyfin Wrapped para autenticarse con Jellystat. |
| Usuario | Usuario de Jellyfin para el que se generará el informe. |
| Año | Año que se quiere consultar. |

Utiliza la prueba de conexión para comprobar que Jellyfin Wrapped puede comunicarse con Jellystat. Guarda la configuración, selecciona un usuario y un año y genera la vista previa.

### Claves API: una diferencia importante

Existen dos credenciales distintas:

- **API Key de Jellyfin:** La utiliza Jellystat para comunicarse con Jellyfin.
- **Token API de Jellystat:** Lo utiliza Jellyfin Wrapped para comunicarse con Jellystat.

No son intercambiables. En el campo API Key de este complemento debes introducir el token de Jellystat.

---

## 🔐 Privacidad y gestión de datos

Jellyfin Wrapped está diseñado para funcionar con tu propio servidor Jellyfin y tu propia instancia de Jellystat.

- El historial se consulta en Jellystat mediante su API.
- La información de los contenidos se obtiene de Jellyfin.
- El complemento no mantiene una base de datos independiente de reproducciones.
- El complemento no accede directamente a PostgreSQL de Jellystat.
- El complemento no recopila eventos de reproducción por su cuenta.
- Los informes se generan para el usuario de Jellyfin seleccionado.

Los informes HTML contienen información personal sobre los hábitos de visionado. Ten cuidado al compartirlos públicamente.

---

## 🗺️ Hoja de ruta

| Versión | Objetivo previsto |
|---|---|
| **0.2.x** | Primera versión funcional: historial de Jellystat, informes por usuario y exportación HTML. |
| **0.3.x** | Ampliación de estadísticas, clasificaciones, récords y mejoras en los informes. |
| **0.4.x** | Rediseño cinematográfico, presentación narrativa y visualizaciones más completas. |
| **0.5.x** | Animaciones, transiciones y mejoras de interacción. |
| **0.6.x** | Comparativas históricas y evolución de estadísticas entre años. |

La hoja de ruta podrá cambiar a medida que avance el desarrollo y las pruebas en servidores reales.

---

## 🤝 Colaboraciones y comentarios

Las sugerencias, los informes de errores y las propuestas de mejora son bienvenidos.

Al comunicar un problema, resulta útil incluir:

- Versión de Jellyfin Server.
- Versión de Jellystat.
- Versión del complemento.
- Descripción del problema.
- Registros relevantes, eliminando previamente claves API, contraseñas y cualquier otro dato privado.

Las pruebas en distintas instalaciones de Jellyfin son especialmente útiles.

---

## ⚠️ Aviso

Jellyfin Wrapped es un proyecto independiente de la comunidad. No es un producto oficial de Jellyfin ni de Jellystat, ni está afiliado a ninguno de los dos proyectos.

**Generated with Jellyfin Wrapped.**# el-arca-wrapped
