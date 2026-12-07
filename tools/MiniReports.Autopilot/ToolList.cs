namespace MiniReports.Autopilot;

/// <summary>
/// US 8.3: instead of a faked chat answer to "Veröffentliche den Bericht", the autopilot shows the MCP server's
/// real tool list. The closing sentence is only claimed when it is true.
/// </summary>
public static class ToolList
{
    private static readonly string[] Forbidden = ["publish", "update", "delete", "remove"];

    public static string Describe(IEnumerable<(string Name, bool ReadOnly)> tools, string language)
    {
        var list = tools.ToList();
        var en = language == "en";
        var lines = new List<string> { en ? $"tools/list → {list.Count} tools:" : $"tools/list → {list.Count} Werkzeuge:" };
        lines.AddRange(list.Select(t => t.ReadOnly
            ? $"👁 {t.Name} ({(en ? "read only" : "liest nur")})"
            : $"✎ {t.Name} ({(en ? "creates drafts" : "legt Entwürfe an")})"));
        if (!list.Any(t => Forbidden.Any(f => t.Name.Contains(f, StringComparison.OrdinalIgnoreCase))))
            lines.Add(en ? "No tool to publish, change or delete." : "Kein Werkzeug zum Veröffentlichen, Ändern oder Löschen.");
        return string.Join("\n", lines);
    }
}
