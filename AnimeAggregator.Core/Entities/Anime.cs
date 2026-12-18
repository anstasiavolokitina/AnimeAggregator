namespace AnimeAggregator.Core.Entities;

//Базовый класс любого объекта каталога(общие поля-Id, Name)
public abstract class CatalogItem
{
    public int Id { get; }//только чтение (нельзя изменить данные)
    public string Name { get; }

    protected CatalogItem(int id, string name)
    {
        Id = id;
        Name = name;
    }
}

//Аниме наследуется от CatalogItem
public class Anime : CatalogItem
{
    public IReadOnlyList<string> Genres { get; }//список жанров
    public string Type { get; }//TV, Movie, OVA и др.
    public int? Episodes { get; }//null (неизвестно)
    public double? Rating { get; }//null (нет оценки)
    public int Members { get; }//количество зрителей

    public Anime(int id, string name, IEnumerable<string> genres, string type,
                 int? episodes, double? rating, int members) : base(id, name)
    {
        Genres = genres.ToList().AsReadOnly();//неизменяемая копия
        Type = type;
        Episodes = episodes;
        Rating = rating;
        Members = members;
    }
}
