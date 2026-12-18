using AnimeAggregator.Core.Entities;

namespace AnimeAggregator.Core;

public class Search
{
    private readonly List<Anime> all;
    private readonly Dictionary<string, List<Anime>> byName;//словарь для точного поиска
    private readonly List<Anime> byRating;//отсортирован для бинарного поиска

    public Search(List<Anime> list)
    {
        all = list;
        byName = list.GroupBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
                     .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);
        byRating = list.Where(a => a.Rating != null).OrderBy(a => a.Rating).ToList();
    }

    //Линейный поиск по части названия
    public List<Anime> ByPart(string text) =>
        all.Where(a => a.Name.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();

    //Поиск по словарю, точное название
    public List<Anime> Exact(string name) =>
        byName.TryGetValue(name, out var found) ? found.ToList() : new List<Anime>();

    //Бинарный поиск(нахождение первого элемента с нужным рейтингом)
    public List<Anime> ByRating(double min, double max)
    {
        int left = 0, right = byRating.Count;
        while (left < right)
        {
            int mid = (left + right) / 2;
            if (byRating[mid].Rating < min) left = mid + 1;
            else right = mid;
        }
        var result = new List<Anime>();
        for (int i = left; i < byRating.Count && byRating[i].Rating <= max; i++)
            result.Add(byRating[i]);
        return result;
    }
}
