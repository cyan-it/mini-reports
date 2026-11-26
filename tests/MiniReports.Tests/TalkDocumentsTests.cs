using MiniReports.Web.Talk;

namespace MiniReports.Tests;

public sealed class TalkDocumentsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("talkdocs-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private const string Review = """
        ## Spec review: Report comparison

        **Verdict:** Not ready (2 blockers, 1 major, 0 minor)

        ### Blockers
        1. **Acceptance criteria**: The spec says *compare* but not what.
           - ❓ What is compared?
        2. **Data impact**: Unclear.
           - ❓ Is anything stored?

        ### Major
        1. **Error handling**: Different groupings.

        ### Minor
        None.

        ### Checklist
        | Item | Result |
        |---|---|
        | User goal | ✅ |
        """;

    [Fact]
    public void Renders_markdown_with_tables()
    {
        var html = TalkDocuments.RenderMarkdown("# Title\n\n| a | b |\n|---|---|\n| 1 | 2 |\n");

        Assert.Contains("<h1", html);
        Assert.Contains("<table>", html);
    }

    [Fact]
    public void Raw_html_in_markdown_is_escaped()
    {
        var html = TalkDocuments.RenderMarkdown("Hello <script>alert(1)</script>");

        Assert.DoesNotContain("<script>", html);
    }

    [Fact]
    public void Review_counts_findings_per_severity()
    {
        var review = TalkDocuments.RenderReview(Review);

        Assert.Equal(new ReviewCounts(Blockers: 2, Major: 1, Minor: 0), review.Counts);
    }

    [Fact]
    public void Review_findings_get_a_class_and_a_text_badge()
    {
        var html = TalkDocuments.RenderReview(Review).Html;

        Assert.Equal(2, CountOf(html, "class=\"finding finding-blocker\""));
        Assert.Equal(1, CountOf(html, "class=\"finding finding-major\""));
        Assert.Equal(2, CountOf(html, ">Blocker</span>"));
        Assert.Equal(1, CountOf(html, ">Major</span>"));
        // Nested question bullets are not findings.
        Assert.Equal(3, CountOf(html, "class=\"finding "));
    }

    [Fact]
    public void Review_without_severity_sections_has_no_counts()
    {
        var review = TalkDocuments.RenderReview("# Some notes\n\n1. first\n2. second\n");

        Assert.Null(review.Counts);
        Assert.DoesNotContain("finding", review.Html);
    }

    [Fact]
    public void Loads_a_repo_file_by_relative_path()
    {
        Directory.CreateDirectory(Path.Combine(_root, "specs", "x"));
        File.WriteAllText(Path.Combine(_root, "specs", "x", "spec.md"), "# Spec");

        var doc = TalkDocuments.Load(_root, "specs/x/spec.md");

        Assert.True(doc.Exists);
        Assert.Equal("# Spec", doc.Markdown);
    }

    [Fact]
    public void Missing_file_is_reported_not_thrown()
    {
        var doc = TalkDocuments.Load(_root, "specs/002-demo-feature/review.md");

        Assert.False(doc.Exists);
        Assert.Equal("specs/002-demo-feature/review.md", doc.RelativePath);
    }

    private static int CountOf(string text, string part) =>
        (text.Length - text.Replace(part, "").Length) / part.Length;
}
