using System.Collections.Generic;
using System.Linq;

namespace Base
{
    public static class IntRange
    {
        public static IEnumerable<int> Create(int n)
        {
            return Enumerable.Range(0, n);
        }

        public static IEnumerable<float> Create(float low, float high, int n)
        {
            if (n == 0)
                yield break;

            if (n == 1)
                yield return (high+low)/2;

            var dx = (high - low) / (n - 1);
            for (var i = 0; i < n; i++)
            {
                yield return low + i * dx;
            }
        }

        public static IEnumerable<double> Create(double low, double high, int n)
        {
            if (n == 0)
                yield break;

            if (n == 1)
                yield return (high + low) / 2;

            var dx = (high - low) / (n - 1);
            for (var i = 0; i < n; i++)
            {
                yield return low + i * dx;
            }
        }

        public static IEnumerable<T> Create<T>(int n) where T : new()
        {
            for (int i = 0; i < n; i++)
            {
                yield return new T();
            }
        }

    }
}