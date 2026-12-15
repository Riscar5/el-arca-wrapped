using System.Globalization;
using System.Net;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;

namespace Jellyfin.Plugin.ElArcaWrapped.Export;

/// <summary>
/// Supplies preset-specific HTML composition and data-driven vector infographics.
/// Every visual asset is emitted inline so the exported report remains self-contained.
/// </summary>
internal static class ThemeCompositionRenderer
{
    private static readonly string[] RadialColors =
    [
        "#ff8c83", "#f06aa8", "#cf77cf", "#a58bfa",
        "#887cf2", "#718fff", "#64b9ec", "#63d7cb",
        "#a0df9e", "#d4e66f", "#ffcb72", "#ff9f75"
    ];

    public static void AppendBackdrop(StringBuilder sb, string preset)
    {
        switch (preset)
        {
            case "aura":
                sb.Append("""
                    <div class="theme-ambient aura-ambient" aria-hidden="true">
                      <svg viewBox="0 0 1440 1000" preserveAspectRatio="xMidYMid slice">
                        <defs>
                          <radialGradient id="auraPink"><stop stop-color="#f05a9b" stop-opacity=".48"/><stop offset="1" stop-color="#f05a9b" stop-opacity="0"/></radialGradient>
                          <radialGradient id="auraPeach"><stop stop-color="#ff9d82" stop-opacity=".38"/><stop offset="1" stop-color="#ff9d82" stop-opacity="0"/></radialGradient>
                          <radialGradient id="auraViolet"><stop stop-color="#9c71dc" stop-opacity=".32"/><stop offset="1" stop-color="#9c71dc" stop-opacity="0"/></radialGradient>
                          <filter id="auraBlur"><feGaussianBlur stdDeviation="34"/></filter>
                        </defs>
                        <g filter="url(#auraBlur)">
                          <ellipse cx="180" cy="170" rx="340" ry="260" fill="url(#auraPink)"/>
                          <ellipse cx="1300" cy="410" rx="360" ry="300" fill="url(#auraPeach)"/>
                          <ellipse cx="720" cy="940" rx="520" ry="280" fill="url(#auraViolet)"/>
                        </g>
                        <path class="aura-ribbon" d="M-120 650 C180 430 280 780 560 560 S980 260 1550 500" fill="none" stroke="#f36baf" stroke-opacity=".15" stroke-width="2"/>
                        <path class="aura-ribbon aura-ribbon-secondary" d="M-80 760 C240 600 420 850 700 680 S1120 420 1510 650" fill="none" stroke="#ffad8b" stroke-opacity=".12" stroke-width="2"/>
                      </svg>
                    </div>
                    """);
                break;

            case "constellation":
                sb.Append("""
                    <div class="theme-ambient constellation-ambient" aria-hidden="true">
                      <svg viewBox="0 0 1440 1000" preserveAspectRatio="xMidYMid slice">
                        <defs>
                          <radialGradient id="starGlow"><stop stop-color="#9bdcff" stop-opacity=".8"/><stop offset="1" stop-color="#9bdcff" stop-opacity="0"/></radialGradient>
                          <linearGradient id="starLine"><stop stop-color="#7cb8e9" stop-opacity="0"/><stop offset=".5" stop-color="#9bdcff" stop-opacity=".34"/><stop offset="1" stop-color="#7cb8e9" stop-opacity="0"/></linearGradient>
                        </defs>
                        <g fill="none" stroke="url(#starLine)" stroke-width="1.2">
                          <path d="M70 240 L210 150 L355 260 L475 110 L625 180 L760 70"/>
                          <path d="M850 360 L980 220 L1130 300 L1270 170 L1390 240"/>
                          <path d="M130 760 L270 650 L430 720 L590 570 L740 650 L890 520"/>
                          <path d="M900 820 L1040 690 L1190 760 L1330 610"/>
                          <path d="M355 260 Q520 390 625 180 M980 220 Q1080 440 1130 300 M590 570 Q720 470 850 360"/>
                        </g>
                        <g fill="#c6eaff">
                          <circle cx="70" cy="240" r="2"/><circle cx="210" cy="150" r="3"/><circle cx="355" cy="260" r="2.5"/><circle cx="475" cy="110" r="2"/><circle cx="625" cy="180" r="3"/><circle cx="760" cy="70" r="2"/>
                          <circle cx="850" cy="360" r="2"/><circle cx="980" cy="220" r="3"/><circle cx="1130" cy="300" r="2.5"/><circle cx="1270" cy="170" r="2"/><circle cx="1390" cy="240" r="3"/>
                          <circle cx="130" cy="760" r="2"/><circle cx="270" cy="650" r="3"/><circle cx="430" cy="720" r="2"/><circle cx="590" cy="570" r="3"/><circle cx="740" cy="650" r="2"/><circle cx="890" cy="520" r="2.5"/>
                          <circle cx="900" cy="820" r="2"/><circle cx="1040" cy="690" r="2.5"/><circle cx="1190" cy="760" r="3"/><circle cx="1330" cy="610" r="2"/>
                        </g>
                        <g fill="url(#starGlow)">
                          <circle cx="210" cy="150" r="28"/><circle cx="625" cy="180" r="34"/><circle cx="980" cy="220" r="30"/><circle cx="590" cy="570" r="34"/><circle cx="1190" cy="760" r="30"/>
                        </g>
                      </svg>
                    </div>
                    """);
                break;

            case "neon":
                sb.Append("""
                    <div class="theme-ambient neon-ambient" aria-hidden="true">
                      <svg viewBox="0 0 1440 1000" preserveAspectRatio="xMidYMid slice">
                        <defs>
                          <radialGradient id="neonPinkGlow"><stop stop-color="#ff4db8" stop-opacity=".36"/><stop offset="1" stop-color="#ff4db8" stop-opacity="0"/></radialGradient>
                          <radialGradient id="neonBlueGlow"><stop stop-color="#63f4ff" stop-opacity=".3"/><stop offset="1" stop-color="#63f4ff" stop-opacity="0"/></radialGradient>
                          <linearGradient id="neonSignalLine"><stop stop-color="#ff4db8" stop-opacity="0"/><stop offset=".5" stop-color="#63f4ff" stop-opacity=".35"/><stop offset="1" stop-color="#ff4db8" stop-opacity="0"/></linearGradient>
                        </defs>
                        <ellipse class="neon-backdrop-glow neon-backdrop-glow-one" cx="230" cy="210" rx="430" ry="330" fill="url(#neonPinkGlow)"/>
                        <ellipse class="neon-backdrop-glow neon-backdrop-glow-two" cx="1230" cy="650" rx="470" ry="360" fill="url(#neonBlueGlow)"/>
                        <g fill="none" stroke="url(#neonSignalLine)" stroke-width="1.5">
                          <path class="neon-backdrop-line" d="M-100 360 C170 120 360 550 650 330 S1110 140 1540 370"/>
                          <path class="neon-backdrop-line neon-backdrop-line-two" d="M-100 760 C230 560 440 910 770 700 S1190 520 1540 760"/>
                          <circle cx="310" cy="410" r="180" stroke-dasharray="3 12"/>
                          <circle cx="1120" cy="300" r="230" stroke-dasharray="2 15"/>
                        </g>
                        <g fill="#b9faff" opacity=".7">
                          <circle cx="310" cy="410" r="3"/><circle cx="650" cy="330" r="4"/>
                          <circle cx="1120" cy="300" r="3"/><circle cx="770" cy="700" r="3"/>
                        </g>
                      </svg>
                    </div>
                    """);
                break;

            case "hyperloop":
                sb.Append("""
                    <div class="theme-ambient hyperloop-ambient" aria-hidden="true">
                      <svg viewBox="0 0 1440 1000" preserveAspectRatio="xMidYMid slice">
                        <defs>
                          <linearGradient id="loopOne" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#b6ff00" stop-opacity="0"/><stop offset=".45" stop-color="#b6ff00" stop-opacity=".24"/><stop offset="1" stop-color="#fffaff" stop-opacity="0"/></linearGradient>
                          <linearGradient id="loopTwo" x1="0" y1="0" x2="1" y2="0"><stop stop-color="#ff2bd6" stop-opacity="0"/><stop offset=".5" stop-color="#ff2bd6" stop-opacity=".2"/><stop offset="1" stop-color="#9d22ff" stop-opacity="0"/></linearGradient>
                        </defs>
                        <path class="hyperloop-flow" d="M-120 270 C180 80 350 470 650 280 S1060 70 1560 300" fill="none" stroke="url(#loopOne)" stroke-width="90" stroke-linecap="round"/>
                        <path class="hyperloop-flow hyperloop-flow-two" d="M-100 720 C220 520 420 900 760 680 S1150 480 1550 710" fill="none" stroke="url(#loopTwo)" stroke-width="120" stroke-linecap="round"/>
                        <path d="M-80 500 C250 320 470 600 760 450 S1180 300 1530 460" fill="none" stroke="#78b8cf" stroke-opacity=".09" stroke-width="2"/>
                        <path d="M-60 560 C250 380 480 660 770 510 S1170 360 1510 520" fill="none" stroke="#ff967a" stroke-opacity=".08" stroke-width="2"/>
                      </svg>
                    </div>
                    """);
                break;
        }
    }

    public static void AppendHeaderAndHero(StringBuilder sb, WrappedReportData report, string? serverLogoDataUri, string preset)
    {
        sb.Append("<header><div class=\"brand-row\">");
        if (serverLogoDataUri is not null)
        {
            sb.Append("<img class=\"server-logo\" alt=\"Logotipo del servidor\" src=\"");
            sb.Append(serverLogoDataUri);
            sb.Append("\" />");
        }
        sb.Append("<div class=\"brand\"><span class=\"brand-top\">EL ARCA</span><span class=\"brand-main\">WRAPPED</span></div></div><small>RESUMEN ANUAL</small></header>");

        var year = report.Year.ToString(CultureInfo.InvariantCulture);
        var displayName = E(report.DisplayName);

        switch (preset)
        {
            case "aura":
                sb.Append("<section class=\"hero hero-aura\"><div class=\"hero-copy\"><p class=\"eyebrow\">TU AÑO EN JELLYFIN · EDICIÓN PERSONAL</p><div class=\"hero-year-row\"><div class=\"year\">");
                sb.Append(year);
                sb.Append("</div><div class=\"hero-user-name\">");
                sb.Append(displayName);
                sb.Append("</div></div><h1>Un año de<br><em>historias.</em></h1><p class=\"intro\">Así se dibuja tu año de visionado.</p><span class=\"hero-caption\">DOCE MESES. INFINITAS HISTORIAS.</span></div><div class=\"aura-hero-art\" aria-hidden=\"true\"><svg viewBox=\"0 0 520 520\"><defs><radialGradient id=\"auraHeroCore\"><stop stop-color=\"#ffe2b7\"/><stop offset=\".24\" stop-color=\"#ff8e9e\"/><stop offset=\".62\" stop-color=\"#c45ac2\" stop-opacity=\".82\"/><stop offset=\"1\" stop-color=\"#5e397d\" stop-opacity=\"0\"/></radialGradient><linearGradient id=\"auraHeroRing\"><stop stop-color=\"#ffb08a\"/><stop offset=\".48\" stop-color=\"#e65caa\"/><stop offset=\"1\" stop-color=\"#9879e8\"/></linearGradient></defs><circle cx=\"260\" cy=\"260\" r=\"190\" fill=\"url(#auraHeroCore)\" opacity=\".8\"/><circle class=\"aura-orbit aura-orbit-one\" cx=\"260\" cy=\"260\" r=\"178\" fill=\"none\" stroke=\"url(#auraHeroRing)\" stroke-width=\"2\" stroke-dasharray=\"250 42 100 35\"/><circle class=\"aura-orbit aura-orbit-two\" cx=\"260\" cy=\"260\" r=\"132\" fill=\"none\" stroke=\"#ffb2b9\" stroke-opacity=\".55\" stroke-width=\"1.5\" stroke-dasharray=\"6 13\"/><path d=\"M65 300 C140 110 340 90 455 220 C360 180 170 390 65 300Z\" fill=\"#ff9b9e\" fill-opacity=\".12\"/><circle cx=\"380\" cy=\"115\" r=\"8\" fill=\"#ffe4ba\"/><circle cx=\"104\" cy=\"360\" r=\"5\" fill=\"#f58cc9\"/></svg><span class=\"aura-art-label\">YOUR YEAR<br>IN MOTION</span></div></section>");
                break;

            case "constellation":
                sb.Append("""
                    <section class="hero hero-constellation">
                      <div class="constellation-galaxy-stage constellation-milky-way" aria-hidden="true">
                        <div class="constellation-galaxy-orbit">
                          <svg class="constellation-galaxy-fallback" viewBox="0 0 640 640" focusable="false">
                          <defs>
                            <radialGradient id="galaxyFallbackGlow"><stop stop-color="#f8f2dc" stop-opacity=".96"/><stop offset=".22" stop-color="#c5eaff" stop-opacity=".55"/><stop offset=".55" stop-color="#62b7ed" stop-opacity=".2"/><stop offset="1" stop-color="#173a64" stop-opacity="0"/></radialGradient>
                            <linearGradient id="galaxyFallbackArm"><stop stop-color="#c9efff" stop-opacity="0"/><stop offset=".52" stop-color="#c9efff" stop-opacity=".55"/><stop offset="1" stop-color="#9b8cff" stop-opacity="0"/></linearGradient>
                            <clipPath id="galaxyFallbackStarClip" clipPathUnits="userSpaceOnUse"><circle cx="0" cy="0" r="238"/></clipPath>
                          </defs>
                          <g transform="translate(320 320) scale(1 .42)">
                            <circle r="292" fill="url(#galaxyFallbackGlow)"/>
                            <circle r="132" fill="url(#galaxyFallbackGlow)" opacity=".8"/>
                            <g fill="none" stroke="url(#galaxyFallbackArm)" stroke-width="15" stroke-linecap="round" clip-path="url(#galaxyFallbackStarClip)">
                              <path d="M0 0 C75 -48 104 -130 210 -130 S318 -48 274 30 S115 90 44 34"/>
                              <path d="M0 0 C-72 45 -122 128 -226 100 S-307 -10 -248 -72 S-120 -95 -38 -28"/>
                              <path d="M0 0 C-58 -65 -100 -153 -44 -229 S118 -285 190 -220"/>
                              <path d="M0 0 C55 68 139 131 231 78 S292 -72 224 -112"/>
                            </g>
                            <g fill="#e7f7ff" clip-path="url(#galaxyFallbackStarClip)">
                              <circle cx="-226" cy="100" r="3.4"/><circle cx="-198" cy="-132" r="2.4"/><circle cx="-160" cy="194" r="2.2"/>
                              <circle cx="-117" cy="-232" r="3.1"/><circle cx="-74" cy="160" r="2.4"/><circle cx="-26" cy="-274" r="2.8"/>
                              <circle cx="48" cy="244" r="2.6"/><circle cx="82" cy="-192" r="3.2"/><circle cx="138" cy="174" r="2.1"/>
                              <circle cx="188" cy="-154" r="3.1"/><circle cx="218" cy="76" r="2.6"/><circle cx="255" cy="-34" r="2.2"/>
                              <circle cx="290" cy="50" r="2.8"/><circle cx="148" cy="-278" r="2.1"/><circle cx="-286" cy="-18" r="2.2"/>
                              <circle cx="-12" cy="88" r="1.8"/><circle cx="21" cy="-92" r="2.1"/><circle cx="-94" cy="18" r="1.8"/>
                              <circle cx="105" cy="25" r="1.8"/><circle cx="40" cy="202" r="2.1"/><circle cx="-178" cy="-56" r="2.3"/>
                            </g>
                          </g>
                          </svg>
                          <canvas class="constellation-galaxy-canvas" width="640" height="640"></canvas>
                        </div>
                        <span class="galaxy-caption">UN UNIVERSO EN MOVIMIENTO</span>
                      </div>
                      <div class="constellation-hero-copy">
                        <p class="eyebrow">ATLAS PERSONAL DE VISIONADO</p>
                        <div class="hero-year-row"><div class="year">
                    """);
                sb.Append(year);
                sb.Append("</div><div class=\"hero-user-name\">");
                sb.Append(displayName);
                sb.Append("""
                        </div></div>
                        <h1>Tu propio<br><em>universo.</em></h1>
                        <p class="intro">Un mapa de las historias que acompañaron tus días.</p>
                        <span class="hero-caption">CADA REPRODUCCIÓN DEJA SU HUELLA.</span>
                      </div>
                    </section>
                    """);
                break;

            case "hyperloop":
                sb.Append("<section class=\"hero hero-hyperloop\"><p class=\"eyebrow\">EL ARCA WRAPPED · RECAP ANUAL</p><div class=\"hero-year-row\"><div class=\"hyperloop-year\">");
                sb.Append(year);
                sb.Append("</div><div class=\"hero-user-name\">");
                sb.Append(displayName);
                sb.Append("""
                    </div></div>
                    <div class="hyperloop-hero-bottom">
                      <div class="hyperloop-hero-copy">
                        <h1>TODO LO QUE<br><em>TE HA MOVIDO.</em></h1>
                        <p class="intro">Un recorrido por las películas y series que dejaron huella.</p>
                      </div>
                      <div class="hyperloop-cassette" aria-hidden="true">
                        <svg viewBox="0 0 420 300" role="presentation">
                          <defs>
                            <linearGradient id="cassetteShell" x1="0" y1="0" x2="1" y2="1">
                              <stop stop-color="#ff2bd6"/><stop offset=".52" stop-color="#8f22ff"/><stop offset="1" stop-color="#b6ff00"/>
                            </linearGradient>
                            <linearGradient id="cassetteLabel" x1="0" y1="0" x2="1" y2="0">
                              <stop stop-color="#b6ff00"/><stop offset=".48" stop-color="#f8fff0"/><stop offset="1" stop-color="#ff2bd6"/>
                            </linearGradient>
                            <radialGradient id="cassetteReel">
                              <stop stop-color="#fffaff"/><stop offset=".25" stop-color="#b6ff00"/><stop offset=".55" stop-color="#ff2bd6"/><stop offset="1" stop-color="#16081f"/>
                            </radialGradient>
                          </defs>
                          <g transform="rotate(-5 210 150)">
                            <rect x="18" y="18" width="384" height="264" rx="22" fill="#12091b" stroke="url(#cassetteShell)" stroke-width="8"/>
                            <rect x="34" y="34" width="352" height="48" rx="8" fill="url(#cassetteLabel)"/>
                            <text x="52" y="54" fill="#17051b" font-size="10" font-weight="900" letter-spacing="2">EL ARCA WRAPPED</text>
                            <text x="52" y="72" fill="#17051b" font-size="13" font-weight="950" letter-spacing="3">SIDE A · PERSONAL MIX</text>
                            <rect x="38" y="94" width="344" height="112" rx="13" fill="#08010d" stroke="#fffaff" stroke-opacity=".42" stroke-width="2"/>
                            <path d="M92 150 C126 111 154 111 178 150 S232 190 260 150 S310 111 332 150" fill="none" stroke="#ff2bd6" stroke-width="4" stroke-linecap="round"/>
                            <g class="cassette-reel cassette-reel-left">
                              <circle cx="126" cy="150" r="36" fill="#1d1029" stroke="#b6ff00" stroke-width="3"/>
                              <circle cx="126" cy="150" r="22" fill="url(#cassetteReel)"/>
                              <circle cx="126" cy="150" r="7" fill="#100817"/>
                              <path d="M126 128 L126 172 M104 150 H148" stroke="#fffaff" stroke-opacity=".78" stroke-width="2"/>
                            </g>
                            <g class="cassette-reel cassette-reel-right">
                              <circle cx="294" cy="150" r="36" fill="#1d1029" stroke="#ff2bd6" stroke-width="3"/>
                              <circle cx="294" cy="150" r="22" fill="url(#cassetteReel)"/>
                              <circle cx="294" cy="150" r="7" fill="#100817"/>
                              <path d="M294 128 L294 172 M272 150 H316" stroke="#fffaff" stroke-opacity=".78" stroke-width="2"/>
                            </g>
                            <rect x="158" y="128" width="104" height="44" rx="6" fill="#27112f" stroke="#ff2bd6" stroke-width="2"/>
                            <path d="M173 138 H247 M173 148 H247 M173 158 H226" stroke="#b6ff00" stroke-width="3" stroke-linecap="round"/>
                            <path d="M64 224 H356" stroke="#b6ff00" stroke-opacity=".8" stroke-width="3"/>
                            <path d="M82 240 H338" stroke="#fffaff" stroke-opacity=".55" stroke-width="2" stroke-dasharray="4 7"/>
                            <g fill="#b6ff00"><circle cx="58" cy="252" r="5"/><circle cx="362" cy="252" r="5"/></g>
                            <g fill="#fffaff" opacity=".8"><circle cx="58" cy="62" r="3"/><circle cx="362" cy="62" r="3"/><circle cx="58" cy="224" r="3"/><circle cx="362" cy="224" r="3"/></g>
                          </g>
                        </svg>
                        <span class="hyperloop-cassette-caption">TU BANDA SONORA · 1980s EDITION</span>
                      </div>
                    </div>
                    <div class="hyperloop-spectrum" aria-hidden="true">
                    """);
                AppendHyperloopSpectrum(sb, report.Statistics.MonthlyActivity);
                sb.Append("</div></section>");
                break;

            default: // Neon: preserve its tested composition and styling.
                sb.Append("<section class=\"hero\"><p class=\"eyebrow\">Tu año en Jellyfin</p><div class=\"hero-year-row\"><div class=\"year\">");
                sb.Append(year);
                sb.Append("</div><div class=\"hero-user-name\">");
                sb.Append(displayName);
                sb.Append("""
                    </div></div>
                    <div class="neon-hero-ship" aria-hidden="true">
                      <div class="neon-ship-stage">
                        <svg class="neon-ship-fallback" viewBox="0 0 640 480" focusable="false" aria-hidden="true">
                          <defs>
                            <linearGradient id="fallbackShipLine" x1="0" y1="0" x2="1" y2="1"><stop stop-color="#f4ffff"/><stop offset=".48" stop-color="#63f4ff"/><stop offset="1" stop-color="#ff4db8"/></linearGradient>
                            <radialGradient id="fallbackShipEngine"><stop stop-color="#fff"/><stop offset=".35" stop-color="#63f4ff" stop-opacity=".9"/><stop offset="1" stop-color="#63f4ff" stop-opacity="0"/></radialGradient>
                          </defs>
                          <g fill="none" stroke="url(#fallbackShipLine)" stroke-linecap="round" stroke-linejoin="round" stroke-width="3">
                            <path d="M320 38 L365 188 L548 306 L480 347 L374 298 L320 438 L266 298 L160 347 L92 306 L275 188 Z"/>
                            <path d="M320 38 L320 438 M275 188 L365 188 M266 298 L374 298"/>
                            <path d="M275 188 L220 286 L144 318 M365 188 L420 286 L496 318"/>
                            <path d="M220 286 L266 298 M420 286 L374 298"/>
                            <path d="M293 152 L320 92 L347 152 L338 205 L302 205 Z"/>
                            <path d="M293 152 L247 232 L275 256 M347 152 L393 232 L365 256"/>
                            <path d="M266 298 L235 370 L276 350 M374 298 L405 370 L364 350"/>
                            <path d="M160 347 L118 374 L92 306 M480 347 L522 374 L548 306"/>
                          </g>
                          <ellipse class="ship-engine-glow" cx="320" cy="396" rx="33" ry="25" fill="url(#fallbackShipEngine)"/>
                          <g fill="#d9fbff"><circle cx="320" cy="39" r="5"/><circle cx="160" cy="347" r="4"/><circle cx="480" cy="347" r="4"/></g>
                        </svg>
                        <canvas class="neon-ship-canvas"></canvas>
                      </div>
                    </div>
                    <h1>Un año de<br><em>historias.</em></h1><p class="intro">Un recorrido personal por las historias que marcaron tu año.</p></section>
                    """);
                break;
        }
    }

    public static void AppendMonthlyChart(StringBuilder sb, IReadOnlyList<MonthlyActivity> monthlyActivity, string preset, string chartIdSuffix = "story")
    {
        var months = monthlyActivity.OrderBy(item => item.Month).ToArray();
        if (months.Length == 0)
        {
            sb.Append("<p class=\"muted\">No hay datos mensuales para representar.</p>");
            return;
        }

        var maximum = Math.Max(1, months.Max(item => item.MinutesWatched));
        switch (preset)
        {
            case "aura":
                AppendAuraRadial(sb, months, maximum, chartIdSuffix);
                break;
            case "constellation":
                AppendConstellationTimeline(sb, months, maximum, chartIdSuffix);
                break;
            case "hyperloop":
                AppendHyperloopWaveform(sb, months, maximum, chartIdSuffix);
                break;
            default:
                AppendNeonBars(sb, months, maximum);
                break;
        }
    }

    public static void AppendGenres(StringBuilder sb, IReadOnlyList<GenreActivity> genres, string preset)
    {
        if (preset == "constellation" && genres.Count > 0)
        {
            AppendConstellationGenres(sb, genres);
            return;
        }

        sb.Append("<section class=\"story\"><p class=\"kicker\">05 / Tus géneros</p><h2>Lo que más te gusta ver.</h2><p class=\"muted\">Ordenados por minutos de visionado acumulados. Se utilizan los géneros asignados en Jellyfin; un mismo título puede sumar en varios géneros.</p>");
        if (genres.Count == 0)
        {
            sb.Append("<p class=\"muted\">No hay etiquetas de género disponibles en la biblioteca para este periodo.</p></section>");
            return;
        }

        var maximum = Math.Max(1, genres.Max(item => item.MinutesWatched));
        sb.Append("<div class=\"insight-bars\">");
        foreach (var item in genres)
        {
            var width = Math.Clamp(item.MinutesWatched / maximum * 100, 0, 100).ToString("0.0", CultureInfo.InvariantCulture);
            var titles = item.Titles ?? Array.Empty<string>();
            sb.Append("<details class=\"genre-activity-details\"><summary><div class=\"insight-row\"><div class=\"insight-label\"><strong>");
            sb.Append(E(item.Genre));
            sb.Append("</strong><small>");
            sb.Append(item.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(" registros · ");
            sb.Append(FormatMinutes(item.MinutesWatched));
            sb.Append(" · ");
            sb.Append(titles.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(titles.Count == 1 ? " título" : " títulos");
            sb.Append("</small></div><div class=\"insight-track\"><div class=\"insight-fill\" style=\"width:");
            sb.Append(width);
            sb.Append("%\"></div></div></div></summary><ul class=\"genre-title-list\">");
            if (titles.Count == 0)
            {
                sb.Append("<li class=\"genre-title-empty\">No hay títulos asociados.</li>");
            }
            else
            {
                foreach (var title in titles)
                {
                    sb.Append("<li>");
                    sb.Append(E(title));
                    sb.Append("</li>");
                }
            }
            sb.Append("</ul></details>");
        }
        sb.Append("</div><p class=\"muted\">Si echas en falta una etiqueta como «Bélico», revisa los géneros de las fichas correspondientes en Jellyfin: el informe no inventa etiquetas que no estén asignadas en el catálogo.</p></section>");
    }

    private static void AppendHyperloopSpectrum(StringBuilder sb, IReadOnlyList<MonthlyActivity> monthlyActivity)
    {
        var months = monthlyActivity.OrderBy(item => item.Month).ToArray();
        var maximum = Math.Max(1, months.Length == 0 ? 0 : months.Max(item => item.MinutesWatched));
        foreach (var month in months)
        {
            var strength = Math.Clamp(month.MinutesWatched / maximum, 0, 1);
            var height = 14 + (strength * 86);
            sb.Append("<i style=\"--h:"); sb.Append(N(height)); sb.Append("%\"></i>");
        }
    }

    private static void AppendNeonBars(StringBuilder sb, IReadOnlyList<MonthlyActivity> months, double maximum)
    {
        sb.Append("<div class=\"bars\">");
        foreach (var month in months)
        {
            var height = Math.Clamp(month.MinutesWatched / maximum * 100, 0, 100).ToString("0.0", CultureInfo.InvariantCulture);
            sb.Append("<div class=\"barwrap\" data-month-item tabindex=\"0\" role=\"img\" aria-label=\"");
            sb.Append(E(CultureInfo.GetCultureInfo("es-ES"), "{0}: {1} minutos de visionado", MonthName(month.Month), Math.Round(month.MinutesWatched)));
            sb.Append("\"><div class=\"bar\" style=\"height:");
            sb.Append(height);
            sb.Append("%\" title=\"");
            sb.Append(E(CultureInfo.InvariantCulture, "{0}: {1} min", MonthName(month.Month), Math.Round(month.MinutesWatched)));
            sb.Append("\"></div><small>");
            sb.Append(MonthShort(month.Month));
            sb.Append("</small></div>");
        }
        sb.Append("</div>");
    }

    private static void AppendAuraRadial(StringBuilder sb, IReadOnlyList<MonthlyActivity> months, double maximum, string chartIdSuffix)
    {
        const double center = 210;
        const double innerRadius = 62;
        const double maxRadius = 142;
        sb.Append($"<svg class=\"monthly-radial\" width=\"420\" height=\"350\" viewBox=\"0 0 420 350\" role=\"img\" aria-label=\"Actividad mensual en gráfico radial\"><defs><radialGradient id=\"auraRadialCore-{chartIdSuffix}\"><stop stop-color=\"#ffb39e\" stop-opacity=\".28\"/><stop offset=\"1\" stop-color=\"#ffb39e\" stop-opacity=\"0\"/></radialGradient></defs><circle cx=\"210\" cy=\"166\" r=\"144\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\".08\" stroke-dasharray=\"2 7\"/><circle cx=\"210\" cy=\"166\" r=\"105\" fill=\"none\" stroke=\"#ffffff\" stroke-opacity=\".08\"/><circle cx=\"210\" cy=\"166\" r=\"62\" fill=\"url(#auraRadialCore-{chartIdSuffix})\"/>");
        for (var index = 0; index < months.Count; index++)
        {
            var angle = (-Math.PI / 2) + (index * Math.PI * 2 / months.Count);
            var radius = innerRadius + (Math.Clamp(months[index].MinutesWatched / maximum, 0, 1) * (maxRadius - innerRadius));
            var x1 = center + Math.Cos(angle) * innerRadius;
            var y1 = 166 + Math.Sin(angle) * innerRadius;
            var x2 = center + Math.Cos(angle) * radius;
            var y2 = 166 + Math.Sin(angle) * radius;
            var labelX = center + Math.Cos(angle) * 158;
            var labelY = 166 + Math.Sin(angle) * 158 + 4;
            sb.Append("<g class=\"radial-month-item\" data-month-item tabindex=\"0\" aria-label=\"");
            sb.Append(E(CultureInfo.GetCultureInfo("es-ES"), "{0}: {1} minutos de visionado", MonthName(months[index].Month), Math.Round(months[index].MinutesWatched)));
            sb.Append("\"><line class=\"radial-month-line\" x1=\""); sb.Append(N(x1)); sb.Append("\" y1=\""); sb.Append(N(y1));
            sb.Append("\" x2=\""); sb.Append(N(x2)); sb.Append("\" y2=\""); sb.Append(N(y2));
            sb.Append("\" stroke=\""); sb.Append(RadialColors[index % RadialColors.Length]); sb.Append("\" stroke-width=\"10\" stroke-linecap=\"round\"/>");
            sb.Append("<circle class=\"radial-month-point\" cx=\""); sb.Append(N(x2)); sb.Append("\" cy=\""); sb.Append(N(y2)); sb.Append("\" r=\"4\" fill=\"#fff2ed\"/>");
            sb.Append("<text x=\""); sb.Append(N(labelX)); sb.Append("\" y=\""); sb.Append(N(labelY)); sb.Append("\" class=\"radial-month\">"); sb.Append(MonthShort(months[index].Month)); sb.Append("</text></g>");
        }
        sb.Append("<text x=\"210\" y=\"158\" class=\"radial-total\">12</text><text x=\"210\" y=\"181\" class=\"radial-caption\">MESES</text></svg><p class=\"chart-note\">Cada radio representa un mes. La longitud muestra sus minutos acumulados de visionado.</p>");
    }

    private static void AppendConstellationTimeline(StringBuilder sb, IReadOnlyList<MonthlyActivity> months, double maximum, string chartIdSuffix)
    {
        var points = new StringBuilder();
        var coordinates = new List<(double X, double Y, double Radius)>();
        for (var index = 0; index < months.Count; index++)
        {
            var x = 42 + (index * 816d / Math.Max(1, months.Count - 1));
            var strength = Math.Clamp(months[index].MinutesWatched / maximum, 0, 1);
            var y = 220 - (strength * 160);
            var radius = 3.5 + (strength * 7.5);
            coordinates.Add((x, y, radius));
            if (index > 0) points.Append(' ');
            points.Append(N(x)).Append(',').Append(N(y));
        }

        sb.Append($"<svg class=\"monthly-constellation\" width=\"900\" height=\"300\" viewBox=\"0 0 900 300\" role=\"img\" aria-label=\"Mapa estelar de actividad mensual\"><defs><linearGradient id=\"constellationPath-{chartIdSuffix}\"><stop stop-color=\"#6c9bcf\"/><stop offset=\".5\" stop-color=\"#b5e5ff\"/><stop offset=\"1\" stop-color=\"#d6c6ff\"/></linearGradient><filter id=\"constellationGlow-{chartIdSuffix}\"><feGaussianBlur stdDeviation=\"5\"/></filter></defs><path d=\"M35 238 H865\" stroke=\"#9ac9e9\" stroke-opacity=\".16\" stroke-dasharray=\"3 8\"/>");
        sb.Append("<polyline points=\""); sb.Append(points); sb.Append($"\" fill=\"none\" stroke=\"url(#constellationPath-{chartIdSuffix})\" stroke-width=\"2.5\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/>");
        for (var index = 0; index < coordinates.Count; index++)
        {
            var point = coordinates[index];
            sb.Append("<g class=\"constellation-month-item\" data-month-item tabindex=\"0\" aria-label=\"");
            sb.Append(E(CultureInfo.GetCultureInfo("es-ES"), "{0}: {1} minutos de visionado", MonthName(months[index].Month), Math.Round(months[index].MinutesWatched)));
            sb.Append("\"><circle class=\"constellation-month-glow\" cx=\""); sb.Append(N(point.X)); sb.Append("\" cy=\""); sb.Append(N(point.Y)); sb.Append("\" r=\""); sb.Append(N(point.Radius * 2.8)); sb.Append($"px\" fill=\"#8acbf3\" opacity=\".17\" filter=\"url(#constellationGlow-{chartIdSuffix})\"/>");
            sb.Append("<circle class=\"constellation-month-star\" cx=\""); sb.Append(N(point.X)); sb.Append("\" cy=\""); sb.Append(N(point.Y)); sb.Append("\" r=\""); sb.Append(N(point.Radius)); sb.Append("\" fill=\"#d9f3ff\" stroke=\"#7fc9f4\" stroke-width=\"2\"/>");
            sb.Append("<circle class=\"constellation-month-focus\" cx=\""); sb.Append(N(point.X)); sb.Append("\" cy=\""); sb.Append(N(point.Y)); sb.Append("\" r=\""); sb.Append(N(point.Radius + 7)); sb.Append("\" fill=\"none\" stroke=\"#d9f3ff\" stroke-opacity=\"0\" stroke-width=\"2\"/>");
            sb.Append("<text x=\""); sb.Append(N(point.X)); sb.Append("\" y=\"266\" class=\"constellation-month-label\">"); sb.Append(MonthShort(months[index].Month)); sb.Append("</text></g>");
        }
        sb.Append("</svg><p class=\"chart-note\">Cada estrella es un mes. Su altura y tamaño reflejan el tiempo de visionado registrado.</p>");
    }

    private static void AppendHyperloopWaveform(StringBuilder sb, IReadOnlyList<MonthlyActivity> months, double maximum, string chartIdSuffix)
    {
        var step = 900d / months.Count;
        sb.Append($"<svg class=\"monthly-waveform\" width=\"960\" height=\"280\" viewBox=\"0 0 960 280\" role=\"img\" aria-label=\"Ondas de actividad mensual\"><defs><linearGradient id=\"hyperloopBars-{chartIdSuffix}\" x1=\"0\" y1=\"0\" x2=\"0\" y2=\"1\"><stop stop-color=\"#67ead8\"/><stop offset=\".55\" stop-color=\"#61aee1\"/><stop offset=\"1\" stop-color=\"#ff8767\"/></linearGradient><linearGradient id=\"hyperloopWave-{chartIdSuffix}\"><stop stop-color=\"#57d9ce\" stop-opacity=\".05\"/><stop offset=\".5\" stop-color=\"#6bb8e2\" stop-opacity=\".18\"/><stop offset=\"1\" stop-color=\"#ff8767\" stop-opacity=\".04\"/></linearGradient></defs><path d=\"M20 212 C150 115 240 255 360 174 S570 115 700 190 S850 240 940 130 L940 250 L20 250Z\" fill=\"url(#hyperloopWave-{chartIdSuffix})\"/>");
        for (var index = 0; index < months.Count; index++)
        {
            var strength = Math.Clamp(months[index].MinutesWatched / maximum, 0, 1);
            var height = 16 + (strength * 160);
            var x = 30 + (index * step);
            var width = Math.Max(12, step * .56);
            var y = 210 - height;
            sb.Append("<g class=\"wave-month-item\" data-month-item tabindex=\"0\" aria-label=\"");
            sb.Append(E(CultureInfo.GetCultureInfo("es-ES"), "{0}: {1} minutos de visionado", MonthName(months[index].Month), Math.Round(months[index].MinutesWatched)));
            sb.Append("\"><rect class=\"wave-bar\" x=\""); sb.Append(N(x)); sb.Append("\" y=\""); sb.Append(N(y));
            sb.Append("\" width=\""); sb.Append(N(width)); sb.Append("\" height=\""); sb.Append(N(height));
            sb.Append("\" rx=\""); sb.Append(N(width / 2)); sb.Append($"px\" fill=\"url(#hyperloopBars-{chartIdSuffix})\" opacity=\""); sb.Append(N(.58 + (strength * .42))); sb.Append("\"/>");
            sb.Append("<text x=\""); sb.Append(N(x + (width / 2))); sb.Append("\" y=\"246\" class=\"wave-month-label\">"); sb.Append(MonthShort(months[index].Month)); sb.Append("</text></g>");
        }
        sb.Append("<path d=\"M20 218 H940\" stroke=\"#9bd5dd\" stroke-opacity=\".22\" stroke-width=\"1\" stroke-dasharray=\"4 7\"/></svg><p class=\"chart-note\">La onda traduce el ritmo del año: cada pulso corresponde a un mes.</p>");
    }

    private static void AppendConstellationGenres(StringBuilder sb, IReadOnlyList<GenreActivity> genres)
    {
        var maximum = Math.Max(1, genres.Max(item => item.MinutesWatched));
        sb.Append("<section class=\"story constellation-genre-story\"><p class=\"kicker\">05 / Mapa de afinidades</p><h2>Los mundos que más visitaste.</h2><p class=\"muted\">Cada punto representa un género de tu biblioteca. Pulsa un género para descubrir todos los títulos asociados.</p><div class=\"constellation-genre-map\"><svg class=\"genre-constellation-lines\" viewBox=\"0 0 900 420\" preserveAspectRatio=\"none\" aria-hidden=\"true\"><path d=\"M60 330 L210 110 L360 280 L510 80 L690 230 L840 100 M210 110 L510 80 L840 100 M60 330 L360 280 L690 230\" fill=\"none\" stroke=\"#84c8ed\" stroke-opacity=\".24\" stroke-width=\"1.5\"/><circle cx=\"510\" cy=\"80\" r=\"32\" fill=\"#8bdcff\" fill-opacity=\".06\"/></svg><div class=\"constellation-genre-nodes\">");
        foreach (var item in genres)
        {
            var share = Math.Clamp(item.MinutesWatched / maximum, 0, 1);
            var starSize = 10 + (share * 25);
            var titles = item.Titles ?? Array.Empty<string>();
            sb.Append("<article class=\"constellation-genre-node\" style=\"--star-size:");
            sb.Append(N(starSize));
            sb.Append("px\"><details class=\"constellation-genre-details\"><summary><span class=\"genre-star\" aria-hidden=\"true\"></span><span class=\"genre-node-copy\"><strong>");
            sb.Append(E(item.Genre));
            sb.Append("</strong><small>");
            sb.Append(FormatMinutes(item.MinutesWatched));
            sb.Append(" · ");
            sb.Append(item.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(item.Plays == 1 ? " registro" : " registros");
            sb.Append(" · ");
            sb.Append(titles.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(titles.Count == 1 ? " título" : " títulos");
            sb.Append("</small></span></summary><ul class=\"genre-title-list\">");
            if (titles.Count == 0)
            {
                sb.Append("<li class=\"genre-title-empty\">No hay títulos asociados.</li>");
            }
            else
            {
                foreach (var title in titles)
                {
                    sb.Append("<li>");
                    sb.Append(E(title));
                    sb.Append("</li>");
                }
            }
            sb.Append("</ul></details></article>");
        }
        sb.Append("</div></div><p class=\"muted\">Si echas en falta una etiqueta como «Bélico», revisa los géneros asignados a las fichas correspondientes en Jellyfin.</p></section>");
    }

    private static string MonthName(int month) => CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetMonthName(month);
    private static string MonthShort(int month) => CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetAbbreviatedMonthName(month).ToUpperInvariant();
    private static string FormatMinutes(double minutes) => minutes < 60
        ? Math.Round(minutes).ToString("N0", CultureInfo.InvariantCulture) + " min"
        : $"{(int)(minutes / 60)} h {Math.Round(minutes % 60):N0} min";
    private static string N(double value) => value.ToString("0.##", CultureInfo.InvariantCulture);
    private static string E(string value) => WebUtility.HtmlEncode(value);
    private static string E(IFormatProvider provider, string format, params object[] args) =>
        WebUtility.HtmlEncode(string.Format(provider, format, args));
}
