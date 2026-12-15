// SPDX-FileCopyrightText: 2026 Ame <ame@akeoot.org>
// SPDX-License-Identifier: LGPL-3.0-or-later

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;

using ZenMonitor.Core.Abstractions;

namespace ZenMonitor.Core.Debug;

internal sealed class MethodExecutor(ITelemetryHub telemetry)
{
    private const int MaxPrettyDepth = 2;

    private readonly Dictionary<string, (Action Update, Func<object> GetSnapshot)> _telemetryMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["cpu"] = (telemetry.Cpu.Update, telemetry.Cpu.GetSnapshot),
        ["drive"] = (telemetry.Drive.Update, telemetry.Drive.GetSnapshot),
        ["gpu"] = (telemetry.Gpu.Update, telemetry.Gpu.GetSnapshot),
        ["memory"] = (telemetry.Memory.Update, telemetry.Memory.GetSnapshot),
        ["network"] = (telemetry.Network.Update, telemetry.Network.GetSnapshot),
        ["process"] = (telemetry.Process.Update, telemetry.Process.GetSnapshot),
        ["system"] = (telemetry.System.Update, telemetry.System.GetSnapshot),
    };

    public void Execute(Options opts)
    {
        var categories = ResolveCategories(opts.DumpCategories);
        if (categories.Count == 0)
            return;

        Console.WriteLine("\n\n--- Updating Snapshots ---\n\n");
        foreach (var category in categories)
            _telemetryMap[category].Update();
        DelayWithSpace();
        foreach (var category in categories)
            _telemetryMap[category].Update();

        var snapshots = categories.Select(category => _telemetryMap[category].GetSnapshot());
        Console.WriteLine("\n\n--- Output ---\n\n");
        Console.WriteLine(string.Join("\n\n", snapshots.Select(SerializeSnapshot)));
    }

    private List<string> ResolveCategories(IEnumerable<string> categories)
    {
        var resolved = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var value in categories)
        {
            foreach (var category in value.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (category.Equals("all", StringComparison.OrdinalIgnoreCase))
                {
                    foreach (var key in _telemetryMap.Keys)
                    {
                        if (seen.Add(key))
                            resolved.Add(key);
                    }
                    continue;
                }

                if (!_telemetryMap.TryGetValue(category, out _))
                {
                    throw new ArgumentException(
                        $"Unknown category: {category}. Available categories: all, {string.Join(", ", _telemetryMap.Keys)}");
                }

                var canonicalKey = _telemetryMap.Keys.First(key => key.Equals(category, StringComparison.OrdinalIgnoreCase));
                if (seen.Add(canonicalKey))
                    resolved.Add(canonicalKey);
            }
        }

        return resolved;
    }

    private static string SerializeSnapshot(object snapshot)
    {
        var builder = new StringBuilder();
        WriteElement(builder, JsonSerializer.SerializeToElement(snapshot), 0);
        return builder.ToString();
    }

    private static void WriteElement(StringBuilder builder, JsonElement element, int depth)
    {
        if (depth >= MaxPrettyDepth || element.ValueKind is not (JsonValueKind.Object or JsonValueKind.Array))
        {
            builder.Append(element.GetRawText());
            return;
        }

        if (element.ValueKind == JsonValueKind.Object)
            WriteObject(builder, element, depth);
        else
            WriteArray(builder, element, depth);
    }

    private static void WriteObject(StringBuilder builder, JsonElement element, int depth)
    {
        if (!element.EnumerateObject().Any())
        {
            builder.Append("{}");
            return;
        }

        builder.Append('{');
        var first = true;
        foreach (var property in element.EnumerateObject())
        {
            if (!first)
                builder.Append(',');
            first = false;

            WriteIndent(builder, depth + 1);
            builder.Append(JsonSerializer.Serialize(property.Name));
            builder.Append(": ");
            WriteElement(builder, property.Value, depth + 1);
        }
        WriteIndent(builder, depth);
        builder.Append('}');
    }

    private static void WriteArray(StringBuilder builder, JsonElement element, int depth)
    {
        if (element.GetArrayLength() == 0)
        {
            builder.Append("[]");
            return;
        }

        builder.Append('[');
        var first = true;
        foreach (var item in element.EnumerateArray())
        {
            if (!first)
                builder.Append(',');
            first = false;

            WriteIndent(builder, depth + 1);
            WriteElement(builder, item, depth + 1);
        }
        WriteIndent(builder, depth);
        builder.Append(']');
    }

    private static void WriteIndent(StringBuilder builder, int depth)
    {
        builder.Append('\n');
        builder.Append(' ', depth * 2);
    }

    private static void DelayWithSpace()
    {
        Console.WriteLine("\n\n--- Separating Updates ---\n\n");
        Thread.Sleep(1000);
    }
}
