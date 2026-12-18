using AnimeAggregator.Core;
using AnimeAggregator.Core.Entities;
using AnimeAggregator.Core.Extensions;
using NUnit.Framework;

namespace AnimeAggregator.Tests;

[TestFixture]
public class CatalogTests
{
    private const string Good = "1,Naruto,\"Action, Comedy\",TV,220,7.8,1000";//правильная строка

    //битые строки(пустая, id, не являющееся числом, пустое имя, рейтинг > 10, зрителей <0)
    [TestCase("")]
    [TestCase("abc,Name,Action,TV,1,5,10")]
    [TestCase("1,,Action,TV,1,5,10")]
    [TestCase("1,Name,Action,TV,1,15,10")]
    [TestCase("1,Name,Action,TV,1,5,-3")]
    public void BadLineIsNull(string line) => Assert.That(Loader.Parse(line), Is.Null);

    [Test]
    public void GoodLineIsParsed()//правильная строка (имя и два жанра)
    {
        var a = Loader.Parse(Good)!;
        Assert.That(a.Name, Is.EqualTo("Naruto"));
        Assert.That(a.Genres.Count, Is.EqualTo(2));
    }

    [Test]
    public void DuplicatesAreSkipped()//если одинаковые строки, то первая загружается, а вторая скипается
    {
        var list = Loader.Load(new[] { "header", Good, Good }, out int skipped);
        Assert.That(list, Has.Count.EqualTo(1));
        Assert.That(skipped, Is.EqualTo(1));
    }

    [Test]
    public void RatingFilterWorks()//фильтр рейтинга
    {
        var a = Loader.Parse(Good)!;
        Assert.That(new RatingFilter(7, 8).Match(a), Is.True);//7.8 входит в диапазон
        Assert.That(new RatingFilter(8, 10).Match(a), Is.False);//7.8 не входит
    }

    [Test]
    public void SearchWorks()//поиск(словарем, линейным или бинарным)
    {
        var s = new Search(new List<Anime> { Loader.Parse(Good)! });
        Assert.That(s.Exact("naruto"), Has.Count.EqualTo(1));
        Assert.That(s.ByPart("aru"), Has.Count.EqualTo(1));
        Assert.That(s.ByRating(7.8, 7.8), Has.Count.EqualTo(1));
        Assert.That(s.ByRating(9, 10), Is.Empty);
    }

    [Test]
    public void MergeSortWorks()//сортировка слиянием
    {
        var a = Loader.Parse(Good)!;
        var b = Loader.Parse("2,B,Action,TV,1,5,5")!;
        var sorted = Sorter.Merge(new List<Anime> { a, b }, (x, y) => x.Members.CompareTo(y.Members));
        Assert.That(sorted[0].Id, Is.EqualTo(2));
    }
    //
    [TestCase("Dune", 10, "Dune")]
    [TestCase("The Lord Of The Rings", 10, "The Lor...")]
    public void ShortenWorks(string text, int width, string expected) =>
        Assert.That(text.Shorten(width), Is.EqualTo(expected));

    [Test]
    public void GenreTreeCountsAnimeOnce()//если у аниме 2 жанра в корне дерева, то это считается за один жанр
    {
        var list = new List<Anime> { Loader.Parse(Good)! };//два жанра в разных ветках
        Assert.That(GenreTree.Count(Constants.Root, list), Is.EqualTo(1));
    }
}
