using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace DaleScript.Runtime;

public static class DaleRuntime
{
    public static void MailDale(object? value) =>
        Console.WriteLine(DaleFormatter.Format(value));
}

public static class DaleFormatter
{
    public static string Format(object? value) =>
        Format(value, new HashSet<object>(ReferenceEqualityComparer.Instance));

    private static string Format(object? value, HashSet<object> active)
    {
        if (value is null) return "null";
        if (value is string s) return s;
        if (value is char c) return c.ToString();
        if (value is bool b) return b ? "true" : "false";

        if (value is IDictionary dictionary)
        {
            if (!active.Add(value)) return "{...}";
            try
            {
                var entries = new List<string>();
                foreach (DictionaryEntry entry in dictionary)
                    entries.Add($"{Format(entry.Key, active)}: {Format(entry.Value, active)}");
                return "{" + string.Join(", ", entries) + "}";
            }
            finally { active.Remove(value); }
        }

        if (value is IEnumerable enumerable)
        {
            if (!active.Add(value)) return "[...]";
            try
            {
                var items = new List<string>();
                foreach (var item in enumerable)
                    items.Add(Format(item, active));
                return "[" + string.Join(", ", items) + "]";
            }
            finally { active.Remove(value); }
        }

        if (value is IFormattable formattable)
            return formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty;

        // Give records and ordinary objects a useful property-based representation.
        var properties = value.GetType()
            .GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .ToArray();

        if (properties.Length > 0)
        {
            if (!active.Add(value)) return "{...}";
            try
            {
                var fields = properties.Select(p =>
                {
                    object? propertyValue;
                    try { propertyValue = p.GetValue(value); }
                    catch { propertyValue = "<unavailable>"; }
                    return $"{p.Name}: {Format(propertyValue, active)}";
                });
                return $"{value.GetType().Name} {{ {string.Join(", ", fields)} }}";
            }
            finally { active.Remove(value); }
        }

        return value.ToString() ?? string.Empty;
    }
}
