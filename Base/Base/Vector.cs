using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Base;

public class Vector : IEnumerable<float>
{
    [DebuggerBrowsable(DebuggerBrowsableState.Never)]
    public float[] Array { get; private set; }

    public int Dim => Array.Length;

    public Vector()
    {
        Array = [];
    }

    public Vector(params float[] arr)
    {
        Array = new float[arr.Length];
        arr.CopyTo(Array, 0);
    }

    public Vector(IEnumerable<float> arr)
    {
        var arr1 = arr.ToArray();
        Array = new float[arr1.Length];
        arr1.CopyTo(Array, 0);
    }

    public Vector(ReadOnlySpan<float> arr)
    {
        Array = new float[arr.Length];
        var target = new Span<float>(Array);
        arr.CopyTo(target);
    }

    public Vector(int[] arr)
    {
        Array = new float[arr.Length];
        for (var i = 0; i < arr.Length; i++)
            Array[i] = arr[i];
    }

    public Vector(Vector other)
    {
        Array = new float[other.Dim];
        other.Array.CopyTo(Array, 0);
    }

    public Vector(int size)
    {
        Array = new float[size];
    }

    public Vector(string s)
    {
        var del = new[] { ',', ' ', '(', ')', '\t', '\n', '\r' };
        var seq = s.Split(del, StringSplitOptions.RemoveEmptyEntries);

        var arr = new List<float>();

        foreach (var t in seq)
        {
            if (t.Length > 0)
            {
                try
                {
                    arr.Add(float.Parse(t));
                }
                catch
                {

                }
            }
        }

        Array = arr.ToArray();
    }

    public static Vector Parse(string s)
    {
        var del = new[] { ',', ' ', '(', ')', '\t', '\n', '\r' };
        var seq = s.Split(del, StringSplitOptions.RemoveEmptyEntries);

        var arr = new List<float>();

        foreach (var t in seq)
        {
            if (t.Length > 0)
            {
                try
                {
                    arr.Add(float.Parse(t));
                }
                catch
                {

                }
            }
        }

        return new Vector(arr.ToArray());
    }

    public Vector Clone()
    {
        var W = new Vector(Array.Length);
        Array.CopyTo(W.Array, 0);
        return W;
    }

    public void CopyTo(Vector Vdst)
    {
        Array.CopyTo(Vdst.Array, 0);
    }

    public void CopyTo(Vector Vdst, int dstIndex, int length)
    {
        System.Array.Copy(Array, 0, Vdst.Array, dstIndex, length);
    }

    public void Set(IEnumerable<float> arr)
    {
        var i = 0;
        foreach (var x in arr)
            Array[i++] = x;
    }

    public float this[int i]
    {
        get => Array[i];
        set => Array[i] = value;
    }

    public Vector this[System.Range range] => Array[range];
    public Vector this[IntVector Inx] => Create(Inx.Dim, i => Array[Inx[i]]);
    public Vector this[int i0, int i1] => GetSubVector(i0, i1);

    public Vector this[IEnumerable<int> Inx]
    {
        get
        {
            var n = Inx.Count();
            var V = new Vector(n);
            var counter = 0;
            foreach (var i in Inx)
            {
                V[counter++] = Array[i];
            }
            return V;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => new VectorEnumerator(this);

    IEnumerator<float> IEnumerable<float>.GetEnumerator() => new VectorEnumerator(this);

    //------------------------------------------------
    // Inner class implements IEnumerator interface:
    //------------------------------------------------

    class VectorEnumerator : IEnumerator<float>
    {
        int _position = -1;
        readonly Vector _V;

        public VectorEnumerator(Vector v)
        {
            _V = v;
        }

        public bool MoveNext()
        {
            if (_position < _V.Dim - 1)
            {
                _position++;
                return true;
            }
            return false;
        }

        public void Reset()
        {
            _position = -1;
        }


        // Declare the Current property required by IEnumerator:
        public float Current => _V.Array[_position];

        public void Dispose()
        {
        }

        object IEnumerator.Current => _V.Array[_position];
    }

    public void Reset(int size)
    {
        if (size != Array.Length)
            Array = new float[size];
        else
        {
            System.Array.Clear(Array, 0, Array.Length);
        }
    }

    public override string ToString() =>
        Array?.Length == 0 ? "" : Array.ToCSV();

    public static float operator *(Vector A, Vector B)
    {
        double s = 0;
        for (var i = 0; i < A.Array.Length; i++)
            s += A.Array[i] * B.Array[i];

        return (float)s;
    }

    public static Vector operator +(Vector A, Vector B) => Create(A.Dim, i => A[i] + B[i]);

    public static Vector operator -(Vector A, Vector B) => Create(A.Dim, i => A[i] - B[i]);

    public static Vector operator *(Vector A, float x) => Create(A.Dim, i => A[i] * x);

    public static Vector operator *(float x, Vector A) => Create(A.Dim, i => A[i] * x);

    public static Vector operator -(Vector A) => Create(A.Dim, i => -A[i]);

    public static Vector operator -(Vector A, float x) => Create(A.Dim, i => A[i] - x);
    public static Vector operator -(float x, Vector A) => Create(A.Dim, i => x - A[i]);

    public static Vector operator +(Vector A, float x) => Create(A.Dim, i => A[i] + x);
    public static Vector operator +(float x, Vector A) => Create(A.Dim, i => A[i] + x);

    public static Vector operator /(Vector A, float x)
    {
        var q = 1 / x;
        return Create(A.Dim, i => A[i] * q);
    }

    public static Vector operator ^(Vector X, float e) => X.Transform(x => x.Pow(e)).ToArray();

    public float Norm2() => Calc.Sqrt(Sum(x => x.Pow2()));

    public static Vector Create(int n, Func<int, float> f) => Range(n).Apply((i, _) => f(i));

    public static Vector Zeros(int n) => new(n);

    public static Vector Ones(int n) => Constant(1f, n);

    public static Vector Unit(int n, int inx) => new(n) { [inx] = 1 };


    public static implicit operator Vector(float[] arr) => new(arr);


    public static implicit operator float[](Vector V) => V.Array;

    public double[] ToDouble() => System.Array.ConvertAll(Array, x => (double)x);

    public float GetMax() => (Dim == 0) ? 0 : Array.Max();

    public float GetMin() => (Dim == 0) ? 0 : Array.Min();

    public void Sort()
    {
        System.Array.Sort(Array);
    }

    public void Sort(ref IntVector I)
    {
        if (I == null)
        {
            I = new IntVector(Dim);
        }
        else
        {
            if (I.Dim != Dim)
                I = new IntVector(Dim);
        }

        for (var i = 0; i < Dim; i++)
            I[i] = i;

        System.Array.Sort(Array, I);
    }

    public Vector ApplyIndices(IntVector Inx)
    {
        var V1 = new Vector(Dim);

        for (var i = 0; i < Dim; i++)
        {
            V1[i] = Array[Inx[i]];
        }

        return V1;
    }

    public int[] SortIndex()
    {
        var Inx = new int[Dim];
        for (var i = 0; i < Dim; i++)
            Inx[i] = i;

        var V1 = (float[])Array.Clone();

        System.Array.Sort(V1, Inx);

        return Inx;
    }

    public Vector GetSubVector(int begin, int end)
    {
        var n = end - begin;
        var sub = new Vector(n);

        System.Array.Copy(Array, begin, sub.Array, 0, n);

        return sub;
    }

    public Vector GetSubVector(int n)
    {
        Vector sub;

        if (n > 0)
        {
            sub = new Vector(n);
            System.Array.Copy(Array, 0, sub.Array, 0, n);
        }
        else
        {
            var N = -n;

            sub = new Vector(N);

            var i1 = Array.Length - N;

            for (var i = 0; i < N; i++)
            {
                sub[i] = Array[i1++];
            }
        }

        return sub;
    }

    public float SetAll
    {
        set
        {
            for (var i = 0; i < Array.Length; i++)
                Array[i] = value;
        }
    }

    public float First => Array[0];

    public float Last => Array[^1];

    public Vector Apply(Func<int, float, float> f)
    {
        for (var i = 0; i < Dim; i++)
        {
            Array[i] = f(i, Array[i]);
        }

        return this;
    }

    public Vector Apply(Func<float, float> f)
    {
        for (var i = 0; i < Dim; i++)
        {
            Array[i] = f(Array[i]);
        }

        return this;
    }

    public Vector Map(Func<float, float> f)
    {
        var V = new Vector(Dim);
        for (var i = 0; i < Dim; i++)
        {
            V[i] = f(Array[i]);
        }

        return V;
    }

    public Vector Map(Func<int, float, float> f)
    {
        var V = new Vector(Dim);
        for (var i = 0; i < Dim; i++)
        {
            V[i] = f(i, Array[i]);
        }

        return V;
    }

    public Vector Map(Func<int, float, float, float> f)
    {
        var V = new Vector(Dim);
        for (var i = 1; i < Dim; i++)
        {
            V[i] = f(i, Array[i], Array[i - 1]);
        }

        return V;
    }
    public float Sum(Func<int, float, float> f)
    {
        double sum = 0;

        for (var i = 0; i < Dim; i++)
        {
            sum += f(i, Array[i]);
        }
        return (float)sum;
    }

    public float Sum(Func<float, float> f)
    {
        double sum = 0;

        foreach (var v in Array)
        {
            sum += f(v);
        }
        return (float)sum;
    }

    public float Sum() => Array.Sum();

    public static Vector Range(int count)
    {
        var V = new Vector(count);

        for (var i = 0; i < count; i++)
        {
            V[i] = i;
        }

        return V;
    }

    public static Vector Range(float start, int count)
    {
        var V = new Vector(count);

        for (var i = 0; i < count; i++)
        {
            V[i] = start + i;
        }

        return V;
    }

    public static Vector Range(float start, float delta, int count)
    {
        var V = new Vector(count);

        var z = start;

        for (var i = 0; i < count; i++)
        {
            V[i] = z;
            z += delta;
        }

        return V;
    }

    public static Vector RangeBetween(float min, float max, int n)
    {
        var d = (max - min) / (n - 1);

        return Range(n).Apply(i => min + d * i);
    }

    public static Vector Constant(float value, int count)
    {
        var V = new Vector(count);

        for (var i = 0; i < count; i++)
        {
            V[i] = value;
        }

        return V;
    }

    public Vector Append(params float[] v)
    {
        var list = Array.ToList();
        list.AddRange(v);
        return new Vector(list);
    }

    public Vector Append(IEnumerable<float> v)
    {
        var list = Array.ToList();
        list.AddRange(v);
        return new Vector(list);
    }

    public Vector Except(int inx)
    {
        var list = Array.ToList();
        list.RemoveAt(inx);
        return new Vector(list);
    }

    public Vector MultiplyElements(Vector W)
    {
        if (W.Dim != Dim)
            throw new Exception("Invalid Dimension");

        var R = new Vector(Dim);

        for (var i = 0; i < Dim; i++)
        {
            R[i] = Array[i] * W[i];
        }

        return R;
    }

    public Vector PadEnd(int size, float value = 0)
    {
        var n1 = System.Math.Min(size, Dim);
        var n2 = size - n1;
        var R = new Vector(size);

        for (var i = 0; i < n1; i++)
        {
            R[i] = this[i];
        }

        if (value != 0)
        {
            for (var i = 0; i < n2; i++)
            {
                R[i + n2] = value;
            }
        }

        return R;
    }

    public Vector PadBegin(int size, float value = 0)
    {
        var n1 = System.Math.Min(size, Dim);
        var n2 = size - n1;
        var R = new Vector(size);

        if (value != 0)
        {
            for (var i = 0; i < n2; i++)
            {
                R[i] = value;
            }
        }
        for (var i = 0; i < n1; i++)
        {
            R[i + n2] = this[i];
        }

        return R;
    }

    public Vector Skip(int n) => new(Array.Skip(n));
    public Vector Take(int n) => new(Array.Take(n));

    #region Equals

    public static bool operator ==(Vector a, Vector b)
    {
        // If both are null, or both are same instance, return true.
        if (ReferenceEquals(a, b)) return true;

        // If one is null, but not both, return false.
        if ((object)a == null || (object)b == null) return false;

        // Return true if the fields match:
        return a.Equals(b);
    }


    public static bool operator !=(Vector a, Vector b) => !(a == b);


    public override bool Equals(object obj)
    {
        // If parameter cannot be cast to Expression return false:
        var exp = obj as Vector;
        if (exp == null) return false;

        return Equals(exp);
    }


    public bool Equals(Vector other)
    {
        if (other.GetType() != GetType()) return false;

        for (var i = 0; i < Dim; i++)
        {
            if (this[i] != other[i]) return false;
        }

        return true;
    }

    public override int GetHashCode() => ToString().GetHashCode();

    #endregion
}