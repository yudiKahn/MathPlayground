using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.SqlTypes;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Base;

public static class ListExtensions
{
    public static TSource Min<TSource>(this IEnumerable<TSource> v, int inx, int n) => v.Skip(inx).Take(n).Min();


    public static IEnumerable<TSource> TakeEnd<TSource>(this IEnumerable<TSource> source, int count)
    {
        var enumerable = source as TSource[] ?? source.ToArray();
        return enumerable.Skip(enumerable.Length - count);
    }
    public static IEnumerable<T> Transform<T>(this IEnumerable<T> source, Func<T, T> f) => source.Select(f);

    public static bool IsEmpty<TSource>(this IEnumerable<TSource> source) => source == null || !source.Any();

    public static bool IsNotEmpty<TSource>(this IEnumerable<TSource> source) => source != null && source.Any();

    public static void Set<T>(this List<T> list, params T[] items)
    {
        list.Clear();
        list.AddRange(items);
    }

    public static void Set<T>(this List<T> list, IEnumerable<T> items)
    {
        list.Clear();
        list.AddRange(items);
    }

    public static void AddRange<T>(this ObservableCollection<T> list, IEnumerable<T> items)
    {
        foreach (var item in items)
        {
            list.Add(item);
        }
    }

    public static TSource MinItem<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> f)
    {
        decimal minValue;
        return MinItem(source, f, out minValue);
    }


    public static TSource MinItem<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> f, out decimal min)
    {
        TSource res = default(TSource);
        min = decimal.MaxValue;

        foreach (var item in source)
        {
            var v = f(item);
            if (v < min)
            {
                min = v;
                res = item;
            }
        }

        return res;
    }

    public static TSource MinItem<TSource>(this IEnumerable<TSource> source, Func<TSource, int> f)
    {
        TSource res = default(TSource);
        var min = int.MaxValue;

        foreach (var item in source)
        {
            var v = f(item);
            if (v < min)
            {
                min = v;
                res = item;
            }
        }

        return res;
    }


    public static TSource MinItem<TSource>(this IEnumerable<TSource> source, Func<TSource, float> f)
    {
        float minValue;
        return MinItem(source, f, out minValue);
    }


    public static TSource MinItem<TSource>(this IEnumerable<TSource> source, Func<TSource, float> f, out float min)
    {
        TSource res = default(TSource);
        min = float.MaxValue;

        foreach (var item in source)
        {
            var v = f(item);
            if (v < min)
            {
                min = v;
                res = item;
            }
        }

        return res;
    }


    public static TSource MaxItem<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> f)
    {
        decimal maxValue;
        return MaxItem(source, f, out maxValue);
    }


    public static TSource MaxItem<TSource>(this IEnumerable<TSource> source, Func<TSource, decimal> f, out decimal maxValue)
    {
        TSource res = default(TSource);
        maxValue = decimal.MinValue;

        foreach (var item in source)
        {
            var v = f(item);
            if (v > maxValue)
            {
                maxValue = v;
                res = item;
            }
        }

        return res;
    }


    public static TSource MaxItem<TSource>(this IEnumerable<TSource> source, Func<TSource, float> f)
    {
        float maxValue;
        return MaxItem(source, f, out maxValue);
    }


    public static TSource MaxItem<TSource>(this IEnumerable<TSource> source, Func<TSource, float> f, out float maxValue)
    {
        TSource res = default(TSource);
        maxValue = float.MinValue;

        foreach (var item in source)
        {
            var v = f(item);
            if (v > maxValue)
            {
                maxValue = v;
                res = item;
            }
        }

        return res;
    }

    public static int MinIndex<TSource>(this IList<TSource> source, Func<TSource, float> f)
    {
        var min = float.MaxValue;
        int inx = -1;

        for (int i = 0; i < source.Count; i++)
        {
            var v = f(source[i]);

            if (v < min)
            {
                min = v;
                inx = i;
            }
        }

        return inx;
    }

    public static int MaxIndex<TSource>(this IList<TSource> source, Func<TSource, float> f)
    {
        var max = float.MinValue;
        int inx = -1;

        for (int i = 0; i < source.Count; i++)
        {
            var v = f(source[i]);

            if (v > max)
            {
                max = v;
                inx = i;
            }
        }

        return inx;
    }


    public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource> f)
    {
        foreach (var item in source)
        {
            f(item);
        }
    }

    public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource, int> f)
    {
        int i = 0;
        foreach (var item in source)
        {
            f(item, i++);
        }
    }

    public static string ToCSV<T>(this IEnumerable<T> source, string delimiter = ", ")
    {
        var enumerable = source.ToList();
        if (enumerable.IsEmpty()) return "";

        var str = new StringBuilder(enumerable.First().ToString());
        enumerable.Skip(1).ForEach(s => str.AppendFormat("{0}{1}", delimiter, s));

        return str.ToString();
    }

    public static float Clip(this float x, float low, float high) => (x < low) ? low : ((x > high) ? high : x);
    public static double Clip(this double x, double low, double high) => (x < low) ? low : ((x > high) ? high : x);
    public static int Clip(this int x, int low, int high) => (x < low) ? low : ((x > high) ? high : x);
    public static long Clip(this long x, long low, long high) => (x < low) ? low : ((x > high) ? high : x);


    public static IList<T> Clone<T>(this IList<T> listToClone) where T : ICloneable
    {
        return listToClone.Select(item => (T)item.Clone()).ToList();
    }

    public static IList<T> ShallowClone<T>(this IList<T> listToClone)
    {
        return listToClone.Select(item => (T)item).ToList();
    }

    public static Dictionary<T, int> Frequency<T>(this IEnumerable<T> collection)
    {
        var dict = new Dictionary<T, int>();

        foreach (var item in collection)
        {
            if (dict.ContainsKey(item))
            {
                dict[item]++;
            }
            else
            {
                dict.Add(item, 1);
            }
        }

        return dict;
    }

    public static List<Tuple<int, T>> Enumerate<T>(this List<T> ls)
    {
        return Enumerable.Range(0, ls.Count).Zip(ls, (i, v) => new Tuple<int, T>(i, v)).ToList();
    }
    public static string FoldStrList(this List<string> ls) => ls.Aggregate((acc, s) => acc + ", " + s);
    public static string FoldStrList<T>(this List<T> ls) => ls.Select(c=> c.ToString()).Aggregate((acc, s) => acc + ", " + s);
    public static List<S> Select<T, S>(this List<T> lst, Func<T, S> map) => (lst as IEnumerable<T>).Select(map).ToList();
    public static string FoldStr(this List<string> strs) => strs.Aggregate("", (acc, s) => acc + s);

    public static string FoldStr<T>(this List<T> strs) => strs.Select(t => t.ToString()).FoldStr();
    public static string FoldStr(this IEnumerable<char> strs) => strs.ToList().FoldStr();
    public static string ReplaceSequence<T>(this string str, List<string> targets, List<T> Values)
    {
        if (Values.IsEmpty() || targets.IsEmpty()) return str;
        return str.Replace(targets.First()?? "", Values.First() != null ? Values.First().ToString() : "")
            .ReplaceSequence(targets.Skip(1).ToList(), Values.Skip(1).ToList());
           
    }

    public static string ReplaceSequence<T>(this string str, char target, List<T> Values)
    {
        if (Values.Count == 0) return str;
        var left = str.TakeWhile(c => c != target).FoldStr();
        var right = str.SkipWhile(c => c != target).Skip(1).FoldStr();
        return left + Values.First().ToString() + right.ReplaceSequence(target, Values.Skip(1).ToList());
    }

    public static bool Contains<T>(this List<T> ls, Func<T, bool> predicate) => ls.Any(predicate);

    public static List<T> Where<T>(this List<T> ls, Func<T, bool> pred) => ((IEnumerable<T>)ls).Where(pred).ToList();

    public static T ElementAtOrDefault<T>(this List<T> ls, int index, T value) =>
        ls.Count > index ? ls[index] : value;


}