using System.Text;

namespace SnapMark.Services;

/// <summary>
/// Превращает распознанные строки в Markdown: крупная короткая строка — заголовок,
/// строка с маркером — пункт списка, остальное — абзацы.
/// </summary>
public static class MarkdownWriter
{
    public static string FromOcr(TextRecognizer.OcrResult result)
    {
        var lines = result.Lines.Where(l => l.Words.Count > 0).ToList();
        if (lines.Count == 0) return "";

        var heights = lines.Select(LineHeight).OrderBy(h => h).ToList();
        double median = heights[heights.Count / 2];

        var builder = new StringBuilder();
        bool inList = false;

        foreach (var line in lines)
        {
            var text = line.Text.Trim();
            if (text.Length == 0) continue;

            if (IsBullet(text, out var body))
            {
                builder.AppendLine("- " + body);
                inList = true;
                continue;
            }

            double height = LineHeight(line);
            if (height > median * 1.25 && text.Length <= 90)
            {
                builder.AppendLine();
                builder.AppendLine((height > median * 1.75 ? "# " : "## ") + text);
                builder.AppendLine();
                inList = false;
                continue;
            }

            if (!inList) builder.AppendLine();
            builder.AppendLine(text);
            inList = false;
        }

        return builder.ToString().Trim();
    }

    static double LineHeight(TextRecognizer.OcrLine line) => line.Words.Average(w => w.H);

    static bool IsBullet(string text, out string body)
    {
        foreach (var mark in new[] { "• ", "· ", "- ", "– ", "— " })
        {
            if (!text.StartsWith(mark, StringComparison.Ordinal)) continue;
            body = text[mark.Length..].Trim();
            return body.Length > 0;
        }

        body = text;
        return false;
    }
}
