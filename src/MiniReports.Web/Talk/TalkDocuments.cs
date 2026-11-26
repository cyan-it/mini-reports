using Markdig;
using Markdig.Renderers;
using Markdig.Renderers.Html;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using MiniReports.Core.Data;

namespace MiniReports.Web.Talk;

public sealed record TalkDocument(string RelativePath, bool Exists, string Markdown);

public sealed record ReviewCounts(int Blockers, int Major, int Minor);

/// <summary>Counts are null when the file has no Blockers/Major/Minor sections (then it is shown as plain Markdown).</summary>
public sealed record RenderedReview(string Html, ReviewCounts? Counts);

/// <summary>Renders the spec and the spec review of the demo feature for the Talk Mode page.</summary>
public static class TalkDocuments
{
    public const string SpecPath = "specs/002-demo-feature/spec.md";
    public const string ReviewPath = "specs/002-demo-feature/review.md";

    // Only repo files at fixed paths are rendered; raw HTML is still disabled so nothing in them can inject markup.
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UseSoftlineBreakAsHardlineBreak() // spec headers are one "**Key**: value" per line
        .DisableHtml()
        .Build();

    public static TalkDocument Load(string relativePath) =>
        Load(RepoPaths.FindRoot(AppContext.BaseDirectory), relativePath);

    public static TalkDocument Load(string repoRoot, string relativePath)
    {
        var path = Path.Combine(repoRoot, relativePath);
        return File.Exists(path)
            ? new TalkDocument(relativePath, true, File.ReadAllText(path))
            : new TalkDocument(relativePath, false, "");
    }

    public static string RenderMarkdown(string markdown) => Markdown.ToHtml(markdown, Pipeline);

    /// <summary>
    /// Every top-level list item under a "### Blockers", "### Major" or "### Minor" heading is a finding:
    /// it gets the classes <c>finding finding-{severity}</c> and a text badge, and it is counted.
    /// </summary>
    public static RenderedReview RenderReview(string markdown)
    {
        var document = Markdown.Parse(markdown, Pipeline);
        var counts = new Dictionary<string, int> { ["blocker"] = 0, ["major"] = 0, ["minor"] = 0 };
        var foundSection = false;
        string? severity = null;

        foreach (var block in document)
        {
            if (block is HeadingBlock heading)
            {
                severity = heading.Level == 3 ? SeverityOf(TextOf(heading)) : heading.Level < 3 ? null : severity;
                foundSection |= severity is not null;
            }
            else if (block is ListBlock list && severity is not null)
            {
                foreach (var item in list.OfType<ListItemBlock>())
                {
                    MarkFinding(item, severity);
                    counts[severity]++;
                }
            }
        }

        var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer);
        Pipeline.Setup(renderer);
        renderer.Render(document);

        var reviewCounts = foundSection ? new ReviewCounts(counts["blocker"], counts["major"], counts["minor"]) : null;
        return new RenderedReview(writer.ToString(), reviewCounts);
    }

    private static string? SeverityOf(string headingText)
    {
        foreach (var severity in (string[])["blocker", "major", "minor"])
        {
            if (headingText.Trim().StartsWith(severity, StringComparison.OrdinalIgnoreCase))
                return severity;
        }
        return null;
    }

    private static void MarkFinding(ListItemBlock item, string severity)
    {
        var attributes = item.GetAttributes();
        attributes.AddClass("finding");
        attributes.AddClass($"finding-{severity}");

        var label = char.ToUpperInvariant(severity[0]) + severity[1..];
        var badge = new HtmlInline($"<span class=\"severity-badge severity-{severity}\">{label}</span> ");
        if (item.FirstOrDefault() is ParagraphBlock { Inline: { } inline })
        {
            if (inline.FirstChild is { } first)
                first.InsertBefore(badge);
            else
                inline.AppendChild(badge);
        }
    }

    private static string TextOf(HeadingBlock heading) =>
        heading.Inline is null ? "" : string.Concat(heading.Inline.Descendants<LiteralInline>().Select(l => l.Content.ToString()));
}
