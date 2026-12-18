using System.Diagnostics;
using System.Globalization;

using AnimeAggregator.Core;
using AnimeAggregator.Core.Entities;
using AnimeAggregator.Core.Extensions;

namespace AnimeAggregator;

public class Menu
{
    private const int PageSize = 10;//количество названий аниме в меню
    private readonly List<Anime> all;//все аниме
    private readonly Search search;//поиск по all
    private readonly List<Filter> filters = new();//активные фильтры
    private Comparison<Anime>? order;//выбранная сортировка
    private string orderName = "нет";//когда сортировка не кативна

    public Menu(List<Anime> all)
    {
        this.all = all;
        search = new Search(all);
    }

    //Чтение строки. Если ввод закрыт, то выход
    private static string Read(string text = "> ")
    {
        Console.Write(text);
        var line = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        return line.Trim();
    }

    //Запрашивание числа, пока пользователь не введет правильно
    private static double ReadNumber(string text, double min, double max)
    {
        while (true)
        {
            string s = Read(text).Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double n)
                && n >= min && n <= max) return n;
            Console.WriteLine($"Нужно число от {min} до {max}");
        }
    }

    //Применяем все фильтры и сортировку
    private List<Anime> Current()
    {
        var list = all;
        foreach (var f in filters) list = f.Apply(list);
        return order == null ? list : Sorter.Merge(list, order);
    }

    public void Run()
    {
        while (true)
        {
            string f = filters.Count == 0 ? "нет" : string.Join(", ", filters.Select(x => x.Title));
            Console.WriteLine($"\nАНИМЕ АГРЕГАТОР  Фильтры: {f}  Сортировка: {orderName}");
            Console.WriteLine("1. Показать каталог\n2. Добавить фильтр\n3. Сбросить фильтры\n4. Сортировка\n5. Поиск\n" +
                              "6. Статистика\n7. Дерево жанров\n0. Выход");
            string choice = Read();
            switch (choice)
            {
                case "1": Show(Current()); break;//каталог
                case "2": AddFilter(); break;//добавить фильтр
                case "3": filters.Clear(); break;//сбросить фильтры
                case "4": ChooseSort(); break;//сортировка
                case "5": Find(); break;//поиск
                case "6": Statistics(); break;//статистика
                case "7": Tree(Constants.Root, 0); break;//дерево жанров
                case "0": return;//выход
                default: Console.WriteLine($"Неизвестная команда. Введите число от 0 до 7."); break;//если другую любую клавишу нажали
            }
        }
    }

    //Постраничный вывод
    private void Show(List<Anime> list)
    {
        if (list.Count == 0) { Console.WriteLine("Ничего не найдено"); return; }
        int pages = (list.Count + PageSize - 1) / PageSize;
        int page = 1;
        while (true)
        {
            Console.WriteLine($"\nНайдено: {list.Count}. Страница {page} из {pages}");
            Console.WriteLine($"{"#",5} {"Название",-45} {"Тип",-8} {"Рейтинг",7} {"Зрителей",9}");
            int start = (page - 1) * PageSize;
            for (int i = start; i < Math.Min(start + PageSize, list.Count); i++)
            {
                var a = list[i];
                string name = a.Name.Shorten(45);//обрезаем длинные
                Console.WriteLine($"{i + 1,5} {name,-45} {a.Type,-8} {a.Rating?.ToString("F2") ?? "-",7} {a.Members,9}");
            }
            string cmd = Read("[n] вперед [p] назад [s] к странице [номер] карточка [q] меню\n> ").ToLower();
            if (cmd == "q") return;//меню
            if (cmd == "n" && page < pages) page++;//следующая страница
            else if (cmd == "p" && page > 1) page--;//предыдущая страница
            else if (cmd == "s") page = (int)ReadNumber("Номер страницы: ", 1, pages);//конкретный номер страницы
            else if (int.TryParse(cmd, out int n) && n >= 1 && n <= list.Count) Card(list[n - 1]);//карточка
            else Console.WriteLine("Неверная команда");
        }
    }

    private static void Card(Anime a)//карточка 1 аниме
    {
        Console.WriteLine($"\n{a.Name}\nЖанры: {string.Join(", ", a.Genres)}\nТип: {a.Type}");
        Console.WriteLine($"Эпизодов: {a.Episodes?.ToString() ?? "неизвестно"}");
        Console.WriteLine($"Рейтинг: {a.Rating?.ToString() ?? "нет"}\nЗрителей: {a.Members}");
    }

    private void AddFilter()
    {
        Console.WriteLine("Фильтр: 1) жанр 2) тип 3) рейтинг 4) количество зрителей");
        switch (Read())
        {
            case "1": AddChoice("Жанр", all.SelectMany(a => a.Genres), s => new GenreFilter(s)); break;
            case "2": AddChoice("Тип", all.Select(a => a.Type).Where(t => t != "Unknown"), s => new TypeFilter(s)); break;
            case "3":
                double min = ReadNumber("Рейтинг от (число 0-10, например 7 или 7.5): ", 0, 10);
                filters.Add(new RatingFilter(min, ReadNumber("Рейтинг до: ", min, 10)));
                break;
            case "4": filters.Add(new MembersFilter((int)ReadNumber("Зрителей от: ", 0, int.MaxValue))); break;
            default: Console.WriteLine("Такого фильтра нет"); break;
        }
    }

    //Показываем все значения и просим выбрать одно из них
    private void AddChoice(string name, IEnumerable<string> values, Func<string, Filter> create)
    {
        var list = values.Distinct().OrderBy(v => v).ToList();
        Console.WriteLine($"{name}: {string.Join(", ", list)}");
        string value = Read($"{name}: ");
        string? found = list.FirstOrDefault(v => v.Equals(value, StringComparison.OrdinalIgnoreCase));
        if (found == null) Console.WriteLine("Такого значения нет в списке");
        else filters.Add(create(found));//берем написание из списка
    }

    private void ChooseSort()
    {
        Console.WriteLine("Сортировка: 1) название 2) жанр 3) тип 4) рейтинг 5) зрители 0) без сортировки");
        string choice = Read();
        if (choice == "0") { orderName = "нет"; order = null; return; }
        Comparison<Anime>? compare = choice switch
        {
            "1" => (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
            "2" => (a, b) => string.Compare(a.Genres.FirstOrDefault(), b.Genres.FirstOrDefault()),
            "3" => (a, b) => string.Compare(a.Type, b.Type),
            "4" => (a, b) => Nullable.Compare(a.Rating, b.Rating),
            "5" => (a, b) => a.Members.CompareTo(b.Members),
            _ => null
        };
        if (compare == null) { Console.WriteLine("Такого варианта нет"); return; }
        Console.WriteLine("1) по возрастанию 2) по убыванию");
        string direction = Read();
        if (direction != "1" && direction != "2") { Console.WriteLine("Нет такого варианта"); return; }
        bool down = direction == "2";
        order = down ? (a, b) => compare(b, a) : compare;//по убыванию меняем местами
        string[] names = { "название", "жанр", "тип", "рейтинг", "зрители" };
        orderName = names[int.Parse(choice) - 1] + (down ? " ↓" : " ↑");
    }

    private void Find()
    {
        Console.WriteLine("Поиск: 1) часть названия 2) точное название 3) по рейтингу");
        string choice = Read();
        var timer = new Stopwatch();//замеряем время поиска
        List<Anime> found;
        if (choice == "1" || choice == "2")
        {
            string text = Read("Название: ");
            if (text == "") { Console.WriteLine("Пустой ввод"); return; }
            timer.Start();
            found = choice == "1" ? search.ByPart(text) : search.Exact(text);
        }
        else if (choice == "3")
        {
            double min = ReadNumber("Рейтинг от (число 0-10, например 7 или 7.5): ", 0, 10);
            double max = ReadNumber("Рейтинг до: ", min, 10);
            timer.Start();
            found = search.ByRating(min, max);
        }
        else { Console.WriteLine("Такого варианта нет"); return; }
        Console.WriteLine($"Время поиска: {timer.Elapsed.TotalMilliseconds:F3} мс");
        Show(found);
    }

    private void Statistics()
    {
        if (all.Count == 0) { Console.WriteLine("Данных нет"); return; }
        double average = all.Average(a => a.Members);//середина по зрителям
        int popular = all.Count(a => a.Members > average);
        Console.WriteLine($"Всего: {all.Count}  Средний рейтинг: {all.Average(a => a.Rating):F2}");
        Console.WriteLine($"Всего отметок зрителей: {all.Sum(a => (long)a.Members)}  В среднем: {average:F0}");
        Console.WriteLine($"Популярных (выше среднего): {popular}, остальных: {all.Count - popular}");
        Console.WriteLine($"\n{"Жанр",-16}{"Кол-во",8}{"Ср. рейтинг",14}");
        var genres = all.SelectMany(a => a.Genres.Select(g => (Genre: g, a.Rating)))
                        .GroupBy(x => x.Genre).OrderByDescending(g => g.Count()).Take(10);
        foreach (var g in genres)
            Console.WriteLine($"{g.Key,-16}{g.Count(),8}{g.Average(x => x.Rating),14:F2}");
    }

    //Рекурсивный вывод дерева с отступами
    private void Tree(string node, int level)
    {
        Console.WriteLine($"{new string(' ', level * 4)}{node} ({GenreTree.Count(node, all)})");
        if (!Constants.Subgenres.TryGetValue(node, out var children)) return;
        foreach (var child in children) Tree(child, level + 1);
    }
}
