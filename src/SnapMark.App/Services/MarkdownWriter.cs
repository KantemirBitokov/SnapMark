using System.Text;

namespace SnapMark.Services;

/// <summary>
/// Превращает распознанные строки в Markdown. Заголовки — по относительной высоте строк,
/// списки — по маркеру или по отступу (движок часто «съедает» сам символ маркера),
/// у пунктов списка поднимаем первую букву: OCR любит отдавать её строчной.
/// </summary>
public static class MarkdownWriter
{
    static readonly char[] Bullets = { '•', '·', '▪', '◦', '●', '○', '■', '□', '‣', '*' };

    public static string FromOcr(TextRecognizer.OcrResult result)
    {
        var lines = result.Lines
            .Where(l => l.Words.Count > 0)
            .Select(l => new Line(l.Text.Trim(), l.Words.Average(w => w.H), l.Words.Min(w => w.X)))
            .Where(l => l.Text.Length > 0)
            .ToList();
        if (lines.Count == 0) return "";

        var heights = lines.Select(l => l.Height).OrderBy(h => h).ToList();
        double median = heights[heights.Count / 2];
        double tallest = heights[^1];
        double margin = lines.Min(l => l.Left);
        bool hasTitles = tallest > median * 1.4;

        var builder = new StringBuilder();
        foreach (var line in lines)
        {
            bool indented = line.Left > margin + line.Height * 0.8
                            && line.Text.Length <= 120
                            && line.Height <= median * 1.15;

            if (IsBullet(line.Text, out var body) || indented)
            {
                builder.AppendLine("- " + Capitalize(body));
                continue;
            }

            if (hasTitles && line.Text.Length <= 90)
            {
                if (line.Height >= tallest * 0.92)
                {
                    builder.AppendLine();
                    builder.AppendLine("# " + line.Text);
                    builder.AppendLine();
                    continue;
                }

                if (line.Height >= median * 1.18)
                {
                    builder.AppendLine();
                    builder.AppendLine("## " + line.Text);
                    builder.AppendLine();
                    continue;
                }
            }

            builder.AppendLine(line.Text);
        }

        return builder.ToString().Trim();
    }

    readonly record struct Line(string Text, double Height, double Left);

    /// <summary>Первая буква строки заглавной: «copy and share» из OCR — «Copy and share».</summary>
    static string Capitalize(string text)
    {
        if (text.Length == 0) return text;
        char first = text[0];
        return char.IsLower(first) ? char.ToUpperInvariant(first) + text[1..] : text;
    }

    static bool IsBullet(string text, out string body)
    {
        body = text;

        if (text.Length > 2 && Bullets.Contains(text[0]) && char.IsWhiteSpace(text[1]))
        {
            body = text[2..].Trim();
            return body.Length > 0;
        }

        foreach (var mark in new[] { "- ", "– ", "— " })
        {
            if (!text.StartsWith(mark, StringComparison.Ordinal)) continue;
            body = text[mark.Length..].Trim();
            return body.Length > 0;
        }

        return false;
    }
}
