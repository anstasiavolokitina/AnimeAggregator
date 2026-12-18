using System.Text;
using AnimeAggregator.Core;
using AnimeAggregator.Core.Entities;

namespace AnimeAggregator;

internal class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;//чтобы правильно вводились русские названия, символы
        var path = Path.Combine(AppContext.BaseDirectory, "anime.csv");//путь к датасету
        List<Anime> all;
        int skipped;
        try { all = Loader.Load(File.ReadLines(path), out skipped); }//загружаем датасет(выдает список аниме и количество пропущенных строк)
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            Console.WriteLine($"Не удалось прочитать файл: {ex.Message}");//елси нет файла или доступа к нему
            return;
        }
        Console.WriteLine($"Загружено: {all.Count}, пропущено строк: {skipped}");
        new Menu(all).Run();//запуск меню
    }
}
