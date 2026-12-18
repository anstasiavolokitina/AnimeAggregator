using AnimeAggregator.Core.Entities;

namespace AnimeAggregator.Core;

//Базовый фильтр, наследники задают свое условие
public abstract class Filter
{
    public abstract string Title { get; }//описание для меню
    public abstract bool Match(Anime a);
    public List<Anime> Apply(IEnumerable<Anime> list) => list.Where(Match).ToList();
}

public class GenreFilter : Filter//фильтр по жанрам 
{
    private readonly string genre;
    public GenreFilter(string genre) => this.genre = genre;
    public override string Title => $"жанр = {genre}";
    public override bool Match(Anime a) => a.Genres.Contains(genre, StringComparer.OrdinalIgnoreCase);
}

public class TypeFilter : Filter//фильтр по типам
{
    private readonly string type;
    public TypeFilter(string type) => this.type = type;
    public override string Title => $"тип = {type}";
    public override bool Match(Anime a) => a.Type.Equals(type, StringComparison.OrdinalIgnoreCase);
}

public class RatingFilter : Filter//фильтр по рейтигу
{
    private readonly double min, max;
    public RatingFilter(double min, double max) { this.min = min; this.max = max; }
    public override string Title => $"рейтинг {min}-{max}";
    public override bool Match(Anime a) => a.Rating >= min && a.Rating <= max;//без оценки не проходит
}

public class MembersFilter : Filter//фильтр по количеству зрителей
{
    private readonly int min;
    public MembersFilter(int min) => this.min = min;
    public override string Title => $"зрителей от {min}";
    public override bool Match(Anime a) => a.Members >= min;
}
