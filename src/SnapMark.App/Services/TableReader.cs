using System.Text;
using static SnapMark.Services.TextRecognizer;

namespace SnapMark.Services;

/// <summary>
/// Собирает таблицу из слов OCR. Колонки определяются по левым краям ячеек:
/// в одной колонке они почти совпадают, поэтому выравнивание устойчивее, чем по центрам.
/// </summary>
public static class TableReader
{
    sealed record Cell(double Left, double Right, string Text);

    public static string ToTsv(OcrResult result)
    {
        var words = result.Lines.SelectMany(l => l.Words).Where(w => !string.IsNullOrWhiteSpace(w.Text)).ToList();
        if (words.Count < 3) return "";

        double height = Median(words.Select(w => w.H).ToList());
        if (height <= 0.5) return "";

        var rows = GroupRows(words, height);
        if (rows.Count < 2) return "";

        var cells = rows.Select(r => SplitCells(r, height)).Where(r => r.Count > 0).ToList();
        if (cells.Count < 2) return "";

        var columns = ClusterColumns(cells, height);
        if (columns.Count < 2) return "";

        var builder = new StringBuilder();
        foreach (var row in cells)
        {
            var line = new string[columns.Count];
            Array.Fill(line, "");
            foreach (var cell in row)
            {
                int index = NearestColumn(columns, cell.Left);
                line[index] = line[index].Length == 0 ? cell.Text : line[index] + " " + cell.Text;
            }

            builder.AppendLine(string.Join('\t', line));
        }

        return builder.ToString().TrimEnd();
    }

    static double Median(List<double> values)
    {
        values.Sort();
        return values.Count == 0 ? 0 : values[values.Count / 2];
    }

    static List<List<OcrWord>> GroupRows(List<OcrWord> words, double height)
    {
        var rows = new List<List<OcrWord>>();
        foreach (var word in words.OrderBy(w => w.Y + w.H / 2))
        {
            double center = word.Y + word.H / 2;
            var last = rows.LastOrDefault();
            if (last is not null && Math.Abs(RowCenter(last) - center) <= height * 0.55)
                last.Add(word);
            else
                rows.Add(new List<OcrWord> { word });
        }

        return rows.OrderBy(RowCenter).ToList();
    }

    static double RowCenter(List<OcrWord> row) => row.Average(w => w.Y + w.H / 2);

    /// <summary>Слова строки → ячейки: разрыв больше высоты строки — новая колонка.</summary>
    static List<Cell> SplitCells(List<OcrWord> row, double height)
    {
        var cells = new List<Cell>();
        var ordered = row.OrderBy(w => w.X).ToList();

        double left = ordered[0].X, right = ordered[0].X + ordered[0].W;
        var text = new StringBuilder(ordered[0].Text);

        for (int i = 1; i < ordered.Count; i++)
        {
            var word = ordered[i];
            double gap = word.X - right;
            if (gap <= Math.Max(4, height * 0.9))
            {
                text.Append(' ').Append(word.Text);
                right = Math.Max(right, word.X + word.W);
            }
            else
            {
                cells.Add(new Cell(left, right, text.ToString()));
                left = word.X;
                right = word.X + word.W;
                text.Clear().Append(word.Text);
            }
        }

        cells.Add(new Cell(left, right, text.ToString()));
        return cells;
    }

    /// <summary>Колонки: левые края ячеек, сгруппированные с допуском чуть больше высоты строки.</summary>
    static List<double> ClusterColumns(List<List<Cell>> rows, double height)
    {
        double tolerance = Math.Max(10, height * 1.25);
        var lefts = rows.SelectMany(r => r).Select(c => c.Left).OrderBy(x => x).ToList();

        var columns = new List<double>();
        foreach (var left in lefts)
        {
            if (columns.Count > 0 && Math.Abs(columns[^1] - left) <= tolerance)
                columns[^1] = (columns[^1] + left) / 2;
            else
                columns.Add(left);
        }

        return columns;
    }

    static int NearestColumn(List<double> columns, double left)
    {
        int best = 0;
        double distance = double.MaxValue;
        for (int i = 0; i < columns.Count; i++)
        {
            double d = Math.Abs(columns[i] - left);
            if (d >= distance) continue;
            distance = d;
            best = i;
        }

        return best;
    }
}
