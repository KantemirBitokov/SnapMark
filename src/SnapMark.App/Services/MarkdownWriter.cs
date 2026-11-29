using System.Text;

namespace SnapMark.Services;

/// <summary>
/// Превращает распознанные строки в Markdown: заголовки определяются по относительной высоте
/// строк (самая крупная группа — «#», следующая — «##»), маркеры списков и абзацы сохраняются.
/// </summary>
public static class MarkdownWriter
{
    static readonly char[] Bullets = { '•', '·', '▪', '◦', '●', '○', '■', '□', '‣', '*' };

    public static string FromOcr(TextRecognizer.OcrResult result)
    {
        var lines = result.Lines
            .Where(l => l.Words.Count > 0)
            .Select(l => new Line(l.Text.Trim(), l.Words.Average(w => w.H)))
            .Where(l => l.Text.Length > 0)
            .ToList();
        if (lines.Count == 0) return "";

        var heights = lines.Select(l => l.Height).OrderBy(h => h).ToList();
        double median = heights[heights.Count / 2];
        double tallest = heights[^1];
        bool hasTitles = tallest > median * 1.4;

        var builder = new StringBuilder();
        foreach (var line in lines)
        {
            if (IsBullet(line.Text, out var body))
            {
                builder.AppendLine("- " + body);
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

    readonly record struct Line(string Text, double Height);

    static bool IsBullet(string text, out string body)
    {
        body = text;

        // Маркер-символ в начале строки.
        if (text.Length > 2 && Bullets.Contains(text[0]) && char.IsWhiteSpace(text[1]))
        {
            body = text[2..].Trim();
            return body.Length > 0;
        }

        // Дефис/тире с пробелом — обычный markdown-список.
        foreach (var mark in new[] { "- ", "– ", "— " })
        {
            if (!text.StartsWith(mark, StringComparison.Ordinal)) continue;
            body = text[mark.Length..].Trim();
            return body.Length > 0;
        }

        return false;
    }
}
