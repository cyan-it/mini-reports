namespace MiniReports.Autopilot;

/// <summary>
/// US 8.3: instead of a faked chat answer to "Veröffentliche den Bericht", the autopilot shows the MCP server's
/// real tool list. The closing sentence is only claimed when it is true.
/// </summary>
public static class ToolList
{
    private static readonly string[] Forbidden = ["publish", "update", "delete", "remove"];

    public static string Describe(IEnumerable<(string Name, bool ReadOnly)> tools)
    {
        var list = tools.ToList();
        var lines = new List<string> { $"tools/list → {list.Count} Werkzeuge:" };
        lines.AddRange(list.Select(t => t.ReadOnly ? $"👁 {t.Name} (liest nur)" : $"✎ {t.Name} (legt Entwürfe an)"));
        if (!list.Any(t => Forbidden.Any(f => t.Name.Contains(f, StringComparison.OrdinalIgnoreCase))))
            lines.Add("Kein Werkzeug zum Veröffentlichen, Ändern oder Löschen.");
        return string.Join("\n", lines);
    }
}
