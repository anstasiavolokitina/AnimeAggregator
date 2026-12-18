namespace AnimeAggregator.Core;

public static class Constants
{
    public const string Root = "Все жанры";//корень дерева жанров

    //иерархия жанров
    public static readonly Dictionary<string, List<string>> Subgenres = new()
    {
        [Root] = new() { "Напряжённое", "Лёгкое", "Другие миры", "Серьёзное" },
        ["Напряжённое"] = new() { "Action", "Thriller", "Horror", "Mystery", "Police" },
        ["Лёгкое"] = new() { "Comedy", "Slice of Life", "Romance", "School", "Kids", "Music" },
        ["Другие миры"] = new() { "Fantasy", "Sci-Fi", "Adventure", "Magic", "Space" },
        ["Серьёзное"] = new() { "Drama", "Historical", "Psychological", "Military" },
    };
}
