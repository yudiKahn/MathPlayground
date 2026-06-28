using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Base;

public static class Extensions
{
    public static bool IsNullOrSpace(this string text) => string.IsNullOrWhiteSpace(text);

    public static bool IsEmpty(this string text) => string.IsNullOrEmpty(text);

    public static bool IsNotEmpty(this string text) => !string.IsNullOrEmpty(text);

    public static float ToFloat(this string value) => float.TryParse(value, out var v) ? v : float.NaN;

    public static long ToLong(this string value) => long.TryParse(value, out var v) ? v : 0;

    public static string ToPascalCase(this string str)
    {
        if (str.IsNotEmpty() && str.Length > 1)
        {
            return char.ToUpperInvariant(str[0]) + str.Substring(1);
        }
        return str;
    }

    public static string GetElementValue(this XElement xml, string name) => xml.Element(name)?.Value ?? "";

    public static bool TryGetAttribute<T>(this XElement xml, string name, out T value)
    {
        value = default(T);
        try
        {
            var type = typeof(T);

            var isNullable = Nullable.GetUnderlyingType(type) != null;

            var attr = xml?.Attribute(name);
            if (attr == null)
                return false;

            if (isNullable)
            {
                type = Nullable.GetUnderlyingType(type);
            }

            if (type.IsEnum)
            {
                value = (T)Enum.Parse(type, attr.Value);
                return true;
            }

            value = (T)Convert.ChangeType(attr.Value, type);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static T GetAttribute<T>(this XElement xml, string name) => TryGetAttribute<T>(xml, name, out var value) ? value : default(T);

    public static XElement AddAttribute(this XElement xml, string name, object value)
    {
        if (value == null) return xml;

        var txt = value.ToString();

        if (txt.IsEmpty()) return xml;

        xml.Add(new XAttribute(name, txt));

        return xml;
    }

    public static XElement AddElement(this XElement xml, string name, object value)
    {
        if (value == null) return xml;

        var txt = value.ToString();

        if (txt.IsEmpty()) return xml;

        xml.Add(new XElement(name, txt));

        return xml;
    }

    public static XElement AddElement(this XElement xml, string name)
    {
        var element = new XElement(name);
        xml.Add(element);

        return element;
    }

    public static async Task<T> TimeoutAfter<T>(this Task<T> task, int t_ms)
    {
        if (task == await Task.WhenAny(task, Task.Delay(t_ms)))
            return await task;

        throw new TimeoutException();
    }

    public static async Task TimeoutAfter(this Task task, int t_ms)
    {
        var winner = await Task.WhenAny(task, Task.Delay(t_ms));

        if (winner != task)
            throw new TimeoutException();

        await task;
    }

    public static async Task<T> WhenAny<T>(this IEnumerable<Task<T>> tasks, Func<T, bool> predicate)
    {
        var taskList = tasks.ToList();
        Task<T> completedTask = null;
        do
        {
            completedTask = await Task.WhenAny(taskList);
            taskList.Remove(completedTask);
        } while (!predicate(await completedTask) && taskList.Any());

        return completedTask == null ? default(T) : await completedTask;
    }


    /// <summary>
    /// Return the current time in format hh.mmss as float number.
    /// example: input "1/1/2000 10:43:59" => 10.4359
    /// </summary>
    /// <param name="date"></param>
    /// <returns></returns>
    public static float GetTimeAsFloat(this DateTime date)
    {
        float hh = date.Hour;
        float mm = date.Minute * 0.01f;
        float ss = date.Second * 0.0001f;
        return (hh + mm + ss).Round(4);
    }

    public static string Name<T>(this T value) where T : struct, Enum => Enum.GetName(typeof(T), value); 
    public static string ToString<T>(this T value) where T : struct, Enum => value.Name();

    public static string ToPath(this string path)
    {
        if (string.IsNullOrWhiteSpace(path) ||
            Path.IsPathRooted(path) ||
            path.StartsWith(AppContext.BaseDirectory))
            return path;

        return Path.Combine(AppContext.BaseDirectory, path);
    }
    public static string[] ToPath(this string[] path)
    {
        return path.Select(p => p.ToPath()).ToArray();
    }

    public static int Int(this string s) => Convert.ToInt32(s);
    public static double Double(this string s) => Convert.ToDouble(s);
    public static bool Bool(this string s) => Convert.ToBoolean(s);
    public static Task<T> ToTask<T>(this T t) => Task.FromResult(t);

    public static async Task ForEachAsync<T>(this IEnumerable<T> values, Func<T,Task> map) {
        foreach (T value in values)
        {
            await map(value);
                 
        }
    }



    public static List<EnumInfo<T>> EnumInfos<T>(this Type enumType) => Enum.GetNames(enumType).ToList()
        .Zip(((T[])Enum.GetValues(enumType)).ToList(), (n, v) => new EnumInfo<T>(n, v)).ToList();

    public static T ToEnum<T>(this string s) where T : Enum
    {
        return (T)Enum.Parse(typeof(T), s);
    }

    public static bool IsNullOrEmpty(this string str) => string.IsNullOrEmpty(str);
}


public record struct EnumInfo<T>(string Name, T Value); 