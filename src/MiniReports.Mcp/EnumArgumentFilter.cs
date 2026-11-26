using System.Text.Json;
using MiniReports.Core.Domain;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace MiniReports.Mcp;

/// <summary>
/// Checks enum arguments before the SDK binds them. Without this, a value like "Atlantis" fails inside
/// JSON binding and the AI only gets "An error occurred invoking ...". With it, the AI is told
/// what was wrong and which values are valid, so it can correct itself.
/// </summary>
public static class EnumArgumentFilter
{
    private static readonly Dictionary<string, Type> EnumArguments = new(StringComparer.OrdinalIgnoreCase)
    {
        ["grouping"] = typeof(Grouping),
        ["region"] = typeof(Region),
        ["category"] = typeof(Category),
        ["status"] = typeof(OrderStatus),
    };

    public static McpRequestHandler<CallToolRequestParams, CallToolResult> Apply(
        McpRequestHandler<CallToolRequestParams, CallToolResult> next) =>
        async (context, cancellationToken) =>
        {
            var error = FindInvalidValue(context.Params?.Arguments);
            if (error is not null)
                return new CallToolResult { IsError = true, Content = [new TextContentBlock { Text = error }] };

            return await next(context, cancellationToken);
        };

    private static string? FindInvalidValue(IDictionary<string, JsonElement>? arguments)
    {
        if (arguments is null)
            return null;

        foreach (var (name, value) in arguments)
        {
            var nested = value.ValueKind == JsonValueKind.Object
                ? FindInvalidValue(value.EnumerateObject().ToDictionary(p => p.Name, p => p.Value))
                : null;
            if (nested is not null)
                return nested;

            if (EnumArguments.TryGetValue(name, out var enumType)
                && value.ValueKind == JsonValueKind.String
                && !Enum.TryParse(enumType, value.GetString(), ignoreCase: true, out _))
            {
                return $"Unknown {name} '{value.GetString()}'. Valid values: {string.Join(", ", Enum.GetNames(enumType))}.";
            }
        }

        return null;
    }
}
