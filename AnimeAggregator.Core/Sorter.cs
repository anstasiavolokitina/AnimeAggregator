using AnimeAggregator.Core.Entities;

namespace AnimeAggregator.Core;

public static class Sorter
{
    //Сортировка слиянием (быстрая)
    public static List<Anime> Merge(List<Anime> list, Comparison<Anime> compare)
    {
        if (list.Count <= 1) return new List<Anime>(list);//база рекурсии
        int mid = list.Count / 2;
        var a = Merge(list.GetRange(0, mid), compare);//левая половина
        var b = Merge(list.GetRange(mid, list.Count - mid), compare);//правая половина
        var result = new List<Anime>(list.Count);
        int i = 0, j = 0;
        while (i < a.Count && j < b.Count)//сливание отсортированных половин
            result.Add(compare(a[i], b[j]) <= 0 ? a[i++] : b[j++]);//берем наименьший
        result.AddRange(a.Skip(i));//добавляем остатки
        result.AddRange(b.Skip(j));
        return result;
    }
}
