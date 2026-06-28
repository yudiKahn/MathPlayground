using System;

namespace Base
{
    public class Vector4d
	{
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }
        public float W { get; set; }

        public Vector4d() { }


        public Vector4d(float x, float y, float z, float w)
		{
			X = x;
			Y = y;
			Z = z;
            W = w;
        }

		public Vector4d(Vector4d other)
		{
			X = other.X;
			Y = other.Y;
			Z = other.Z;
            W = other.W;
		}

        public void Deconstruct(out float x, out float y, out float z, out float w)
        {
            x = this.X;
            y = this.Y;
            z = this.Z;
            w = this.W;
        }

        public static Vector4d Parse(string str)
        {
            var coords = str.Split(new char[] { '"', ',', ' ', '(', ')' }, StringSplitOptions.RemoveEmptyEntries);
            return new Vector4d(float.Parse(coords[0]), float.Parse(coords[1]), float.Parse(coords[2]), float.Parse(coords[3]));
        }

        public Vector4d Clone() => new(X, Y, Z, W);

        public static Vector4d operator + (Vector4d a, Vector4d b) => new(a.X+b.X, a.Y+b.Y, a.Z+b.Z, a.W+b.W);

        public static Vector4d operator - (Vector4d a, Vector4d b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z, a.W - b.W);

        public static float operator * (Vector4d a, Vector4d b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z + a.W * b.W;

        public static Vector4d operator *(Vector4d v, float s) => new(v.X * s, v.Y * s, v.Z * s, v.W * s);

        public static Vector4d operator /(Vector4d v, float s) => new(v.X / s, v.Y / s, v.Z / s, v.W / s);

	    public static Vector4d operator *(float s, Vector4d v) => new Vector4d(v.X * s, v.Y * s, v.Z * s, v.W * s);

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

                    case 3:
                        return W;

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

                    case 3:
                        W = value;
                        break;

                    default:
                        throw new Exception();
                }
            }
        }

        public override string ToString() => $"({X}, {Y}, {Z}, {W})";

	    public float Length2() => X * X + Y * Y + Z * Z + W * W;

        public float Length() => (float)Math.Sqrt(X * X + Y * Y + Z * Z + W * W);


        public static float Angle(Vector4d v1, Vector4d v2)
        {
            float dot = v1 * v2 / v1.Length() / v2.Length();
            if (dot > 1.0f) dot = 1.0f;
            if (dot < -1.0f) dot = -1.0f;
			return (float)System.Math.Acos(dot);
		}

		//public Vector4d Cross(Vector4d V) => new Vector4d
		//{
		//    X = Y * V.Z - Z * V.Y,
		//    Y = Z * V.X - X * V.Z,
		//    Z = X * V.Y - Y * V.X,
  //          H = X * V.Y - Y * V.X
  //      };

	 //   public static Vector4d Cross(Vector4d V, Vector4d W) => new Vector4d
  //      {
  //          X = V.Y * W.Z - V.Z * W.Y,
  //          Y = V.Z * W.X - V.X * W.Z,
  //          Z = V.X * W.Y - V.Y * W.X
  //      };

        public void Normalize()
		{
			var l = Length();
            X /= l;
            Y /= l;
            Z /= l;
            W /= l;
		}


        public void Set(float x, float y, float z, float w)
		{
			X = x;
			Y = y;
			Z = z;
            W = w;
		}


		public void Set(Vector4d V)
		{
			X = V.X;
			Y = V.Y;
			Z = V.Z;
            W = V.W;
		}

        #region Equals

        public static bool operator ==(Vector4d a, Vector4d b)
        {
            // If both are null, or both are same instance, return true.
            if (ReferenceEquals(a, b)) return true;

            // If one is null, but not both, return false.
            if ((object)a == null || (object)b == null) return false;

            // Return true if the fields match:
            return a.Equals(b);
        }

        
        public static bool operator !=(Vector4d a, Vector4d b) => !(a == b);


        public override bool Equals(object obj)
        {
            // If parameter cannot be cast to Expression return false:
            var exp = obj as Vector4d;
            if (exp == null) return false;

            return Equals(exp);
        }

        public bool Equals(Vector4d other)
        {
            if (other.GetType() != this.GetType()) return false;

            return this.X == other.X && this.Y == other.Y && this.Z == other.Z && this.W == other.W;
        }


        public override int GetHashCode() => ToString().GetHashCode();

        #endregion
    }
}
