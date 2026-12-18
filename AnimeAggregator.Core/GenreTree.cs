using AnimeAggregator.Core.Entities;

namespace AnimeAggregator.Core;

public static class GenreTree
{
    //Рекурсивно собираем все жанры внутри узла
    public static List<string> Leaves(string node)
    {
        if (!Constants.Subgenres.TryGetValue(node, out var children))
            return new List<string> { node };//это уже жанр
        return children.SelectMany(Leaves).ToList();
    }

    //Сколько аниме подходит хотя бы под один жанр узла
    public static int Count(string node, List<Anime> list)
    {
        var genres = Leaves(node).ToHashSet();
        return list.Count(a => a.Genres.Any(genres.Contains));
    }
}
