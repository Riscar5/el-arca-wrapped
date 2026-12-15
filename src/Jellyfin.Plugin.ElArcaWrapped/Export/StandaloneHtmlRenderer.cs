using System.Globalization;
using System.Net;
using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;

namespace Jellyfin.Plugin.ElArcaWrapped.Export;

/// <summary>Renders a responsive, self-contained annual recap without external assets.</summary>
public sealed class StandaloneHtmlRenderer
{
    public string Render(WrappedReportData report, string? serverLogoDataUri = null, string? preset = null)
    {
        ArgumentNullException.ThrowIfNull(report);
        var stats = report.Statistics;
        var selectedPreset = NormalizePreset(preset);
        var safeServerLogo = ValidateServerLogoDataUri(serverLogoDataUri);
        var sb = new StringBuilder();
        sb.Append("<!doctype html><html lang=\"es\"><head><meta charset=\"utf-8\"><meta name=\"viewport\" content=\"width=device-width,initial-scale=1\"><meta name=\"theme-color\" content=\"#101014\"><title>El Arca Wrapped ");
        sb.Append(report.Year.ToString(CultureInfo.InvariantCulture));
        sb.Append("</title><style>");
        sb.Append(Css);
        sb.Append(MotionCss);
        sb.Append(GetPresetCss(selectedPreset));
        sb.Append(GetIdentityFontCss(selectedPreset));
        sb.Append(GetIdentityLayoutCss(selectedPreset));
        sb.Append(GetStoryCss());
        sb.Append(EnhancementCss);
        sb.Append("</style></head><body class=\"theme-");
        sb.Append(selectedPreset);
        sb.Append("\">");
        ThemeCompositionRenderer.AppendBackdrop(sb, selectedPreset);
        sb.Append("<main class=\"wrap\">");
        StoryHtmlRenderer.Append(sb, report, selectedPreset, safeServerLogo);
        sb.Append("<details open class=\"full-report-access\" data-full-report><summary>Ver informe detallado</summary><a class=\"story-return-button\" href=\"#story-experience\" data-story-back>← Volver a las historias</a><section class=\"full-report\" id=\"full-report\" aria-labelledby=\"full-report-title\"><div class=\"full-report-heading\"><p class=\"kicker\">INFORME COMPLETO</p><h2 id=\"full-report-title\">Todos los detalles de tu año.</h2><p class=\"muted\">Consulta las estadísticas, el calendario y las clasificaciones completas.</p></div>");
        RenderProfile(sb, stats.ViewingProfile);
        RenderFormatSplit(sb, stats);
        sb.Append("<section class=\"story\"><p class=\"kicker\">01 / Tu ritmo</p><h2>Así transcurrió tu año.</h2><div class=\"chart theme-monthly-chart\">");
        ThemeCompositionRenderer.AppendMonthlyChart(sb, stats.MonthlyActivity, selectedPreset, "report");
        sb.Append("</div><p class=\"muted\">Meses con actividad registrada: <strong>");
        sb.Append(stats.MonthsWithActivity.ToString(CultureInfo.InvariantCulture));
        sb.Append(" de 12</strong>. El periodo de captura puede ser incompleto.");
        if (stats.PeakMonth is { } peakMonth)
        {
            sb.Append(" Mes con más minutos registrados: <strong>");
            sb.Append(E(MonthName(peakMonth)));
            sb.Append("</strong>.");
        }
        sb.Append("</p></section>");
        RenderCalendar(sb, stats);
        RenderRank(
            sb,
            "02 / Tus películas",
            "Películas más vistas",
            stats.TopMovies,
            "No hay películas con minutos de visionado registrados en este periodo.",
            "Ordenadas de mayor a menor por tiempo total acumulado en Jellystat. Los visionados equivalentes comparan los minutos registrados con la duración oficial de cada película en Jellyfin; son una estimación, no una confirmación de sesiones completas.");
        RenderRank(sb, "03 / Tus series", "Series con más tiempo de visionado registrado", stats.TopSeries);
        sb.Append("<section class=\"story\"><p class=\"kicker\">04 / Tus marcas</p><h2>Algunos datos que destacan.</h2><div class=\"tiles\">");
        Tile(sb, FormatMinutes(stats.LongestPlayMinutes), "Registro con más minutos", stats.LongestPlayItemName);
        Tile(sb, stats.LongestStreakDays.ToString(CultureInfo.InvariantCulture) + " días", "Tu racha más larga", null);
        Tile(sb, stats.CompletionRatePercent.ToString("0", CultureInfo.InvariantCulture) + "%", "Reproducciones con al menos el 90 % de la duración registrada (estimación)", null);
        Tile(sb, FormatMinutes(stats.LongestViewingDayMinutes), "Tu día con más minutos registrados", stats.LongestViewingDayDateUtc?.ToString("dd MMM", CultureInfo.GetCultureInfo("es-ES")));
        Tile(sb, stats.UniqueEpisodes.ToString("N0", CultureInfo.InvariantCulture), "Capítulos distintos", null);
        Tile(sb, stats.UniqueSeries.ToString("N0", CultureInfo.InvariantCulture), "Series distintas", null);
        Tile(sb, stats.GenreDiversityCount.ToString("N0", CultureInfo.InvariantCulture), "Géneros identificados", null);
        sb.Append("</div>");
        if (stats.MostActiveDayDateUtc is { } activeDay)
        {
            sb.Append("<p class=\"muted\">Día con más registros: <strong>");
            sb.Append(E(activeDay.ToString("dd MMM yyyy", CultureInfo.GetCultureInfo("es-ES"))));
            sb.Append("</strong> (");
            sb.Append(stats.MostActiveDayPlays.ToString(CultureInfo.InvariantCulture));
            sb.Append(" registros).</p>");
        }
        sb.Append("</section>");
        ThemeCompositionRenderer.AppendGenres(sb, stats.TopGenres, selectedPreset);
        RenderDecades(sb, stats.MovieDecades);
        RenderInsightBars(sb, "07 / Tu horario UTC", "Horas UTC de inicio estimadas de los registros", stats.HourlyActivityUtc.Select(item => ($"{item.HourUtc:00}:00", item.MinutesWatched, item.Plays)).Where(item => item.Plays > 0).OrderByDescending(item => item.Plays).Take(8));
        RenderInsightBars(sb, "08 / Tus días UTC", "Días UTC con más minutos registrados", stats.WeekdayActivityUtc.Select(item => (DayName(item.Day), item.MinutesWatched, item.Plays)));
        sb.Append("</section></details>");
        sb.Append("<footer>");
        var productLogo = GetProductLogoDataUri();
        if (productLogo is not null)
        {
            sb.Append("<img class=\"product-logo\" alt=\"El Arca Wrapped\" src=\"");
            sb.Append(productLogo);
            sb.Append("\" />");
        }
        sb.Append("<small>Generated with El Arca Wrapped. All rights reserved 2027.</small></footer></main>");
        var motionScript = GetMotionScript(selectedPreset);
        if (!string.IsNullOrEmpty(motionScript))
        {
            sb.Append("<script>");
            sb.Append(motionScript);
            sb.Append("</script>");
        }
        sb.Append("</body></html>");
        return sb.ToString();
    }


    private static string GetMotionScript(string preset)
    {
        var sb = new StringBuilder();
        AppendMotionResource(sb, "StoryNavigation.js");
        AppendMotionResource(sb, "MonthlyChartInteraction.js");
        AppendMotionResource(sb, "MotionVisibility.js");
        if (preset == "constellation")
        {
            AppendMotionResource(sb, "MilkyWay.js");
        }
        else if (preset == "neon")
        {
            AppendMotionResource(sb, "Starfighter.js");
        }

        return sb.ToString();
    }

    private static void AppendMotionResource(StringBuilder sb, string fileName)
    {
        var resourceName = $"Jellyfin.Plugin.ElArcaWrapped.Assets.Animations.{fileName}";
        using var stream = typeof(StandaloneHtmlRenderer).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null || stream.Length <= 0 || stream.Length > 64 * 1024)
        {
            return;
        }

        using var reader = new StreamReader(stream, Encoding.UTF8);
        sb.Append(reader.ReadToEnd());
        sb.Append('\n');
    }

    private const string EnhancementCss = """
      .hero-year-row,.hero h1{transform:none!important;transform-style:flat!important;transition:none!important;will-change:auto!important}
      .hero-year-row::after{content:none!important}
      """;

    private static string GetStoryCss()
    {
        const string resourceName = "Jellyfin.Plugin.ElArcaWrapped.Assets.Themes.story.css";
        using var stream = typeof(StandaloneHtmlRenderer).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null || stream.Length <= 0 || stream.Length > 64 * 1024)
        {
            return string.Empty;
        }

        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string NormalizePreset(string? preset)
    {
        return preset?.Trim().ToLowerInvariant() switch
        {
            "neon" => "neon",
            "aura" or "hollywood" => "aura",
            "constellation" or "editorial" => "constellation",
            "hyperloop" or "retro-cinema" => "hyperloop",
            _ => "aura"
        };
    }

    private static string GetPresetCss(string preset)
    {
        var resourceName = $"Jellyfin.Plugin.ElArcaWrapped.Assets.Themes.{preset}.css";
        using var stream = typeof(StandaloneHtmlRenderer).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null || stream.Length <= 0 || stream.Length > 64 * 1024)
        {
            return string.Empty;
        }

        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    private static string GetIdentityFontCss(string preset)
    {
        var (resourceName, fontFamily, fontWeight) = preset switch
        {
            "neon" => ("Jellyfin.Plugin.ElArcaWrapped.Assets.Fonts.CaveatBrush-Regular.ttf", "ArcaCaveatBrush", "400"),
            "aura" => ("Jellyfin.Plugin.ElArcaWrapped.Assets.Fonts.DancingScript-Variable.ttf", "ArcaDancingScript", "400 700"),
            "constellation" => ("Jellyfin.Plugin.ElArcaWrapped.Assets.Fonts.Knewave-Regular.ttf", "ArcaKnewave", "400"),
            "hyperloop" => ("Jellyfin.Plugin.ElArcaWrapped.Assets.Fonts.SpaceGrotesk-Variable.ttf", "ArcaSpaceGrotesk", "400 700"),
            _ => (null, null, null)
        };

        if (resourceName is null || fontFamily is null || fontWeight is null)
        {
            return string.Empty;
        }

        using var stream = typeof(StandaloneHtmlRenderer).Assembly.GetManifestResourceStream(resourceName);
        if (stream is null || stream.Length <= 0 || stream.Length > 1024 * 1024)
        {
            return string.Empty;
        }

        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        var fontData = Convert.ToBase64String(memory.ToArray());

        const string cssTemplate = """
            @font-face{font-family:'__FONT_FAMILY__';src:url(data:font/ttf;base64,__FONT_BASE64__) format('truetype');font-style:normal;font-weight:__FONT_WEIGHT__;font-display:swap}
            """;
        return cssTemplate
            .Replace("__FONT_FAMILY__", fontFamily, StringComparison.Ordinal)
            .Replace("__FONT_BASE64__", fontData, StringComparison.Ordinal)
            .Replace("__FONT_WEIGHT__", fontWeight, StringComparison.Ordinal);
    }

    private static string GetIdentityLayoutCss(string preset)
    {
        const string shared = """
            .hero-year-row{position:relative;display:inline-block;vertical-align:top;width:max-content;max-width:100%;min-width:0;margin:18px 0 clamp(4rem,6.8vw,5.9rem)}
            .hero-year-row>.year,.hero-year-row>.hyperloop-year{display:block;width:max-content;min-width:0;max-width:none;margin:0;padding-right:.16em;overflow:visible;white-space:nowrap}
            body.theme-neon .hero-year-row>.hero-user-name,
            body.theme-aura .hero-year-row>.hero-user-name,
            body.theme-constellation .hero-year-row>.hero-user-name,
            body.theme-hyperloop .hero-year-row>.hero-user-name{position:absolute;left:0;top:calc(100% + clamp(2px,.6vw,8px));display:block;min-width:0;max-width:100%;width:max-content;margin:0;text-align:left;overflow-wrap:anywhere;font-family:'Cyber Brush','ArcaCaveatBrush','ArcaDancingScript','ArcaKnewave','ArcaSpaceGrotesk',cursive;font-style:normal;font-weight:400;line-height:1.04;letter-spacing:0;border:0;padding:0}
            @media(max-width:680px){.hero-year-row{margin:12px 0 clamp(3rem,7vw,3.6rem)}body.theme-neon .hero-year-row>.hero-user-name,body.theme-aura .hero-year-row>.hero-user-name,body.theme-constellation .hero-year-row>.hero-user-name,body.theme-hyperloop .hero-year-row>.hero-user-name{top:calc(100% + 2px)}}
            """;

        var presetRules = preset switch
        {
            "neon" => """
                body.theme-neon .hero-year-row>.year{margin:0}
                body.theme-neon .hero-year-row .hero-user-name{font-size:clamp(2.7rem,5.88vw,4.38rem)}
                @media(max-width:680px){body.theme-neon .hero-year-row>.year{font-size:clamp(3.5rem,15vw,5.8rem);letter-spacing:-.08em;line-height:.95}body.theme-neon .hero-year-row .hero-user-name{font-size:clamp(1.65rem,6.1vw,2.5rem);max-width:58%}}
                """,
            "aura" => """
                body.theme-aura .hero-year-row>.year{margin:0}
                body.theme-aura .hero-year-row .hero-user-name{font-size:clamp(2.64rem,5.76vw,4.56rem)}
                @media(max-width:680px){body.theme-aura .hero-year-row>.year{font-size:clamp(3.5rem,15vw,5.8rem);letter-spacing:-.08em;line-height:.95}body.theme-aura .hero-year-row .hero-user-name{font-size:clamp(1.7rem,6.2vw,2.65rem);max-width:58%}}
                """,
            "constellation" => """
                body.theme-constellation .hero-year-row>.year{margin:0}
                body.theme-constellation .hero-year-row .hero-user-name{font-size:clamp(2.4rem,5.16vw,3.9rem);color:#e3f5ff;text-shadow:0 0 28px rgba(139,210,255,.2)}
                @media(max-width:680px){body.theme-constellation .hero-year-row>.year{font-size:clamp(3.5rem,15vw,5.8rem);letter-spacing:-.08em;line-height:.95}body.theme-constellation .hero-year-row .hero-user-name{font-size:clamp(1.7rem,6.2vw,2.65rem);max-width:58%}}
                """,
            _ => """
                body.theme-hyperloop .hero-year-row>.hyperloop-year{margin:0}
                body.theme-hyperloop .hero-year-row .hero-user-name{font-size:clamp(2.34rem,5.64vw,4.02rem)}
                @media(max-width:680px){body.theme-hyperloop .hero-year-row>.hyperloop-year{font-size:clamp(3.8rem,16vw,5.9rem);letter-spacing:-.1em;line-height:.95}body.theme-hyperloop .hero-year-row .hero-user-name{font-size:clamp(1.65rem,6vw,2.5rem);max-width:58%}}
                """
        };

        return shared + presetRules;
    }

    private static string? ValidateServerLogoDataUri(string? value)
    {
        const string prefix = "data:image/png;base64,";
        const int maxEncodedLength = 700_000;
        const int maxBytes = 512 * 1024;
        ReadOnlySpan<byte> pngSignature = [137, 80, 78, 71, 13, 10, 26, 10];

        if (string.IsNullOrWhiteSpace(value)
            || value.Length > maxEncodedLength
            || !value.StartsWith(prefix, StringComparison.Ordinal))
        {
            return null;
        }

        try
        {
            var bytes = Convert.FromBase64String(value[prefix.Length..]);
            return bytes.Length > 0
                && bytes.Length <= maxBytes
                && bytes.AsSpan().StartsWith(pngSignature)
                    ? prefix + Convert.ToBase64String(bytes)
                    : null;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static string? GetProductLogoDataUri()
    {
        const int chunkCount = 6;
        const int maxBase64Characters = 32 * 1024;
        const int maxLogoBytes = 24 * 1024;
        var assembly = typeof(StandaloneHtmlRenderer).Assembly;
        var base64 = new StringBuilder(28 * 1024);

        // The transparent footer mark is stored as small text resources so the project
        // does not need a binary upload step. It remains embedded and works offline.
        for (var index = 1; index <= chunkCount; index++)
        {
            var resourceName = $"Jellyfin.Plugin.ElArcaWrapped.Assets.FooterLogo.footer-logo-{index:00}.b64";
            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null || stream.Length <= 0 || stream.Length > 5 * 1024)
            {
                return null;
            }

            using var reader = new StreamReader(stream, Encoding.ASCII);
            var chunk = reader.ReadToEnd();
            if (chunk.Length > 5 * 1024 || chunk.Any(char.IsWhiteSpace))
            {
                return null;
            }

            base64.Append(chunk);
            if (base64.Length > maxBase64Characters)
            {
                return null;
            }
        }

        try
        {
            var encoded = base64.ToString();
            var bytes = Convert.FromBase64String(encoded);
            if (bytes.Length <= 0
                || bytes.Length > maxLogoBytes
                || bytes.Length < 12
                || Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF"
                || Encoding.ASCII.GetString(bytes, 8, 4) != "WEBP")
            {
                return null;
            }

            return "data:image/webp;base64," + encoded;
        }
        catch (FormatException)
        {
            return null;
        }
    }

    private static void RenderProfile(StringBuilder sb, ViewingProfile profile)
    {
        sb.Append("<section class=\"story profile\"><p class=\"kicker\">Tu estilo de visionado</p><h2>");
        sb.Append(E(profile.Name));
        sb.Append("</h2><p class=\"muted\">");
        sb.Append(E(profile.Description));
        sb.Append("</p><small class=\"muted\">Perfil orientativo calculado a partir de los registros disponibles; no es una valoración personal.</small></section>");
    }

    private static void RenderFormatSplit(StringBuilder sb, WrappedStatistics stats)
    {
        var movieWidth = Math.Clamp(stats.MovieViewingSharePercent, 0, 100).ToString("0.0", CultureInfo.InvariantCulture);
        var episodeWidth = Math.Clamp(stats.EpisodeViewingSharePercent, 0, 100).ToString("0.0", CultureInfo.InvariantCulture);
        sb.Append("<section class=\"story\"><p class=\"kicker\">Películas frente a series</p><h2>Tu mezcla audiovisual.</h2><div class=\"format-split\"><div><strong>Películas</strong><span>");
        sb.Append(stats.MovieViewingSharePercent.ToString("0", CultureInfo.InvariantCulture));
        sb.Append("% · ");
        sb.Append(FormatHours(stats.MovieMinutesWatched));
        sb.Append("</span><div class=\"format-track\"><div class=\"format-movies\" style=\"width:");
        sb.Append(movieWidth);
        sb.Append("%\"></div></div></div><div><strong>Series</strong><span>");
        sb.Append(stats.EpisodeViewingSharePercent.ToString("0", CultureInfo.InvariantCulture));
        sb.Append("% · ");
        sb.Append(FormatHours(stats.EpisodeMinutesWatched));
        sb.Append("</span><div class=\"format-track\"><div class=\"format-episodes\" style=\"width:");
        sb.Append(episodeWidth);
        sb.Append("%\"></div></div></div></div><p class=\"muted\">Porcentaje calculado sobre minutos registrados. Los registros sin duración positiva no aportan tiempo a esta comparación.</p></section>");
    }

    private static void RenderCalendar(StringBuilder sb, WrappedStatistics stats)
    {
        var days = stats.DailyActivity.OrderBy(day => day.DateUtc).ToArray();
        var firstDate = new DateTime(stats.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var leadingCells = ((int)firstDate.DayOfWeek + 6) % 7;
        var weekCount = Math.Max(1, (leadingCells + days.Length + 6) / 7);

        sb.Append("<section class=\"story\"><p class=\"kicker\">Calendario de actividad</p><h2>Tu ADN cinematográfico.</h2><p class=\"muted\">Cada columna representa una semana. L = lunes, D = domingo. El color muestra los minutos registrados; pasa el cursor por un día para consultar su fecha y detalle.</p>");
        sb.Append("<div class=\"calendar-layout\"><div class=\"calendar-days\" aria-hidden=\"true\"><span>L</span><span>M</span><span>X</span><span>J</span><span>V</span><span>S</span><span>D</span></div><div class=\"calendar-scroll\">");
        sb.Append("<div class=\"calendar-months\" style=\"--weeks:");
        sb.Append(weekCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("\">");
        for (var month = 1; month <= 12; month++)
        {
            var monthStart = new DateTime(stats.Year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var week = ((leadingCells + (monthStart - firstDate).Days) / 7) + 1;
            sb.Append("<span style=\"grid-column:");
            sb.Append(week.ToString(CultureInfo.InvariantCulture));
            sb.Append("\">");
            sb.Append(E(MonthShort(month)));
            sb.Append("</span>");
        }
        sb.Append("</div><div class=\"calendar\" style=\"--weeks:");
        sb.Append(weekCount.ToString(CultureInfo.InvariantCulture));
        sb.Append("\" aria-label=\"Actividad diaria de ");
        sb.Append(stats.Year.ToString(CultureInfo.InvariantCulture));
        sb.Append("\">");

        var maximum = Math.Max(1, days.Length == 0 ? 0 : days.Max(day => day.MinutesWatched));
        for (var index = 0; index < days.Length; index++)
        {
            var day = days[index];
            var level = day.MinutesWatched <= 0
                ? 0
                : Math.Clamp((int)Math.Ceiling(day.MinutesWatched / maximum * 4), 1, 4);
            var week = ((leadingCells + index) / 7) + 1;
            var weekday = ((int)day.DateUtc.DayOfWeek + 6) % 7 + 1;
            var tooltip = E(CultureInfo.GetCultureInfo("es-ES"),
                "{0:dd MMM yyyy}: {1} registros · {2} min",
                day.DateUtc, day.Plays, Math.Round(day.MinutesWatched));
            sb.Append("<span class=\"day level");
            sb.Append(level.ToString(CultureInfo.InvariantCulture));
            sb.Append("\" style=\"grid-column:");
            sb.Append(week.ToString(CultureInfo.InvariantCulture));
            sb.Append(";grid-row:");
            sb.Append(weekday.ToString(CultureInfo.InvariantCulture));
            sb.Append("\" title=\"");
            sb.Append(tooltip);
            sb.Append("\"></span>");
        }

        sb.Append("</div></div></div><div class=\"calendar-legend\"><span>Menos actividad</span><i class=\"day level0\"></i><i class=\"day level1\"></i><i class=\"day level2\"></i><i class=\"day level3\"></i><i class=\"day level4\"></i><span>Más actividad</span></div></section>");
    }

    private static void RenderRank(
        StringBuilder sb,
        string kicker,
        string heading,
        IReadOnlyList<RankedItem> items,
        string emptyMessage = "No hay datos suficientes.",
        string explanation = "Resumen basado en los registros de actividad disponibles.")
    {
        sb.Append("<section class=\"story\"><p class=\"kicker\">");
        sb.Append(E(kicker));
        sb.Append("</p><h2>");
        sb.Append(E(heading));
        sb.Append("</h2><p class=\"muted\">");
        sb.Append(E(explanation));
        sb.Append("</p><div class=\"rank\">");
        if (items.Count == 0)
        {
            sb.Append("<p class=\"muted\">");
            sb.Append(E(emptyMessage));
            sb.Append("</p>");
        }

        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            sb.Append("<article class=\"rankrow\">");
            if (!string.IsNullOrWhiteSpace(item.ArtworkDataUri))
            {
                sb.Append("<img class=\"poster\" src=\"");
                sb.Append(E(item.ArtworkDataUri));
                sb.Append("\" alt=\"");
                sb.Append(E(item.Name));
                sb.Append("\" loading=\"lazy\">");
            }
            else
            {
                sb.Append("<span class=\"poster-placeholder\" aria-hidden=\"true\"></span>");
            }

            sb.Append("<span class=\"num\">");
            sb.Append((i + 1).ToString("00", CultureInfo.InvariantCulture));
            sb.Append("</span><div><strong>");
            sb.Append(E(item.Name));
            sb.Append("</strong><small>");
            sb.Append(item.Plays.ToString(CultureInfo.InvariantCulture));
            sb.Append(item.Plays == 1 ? " registro" : " registros");
            sb.Append(" · ");
            sb.Append(item.ActiveDaysCount.ToString(CultureInfo.InvariantCulture));
            sb.Append(item.ActiveDaysCount == 1 ? " día distinto" : " días distintos");
            if (item.EquivalentFullViews is { } equivalentViews)
            {
                sb.Append(" · ≈");
                sb.Append(equivalentViews.ToString("0.0", CultureInfo.GetCultureInfo("es-ES")));
                sb.Append(" visionados completos equivalentes");
            }
            if (item.IsFavorite)
            {
                sb.Append(" · Favorita");
            }
            sb.Append("</small></div><b class=\"mins\" title=\"Minutos acumulados en los registros\">");
            sb.Append(FormatMinutes(item.MinutesWatched));
            sb.Append("</b></article>");
        }

        sb.Append("</div></section>");
    }

    private static void RenderGenreBars(StringBuilder sb, IReadOnlyList<GenreActivity> genres)
    {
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
            var width = Math.Clamp(item.MinutesWatched / maximum * 100, 0, 100)
                .ToString("0.0", CultureInfo.InvariantCulture);
            sb.Append("<div class=\"insight-row\"><div class=\"insight-label\"><strong>");
            sb.Append(E(item.Genre));
            sb.Append("</strong><small>");
            sb.Append(item.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(" registros · ");
            sb.Append(FormatMinutes(item.MinutesWatched));
            sb.Append("</small></div><div class=\"insight-track\"><div class=\"insight-fill\" style=\"width:");
            sb.Append(width);
            sb.Append("%\"></div></div></div>");
        }
        sb.Append("</div><p class=\"muted\">Si echas en falta una etiqueta como «Bélico», revisa los géneros de las fichas correspondientes en Jellyfin: el informe no inventa etiquetas que no estén asignadas en el catálogo.</p></section>");
    }

    private static void RenderDecades(StringBuilder sb, IReadOnlyList<DecadeActivity> decades)
    {
        sb.Append("<section class=\"story\"><p class=\"kicker\">06 / Décadas</p><h2>Las épocas de tus películas.</h2><p class=\"muted\">Pulsa sobre una década para ver los títulos que has visto, sus carátulas y el año de estreno. Pulsa de nuevo para contraer la lista.</p>");
        if (decades.Count == 0)
        {
            sb.Append("<p class=\"muted\">No hay películas con año de producción disponible para agrupar por décadas.</p></section>");
            return;
        }

        var maximum = Math.Max(1, decades.Max(item => item.MinutesWatched));
        sb.Append("<div class=\"decade-list\">");
        foreach (var decade in decades)
        {
            var width = Math.Clamp(decade.MinutesWatched / maximum * 100, 0, 100)
                .ToString("0.0", CultureInfo.InvariantCulture);
            var movies = decade.Movies ?? Array.Empty<DecadeMovie>();
            sb.Append("<details class=\"decade-item\"><summary><div class=\"decade-summary\"><strong>");
            sb.Append(decade.Decade.ToString(CultureInfo.InvariantCulture));
            sb.Append("s</strong><small>");
            sb.Append(movies.Count.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(movies.Count == 1 ? " título · " : " títulos · ");
            sb.Append(decade.Plays.ToString("N0", CultureInfo.InvariantCulture));
            sb.Append(decade.Plays == 1 ? " registro" : " registros");
            sb.Append("</small><span class=\"decade-total\">");
            sb.Append(FormatMinutes(decade.MinutesWatched));
            sb.Append("</span></div><div class=\"decade-bar\"><span style=\"width:");
            sb.Append(width);
            sb.Append("%\"></span></div></summary><div class=\"decade-movies\">");

            foreach (var movie in movies.OrderByDescending(item => item.MinutesWatched)
                         .ThenBy(item => item.Title, StringComparer.OrdinalIgnoreCase))
            {
                sb.Append("<article class=\"decade-movie\">");
                if (!string.IsNullOrWhiteSpace(movie.ArtworkDataUri)
                    && movie.ArtworkDataUri.StartsWith("data:image/jpeg;base64,", StringComparison.OrdinalIgnoreCase))
                {
                    sb.Append("<img class=\"decade-poster\" src=\"");
                    sb.Append(E(movie.ArtworkDataUri));
                    sb.Append("\" alt=\"Carátula de ");
                    sb.Append(E(movie.Title));
                    sb.Append("\" loading=\"lazy\" decoding=\"async\">");
                }
                else
                {
                    sb.Append("<span class=\"decade-poster decade-poster-placeholder\" aria-hidden=\"true\"></span>");
                }

                sb.Append("<span class=\"decade-movie-copy\"><strong>");
                sb.Append(E(movie.Title));
                sb.Append("</strong><small>");
                sb.Append(movie.ProductionYear.ToString(CultureInfo.InvariantCulture));
                sb.Append(" · ");
                sb.Append(movie.Plays.ToString(CultureInfo.InvariantCulture));
                sb.Append(movie.Plays == 1 ? " registro" : " registros");
                sb.Append("</small></span><b>");
                sb.Append(FormatMinutes(movie.MinutesWatched));
                sb.Append("</b></article>");
            }

            sb.Append("</div></details>");
        }
        sb.Append("</div></section>");
    }

    private static void RenderInsightBars(StringBuilder sb, string kicker, string heading, IEnumerable<(string Label, double Minutes, int Plays)> source)
    {
        var items = source.Where(item => item.Minutes > 0 || item.Plays > 0).ToArray();
        sb.Append("<section class=\"story\"><p class=\"kicker\">"); sb.Append(E(kicker)); sb.Append("</p><h2>"); sb.Append(E(heading)); sb.Append("</h2>");
        if (items.Length == 0)
        {
            sb.Append("<p class=\"muted\">No hay datos suficientes.</p></section>");
            return;
        }
        var max = Math.Max(1, items.Max(item => item.Minutes));
        sb.Append("<div class=\"insight-bars\">");
        foreach (var item in items)
        {
            var width = Math.Clamp(item.Minutes / max * 100, 0, 100).ToString("0.0", CultureInfo.InvariantCulture);
            sb.Append("<div class=\"insight-row\"><div class=\"insight-label\"><strong>"); sb.Append(E(item.Label)); sb.Append("</strong><small>"); sb.Append(item.Plays.ToString("N0", CultureInfo.InvariantCulture)); sb.Append(" registros · "); sb.Append(FormatMinutes(item.Minutes)); sb.Append("</small></div><div class=\"insight-track\"><div class=\"insight-fill\" style=\"width:");
            sb.Append(width);
            sb.Append("%\"></div></div></div>");
        }
        sb.Append("</div></section>");
    }

    private static string DayName(DayOfWeek day) => CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetDayName(day);


    private static void Stat(StringBuilder sb, string value, string label)
    { sb.Append("<article class=\"stat\"><strong>"); sb.Append(E(value)); sb.Append("</strong><span>"); sb.Append(E(label)); sb.Append("</span></article>"); }
    private static void Tile(StringBuilder sb, string value, string label, string? detail)
    { sb.Append("<article class=\"tile\"><strong>"); sb.Append(E(value)); sb.Append("</strong><span>"); sb.Append(E(label)); if (!string.IsNullOrWhiteSpace(detail)) { sb.Append("<small>"); sb.Append(E(detail)); sb.Append("</small>"); } sb.Append("</span></article>"); }
    private static string E(string value) => WebUtility.HtmlEncode(value);
    private static string E(IFormatProvider provider, string format, params object[] args) => WebUtility.HtmlEncode(string.Format(provider, format, args));
    private static string FormatHours(double minutes) => (minutes / 60).ToString("N1", CultureInfo.InvariantCulture) + " h";
    private static string FormatMinutes(double minutes) => minutes < 60 ? Math.Round(minutes).ToString("N0", CultureInfo.InvariantCulture) + " min" : $"{(int)(minutes / 60)} h {Math.Round(minutes % 60):N0} min";
    private static string MonthName(int month) => CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetMonthName(month);
    private static string MonthShort(int month) => CultureInfo.GetCultureInfo("es-ES").DateTimeFormat.GetAbbreviatedMonthName(month).ToUpperInvariant();

    private const string MotionCss = """
      @keyframes wrapped-hero-in{from{opacity:0;transform:translateY(18px)}to{opacity:1;transform:translateY(0)}}
      .hero{animation:wrapped-hero-in .75s cubic-bezier(.2,.7,.2,1) both}.stat,.tile,.rankrow,.decade-item{transition:transform .22s ease,box-shadow .22s ease,border-color .22s ease}
      @media(hover:hover){.stat:hover,.tile:hover{transform:translateY(-3px)}}
      @media(hover:hover) and (pointer:fine){
        .bars .barwrap:hover .bar,.bars .barwrap:focus-visible .bar{animation:month-heartbeat .82s ease-out;filter:brightness(1.16) drop-shadow(0 0 7px currentColor);transform-origin:center bottom}
        .monthly-radial .radial-month-item:hover .radial-month-line,.monthly-radial .radial-month-item:focus-visible .radial-month-line{animation:month-heartbeat-stroke .82s ease-out}
        .monthly-radial .radial-month-item:hover .radial-month-point,.monthly-radial .radial-month-item:focus-visible .radial-month-point{animation:month-heartbeat-dot .82s ease-out}
        .monthly-constellation .constellation-month-item:hover .constellation-month-star,.monthly-constellation .constellation-month-item:focus-visible .constellation-month-star{animation:month-heartbeat-dot .82s ease-out}
        .monthly-constellation .constellation-month-item:hover .constellation-month-focus,.monthly-constellation .constellation-month-item:focus-visible .constellation-month-focus{animation:month-heartbeat-ring .82s ease-out}
        .monthly-waveform .wave-month-item:hover .wave-bar,.monthly-waveform .wave-month-item:focus-visible .wave-bar{animation:month-heartbeat .82s ease-out;filter:brightness(1.17) drop-shadow(0 0 8px currentColor);transform-origin:center bottom}
        .radial-month-item,.constellation-month-item,.wave-month-item{cursor:pointer;outline:none}
      }
      @keyframes month-heartbeat{0%,100%{transform:scaleY(1)}15%{transform:scaleY(1.12)}29%{transform:scaleY(1)}46%{transform:scaleY(1.075)}63%{transform:scaleY(1)}}
      @keyframes month-heartbeat-stroke{0%,100%{stroke-width:10}15%{stroke-width:13}29%{stroke-width:10}46%{stroke-width:12}63%{stroke-width:10}}
      @keyframes month-heartbeat-dot{0%,100%{transform:scale(1)}15%{transform:scale(1.28)}29%{transform:scale(1)}46%{transform:scale(1.16)}63%{transform:scale(1)}}
      @keyframes month-heartbeat-ring{0%,100%{stroke-opacity:0;transform:scale(.88)}15%{stroke-opacity:.72;transform:scale(1.16)}29%{stroke-opacity:.18;transform:scale(1.04)}46%{stroke-opacity:.48;transform:scale(1.12)}63%{stroke-opacity:0;transform:scale(1)}}
      .radial-month-item .radial-month-line,.radial-month-item .radial-month-point,.constellation-month-item .constellation-month-star,.constellation-month-item .constellation-month-focus{transform-box:fill-box;transform-origin:center}
      .bars .barwrap:is(:active,.month-touch-active) .bar,
      .monthly-waveform .wave-month-item:is(:active,.month-touch-active) .wave-bar{animation:month-heartbeat .82s ease-out;filter:brightness(1.17) drop-shadow(0 0 8px currentColor);transform-origin:center bottom}
      .monthly-radial .radial-month-item:is(:active,.month-touch-active) .radial-month-line{animation:month-heartbeat-stroke .82s ease-out}
      .monthly-radial .radial-month-item:is(:active,.month-touch-active) .radial-month-point,
      .monthly-constellation .constellation-month-item:is(:active,.month-touch-active) .constellation-month-star{animation:month-heartbeat-dot .82s ease-out}
      .monthly-constellation .constellation-month-item:is(:active,.month-touch-active) .constellation-month-focus{animation:month-heartbeat-ring .82s ease-out}
      [data-month-item]{-webkit-tap-highlight-color:transparent;outline-offset:4px}

      @media(prefers-reduced-motion:reduce){.stat,.tile,.rankrow,.decade-item{transition-duration:.01ms!important}.hero{animation:none!important}.hero-year-row,.hero h1{transform:none!important;transition:none!important;will-change:auto!important}.barwrap:hover .bar,.barwrap:focus-visible .bar,.barwrap:active .bar,.barwrap.month-touch-active .bar,.radial-month-item:hover .radial-month-line,.radial-month-item:focus-visible .radial-month-line,.radial-month-item:active .radial-month-line,.radial-month-item.month-touch-active .radial-month-line,.radial-month-item:hover .radial-month-point,.radial-month-item:focus-visible .radial-month-point,.radial-month-item:active .radial-month-point,.radial-month-item.month-touch-active .radial-month-point,.constellation-month-item:hover .constellation-month-star,.constellation-month-item:focus-visible .constellation-month-star,.constellation-month-item:active .constellation-month-star,.constellation-month-item.month-touch-active .constellation-month-star,.constellation-month-item:hover .constellation-month-focus,.constellation-month-item:focus-visible .constellation-month-focus,.constellation-month-item:active .constellation-month-focus,.constellation-month-item.month-touch-active .constellation-month-focus,.wave-month-item:hover .wave-bar,.wave-month-item:focus-visible .wave-bar,.wave-month-item:active .wave-bar,.wave-month-item.month-touch-active .wave-bar{animation:none!important;transform:none!important;filter:none!important}}
      /* 0.5.0.8: dependable hover feedback in every monthly chart, including hybrid-pointer desktops. */
      @media(hover:hover) and (prefers-reduced-motion:no-preference){
        .bars .barwrap:hover .bar,.bars .barwrap:focus-visible .bar{animation:month-heartbeat 1.15s ease-in-out infinite;filter:brightness(1.18) drop-shadow(0 0 8px currentColor);transform-origin:center bottom}
        .monthly-radial .radial-month-item:hover .radial-month-line,.monthly-radial .radial-month-item:focus-visible .radial-month-line{animation:month-heartbeat-stroke 1.15s ease-in-out infinite}
        .monthly-radial .radial-month-item:hover .radial-month-point,.monthly-radial .radial-month-item:focus-visible .radial-month-point{animation:month-heartbeat-dot 1.15s ease-in-out infinite}
        .monthly-constellation .constellation-month-item:hover .constellation-month-star,.monthly-constellation .constellation-month-item:focus-visible .constellation-month-star{animation:month-heartbeat-dot 1.15s ease-in-out infinite}
        .monthly-constellation .constellation-month-item:hover .constellation-month-focus,.monthly-constellation .constellation-month-item:focus-visible .constellation-month-focus{animation:month-heartbeat-ring 1.15s ease-in-out infinite}
        .monthly-waveform .wave-month-item:hover .wave-bar,.monthly-waveform .wave-month-item:focus-visible .wave-bar{animation:month-heartbeat 1.15s ease-in-out infinite;filter:brightness(1.18) drop-shadow(0 0 8px currentColor);transform-origin:center bottom}
        .radial-month-item,.constellation-month-item,.wave-month-item{cursor:default;outline:none}
      }
      @media(prefers-reduced-motion:reduce){
        .barwrap:is(:hover,:focus-visible,:active,.month-touch-active) .bar,.wave-month-item:is(:hover,:focus-visible,:active,.month-touch-active) .wave-bar{animation:none!important;transform:scaleY(1.12)!important;filter:brightness(1.2) drop-shadow(0 0 7px currentColor)!important}
        .radial-month-item:is(:hover,:focus-visible,:active,.month-touch-active) .radial-month-line{animation:none!important;stroke-width:13!important}
        .radial-month-item:is(:hover,:focus-visible,:active,.month-touch-active) .radial-month-point,.constellation-month-item:is(:hover,:focus-visible,:active,.month-touch-active) .constellation-month-star{animation:none!important;transform:scale(1.24)!important;filter:brightness(1.2)!important}
        .constellation-month-item:is(:hover,:focus-visible,:active,.month-touch-active) .constellation-month-focus{animation:none!important;transform:scale(1.15)!important;stroke-opacity:.72!important}
      }
      """;

    private const string Css = """
      :root{color-scheme:dark;--bg:#101014;--panel:#1b1b23;--ink:#f7f4ed;--muted:#aaa7b5;--lime:#d5ff48;--pink:#ff5d9e;--line:#34343e}*{box-sizing:border-box}body{margin:0;background:var(--bg);color:var(--ink);font:16px/1.5 system-ui,-apple-system,Segoe UI,sans-serif}.wrap{width:min(100% - 32px,960px);margin:auto}header{display:flex;justify-content:space-between;align-items:center;gap:14px;padding:22px 0;color:var(--muted);font-size:.75rem;letter-spacing:.1em}.brand-row{display:flex;align-items:center;gap:14px;min-width:0}.server-logo{display:block;max-width:180px;max-height:64px;width:auto;height:auto;object-fit:contain;border-radius:8px}.brand{display:flex;flex-direction:column;align-items:flex-start;gap:3px;line-height:.86}.brand-top{font-size:.72em;font-weight:800;letter-spacing:.24em;color:var(--muted)}.brand-main{font-size:1.55em;font-weight:1000;letter-spacing:-.045em;color:var(--lime)}.hero{min-height:64vh;display:flex;flex-direction:column;justify-content:center;padding:42px 0}.eyebrow,.kicker{color:var(--pink);font-weight:800;letter-spacing:.15em;text-transform:uppercase;font-size:.78rem}.year{font-size:clamp(5rem,23vw,12rem);font-weight:950;line-height:.8;letter-spacing:-.1em;color:var(--lime);margin:20px 0}.hero h1{font-size:clamp(3rem,10vw,6.5rem);line-height:.9;letter-spacing:-.08em;margin:0}.hero em{color:var(--pink);font-style:normal}.intro,.muted{color:var(--muted);max-width:700px}.stats{display:grid;grid-template-columns:repeat(2,1fr);gap:10px;margin-bottom:55px}.stat,.tile{background:var(--panel);border-radius:16px;padding:20px;min-height:120px}.stat strong,.tile strong{display:block;color:var(--lime);font-size:clamp(1.8rem,7vw,3.4rem);line-height:1.1;overflow-wrap:anywhere}.stat span,.tile span{display:block;color:var(--muted);margin-top:10px;font-size:.88rem}.story{border-top:1px solid var(--line);padding:48px 0}.story h2{font-size:clamp(2rem,8vw,4.4rem);line-height:1;letter-spacing:-.06em;margin:12px 0 22px}.chart{background:var(--panel);padding:18px;border-radius:16px}.bars{display:flex;align-items:stretch;gap:4px;height:220px}.barwrap{flex:1;display:flex;flex-direction:column;justify-content:end;min-width:0;gap:7px}.bar{background:linear-gradient(180deg,var(--lime),#849d2d);min-height:2px;border-radius:5px 5px 0 0}.barwrap:nth-child(3n) .bar{background:linear-gradient(180deg,var(--pink),#9e3763)}.barwrap small{text-align:center;color:var(--muted);font-size:.72rem}.insight-bars{display:grid;gap:13px;background:var(--panel);border-radius:16px;padding:18px}.insight-row{display:grid;gap:5px}.insight-label{display:flex;justify-content:space-between;gap:12px;align-items:baseline}.insight-label strong{overflow-wrap:anywhere}.insight-label small{color:var(--muted);font-size:.75rem;text-align:right;white-space:nowrap}.insight-track{height:8px;background:#34343e;border-radius:99px;overflow:hidden}.insight-fill{height:100%;background:linear-gradient(90deg,var(--pink),var(--lime));border-radius:99px}.rank{display:grid;gap:9px}.rankrow{display:grid;grid-template-columns:52px 28px minmax(0,1fr) auto;gap:10px;align-items:center;background:var(--panel);padding:13px;border-radius:12px}.poster,.poster-placeholder{width:52px;height:72px;object-fit:cover;border-radius:7px;background:#34343e}.poster-placeholder{display:block}.num{font-weight:900;color:var(--lime)}.rankrow strong{display:block;overflow-wrap:anywhere}.rankrow small{display:block;color:var(--muted);font-size:.78rem;line-height:1.35}.mins{font-size:.8rem;white-space:nowrap}.tiles{display:grid;grid-template-columns:repeat(2,1fr);gap:10px}.tile strong{color:var(--blue,#73c9ff)}.tile small{display:block;font-size:.8rem;color:var(--muted);margin-top:5px}.profile{background:linear-gradient(135deg,#211b2e,#17232d);border-radius:18px;padding:30px;margin-top:12px}.profile h2{color:var(--lime)}.format-split{display:grid;gap:18px;background:var(--panel);border-radius:16px;padding:20px}.format-split>div{display:grid;grid-template-columns:1fr auto;gap:8px 12px;align-items:center}.format-split strong{font-size:1.05rem}.format-split span{color:var(--muted);font-size:.88rem}.format-track{grid-column:1/-1;height:12px;background:#34343e;border-radius:99px;overflow:hidden}.format-movies,.format-episodes{height:100%;border-radius:99px}.format-movies{background:linear-gradient(90deg,var(--pink),#ffad73)}.format-episodes{background:linear-gradient(90deg,#73c9ff,#9d8aff)}.calendar-layout{display:grid;grid-template-columns:16px minmax(0,1fr);gap:10px;background:var(--panel);padding:18px;border-radius:16px}.calendar-days{display:grid;grid-template-rows:repeat(7,11px);gap:4px;margin-top:22px;color:var(--muted);font-size:.58rem;align-content:start}.calendar-scroll{overflow-x:auto;padding-bottom:5px}.calendar-months{display:grid;grid-template-columns:repeat(var(--weeks),11px);gap:4px;min-width:max-content;height:18px;margin-bottom:8px;font-size:.62rem;color:var(--muted)}.calendar-months span{white-space:nowrap;grid-row:1;align-self:end}.calendar{display:grid;grid-template-columns:repeat(var(--weeks),11px);grid-template-rows:repeat(7,11px);gap:4px;min-width:max-content;background:transparent;padding:0;overflow:visible}.day{width:11px;height:11px;border-radius:3px;display:block;background:#34343e}.level1{background:#62733b}.level2{background:#94a942}.level3{background:#c2d94b}.level4{background:var(--lime)}.calendar-legend{display:flex;align-items:center;justify-content:flex-end;gap:5px;margin-top:10px;color:var(--muted);font-size:.72rem}.calendar-legend .day{width:10px;height:10px}.decade-list{display:grid;gap:10px}.decade-item{background:var(--panel);border-radius:14px;overflow:hidden}.decade-item summary{list-style:none;cursor:pointer;padding:16px;display:grid;gap:10px}.decade-item summary::-webkit-details-marker{display:none}.decade-item summary::after{content:"+";color:var(--pink);font-weight:900;justify-self:end}.decade-item[open] summary::after{content:"−"}.decade-summary{display:flex;justify-content:space-between;align-items:baseline;gap:12px;flex-wrap:wrap}.decade-summary strong{font-size:1.15rem;color:var(--lime)}.decade-summary small{color:var(--muted)}.decade-total{font-weight:800;white-space:nowrap}.decade-bar{height:8px;background:#34343e;border-radius:99px;overflow:hidden}.decade-bar span{display:block;height:100%;background:linear-gradient(90deg,var(--pink),var(--lime))}.decade-movies{padding:0 16px 16px;display:grid;gap:8px}.decade-movie{display:flex;justify-content:space-between;align-items:center;gap:12px;border-top:1px solid var(--line);padding-top:8px;min-width:0}.decade-poster{width:42px;height:63px;flex:0 0 42px;object-fit:cover;border-radius:6px;background:#282832}.decade-poster-placeholder{display:block}.decade-movie-copy{min-width:0;flex:1}.decade-movie strong{display:block;overflow-wrap:anywhere}.decade-movie small{display:block;color:var(--muted);font-size:.78rem}.decade-movie b{white-space:nowrap;font-size:.82rem}.notice{background:#282817;border:1px solid #55512c;border-radius:12px;padding:14px;color:#e9e6bd;font-size:.85rem}footer{display:flex;flex-direction:column;align-items:center;justify-content:center;gap:12px;padding:30px 0 45px;border-top:1px solid var(--line);color:var(--muted);font-size:.8rem;text-align:center}.product-logo{display:block;width:min(340px,78%);height:auto;max-height:140px;margin:0 auto;object-fit:contain;object-position:center;opacity:.92}footer small{font-size:.72rem;letter-spacing:.02em}@media(max-width:480px){header{align-items:flex-start}header>small{white-space:nowrap;margin-top:8px}.server-logo{max-width:112px;max-height:50px}.brand-row{gap:10px}.brand{font-size:.9rem}.brand-main{font-size:1.4em}.brand-top{font-size:.65em}}@media(min-width:700px){.stats{grid-template-columns:repeat(4,1fr)}.tiles{grid-template-columns:repeat(4,1fr)}.hero{min-height:78vh}.bars{height:260px}}
      """;
}
