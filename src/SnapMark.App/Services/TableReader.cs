using System.Text;
using static SnapMark.Services.TextRecognizer;

namespace SnapMark.Services;

/// <summary>
/// Собирает таблицу из слов OCR: слова с общим вертикальным центром — строка,
/// близкие по горизонтали слова — одна ячейка, ячейки выравниваются по колонкам.
/// Результат — TSV, который вставляется в таблицы и Excel.
/// </summary>
public static class TableReader
{
    sealed record Cell(double Left, double Right, double Center, string Text)
    {
        public double Width => Right - Left;
    }

    public static string ToTsv(OcrResult result)
    {
        var words = result.Lines.SelectMany(l => l.Words).Where(w => !string.IsNullOrWhiteSpace(w.Text)).ToList();
        if (words.Count < 3) return "";

        var rows = GroupRows(words);
        if (rows.Count < 2) return "";

        var cells = rows.Select(SplitCells).Where(r => r.Count > 0).ToList();
        if (cells.Count < 2) return "";

        var columns = ClusterColumns(cells);
        if (columns.Count < 2) return "";

        var builder = new StringBuilder();
        foreach (var row in cells)
        {
            var line = new string[columns.Count];
            Array.Fill(line, "");
            foreach (var cell in row)
            {
                int index = NearestColumn(columns, cell.Center);
                line[index] = line[index].Length == 0 ? cell.Text : line[index] + " " + cell.Text;
            }

            builder.AppendLine(string.Join('\t', line));
        }

        return builder.ToString().TrimEnd();
    }

    static List<List<OcrWord>> GroupRows(List<OcrWord> words)
    {
        var rows = new List<List<OcrWord>>();
        foreach (var word in words.OrderBy(w => w.Y + w.H / 2))
        {
            double center = word.Y + word.H / 2;
            var last = rows.LastOrDefault();
            if (last is not null && Math.Abs(RowCenter(last) - center) <= Math.Max(4, last[0].H * 0.55))
                last.Add(word);
            else
                rows.Add(new List<OcrWord> { word });
        }

        return rows.OrderBy(RowCenter).ToList();
    }

    static double RowCenter(List<OcrWord> row) => row.Average(w => w.Y + w.H / 2);

    static List<Cell> SplitCells(List<OcrWord> row)
    {
        var cells = new List<Cell>();
        var ordered = row.OrderBy(w => w.X).ToList();
        double height = ordered[0].H;

        double left = ordered[0].X, right = ordered[0].X + ordered[0].W;
        var text = new StringBuilder(ordered[0].Text);

        for (int i = 1; i < ordered.Count; i++)
        {
            var word = ordered[i];
            double gap = word.X - right;
            if (gap <= Math.Max(6, height * 0.75))
            {
                text.Append(' ').Append(word.Text);
                right = Math.Max(right, word.X + word.W);
            }
            else
            {
                cells.Add(new Cell(left, right, (left + right) / 2, text.ToString()));
                left = word.X;
                right = word.X + word.W;
                text.Clear().Append(word.Text);
            }
        }

        cells.Add(new Cell(left, right, (left + right) / 2, text.ToString()));
        return cells;
    }

    /// <summary>Колонки: центры ячеек, сгруппированные с допуском в половину типичной ширины.</summary>
    static List<double> ClusterColumns(List<List<Cell>> rows)
    {
        var all = rows.SelectMany(r => r).OrderBy(c => c.Center).ToList();
        double width = all.Select(c => c.Width).OrderBy(w => w).ElementAt(all.Count / 2);
        double tolerance = Math.Max(18, width * 0.55);

        var centers = new List<double>();
        foreach (var cell in all)
        {
            if (centers.Count > 0 && Math.Abs(centers[^1] - cell.Center) <= tolerance)
                centers[^1] = (centers[^1] + cell.Center) / 2;
            else
                centers.Add(cell.Center);
        }

        return centers;
    }

    static int NearestColumn(List<double> columns, double center)
    {
        int best = 0;
        double distance = double.MaxValue;
        for (int i = 0; i < columns.Count; i++)
        {
            double d = Math.Abs(columns[i] - center);
            if (d >= distance) continue;
            distance = d;
            best = i;
        }

        return best;
    }
}
