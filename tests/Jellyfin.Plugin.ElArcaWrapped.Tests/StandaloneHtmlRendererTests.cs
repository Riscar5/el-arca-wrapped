using System.Text;
using Jellyfin.Plugin.ElArcaWrapped.Export;
using Jellyfin.Plugin.ElArcaWrapped.Statistics;
using Xunit;

namespace Jellyfin.Plugin.ElArcaWrapped.Tests;

public sealed class StandaloneHtmlRendererTests
{
    [Fact]
    public void ProducesSelfContainedHtmlAndEncodesUserContent()
    {
        var record = new PlaybackRecord
        {
            UserId = "u1", ItemId = "movie1", ItemName = "Film <script>alert(1)</script>", ItemType = "Movie",
            StartedAtUtc = new DateTimeOffset(2026, 2, 1, 20, 0, 0, TimeSpan.Zero),
            EndedAtUtc = new DateTimeOffset(2026, 2, 1, 21, 0, 0, TimeSpan.Zero),
            RuntimeTicks = TimeSpan.FromHours(1).Ticks, WatchedTicks = TimeSpan.FromHours(1).Ticks,
            PlayedToCompletion = true, ProductionYear = 2024, Genres = ["Drama"]
        };
        var stats = WrappedStatisticsCalculator.Calculate([record], "u1", 2026) with
        {
            TopMovies = [new RankedItem("Film", 1, 60, Guid.Parse("00000000-0000-0000-0000-000000000001"), "data:image/jpeg;base64,AA==")]
        };
        var report = WrappedReportDataFactory.Create(stats, "User <img src=x onerror=alert(1)>", DateTimeOffset.UtcNow);
        var html = new StandaloneHtmlRenderer().Render(report);

        Assert.Contains("<!doctype html>", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("<style>", html);
        Assert.Contains("2026", html);
        Assert.Contains("User &lt;img src=x onerror=alert(1)&gt;", html);
        Assert.Contains("Film &lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Contains("Feb", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("05 /", html);
        Assert.DoesNotContain("Drama y romance", html, StringComparison.Ordinal);
        Assert.Contains("06 /", html);
        Assert.Contains("07 /", html);
        Assert.Contains("08 /", html);
        Assert.Contains("class=\"brand-top\">EL ARCA", html);
        Assert.Contains("class=\"brand-main\">WRAPPED", html);
        Assert.Contains("Tu ADN cinematográfico", html, StringComparison.Ordinal);
        Assert.Contains("calendar-months", html);
        Assert.Contains(">ENE</span>", html);
        Assert.Contains("calendar-days", html);
        var decodedHtml = System.Net.WebUtility.HtmlDecode(html);
        Assert.Contains("Películas más vistas", decodedHtml);
        Assert.DoesNotContain("Favoritas", decodedHtml);
        Assert.DoesNotContain("Cobertura", decodedHtml);
        Assert.DoesNotContain("Episodios", decodedHtml);
        Assert.Contains("<details class=\"decade-item\">", html);
        Assert.Contains("<summary>", html);
        Assert.Contains("Film &lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.Contains("poster", html);
        Assert.Contains("data:image/jpeg;base64,AA==", html);
        Assert.Contains("data-story-experience", html, StringComparison.Ordinal);
        Assert.Contains("data-story-track", html, StringComparison.Ordinal);
        Assert.Contains("data-story-chapter", html, StringComparison.Ordinal);
        Assert.Contains("data-story-prev", html, StringComparison.Ordinal);
        Assert.Contains("data-story-next", html, StringComparison.Ordinal);
        Assert.Contains("data-story-dots", html, StringComparison.Ordinal);
        Assert.Contains("data-story-scroll", html, StringComparison.Ordinal);
        Assert.Contains("data-story-title", html, StringComparison.Ordinal);
        Assert.Contains("data-story-open-report", html, StringComparison.Ordinal);
        Assert.Contains("data-full-report", html, StringComparison.Ordinal);
        Assert.Contains("data-story-back", html, StringComparison.Ordinal);
        Assert.Contains("data-story-restart", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<section class=\"stats\">", html, StringComparison.Ordinal);
        Assert.Contains("document.querySelector('[data-story-experience]')", html, StringComparison.Ordinal);
        Assert.Contains("id=\"full-report\"", html, StringComparison.Ordinal);
        Assert.Contains("@keyframes story-enter", html, StringComparison.Ordinal);
        Assert.Contains("ArrowRight", html, StringComparison.Ordinal);
        Assert.Contains("ArrowLeft", html, StringComparison.Ordinal);
        Assert.Contains("story-report-mode", html, StringComparison.Ordinal);
        Assert.Contains("story-ready", html, StringComparison.Ordinal);
        Assert.Contains("scroll-snap-type:x mandatory", html, StringComparison.Ordinal);
        Assert.Contains("overflow-y:auto", html, StringComparison.Ordinal);
        Assert.Contains("touch-action:auto", html, StringComparison.Ordinal);
        Assert.Contains("event.shiftKey", html, StringComparison.Ordinal);
        Assert.Contains("event.pointerType !== 'mouse'", html, StringComparison.Ordinal);
        Assert.Contains("ARRASTRA O USA LAS FLECHAS", html, StringComparison.Ordinal);
        Assert.Contains("DESLIZA PARA CONTINUAR", html, StringComparison.Ordinal);
        Assert.Contains("pointerdown", html, StringComparison.Ordinal);
        Assert.Contains("horizontalTrackpadGesture", html, StringComparison.Ordinal);
        Assert.Contains("overscroll-behavior-x:auto", html, StringComparison.Ordinal);
        Assert.Contains("reportDetails.open = true", html, StringComparison.Ordinal);
        Assert.Contains("restartButtons.forEach", html, StringComparison.Ordinal);
    }

    [Fact]
    public void AddsServerLogoAndElArcaWrappedBrandingToStandaloneHtml()
    {
        var record = new PlaybackRecord
        {
            UserId = "u1", ItemId = "movie1", ItemName = "Film", ItemType = "Movie",
            StartedAtUtc = new DateTimeOffset(2026, 2, 1, 20, 0, 0, TimeSpan.Zero),
            EndedAtUtc = new DateTimeOffset(2026, 2, 1, 21, 0, 0, TimeSpan.Zero),
            RuntimeTicks = TimeSpan.FromHours(1).Ticks, WatchedTicks = TimeSpan.FromHours(1).Ticks,
            PlayedToCompletion = true, ProductionYear = 2024, Genres = ["Drama"]
        };
        var stats = WrappedStatisticsCalculator.Calculate([record], "u1", 2026);
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);
        const string serverLogo = "data:image/png;base64,iVBORw0KGgo=";

        var html = new StandaloneHtmlRenderer().Render(report, serverLogo);

        Assert.Contains("<img class=\"server-logo\"", html, StringComparison.Ordinal);
        Assert.Contains(serverLogo, html, StringComparison.Ordinal);
        Assert.Contains("Generated with El Arca Wrapped. All rights reserved 2027.", html, StringComparison.Ordinal);
        Assert.Contains("data:image/png;base64,", html, StringComparison.Ordinal);
        Assert.Contains("src=\"data:image/webp;base64,", html, StringComparison.Ordinal);
        Assert.Contains("alt=\"El Arca Wrapped\"", html, StringComparison.Ordinal);
        Assert.Contains("El Arca Wrapped", html, StringComparison.Ordinal);
        Assert.DoesNotContain("logo-horizontal.svg", html, StringComparison.Ordinal);
    }

    [Fact]
    public void RejectsNonPngServerLogoDataUri()
    {
        var report = WrappedReportDataFactory.Create(
            WrappedStatisticsCalculator.Calculate([], "u1", 2026),
            "User",
            DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(
            report,
            "data:image/svg+xml,<svg onload=alert(1)>");

        Assert.DoesNotContain("<img class=\"server-logo\"", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<svg onload=alert(1)>", html, StringComparison.Ordinal);
        Assert.Contains("Generated with El Arca Wrapped. All rights reserved 2027.", html, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(null, "aura")]
    [InlineData("aura", "aura")]
    [InlineData("hollywood", "aura")]
    [InlineData("Neon", "neon")]
    [InlineData("constellation", "constellation")]
    [InlineData("editorial", "constellation")]
    [InlineData("hyperloop", "hyperloop")]
    [InlineData("retro-cinema", "hyperloop")]
    [InlineData("unsupported-theme", "aura")]
    public void UsesSelectedEmbeddedPresetAndFallsBackSafely(string? preset, string expectedTheme)
    {
        var report = WrappedReportDataFactory.Create(
            WrappedStatisticsCalculator.Calculate([], "u1", 2026),
            "User",
            DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report, preset: preset);

        Assert.Contains($"<body class=\"theme-{expectedTheme}\">", html, StringComparison.Ordinal);
        Assert.Contains($"body.theme-{expectedTheme}", html, StringComparison.Ordinal);
        Assert.Contains("@media(prefers-reduced-motion:reduce)", html, StringComparison.Ordinal);
        Assert.DoesNotContain("https://", html, StringComparison.Ordinal);
    }

    [Fact]
    public void RendersDistinctSelfContainedCompositionsForAllFourPresets()
    {
        var report = WrappedReportDataFactory.Create(
            WrappedStatisticsCalculator.Calculate([], "u1", 2026),
            "User",
            DateTimeOffset.UtcNow);
        var renderer = new StandaloneHtmlRenderer();

        var neon = renderer.Render(report, preset: "neon");
        var aura = renderer.Render(report, preset: "aura");
        var constellation = renderer.Render(report, preset: "constellation");
        var hyperloop = renderer.Render(report, preset: "hyperloop");

        Assert.Contains("<section class=\"hero\">", neon, StringComparison.Ordinal);
        Assert.Contains("<div class=\"bars\">", neon, StringComparison.Ordinal);
        Assert.Contains("class=\"hero hero-aura\"", aura, StringComparison.Ordinal);
        Assert.Contains("class=\"monthly-radial\"", aura, StringComparison.Ordinal);
        Assert.Contains("class=\"hero hero-constellation\"", constellation, StringComparison.Ordinal);
        Assert.Contains("class=\"monthly-constellation\"", constellation, StringComparison.Ordinal);
        Assert.Contains("class=\"hero hero-hyperloop\"", hyperloop, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-year-row\"><div class=\"year\">2026</div><div class=\"hero-user-name\">User</div></div>", neon, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-user-name\">User</div>", neon, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-year-row\"><div class=\"year\">2026</div><div class=\"hero-user-name\">User</div></div>", aura, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-user-name\">User</div>", aura, StringComparison.Ordinal);
        Assert.Contains("<div class=\"hero-year-row\"><div class=\"year\">", constellation, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-user-name\">User", constellation, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-year-row\"><div class=\"hyperloop-year\">2026</div><div class=\"hero-user-name\">User</div></div>", hyperloop, StringComparison.Ordinal);
        Assert.Contains("class=\"hero-user-name\">User</div>", hyperloop, StringComparison.Ordinal);
        var longNameReport = report with { DisplayName = "MiguelOliveira" };
        var longNameHtml = renderer.Render(longNameReport, preset: "neon");
        Assert.Contains("class=\"hero-user-name\">MiguelOliveira</div>", longNameHtml, StringComparison.Ordinal);
        Assert.Contains(".hero-year-row{position:relative;display:block;vertical-align:top;width:100%", neon, StringComparison.Ordinal);
        Assert.Contains("position:relative;left:auto;top:auto;display:block;min-width:0;max-width:100%;width:100%", neon, StringComparison.Ordinal);
        Assert.DoesNotContain("position:absolute;left:0;top:calc(100%", neon, StringComparison.Ordinal);
        Assert.Contains("font-family:'Cyber Brush'", neon, StringComparison.Ordinal);
        Assert.Contains("font-family:'Cyber Brush'", aura, StringComparison.Ordinal);
        Assert.Contains("font-family:'Cyber Brush'", constellation, StringComparison.Ordinal);
        Assert.Contains("font-family:'Cyber Brush'", hyperloop, StringComparison.Ordinal);
        Assert.Contains("margin:clamp(2px,.6vw,8px) 0 0;text-align:left", neon, StringComparison.Ordinal);
        Assert.DoesNotContain("align-self:flex-end", hyperloop, StringComparison.Ordinal);
        Assert.Contains("@font-face{font-family:'ArcaCaveatBrush'", neon, StringComparison.Ordinal);
        Assert.Contains("@font-face{font-family:'ArcaDancingScript'", aura, StringComparison.Ordinal);
        Assert.Contains("@font-face{font-family:'ArcaSpaceGrotesk'", hyperloop, StringComparison.Ordinal);
        Assert.Contains("data:font/ttf;base64,", neon, StringComparison.Ordinal);
        Assert.Contains("@font-face{font-family:'ArcaKnewave'", constellation, StringComparison.Ordinal);
        Assert.Contains("font-family:'ArcaKnewave'", constellation, StringComparison.Ordinal);
        Assert.DoesNotContain("font-family:'Splash'", neon, StringComparison.Ordinal);
        Assert.Contains("font-size:clamp(2.7rem,5.88vw,4.38rem)", neon, StringComparison.Ordinal);
        Assert.Contains("font-size:clamp(2.64rem,5.76vw,4.56rem)", aura, StringComparison.Ordinal);
        Assert.Contains("font-size:clamp(2.4rem,5.16vw,3.9rem)", constellation, StringComparison.Ordinal);
        Assert.Contains("font-size:clamp(2.34rem,5.64vw,4.02rem)", hyperloop, StringComparison.Ordinal);
        Assert.Contains("class=\"hyperloop-cassette\"", hyperloop, StringComparison.Ordinal);
        Assert.Contains("SIDE A", hyperloop, StringComparison.Ordinal);
        Assert.Contains("#ff2bd6", hyperloop, StringComparison.Ordinal);
        Assert.Contains("#b6ff00", hyperloop, StringComparison.Ordinal);
        Assert.Contains("neon-ambient", neon, StringComparison.Ordinal);
        Assert.Contains("class=\"neon-hero-ship\"", neon, StringComparison.Ordinal);
        Assert.Contains("class=\"neon-ship-canvas\"", neon, StringComparison.Ordinal);
        Assert.Contains("new IntersectionObserver", neon, StringComparison.Ordinal);
        Assert.DoesNotContain("wrapped-gradient-drift", neon, StringComparison.Ordinal);
        Assert.DoesNotContain("wrapped-gradient-wash", neon, StringComparison.Ordinal);
        Assert.Contains("getAnimations({ subtree: true })", neon, StringComparison.Ordinal);
        Assert.Contains(".hero-year-row,.hero h1{transform:none!important;transform-style:flat!important;transition:none!important;will-change:auto!important}", aura, StringComparison.Ordinal);
        Assert.DoesNotContain("hero.addEventListener('pointermove', update)", aura, StringComparison.Ordinal);
        Assert.DoesNotContain("wrapped-gradient-wash", aura, StringComparison.Ordinal);
        Assert.DoesNotContain("animation-duration:.01ms!important;animation-iteration-count:1!important", aura, StringComparison.Ordinal);
        Assert.Contains("rotateY", hyperloop, StringComparison.Ordinal);
        Assert.Contains("TODO LO QUE", hyperloop, StringComparison.Ordinal);
        Assert.DoesNotContain("EN PLAY", hyperloop, StringComparison.Ordinal);
        Assert.DoesNotContain("class=\"hyperloop-sticker\"", hyperloop, StringComparison.Ordinal);
        Assert.Contains("class=\"monthly-waveform\"", hyperloop, StringComparison.Ordinal);
        Assert.Contains("class=\"constellation-galaxy-stage constellation-milky-way\"", constellation, StringComparison.Ordinal);
        Assert.Contains("class=\"constellation-galaxy-canvas\"", constellation, StringComparison.Ordinal);
        Assert.Contains("const armCount = 4", constellation, StringComparison.Ordinal);
        Assert.Contains("const STAR_FIELD_RADIUS = 226", constellation, StringComparison.Ordinal);
        Assert.Contains("const STAR_FIELD_CLIP_RADIUS = 238", constellation, StringComparison.Ordinal);
        Assert.Contains("ctx.clip()", constellation, StringComparison.Ordinal);
        Assert.Contains("galaxyFallbackStarClip", constellation, StringComparison.Ordinal);
        Assert.Contains("animation.effect?.target?.closest?.('.constellation-galaxy-stage')", constellation, StringComparison.Ordinal);
        Assert.Contains("constellation-galaxy-orbit", constellation, StringComparison.Ordinal);
        Assert.Contains("const rotationDuration = prefersReducedMotion ? 180000 : 48000", constellation, StringComparison.Ordinal);
        Assert.Contains("orbit.animate(", constellation, StringComparison.Ordinal);
        Assert.Contains("if (autoSpin) autoSpin.pause()", constellation, StringComparison.Ordinal);
        Assert.Contains("if (autoSpin) autoSpin.play()", constellation, StringComparison.Ordinal);
        Assert.Contains("animation:none;mix-blend-mode:normal", constellation, StringComparison.Ordinal);
        Assert.DoesNotContain("canvas.animate(", constellation, StringComparison.Ordinal);
        Assert.Contains("canvas.style.rotate", constellation, StringComparison.Ordinal);
        Assert.DoesNotContain("requestAnimationFrame(frame)", constellation, StringComparison.Ordinal);
        Assert.Contains("canvas.addEventListener('pointermove'", constellation, StringComparison.Ordinal);
        Assert.Contains("getAnimations({ subtree: true })", constellation, StringComparison.Ordinal);
        Assert.DoesNotContain("if (!isDragging && !reducedMotion)", constellation, StringComparison.Ordinal);
        Assert.Contains("aura-art-float", aura, StringComparison.Ordinal);
        Assert.Contains("animation:aura-spin 24s linear infinite", aura, StringComparison.Ordinal);
        Assert.Contains("animation:aura-spin 13s linear infinite reverse", aura, StringComparison.Ordinal);
        Assert.Contains("grid-template-columns:1fr", aura, StringComparison.Ordinal);
        Assert.Contains("class=\"cassette-reel cassette-reel-left\"", hyperloop, StringComparison.Ordinal);
        Assert.Contains("animation:hyperloop-cassette-float 5.2s ease-in-out infinite alternate", hyperloop, StringComparison.Ordinal);
        Assert.Contains("animation:cassette-reel-spin 2.6s linear infinite", hyperloop, StringComparison.Ordinal);
        Assert.Contains("const AUTO_ROTATION_SPEED = 0.42", neon, StringComparison.Ordinal);
        Assert.Contains("const TARGET_FPS = 30", neon, StringComparison.Ordinal);
        Assert.Contains("1, 1.25", neon, StringComparison.Ordinal);
        Assert.Contains("yaw += yawVelocity * dt", neon, StringComparison.Ordinal);
        Assert.Contains("canvas.setPointerCapture(event.pointerId)", neon, StringComparison.Ordinal);
        Assert.Contains("touch-action:none", neon, StringComparison.Ordinal);
        Assert.DoesNotContain("SEÑAL PERSONAL", neon, StringComparison.Ordinal);
        Assert.Contains("<svg", aura, StringComparison.Ordinal);
        Assert.Contains("<svg", constellation, StringComparison.Ordinal);
        Assert.Contains("<svg", hyperloop, StringComparison.Ordinal);
        Assert.DoesNotContain("https://", aura, StringComparison.Ordinal);
        Assert.DoesNotContain("https://", constellation, StringComparison.Ordinal);
        Assert.DoesNotContain("https://", hyperloop, StringComparison.Ordinal);
    }

    [Fact]
    public void RendersConstellationGenreMapWithExpandableTextOnlyTitleLists()
    {
        var movie = new PlaybackRecord
        {
            UserId = "u1", ItemId = "movie1", ItemName = "Film de prueba", ItemType = "Movie",
            StartedAtUtc = new DateTimeOffset(2026, 2, 1, 20, 0, 0, TimeSpan.Zero),
            EndedAtUtc = new DateTimeOffset(2026, 2, 1, 21, 0, 0, TimeSpan.Zero),
            RuntimeTicks = TimeSpan.FromHours(1).Ticks, WatchedTicks = TimeSpan.FromHours(1).Ticks,
            PlayedToCompletion = true, ProductionYear = 2024, Genres = ["Western"]
        };
        var episode = new PlaybackRecord
        {
            UserId = "u1", ItemId = "episode1", ItemName = "Capítulo piloto", ItemType = "Episode",
            SeriesId = "series1", SeriesName = "Serie de prueba",
            StartedAtUtc = new DateTimeOffset(2026, 3, 1, 20, 0, 0, TimeSpan.Zero),
            EndedAtUtc = new DateTimeOffset(2026, 3, 1, 21, 0, 0, TimeSpan.Zero),
            RuntimeTicks = TimeSpan.FromHours(1).Ticks, WatchedTicks = TimeSpan.FromHours(1).Ticks,
            PlayedToCompletion = true, Genres = ["Western"]
        };
        var report = WrappedReportDataFactory.Create(
            WrappedStatisticsCalculator.Calculate([movie, episode], "u1", 2026),
            "User",
            DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report, preset: "constellation");

        Assert.Contains("constellation-genre-map", html, StringComparison.Ordinal);
        Assert.Contains("genre-star", html, StringComparison.Ordinal);
        Assert.Contains("class=\"constellation-genre-details\"", html, StringComparison.Ordinal);
        Assert.Contains("<ul class=\"genre-title-list\">", html, StringComparison.Ordinal);
        Assert.Contains("<li>Film de prueba</li>", html, StringComparison.Ordinal);
        Assert.Contains("<li>Serie de prueba</li>", html, StringComparison.Ordinal);
        Assert.DoesNotContain("<li>Capítulo piloto</li>", html, StringComparison.Ordinal);

        var titleListStart = html.IndexOf("<ul class=\"genre-title-list\">", StringComparison.Ordinal);
        var titleListEnd = html.IndexOf("</ul>", titleListStart, StringComparison.Ordinal);
        Assert.True(titleListEnd > titleListStart);
        var titleList = html[titleListStart..titleListEnd];
        Assert.DoesNotContain("<img", titleList, StringComparison.OrdinalIgnoreCase);
    }


    [Theory]
    [InlineData("neon")]
    [InlineData("aura")]
    [InlineData("constellation")]
    [InlineData("hyperloop")]
    public void RendersExpandableTextOnlyGenreListsInsideImmersiveStoriesForEveryPreset(string preset)
    {
        var stats = WrappedStatisticsCalculator.Calculate([], "u1", 2026) with
        {
            TopGenres =
            [
                new GenreActivity("Western", 2, 120, ["Película A", "Película B"])
            ]
        };
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report, preset: preset);

        var decodedHtml = System.Net.WebUtility.HtmlDecode(html);
        Assert.Contains("<details class=\"story-genre-item\">", decodedHtml, StringComparison.Ordinal);
        Assert.Contains("Película A", decodedHtml, StringComparison.Ordinal);
        Assert.Contains("Película B", decodedHtml, StringComparison.Ordinal);
        var listStart = decodedHtml.IndexOf("<ul class=\"story-genre-title-list\">", StringComparison.Ordinal);
        var listEnd = decodedHtml.IndexOf("</ul>", listStart, StringComparison.Ordinal);
        Assert.True(listStart >= 0 && listEnd > listStart);
        Assert.DoesNotContain("<img", decodedHtml[listStart..listEnd], StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("neon")]
    [InlineData("aura")]
    [InlineData("hyperloop")]
    public void RendersExpandableTextOnlyGenreListsInTheFullReportForNonConstellationPresets(string preset)
    {
        var stats = WrappedStatisticsCalculator.Calculate([], "u1", 2026) with
        {
            TopGenres =
            [
                new GenreActivity("Western", 2, 120, ["Película A", "Película B"])
            ]
        };
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report, preset: preset);

        var decodedHtml = System.Net.WebUtility.HtmlDecode(html);
        Assert.Contains("<details class=\"genre-activity-details\">", decodedHtml, StringComparison.Ordinal);
        Assert.Contains("<li>Película A</li>", decodedHtml, StringComparison.Ordinal);
        var listStart = decodedHtml.IndexOf("<ul class=\"genre-title-list\">", StringComparison.Ordinal);
        var listEnd = decodedHtml.IndexOf("</ul>", listStart, StringComparison.Ordinal);
        Assert.True(listStart >= 0 && listEnd > listStart);
        Assert.DoesNotContain("<img", decodedHtml[listStart..listEnd], StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RendersEveryGenreAndExpandableMovieDecadePostersInTheFinalStory()
    {
        var stats = WrappedStatisticsCalculator.Calculate([], "u1", 2026) with
        {
            GenreDiversityCount = 4,
            TopGenres =
            [
                new GenreActivity("Drama y romance", 4, 240),
                new GenreActivity("Ciencia ficción", 3, 180),
                new GenreActivity("Western", 2, 95),
                new GenreActivity("Documentales", 1, 45)
            ],
            MovieDecades =
            [
                new DecadeActivity(
                    2020,
                    2,
                    110,
                    [
                        new DecadeMovie(
                            "La película de prueba",
                            2021,
                            2,
                            110,
                            Guid.Parse("00000000-0000-0000-0000-000000000021"),
                            "data:image/jpeg;base64,AA==")
                    ])
            ]
        };
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report);
        var signatureStart = html.IndexOf("TU FIRMA DE VISIONADO", StringComparison.Ordinal);
        Assert.True(signatureStart >= 0);
        var signatureEnd = html.IndexOf("FIN DE ESTE RECORRIDO", signatureStart, StringComparison.Ordinal);
        Assert.True(signatureEnd > signatureStart);
        var signature = System.Net.WebUtility.HtmlDecode(html[signatureStart..signatureEnd]);

        Assert.Contains("Drama y romance", signature, StringComparison.Ordinal);
        Assert.Contains("Ciencia ficción", signature, StringComparison.Ordinal);
        Assert.Contains("Western", signature, StringComparison.Ordinal);
        Assert.Contains("Documentales", signature, StringComparison.Ordinal);
        Assert.Contains("story-decade-item", signature, StringComparison.Ordinal);
        Assert.Contains("2020s", signature, StringComparison.Ordinal);
        Assert.Contains("La película de prueba", signature, StringComparison.Ordinal);
        Assert.Contains("2021", signature, StringComparison.Ordinal);
        Assert.Contains("story-decade-poster", signature, StringComparison.Ordinal);
        Assert.Contains("data:image/jpeg;base64,AA==", signature, StringComparison.Ordinal);

        // The detailed report uses the same embedded decade poster data.
        Assert.Contains("class=\"decade-poster\"", html, StringComparison.Ordinal);
        Assert.Contains("Las épocas de tus películas.", html, StringComparison.Ordinal);
    }


    [Theory]
    [InlineData("neon", "barwrap")]
    [InlineData("aura", "radial-month-item")]
    [InlineData("constellation", "constellation-month-item")]
    [InlineData("hyperloop", "wave-month-item")]
    public void MonthlyChartHighlightsHoveredMonthWithLightweightHeartbeat(string preset, string expectedTarget)
    {
        var stats = WrappedStatisticsCalculator.Calculate([], "u1", 2026) with
        {
            MonthlyActivity =
            [
                new MonthlyActivity(1, 2, 60),
                new MonthlyActivity(2, 1, 30)
            ]
        };
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);

        var html = new StandaloneHtmlRenderer().Render(report, preset: preset);

        Assert.Contains(expectedTarget, html, StringComparison.Ordinal);
        Assert.Contains("enero: 60 minutos de visionado", html, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("@keyframes month-heartbeat", html, StringComparison.Ordinal);
        Assert.Contains("animation:month-heartbeat 1.15s ease-in-out infinite", html, StringComparison.Ordinal);
        Assert.Contains("@media(hover:hover) and (prefers-reduced-motion:no-preference)", html, StringComparison.Ordinal);
        Assert.Contains("prefers-reduced-motion:reduce", html, StringComparison.Ordinal);
        Assert.Contains("@media(hover:hover) and (pointer:fine)", html, StringComparison.Ordinal);
    }


    [Fact]
    public void EmbedsTransparentFooterLogoAsSelfContainedWebp()
    {
        var assembly = typeof(StandaloneHtmlRenderer).Assembly;
        var chunks = new List<string>();
        for (var index = 1; index <= 6; index++)
        {
            var resourceName = $"Jellyfin.Plugin.ElArcaWrapped.Assets.FooterLogo.footer-logo-{index:00}.b64";
            using var stream = assembly.GetManifestResourceStream(resourceName);
            Assert.NotNull(stream);
            using var reader = new StreamReader(stream!, Encoding.ASCII);
            chunks.Add(reader.ReadToEnd());
        }

        var bytes = Convert.FromBase64String(string.Concat(chunks));
        Assert.Equal("RIFF", Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal("WEBP", Encoding.ASCII.GetString(bytes, 8, 4));

        var report = WrappedReportDataFactory.Create(
            WrappedStatisticsCalculator.Calculate([], "u1", 2026),
            "User",
            DateTimeOffset.UtcNow);
        var html = new StandaloneHtmlRenderer().Render(report);

        Assert.Contains("<img class=\"product-logo\"", html, StringComparison.Ordinal);
        Assert.Contains("src=\"data:image/webp;base64,", html, StringComparison.Ordinal);
        Assert.Contains("Generated with El Arca Wrapped. All rights reserved 2027.", html, StringComparison.Ordinal);
    }


    [Fact]
    public void EmbeddedViewerGetsNativeNavigationAndStaticHeroFallbacks()
    {
        var stats = WrappedStatisticsCalculator.Calculate([], "u1", 2026) with
        {
            MonthlyActivity =
            [
                new MonthlyActivity(1, 2, 60),
                new MonthlyActivity(2, 1, 30)
            ]
        };
        var report = WrappedReportDataFactory.Create(stats, "User", DateTimeOffset.UtcNow);

        var neonHtml = new StandaloneHtmlRenderer().Render(report, preset: "neon");
        Assert.Contains("<details open class=\"full-report-access\"", neonHtml, StringComparison.Ordinal);
        Assert.Contains(".full-report .story.profile{padding:38px 34px}", neonHtml, StringComparison.Ordinal);
        Assert.Contains("<a class=\"story-report-button\" href=\"#full-report\"", neonHtml, StringComparison.Ordinal);
        Assert.Contains("href=\"#story-experience\" data-story-back", neonHtml, StringComparison.Ordinal);
        Assert.Contains("id=\"story-cover\"", neonHtml, StringComparison.Ordinal);
        Assert.Contains("<svg class=\"neon-ship-fallback\"", neonHtml, StringComparison.Ordinal);
        Assert.Contains("let zoom = 1.7", neonHtml, StringComparison.Ordinal);
        Assert.Contains("canvas.addEventListener('wheel'", neonHtml, StringComparison.Ordinal);
        Assert.Contains("pinchStart.zoom * (distance / pinchStart.distance)", neonHtml, StringComparison.Ordinal);
        Assert.Contains("data-month-item", neonHtml, StringComparison.Ordinal);
        Assert.Contains("month-touch-active", neonHtml, StringComparison.Ordinal);

        var constellationHtml = new StandaloneHtmlRenderer().Render(report, preset: "constellation");
        Assert.Contains("<svg class=\"constellation-galaxy-fallback\"", constellationHtml, StringComparison.Ordinal);
        Assert.Contains("Math.sin(angle) * radius, size", constellationHtml, StringComparison.Ordinal);
        Assert.Contains("galaxy-caption", constellationHtml, StringComparison.Ordinal);

        var hyperloopHtml = new StandaloneHtmlRenderer().Render(report, preset: "hyperloop");
        Assert.Contains("wave-month-label", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("width=\"960\" height=\"280\"", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("id=\"hyperloopBars-story\"", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("id=\"hyperloopBars-report\"", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("url(#hyperloopWave-report)", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("<details open class=\"full-report-access\"", hyperloopHtml, StringComparison.Ordinal);
        Assert.Contains("body.theme-hyperloop .cassette-reel-left,body.theme-hyperloop .cassette-reel-right{animation-direction:normal!important}", hyperloopHtml, StringComparison.Ordinal);
    }


}
