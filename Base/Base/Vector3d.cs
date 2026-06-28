using System;

namespace Base
{
	public struct Vector3d
	{
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public static Vector3d Create(double x, double y, double z) => new Vector3d((float)x, (float)y, (float)z);

        public Vector3d(float x, float y, float z)
		{
			X = x;
			Y = y;
			Z = z;
		}

		public Vector3d(Vector3d other)
		{
			X = other.X;
			Y = other.Y;
			Z = other.Z;
		}

        public void Deconstruct(out float x, out float y, out float z)
        {
            x = this.X;
            y = this.Y;
            z = this.Z;
        }

        public static Vector3d Parse(string str)
        {
            var coords = str.Split(new char[] { '"', ',', ' ', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            return new Vector3d(float.Parse(coords[0]), float.Parse(coords[1]), float.Parse(coords[2]));
        }
        // used for auto alignment this is the output of the output stream 
        public static Vector3d ParseRemoveBeginningDescription(string str)
        {
            var coords = str.Split(new char[] { '"', ',', ' ', '(', ')', '\r','[',']' }, StringSplitOptions.RemoveEmptyEntries);
            int iCount = 0;
            for (; iCount < coords.Length; ++iCount)
            {
                if (float.TryParse(coords[iCount], out var ffdata))
                {
                    break;
                }
            }
            if (iCount <= coords.Length - 3)
                return new Vector3d(float.Parse(coords[iCount + 0]), float.Parse(coords[iCount + 1]), float.Parse(coords[iCount + 2]));
            else
            {
                if (iCount < coords.Length)
                {
                    if (iCount < coords.Length - 1)
                    {
                        if (float.TryParse(coords[iCount + 1], out var ffdata))
                            return new Vector3d(float.MaxValue, float.Parse(coords[iCount + 0]), float.Parse(coords[iCount + 1]));
                        else
                            return new Vector3d(float.MaxValue, float.MaxValue, float.Parse(coords[iCount + 0]));

                    }
                    else
                    {
                        return new Vector3d(float.MaxValue, float.MaxValue, float.Parse(coords[iCount + 0]));
                    }
                }
                else
                    return new Vector3d(float.MaxValue, float.MaxValue, float.MaxValue);
            }
        }
        public Vector3d Clone() => new Vector3d(X,Y,Z);

	    public static Vector3d Zero => new Vector3d();

	    //public static implicit operator Vector3d(string s) => new Vector3d(s);

	    public static Vector3d operator -(Vector3d V) => new Vector3d(-V.X, -V.Y, -V.Z);

	    public static Vector3d operator + (Vector3d V, Vector3d W) => new Vector3d(V.X + W.X, V.Y + W.Y, V.Z + W.Z);

	    public static Vector3d operator - (Vector3d V, Vector3d W) => new Vector3d(V.X - W.X, V.Y - W.Y, V.Z - W.Z);

	    public static float operator * (Vector3d V, Vector3d W) => V.X*W.X + V.Y*W.Y + V.Z*W.Z;

	    public static Vector3d operator * (Vector3d V, float s) => new Vector3d(V.X * s, V.Y * s, V.Z * s);

	    public static Vector3d operator *(float s, Vector3d V) => new Vector3d(V.X * s, V.Y * s, V.Z * s);

	    public static Vector3d operator / (Vector3d V, float s) => new Vector3d(V.X / s, V.Y / s, V.Z / s);

	    public float this[int i]
        {
            get
            {
                switch (i)
                {
                    case 0:
                        return X;

                    case 1:
                        return Y;

                    case 2:
                        return Z;
                    default:
                        throw new Exception();
                }
            }
            set
            {
                switch (i)
                {
                    case 0:
                        X = value;
                        break;

                    case 1:
                        Y = value;
                        break;

                    case 2:
                        Z = value;
                        break;

                    default:
                        throw new Exception();
                }
            }
        }

        public override string ToString() => $"({X.Round(3)}, {Y.Round(3)}, {Z.Round(3)})";

	    public float Length() => (float) System.Math.Sqrt(X * X + Y * Y + Z * Z);

	    public float Length2() => X * X + Y * Y + Z * Z;

	    public static float Angle(Vector3d V1, Vector3d V2) // [Rad]
        {
            float dot = V1 * V2 / V1.Length() / V2.Length();
            if (float.IsNaN(dot)) return 0;
			if (dot>1.0f) dot=1.0f;
			if (dot<-1.0f) dot=-1.0f;
			return (float)System.Math.Acos(dot);
		}

		public Vector3d Cross(Vector3d V) => new Vector3d
		{
		    X = Y * V.Z - Z * V.Y,
		    Y = Z * V.X - X * V.Z,
		    Z = X * V.Y - Y * V.X
		};

	    public static Vector3d Cross(Vector3d V, Vector3d W) => new Vector3d
        {
            X = V.Y * W.Z - V.Z * W.Y,
            Y = V.Z * W.X - V.X * W.Z,
            Z = V.X * W.Y - V.Y * W.X
        };

	    public Vector3d Normalize()
		{
			var l = Length();
            return l == 0 ? Vector3d.Zero : new Vector3d(X/l, Y/l, Z/l);
		}

		public void Set(float x, float y, float z)
		{
			X = x;
			Y = y;
			Z = z;
		}

		public void Set(Vector3d V)
		{
			X = V.X;
			Y = V.Y;
			Z = V.Z;
		}

        public static Vector3d UnitX => new Vector3d(1, 0, 0);    
	    public static Vector3d UnitY => new Vector3d(0, 1, 0);
	    public static Vector3d UnitZ => new Vector3d(0, 0, 1);


        #region Equals

        public static bool operator ==(Vector3d a, Vector3d b) => a.Equals(b);

        public static bool operator !=(Vector3d a, Vector3d b) => !(a == b);


        public override bool Equals(object obj)
        {
            var exp = (Vector3d)obj;
            return Equals(exp);
        }

        public bool Equals(Vector3d other)
        {
            if (other.GetType() != this.GetType()) return false;

            return this.X == other.X && this.Y == other.Y && this.Z == other.Z;
        }


        public override int GetHashCode() => ToString().GetHashCode();

        #endregion
    }
}
