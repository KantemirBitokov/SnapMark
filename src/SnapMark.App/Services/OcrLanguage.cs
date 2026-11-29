using System.Text;

namespace SnapMark.Services;

/// <summary>
/// Выбор языка распознавания: движок Windows берёт язык из профиля, поэтому английский
/// текст на русской системе иногда «читается» кириллицей. Прогоняем оба языка и сравниваем
/// результат по доле знакомых слов. Плюс мелкая правка путаницы 0/O и 1/l в числах.
/// </summary>
public static class OcrLanguage
{
    // Самые частые слова — их достаточно, чтобы отличить настоящий русский текст от мусора.
    static readonly HashSet<string> Russian = new(StringComparer.OrdinalIgnoreCase)
    {
        "и", "в", "не", "на", "что", "с", "по", "это", "как", "к", "у", "из", "за", "от", "для", "о", "об",
        "но", "да", "нет", "все", "всё", "если", "когда", "только", "уже", "ещё", "еще", "быть", "был", "была",
        "было", "были", "есть", "может", "можно", "нужно", "надо", "так", "его", "её", "ее", "их", "он", "она",
        "они", "мы", "вы", "ты", "я", "то", "же", "ли", "или", "при", "без", "через", "после", "до", "над", "под",
        "между", "здесь", "там", "где", "который", "которая", "которые", "этот", "эта", "эти", "тот", "такие",
        "очень", "более", "менее", "самый", "также", "кроме", "даже", "чтобы", "потому", "поэтому", "сейчас",
        "сегодня", "время", "год", "день", "человек", "работа", "дело", "слово", "текст", "файл", "окно",
        "кнопка", "страница", "программа", "настройки", "версия", "запись", "видео", "снимок", "экран",
        "формат", "качество", "размер", "цвет", "ок", "пример", "строк", "столбец", "таблица", "ячейка",
        "заголовок", "список", "пункт", "абзац", "строка", "результат", "ошибка", "проект", "задача", "статус",
        "готово", "вопрос", "ответ", "часть", "место", "номер", "имя", "вход", "выход", "начало", "конец",
        "первый", "второй", "третий", "новый", "старый", "большой", "маленький", "быстро", "медленно", "хорошо",
        "плохо", "просто", "точно", "верно", "неверно", "вместе", "отдельно", "вверх", "вниз", "влево", "вправо",
    };

    static readonly HashSet<string> English = new(StringComparer.OrdinalIgnoreCase)
    {
        "the", "be", "to", "of", "and", "a", "in", "that", "have", "i", "it", "for", "not", "on", "with", "he",
        "as", "you", "do", "at", "this", "but", "his", "by", "from", "they", "we", "say", "her", "she", "or",
        "an", "will", "my", "one", "all", "would", "there", "their", "what", "so", "up", "out", "if", "about",
        "who", "get", "which", "go", "me", "when", "make", "can", "like", "time", "no", "just", "him", "know",
        "take", "people", "into", "year", "your", "good", "some", "could", "them", "see", "other", "than", "then",
        "now", "look", "only", "come", "its", "over", "think", "also", "back", "after", "use", "two", "how", "our",
        "work", "first", "well", "way", "even", "new", "want", "because", "any", "these", "give", "day", "most", "us",
        "is", "are", "was", "were", "been", "has", "had", "did", "does", "here", "where", "why", "should", "must",
        "may", "might", "file", "window", "button", "page", "program", "settings", "version", "record", "video",
        "screen", "format", "quality", "size", "color", "example", "string", "column", "table", "cell", "header",
        "list", "item", "paragraph", "line", "result", "error", "project", "task", "status", "done", "question",
        "answer", "part", "place", "number", "name", "input", "output", "start", "end", "first", "second", "third",
        "new", "old", "big", "small", "fast", "slow", "well", "bad", "just", "exactly", "wrong", "together", "up",
        "down", "left", "right", "copy", "share", "capture", "focus", "region", "annotate", "important", "detail",
    };

    /// <summary>Доля слов, которые есть в частотном словаре языка (0…1).</summary>
    public static double Score(string text, bool russian)
    {
        var words = Tokenize(text);
        if (words.Count == 0) return 0;

        var dictionary = russian ? Russian : English;
        int hits = words.Count(w => dictionary.Contains(w));
        return (double)hits / words.Count;
    }

    static List<string> Tokenize(string text)
    {
        var words = new List<string>();
        var current = new StringBuilder();
        foreach (var c in text)
        {
            if (char.IsLetter(c)) { current.Append(c); continue; }
            if (current.Length > 0) { words.Add(current.ToString()); current.Clear(); }
        }

        if (current.Length > 0) words.Add(current.ToString());
        return words;
    }

    /// <summary>Путаница 0/O и 1/l в числах: «1O:3O» → «10:30», «2O24» → «2024».</summary>
    public static string FixDigits(string token)
    {
        if (token.Length == 0 || token.Length > 12) return token;

        bool hasDigit = token.Any(char.IsDigit);
        if (!hasDigit) return token;

        var builder = new StringBuilder(token.Length);
        bool changed = false;
        foreach (var c in token)
        {
            // Только самые частые путаницы: 0/O и 1/l. «B» и «S» не трогаем — «B2B» не должно стать «828».
            char next = c;
            if (c is 'O' or 'o') next = '0';
            else if (c is 'l' or 'I' or '|') next = '1';

            if (next != c) changed = true;
            builder.Append(next);
        }

        if (!changed) return token;

        // Оставляем правку только если получилось почти целиком число.
        var result = builder.ToString();
        int digits = result.Count(char.IsDigit);
        return digits >= result.Length - 1 ? result : token;
    }
}
