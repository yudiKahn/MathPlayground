using System.Collections.Generic;
using System.Linq;

namespace Base.WPF.DrawControl
{
    public class Transformation2d
    {
        double _ScaleX = 1;
        double _ScaleY = 1;
        double _X0;
        double _Y0;

        Matrix2 _Rotation = Matrix2.CreateIdentity();

        public void SetX(double min, double max, double winWidth)
        {
            _X0 = min;
            _ScaleX = winWidth / (max - min);
        }
        public void SetY(double min, double max, double winHeight)
        {
            _Y0 = max;
            _ScaleY = winHeight / (max - min);
        }

        public void SetTranslation(double x, double y)
        {
            _X0 = x;
            _Y0 = y;
        }

        public void SetRotation(double angle_rad)
        {
            _Rotation = Matrix2.CreateRotation((float)angle_rad);
        }

        //public Vector2d Apply(Vector2d v) => 
        //    _Rotation * vec2(v.X * _ScaleX, v.Y * _ScaleY) - vec2(_X0 * _ScaleX, _Y0 * _ScaleY);

        public Vector2d Apply(Vector2d v) =>
            _Rotation.Multiply(vec2(v.X * _ScaleX, v.Y * _ScaleY)) - vec2(_X0 * _ScaleX, _Y0 * _ScaleY);

        public Vector2d ApplyInverse(Vector2d v)
        {
            var w = _Rotation.MultiplyTranspose(v - vec2(-_X0, _Y0).Scale((float)_ScaleX, (float)_ScaleY));
            return vec2(w.X / _ScaleX, -w.Y / _ScaleY);
        }

        public Vector2d Scale(Vector2d v) => vec2(abs(v.X * _ScaleX), abs(v.Y * _ScaleY));

        public IEnumerable<Vector2d> Apply(IEnumerable<Vector2d> v) => v.Select(Apply);

        public static Vector2d operator *(Transformation2d T, Vector2d V) => T.Apply(V);

    }
}