namespace AnimeAggregator.Core.Extensions;

public static class StringExtensions
{
    //Обрезает длинный текст и добавляет многоточие
    public static string Shorten(this string text, int width) =>
        text.Length <= width ? text : text.Substring(0, width - 3) + "...";
}
