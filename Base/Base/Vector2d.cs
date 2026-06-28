using System;
using System.Text.Json.Serialization;

namespace Base
{
    public struct Vector2d
    {
        public float X { get; set; }
        public float Y { get; set; }

        public Vector2d() { }

        public Vector2d(float x, float y)
        {
            X = x;
            Y = y;
        }

        public Vector2d(Vector2d other)
        {
            X = other.X;
            Y = other.Y;
        }

        public static Vector2d Create(float x, float y) => new(x, y);

        public void Set(float x, float y)
        {
            X = x;
            Y = y;
        }

        public void Set(Vector2d V)
        {
            X = V.X;
            Y = V.Y;
        }

        [JsonIgnore]
        public float[] Array => new[] { X, Y };

        public Vector2d Clone() => new(X, Y);

        public static Vector2d operator +(Vector2d V, Vector2d W) => new(V.X + W.X, V.Y + W.Y);

        public static Vector2d operator -(Vector2d V, Vector2d W) => new(V.X - W.X, V.Y - W.Y);

        public static Vector2d operator -(Vector2d V) => new(-V.X, -V.Y);

        public static Vector2d operator -(Vector2d V, float s) => new(V.X - s, V.Y - s);

        public static float operator *(Vector2d V, Vector2d W) => V.X * W.X + V.Y * W.Y;

        public static Vector2d operator *(Vector2d V, float s) => new(V.X * s, V.Y * s);

        public static Vector2d operator *(float s, Vector2d V) => new(V.X * s, V.Y * s);

        public static Vector2d operator /(Vector2d V, float s) => new(V.X / s, V.Y / s);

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
                    default:
                        throw new Exception();
                }
            }
        }

        public override string ToString() => $"({X}, {Y})";

        public static Vector2d Parse(string str)
        {
            var coords = str.Split(['"', ',', ' ', '(', ')'], StringSplitOptions.RemoveEmptyEntries);
            if (coords != null)
                return new Vector2d(float.Parse(coords[0]), float.Parse(coords[1]));
            else
            {
                return new Vector2d(0, 0);
            }
        }

        public float Length() => (float)Math.Sqrt(X * X + Y * Y);

        public float Length2() => X * X + Y * Y;

        public Vector2d Normalize()
        {
            var l = Length();
            X /= l;
            Y /= l;

            return this;
        }

        public Vector2d GetNormal()
        {
            var l = Length();
            return this * (1 / l);
        }

        public static float Angle(Vector2d V, Vector2d W) // [Rad]
            => Calc.Atan2(V.Y - W.Y, V.X - W.X);

        //public static float Angle(Vector2d V, Vector2d W) // [Rad]
        //    => Calc.Acos(Calc.Clip(V * W / V.Length() / W.Length(), -1, 1));

        public static float Cross(Vector2d V, Vector2d W) // returns Z component of 3d Vector
                                                          //  (Vx, Vy, 0) x (Wx, Wy, 0) = (0, 0, z)
            => V.X * W.Y - V.Y - W.X;
        
        public Vector2d Scale(float scaleX, float scaleY) => new(X * scaleX, Y * scaleY);

        public Vector2d Scale(Vector2d scale) => new(X * scale.X, Y * scale.Y);

        public static Vector2d UnitX => new(1, 0);

        public static Vector2d UnitY => new(0, 1);

        public static Vector2d Unit(float θ) => new((float)Math.Cos(θ), (float)Math.Sin(θ));

        #region Equals

        public static bool operator ==(Vector2d a, Vector2d b) => a.Equals(b);
        
        public static bool operator !=(Vector2d a, Vector2d b) => !(a == b);
        
        public override bool Equals(object obj) => Equals((Vector2d)obj);

        public bool Equals(Vector2d other)
        {
            if (other.GetType() != this.GetType()) return false;

            return this.X == other.X && this.Y == other.Y;
        }


        public override int GetHashCode() => ToString().GetHashCode();

        #endregion

        public void Deconstruct(out float x, out float y)
        {
            x = X; y = Y;
        }
    }
}
