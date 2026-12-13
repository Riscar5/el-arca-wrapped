# El Arca Wrapped — project plan

## Product goal

Create an individual, story-driven annual viewing recap for each Jellyfin user. An administrator selects a user and year, previews the result, and exports a standalone HTML file suitable for offline viewing or sharing.

The experience combines trustworthy playback statistics with a polished visual presentation. Narratives must be generated from available report data; the plugin must not invent viewing facts or infer sensitive personal traits.

## Agreed data architecture

- Jellystat is the source of playback history, accessed through its HTTP API.
- Jellyfin is the source of users and current library metadata/artwork.
- El Arca Wrapped owns **no database**: no SQLite, no direct PostgreSQL connection, no database migrations and no playback-event capture.
- All requests to Jellystat are read-only and use X-API-Token.
- The plugin must never write to either Jellystat or Jellyfin databases.
- Reports are user-scoped and admin-only.
- Historical reports are limited by Jellystat's retained/synchronized history and the current Jellyfin library.
- CSS, JavaScript, fonts and available artwork required by a report are embedded so the exported HTML can work offline.

## Stable baseline — 0.4.0.0

Version 0.4.0.0 is the accepted stable visual baseline for Jellyfin Server 12.4.0 / ABI 12.4.0.0.

Implemented:
- Four individual visual presets: Neon, Aura, Constellation and Hyperloop.
- One global default preset and a separate per-report override, independent of the report year.
- Embedded fonts and standalone HTML resources.
- Animated hero compositions, including mouse/touch interaction for the year heading and interactive canvas scenes.
- Optimized Constellation starfield rendering using pre-rendered layers.
- Optimized Neon ship projection and canvas drawing.
- Visibility-aware animation and lower-cost visual effects across the themes.
- Existing report statistics, rankings, genre and monthly visualizations preserved.
- CI build, automated tests and validation package pass.

The visual presets change presentation only. They must not alter source history, statistics calculations, user isolation or report data.

## Version 0.5.0 — interactive stories and navigation (in development)

The 0.5.0.4 validation iteration keeps the catalogue PNG unchanged and uses a compact transparent WebP rendition of the supplied logo for the standalone HTML footer. Monthly activity chart marks receive a small double-beat hover/focus response across Neon bars, Aura radial segments, Constellation points and Hyperloop waveform bars; the effect is hover-only and disabled for reduced-motion preferences.

The 0.5.0.5 validation iteration adds progressive-enhancement links and an initially open native details fallback for embedded HTML viewers, plus static SVG ship/Milky Way fallbacks if inline scripts are blocked. The Neon canvas ship starts 70% larger and supports mouse-wheel zoom and two-pointer pinch. Constellation's star distribution now shares the galaxy glow's elliptical squash and the fallback Milky Way rotates in CSS. Touch taps trigger the same short monthly chart heartbeat in every theme, and both Hyperloop cassette reels rotate clockwise together.

The 0.5.0.3 validation iteration restores the complete genre list and expandable movie-decade galleries with compact embedded artwork in the final story. Subtle entrance, bar-fill and hover effects use CSS transforms and opacity only and respect reduced-motion preferences.

Initial implementation is underway on `feature/v0.5.0-interactive-stories`. The initial slice added five chapters before the detailed report. User feedback identified duplicate summaries and an unclear nested navigation model; the current UX iteration turns the visual cover into the opening screen and moves the full report behind an explicit secondary action.

### Product outcome

Make the annual recap feel like an immersive, polished Spotify-Wrapped-style experience. The primary journey is a full-screen horizontal sequence: swipe or navigate laterally between stories, then scroll vertically inside the active story when it contains more detail. Avoid presenting repeated summaries in consecutive blocks. Keep the exhaustive report available as a separate, explicit secondary view and preserve offline HTML export.

### Planned experience

1. **Story chapters:** Present selected highlights as individual chapters with a clear title, one main statistic or insight, supporting context and relevant artwork/visualization.
2. **Two-axis navigation:** The main story deck moves horizontally between full-screen sections. Each section owns an independent vertical scroll area; ordinary vertical wheel/touch scrolling must not accidentally change the story. Native horizontal touch swipes on mobile, mouse drag, horizontal trackpad movement, Shift+wheel, keyboard arrows and visible next/previous controls all provide clear ways to move between sections. Vertical scrolling remains inside the active chapter.
3. **Progress and controls:** Show the reader's position in the story and provide intuitive next/previous controls, keyboard navigation, mouse drag, trackpad and native touch/swipe support.
4. **Data-driven motion:** Animate counters, poster reveals, chart growth and chapter transitions using values already present in the report model. No fabricated numbers or narratives.
5. **Graceful fallbacks:** Missing artwork, empty datasets, reduced motion preferences, narrow screens and browsers with limited animation support must not block reading the report.
6. **Theme continuity:** Preserve the identity of Neon, Aura, Constellation and Hyperloop. Each theme may style the story controls and transitions, but story content and navigation behavior remain consistent.
7. **Offline-first output:** Keep all assets and behavior self-contained in the exported HTML. No external runtime dependency or web request should be required to navigate a report.

### Proposed story structure

The exact chapter list will be driven by available data and may omit chapters with insufficient information. Candidate chapters:
- Opening: selected year and user.
- The year in numbers: total activity and watched time.
- Formats: films, series and episodes, when the data supports them.
- Standout titles: top movies and series.
- Genres and viewing worlds.
- Monthly rhythm and activity timeline.
- Personal records or closing summary.

The detailed report is not shown immediately after the story deck. It is opened deliberately from the persistent top bar and offers a clear return action. This prevents the primary viewing experience from repeating the same headline metrics in a second long report.

### Implementation sequence

1. Inspect and formalize the existing standalone HTML section model.
2. Add a story/chapter view model derived only from WrappedReportData.
3. Render a navigable horizontal story track with scroll snapping and accessible controls.
4. Add progress state and synchronize it with the visible chapter.
5. Add lightweight, viewport-aware transitions and data-driven counters.
6. Adapt each of the four themes without duplicating statistics or data logic.
7. Add tests for chapter content, missing data, navigation markup, offline resources and theme coverage.
8. Validate on desktop and mobile browsers, including touch interaction and keyboard-only use.
9. Produce a validation package for real Jellyfin/browser testing before considering 0.5.0 stable.

## Later improvements (not part of 0.5.0 unless separately agreed)

- Configurable local timezone support.
- Multi-year comparisons, only when Jellystat history coverage is sufficient and comparable.
- Additional export formats.

## Data limitations to preserve

- No reliable completion flag is exposed by Jellystat for every activity row; completion is estimated at 90% of the current Jellyfin runtime.
- Activity start time is derived by subtracting Jellystat's recorded duration from its activity timestamp. Counts represent the activity rows returned by Jellystat; the plugin does not merge or invent sessions.
- Calendar buckets currently use UTC.
- Library metadata comes from the current Jellyfin library. Removed items may lack current title, runtime, genres and artwork. Unclassifiable items are omitted.
- Maximum history page count is bounded to prevent unexpectedly large responses from exhausting Jellyfin resources.
- Genre totals may overlap because one item may have multiple genres; they must not be presented as shares that sum to 100%.
- Generated profiles, where shown, are indicative descriptions of the selected year's recorded activity, not personality assessments.

## Quality gates

- Build and run all automated tests.
- Verify every visual theme and all story/navigation states.
- Verify the HTML export with network access disabled.
- Confirm that keyboard, pointer, touch and narrow-screen navigation work.
- Confirm that the detailed report remains reachable and readable.
- Check that motion stops or pauses when chapters are off screen and does not create sustained low frame rates.
- Test against the target Jellyfin/Jellystat installation with a reversible update and rollback path.
