using System.Globalization;
using System.Net;
using System.Text;

using AnimeAggregator.Core.Entities;

namespace AnimeAggregator.Core;

public static class Loader
{
    //Делит строку CSV на поля с учетом кавычек
    public static List<string> Split(string line)
    {
        var parts = new List<string>();
        var current = new StringBuilder();
        bool quoted = false;//внутри кавычек или нет
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"' && quoted && i + 1 < line.Length && line[i + 1] == '"')
            {
                current.Append('"');//две кавычки = одна кавычка
                i++;
            }
            //вход или выход из кавычек
            else if (c == '"') quoted = !quoted;
            else if (c == ',' && !quoted)
            {
                parts.Add(current.ToString());//поле закончилось
                current.Clear();
            }
            else current.Append(c);
        }
        parts.Add(current.ToString());
        return parts;
    }

    //Возвращает null, если строка битая
    public static Anime? Parse(string line)
    {
        var p = Split(line);
        if (p.Count != 7) return null;
        if (!int.TryParse(p[0], out int id)) return null;
        string name = WebUtility.HtmlDecode(p[1]).Trim();//&#039; превращается в '
        if (name == "") return null;
        if (!int.TryParse(p[6], out int members) || members < 0) return null;

        double? rating = null;
        if (p[5] != "")
        {
            if (!double.TryParse(p[5], NumberStyles.Float, CultureInfo.InvariantCulture, out double r)
                || r < 0 || r > 10) return null;
            rating = r;
        }

        int? episodes = int.TryParse(p[4], out int e) && e > 0 ? e : null;
        var genres = p[2].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string type = p[3] == "" ? "Unknown" : p[3];//если тип пустой, то пишется unknown
        return new Anime(id, name, genres, type, episodes, rating, members);
    }

    public static List<Anime> Load(IEnumerable<string> lines, out int skipped)
    {
        var result = new List<Anime>();
        var ids = new HashSet<int>();//чтобы не было повторов
        skipped = 0;
        foreach (var line in lines.Skip(1))//пропуск заголовока
        {
            var anime = Parse(line);
            //битые строки, повторы и аниме 18+ пропускается
            if (anime == null || anime.Genres.Contains("Hentai") || !ids.Add(anime.Id)) skipped++;
            else result.Add(anime);
        }
        return result;
    }
}
