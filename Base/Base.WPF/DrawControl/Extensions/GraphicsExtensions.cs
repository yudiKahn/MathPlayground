using System.Collections.Generic;
using System.Windows;

namespace Base.WPF.DrawControl.Extensions;

public static class GraphicsExtensions
{
    public static Point ToPoint(this Vector2d v) => new(v.X, -v.Y);

    public static Vector2d Transform(this Vector2d v, Transformation2d t) => t.Apply(v);

    public static Vector2d Scale(this Vector2d v, Transformation2d t) => t.Scale(v);

    public static IEnumerable<Vector2d> Transform(this IEnumerable<Vector2d> v, Transformation2d t)
        => t.Apply(v);
}
