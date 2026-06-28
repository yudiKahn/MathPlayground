using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Base;

[JsonConverter(typeof(IntVectorJsonConverter))]
public class IntVector : IEnumerable<int>, IXmlSerializable
{
    int[] _V;

    public IntVector()
    {
        _V = [];
    }

    public IntVector(int[] arr)
    {
        _V = new int[arr.Length];
        arr.CopyTo(_V, 0);
    }

    public IntVector(IntVector other)
    {
        _V = new int[other.Dim];
        other._V.CopyTo(_V, 0);
    }

    public IntVector(int size)
    {
        _V = new int[size];
    }

    public static IntVector Parse(string s)
    {
        char[] delimiters = [' ', '\t', '=', '(', ')', ',', ';', '{', '}', '\r'];

        var seq = s.Split(delimiters, StringSplitOptions.RemoveEmptyEntries);

        var list = new List<int>();

        foreach (var t in seq)
        {
            if (t.Length > 0)
            {
                if (int.TryParse(t, out var x))
                    list.Add(x);
            }
        }

        return new IntVector(list.ToArray());
    }

    public IntVector Clone()
    {
        var W = new IntVector(_V.Length);
        _V.CopyTo(W._V, 0);
        return _V;
    }

    public static implicit operator IntVector(string s) => IntVector.Parse(s);

    public void CopyTo(ref IntVector Vdst)
    {
        if (Vdst == null)
        {
            Vdst = new IntVector(this);
            return;
        }

        Vdst.Reset(Dim);
        _V.CopyTo(Vdst._V, 0);
    }

    public int this[int i]
    {
        get => _V[i];
        set => _V[i] = value;
    }
        
    public IntVector this[System.Range range] => Array[range];

    public IntVector this[IntVector Inx] => Create(Inx.Dim, i => Array[Inx[i]]);

    public IntVector this[int i0, int i1] => GetSubVector(i0, i1);


    public void Increment(int i)
    {
        _V[i]++;
    }

    //------------------------------------------------
    // IEnumerable Interface Implementation:
    //------------------------------------------------
    //   Declaration of the GetEnumerator() method required by IEnumerable
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    public IEnumerator<int> GetEnumerator() => new IntVectorEnumerator(this);
        
    //------------------------------------------------
    // Inner class implements IEnumerator interface:
    //------------------------------------------------

    class IntVectorEnumerator(IntVector v) : IEnumerator<int>
    {
        int _Position = -1;

        // Declare the MoveNext method required by IEnumerator:
        public bool MoveNext()
        {
            if (_Position < v.Dim - 1)
            {
                _Position++;
                return true;
            }

            return false;
        }


        // Declare the Reset method required by IEnumerator:
        public void Reset()
        {
            _Position = -1;
        }

        // Declare the Current property required by IEnumerator:
        public int Current => v._V[_Position];
        object IEnumerator.Current => v._V[_Position];

        public void Dispose()
        {
        }
    }


    public int Dim => _V.Length;

    public void Set(int value)
    {
        for (var i = 0; i < _V.Length; i++)
            _V[i] = value;
    }
    public void Set(IEnumerable<int> collection)
    {
        var list = collection.ToList();

        Reset(list.Count);
        for (var i = 0; i < _V.Length; i++)
            _V[i] = list[i];
    }

    public void Reset(int size)
    {
        if (size != _V.Length)
            _V = new int[size];
        else
        {
            System.Array.Clear(_V, 0, _V.Length);
        }
    }

    public override string ToString()
    {
        if (_V == null) return "";
        if (_V.Length == 0) return "";

        var s = new StringBuilder("(");

        for (var i = 0; i < _V.Length - 1; i++)
        {
            s.AppendFormat("{0}, ", _V[i]);
        }
        s.AppendFormat("{0})", _V[_V.Length - 1]);

        return s.ToString();
    }

    public static long operator *(IntVector A, IntVector B)
    {
        long s = 0;
        for (var i = 0; i < A._V.Length; i++)
            s += A._V[i] * B._V[i];

        return s;
    }

    public static IntVector operator *(IntVector A, int x)
    {
        return IntVector.Create(A.Dim, i => A[i] * x);
    }

    public static IntVector operator *(int x, IntVector A)
    {
        return Create(A.Dim, i => A[i] * x);
    }

    public static IntVector operator +(IntVector A, IntVector B)
    {
        var R = new IntVector(A._V.Length);
        for (var i = 0; i < A._V.Length; i++)
            R[i] = A._V[i] + B._V[i];

        return R;
    }

    public static IntVector operator -(IntVector A, IntVector B)
    {
        var R = new IntVector(A._V.Length);
        for (var i = 0; i < A._V.Length; i++)
            R[i] = A._V[i] - B._V[i];

        return R;
    }

    public float CalcLength()
    {
        float s = 0;

        foreach (var t in _V)
            s += t * t;

        return (float)System.Math.Sqrt(s);
    }


    public static implicit operator IntVector(int[] arr)
    {
        var R = new IntVector(arr.Length);

        for (var i = 0; i < R.Dim; i++)
            R[i] = arr[i];

        return R;
    }

    public static implicit operator int[](IntVector V)
    {
        return V._V;
    }

    public int[] Array
    {
        get => _V;
        set => _V = value;
    }

    public int GetMax()
    {
        var max = _V[0];

        for (var i = 1; i < Dim; i++)
            if (max < _V[i]) max = _V[i];

        return max;
    }

    public int GetMin()
    {
        var min = _V[0];

        for (var i = 1; i < Dim; i++)
            if (min > _V[i]) min = _V[i];

        return min;
    }

    public IntVector Add(IntVector A)
    {
        for (var i = 0; i < Dim; i++)
        {
            _V[i] += A[i];
        }

        return this;
    }

    public IntVector GetSubVector(int begin, int end)
    {
        var n = end - begin;
        var sub = new IntVector(n);

        var i1 = begin;
        for (var i = 0; i < n; i++)
        {
            sub[i] = _V[i1++];
        }

        return sub;
    }

    public IntVector GetSubVector(int n)
    {
        IntVector sub;
        int i;

        if (n > 0)
        {
            sub = new IntVector(n);

            for (i = 0; i < n; i++)
            {
                sub[i] = _V[i];
            }

        }
        else
        {

            var N = -n;

            sub = new IntVector(N);

            var i1 = _V.Length - N;
            for (i = 0; i < N; i++)
            {
                sub[i] = _V[i1++];
            }

        }

        return sub;
    }

    public int AllElements
    {
        set
        {
            for (var i = 0; i < _V.Length; i++)
                _V[i] = value;
        }
    }

    public static IntVector Create(int n, Func<int, int> f)
    {
        return new IntVector(n).Apply(f);
    }

    public IntVector Apply(Func<int, int, int> f)
    {
        for (var i = 0; i < _V.Length; i++)
        {
            _V[i] = f(i, _V[i]);
        }

        return this;
    }

    public IntVector Apply(Func<int, int> f)
    {
        for (var i = 0; i < _V.Length; i++)
        {
            _V[i] = f(i);
        }

        return this;
    }

    public static IntVector Range(int count)
    {
        var V = new IntVector(count);

        for (var i = 0; i < count; i++)
        {
            V[i] = i;
        }

        return V;
    }

    public static IntVector Range(int start, int count)
    {
        var V = new IntVector(count);

        for (var i = 0; i < count; i++)
        {
            V[i] = start + i;
        }

        return V;
    }

    public static bool operator ==(IntVector a, IntVector b)
    {
        // If both are null, or both are same instance, return true.
        if (ReferenceEquals(a, b)) return true;

        // If one is null, but not both, return false.
        if (a is null || b is null) return false;

        // Return true if the fields match:
        return a.Equals(b);
    }

    public static bool operator !=(IntVector a, IntVector b) => !(a == b);

    public override bool Equals(object obj)
    {
        if (obj is IntVector exp)
            return Equals(exp);

        return false;
    }

    public bool Equals(IntVector other)
    {
        if (this.Dim != other.Dim) return false;

        for (var i = 0; i < Dim; i++)
            if (this[i] != other[i]) return false;

        return true;
    }

    public override int GetHashCode() => ToString().GetHashCode();

    public XmlSchema GetSchema() => null;

    public void ReadXml(XmlReader reader)
    {
        reader.MoveToContent();

        reader.ReadStartElement();
        if (!reader.IsEmptyElement)
        {
            var val = reader.ReadContentAsString();

            _V = val.Split(new[] { ',', '(', ')' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse).ToArray();

            reader.ReadEndElement();
        }
    }

    public void WriteXml(XmlWriter writer)
    {
        writer.WriteValue(this.ToString());
    }
}

public class IntVectorJsonConverter : JsonConverter<IntVector>
{
    public override IntVector Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        new(reader.GetString());

    public override void Write(
        Utf8JsonWriter writer, IntVector vector, JsonSerializerOptions options) =>
        writer.WriteStringValue(vector.ToString());
}