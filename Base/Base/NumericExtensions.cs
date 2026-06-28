namespace Base;

public static class NumericExtensions
{
    public static float Pow2(this float x) => x * x;
    public static double Pow2(this double x) => x * x;
    public static float Pow3(this float x) => x * x * x;
    public static float Pow(this float x, float y) => Calc.Pow(x, y);
    public static double Pow(this double x, double y) => System.Math.Pow(x, y);
    public static int Pow(this int n, int y) => (int)(Calc.Pow(n, y) + 1E-6f);

    public static int Pow2(this int n) => n * n;
    public static int Pow3(this int n) => n * n * n;
    public static float Pow(this int n, float y) => Calc.Pow(n, y);
    public static int Pow(this int n, uint y) => Calc.Pow(n, y);

    public static bool IsEven(this int n) => ((n & 1) == 0);
    public static bool IsOdd(this int n) => ((n & 1) == 1);

    public static bool IsBetween(this float x, float low, float heigh) => (x >= low && x <= heigh);

    public static float ToRadian(this float deg) => deg * 0.0174532925199f;
    public static float ToMilliRadian(this float deg) => deg * 17.4532925199f;
    public static float ToDegrees(this float rad) => rad * 57.295779513f;

    public static double ToRadian(this double deg) => deg * 0.0174532925199;
    public static double ToDegrees(this double rad) => rad * 57.295779513;


    public static float Round(this float x, int n) => Calc.Round(x, n);

    public static float Mod(this float x, float y) // floating point operation
    { 
        bool s = (x > 0);

        y = System.Math.Abs(y);
        x = System.Math.Abs(x);

        float z = (float)(x - y * System.Math.Floor(x / y));

        return (s) ? z : -z;      
    }  


    public static int Mod(this int N, int n) // interger operation
    {
        int z = N % n;
        if (N < 0) if (z != 0) z += n;
        return z;
    }
}