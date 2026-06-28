using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Base;

[SuppressMessage("ReSharper", "InconsistentNaming")]
public static class MathFunctions
{
    public const float π = (float)Math.PI;
    public const float π2 = (float)(Math.PI * 2);

    public static float min(float x1, float x2) => x1 < x2 ? x1 : x2;
    public static double min(double x1, double x2) => x1 < x2 ? x1 : x2;
    public static float min(float x1, float x2, float x3) => min(min(x1, x2), x3);
    public static int min(int x1, int x2) => x1 < x2 ? x1 : x2;
    public static int min(int x1, int x2, int x3) => min(min(x1, x2), x3);
    public static ushort min(ushort x1, ushort x2) => x1 < x2 ? x1 : x2;
    public static short min(short x1, short x2) => x1 < x2 ? x1 : x2;
    public static float min(IEnumerable<float> V) => V.Min();
    public static double min(IEnumerable<double> V) => V.Min();
    public static int min(IEnumerable<int> V) => V.Min();

    public static float max(float x1, float x2) => x1 > x2 ? x1 : x2;
    public static double max(double x1, double x2) => x1 > x2 ? x1 : x2;
    public static int max(int x1, int x2) => x1 > x2 ? x1 : x2;
    public static ushort max(ushort x1, ushort x2) => x1 > x2 ? x1 : x2;
    public static short max(short x1, short x2) => x1 > x2 ? x1 : x2;


    public static float sin(double θ_rad) => (float)Math.Sin(θ_rad);
    public static float cos(double θ_rad) => (float)Math.Cos(θ_rad);
    public static float tan(float θ_rad) => (float)Math.Tan(θ_rad);

    public static float asin(float x) => (float)Math.Asin(x);
    public static float acos(float x) => (float)Math.Acos(x);
    public static float atan(float x) => (float)Math.Atan(x);
    public static float atan2(float y, float x) => (float)Math.Atan2(y, x);
    public static double atan2(double y, double x) => Math.Atan2(y, x);

    public static float sqrt(float x) => (float)Math.Sqrt(x);
    public static float ln(float x) => (float)Math.Log(x);   // base e
    public static float log10(float x) => (float)Math.Log10(x);  // base 10
    public static float log2(float x) => (float)Math.Log(x, 2);  // base 2
    public static float exp(float x) => (float)Math.Exp(x);  // e^x

    public static double abs(double x) => Math.Abs(x);
    public static float abs(float x) => Math.Abs(x);
    public static int sign(float x) => Math.Sign(x);
    public static int abs(int x) => x < 0 ? -x : x;


    public static float gaussian(float x, float sig = 1) => Calc.Gaussian(x, sig);

    public static int floor(float x) => (int)Math.Floor(x);
    public static int ceiling(float x) => (int)Math.Ceiling(x);
    public static double round(double x) => Math.Round(x);
    public static float round(float x) => float.Round(x);
    public static double round(double x, int dec) => Math.Round(x, dec);
    public static float round(float x, int dec) => float.Round(x, dec);

    public static int mod(int N, int n) => Calc.Mod(N, n);
    public static float mod(float N, float n) => Calc.Mod(N, n);

    public static float modDiff(float x, float y, float n)
    {
        x = mod(x, n);
        if (x > n / 2) x = x - n;
        y = mod(y, n);
        if (y > n / 2) y = y - n;

        var del = x - y;
        var absDel = abs(del);
        return sign(del) * min(absDel, n - absDel);
    }

    public static int modDiff(int x, int y, int n)
    {
        x = mod(x, n);
        if (x > n / 2) x = x - n;
        y = mod(y, n);
        if (y > n / 2) y = y - n;

        var del = x - y;
        var absDel = abs(del);
        return sign(del) * min(absDel, n - absDel);
    }

    public static float clip(this float x, float low, float high) => x < low ? low : x > high ? high : x;
    public static double clip(double x, double low, double high) => x < low ? low : x > high ? high : x;

    public static int clip(int x, int low, int high) => Calc.Clip(x, low, high);

    public static float pow2(float x) => x * x;
    public static double pow2(double x) => x * x;
    public static int pow2(int x) => x * x;
    public static int pow(int b, int exp) => (int)Math.Pow(b, exp);
    public static float pow(float b, float exp) => (float)Math.Pow(b, exp);
    public static double pow(double b, double exp) => Math.Pow(b, exp);

    public static float randn() => Random.GetNormal();
    public static int rand(int min, int max) => min + (int)(Random.GetUniform() * (max - min));
    public static float rand(float min, float max) => min + Random.GetUniform() * (max - min);

    public static Vector2d vec2(float x, float y) => new(x, y);
    public static Vector2d vec2(double x, double y) => new((float)x, (float)y);
    public static Vector3d vec3(float x, float y, float z) => new(x, y, z);
    public static Vector4d vec4(float x, float y, float z, float w) => new(x, y, z, w);
    public static Vector vec(int dim) => new(dim);
    public static Vector vec(params float[] x) => new(x);

    public static float Distance(this Vector2d p1, Vector2d p2)
    {
        var a = pow2(p2.X - p1.X);
        var b = pow2(p2.Y - p1.Y);
        return sqrt(a + b);
    }

    public static float angle(Vector2d V1, Vector2d V2) => Vector2d.Angle(V1, V2).ToDegrees();
    public static float angleRad(Vector2d V1, Vector2d V2) => Vector2d.Angle(V1, V2);
    public static float cross(Vector2d V, Vector2d W) => (V.X * W.Y) - (V.Y * W.X);
    public static double interpolate(double x1, double x2, double alfa) => x2 * alfa + x1 * (1 - alfa);

    public static IEnumerable<int> range(int n) => Enumerable.Range(0, n);
    public static IEnumerable<int> range(int min, int max) => Enumerable.Range(min, max - min);
    public static IEnumerable<float> range(float min, float max, int n = 1) => IntRange.Create(min, max, n);

    public static float CalcStd(float mean, List<float> values)
    {
        var variance = values
            .Select(value => pow2(value - mean))
            .Average();
        return sqrt(variance);
    }
    public static float CalcSampleStd(float mean, List<float> values)
    {
        var variance = values
            .Select(value => pow2(value - mean))
            .Sum() / (values.Count - 1);
        return sqrt(variance);
    }



}