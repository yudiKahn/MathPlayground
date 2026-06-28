using Base.WPF.DrawControl.Extensions;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Windows;
using System.Windows.Media;

namespace Base.WPF.DrawControl;

public class DrawContext
{
    public DrawingContext DrawingContext { get; set; }

    Pen _CurrentPen;
    Brush _CurrentBrush;

    public float PointSize { get; set; } = 5;

    #region Property: LineWidth

    float _LineWidth = 1;

    public float LineWidth
    {
        get => _LineWidth;
        set
        {
            if (_LineWidth != value)
            {
                _LineWidth = value;
                _CurrentPen = new Pen(new SolidColorBrush(_LineColor), _LineWidth);
            }
        }
    }

    #endregion

    public Transformation2d Transformation { get; } = new();

    #region Property: FillColor

    Color _FillColor = Colors.Black;
    public Color FillColor
    {
        get => _FillColor;
        set
        {
            if (_FillColor != value)
            {
                _FillColor = value;
                _CurrentBrush = new SolidColorBrush(value);
            }
        }
    }
    #endregion

    #region Property: LineColor

    Color _LineColor = Colors.Black;
    public Color LineColor
    {
        get => _LineColor;
        set
        {
            if (_LineColor != value)
            {
                _LineColor = value;
                _CurrentPen = new Pen(new SolidColorBrush(value), LineWidth);
            }
        }
    }
    #endregion

    public DrawContext()
    {
        LineColor = Colors.Black;
        FillColor = Colors.Black;
    }

    public void DrawPoints(params Vector2d[] points)
    {
        foreach (var p in points.Transform(Transformation))
        {
            DrawingContext.DrawEllipse(_CurrentBrush, null, p.ToPoint(), PointSize, PointSize);
        }
    }

    public void DrawLines(params Vector2d[] points)
    {
        var p0 = points[0].Transform(Transformation).ToPoint();

        for (var i = 1; i < points.Length; i++)
        {
            var p = points[i].Transform(Transformation).ToPoint();
            DrawingContext.DrawLine(_CurrentPen, p0, null, p, null);
            p0 = p;
        }
        //DrawingContext.PushClip();

    }

    public void DrawEllipse(Vector2d center, Vector2d radius)
    {
        var c = center.Transform(Transformation).ToPoint();
        var r = radius.Scale(Transformation);
        DrawingContext.DrawEllipse(_CurrentBrush, _CurrentPen, c, r.X, r.Y);
    }

    public void DrawPolygon(float alpha, params Vector2d[] points)
    {
        var p0 = points[0].Transform(Transformation).ToPoint();

        var fig = points.Select(p => p.Transform(Transformation)).ToList();

        var segments = points
            .Skip(1)
            .Transform(Transformation)
            .Select(p => new LineSegment(p.ToPoint(), true));

        var pathFig = new PathFigure(p0, segments, true);
        var path = new PathGeometry();
        path.Figures.Add(pathFig);

        var fillBrush = _CurrentBrush.Clone();
        fillBrush.Opacity = alpha;

        DrawingContext.DrawGeometry(fillBrush, _CurrentPen, path);
    }

    public void DrawRect(Vector2d center, float width, float height, bool fill = true)
    {
        var c = center.Transform(Transformation).ToPoint();
        var (scaledWidth, scaledHeight) = (vec2(width, height)).Scale(Transformation);

        var rect = new Rect
        {
            X = c.X - scaledWidth / 2,
            Y = c.Y - scaledHeight / 2,
            Height = scaledHeight,
            Width = scaledWidth
        };

        var fillBrush = fill ? _CurrentBrush : new SolidColorBrush(Colors.Transparent);

        DrawingContext.DrawRectangle(fillBrush, _CurrentPen, rect);
    }

    public void DrawRect(float x0, float y0, float width, float height)
    {
        var c = vec2(x0, y0).Transform(Transformation).ToPoint();
        var (scaledWidth, scaledHeight) = (vec2(width, height)).Scale(Transformation);

        var rect = new Rect()
        {
            X = c.X,
            Y = c.Y,
            Height = scaledHeight,
            Width = scaledWidth,
        };

        DrawingContext.DrawRectangle(_CurrentBrush, _CurrentPen, rect);
    }

    public void PushRectClip(Vector2d center, float width, float height)
    {
        var c = center.Transform(Transformation).ToPoint();
        var (scaledWidth, scaledHeight) = (new Vector2d(width, height)).Scale(Transformation);

        var rect = new Rect()
        {
            Height = scaledHeight,
            Width = scaledWidth,
            X = c.X - scaledWidth / 2,
            Y = c.Y - scaledHeight / 2
        };

        DrawingContext.PushClip(new RectangleGeometry(rect));
    }

    public void Pop()
    {
        DrawingContext.Pop();
    }

    public void DrawRoundGeometry(Vector2d startPoint, Vector2d controlPoint, Vector2d endPoint, Vector2d centerPoint)
    {
        var geo = new PathGeometry();
        var figure = new PathFigure
        {
            StartPoint = startPoint.Transform(Transformation).ToPoint(),
            IsClosed = true
        };
        geo.Figures.Add(figure);

        // 1. Draw the rounded arc using a Bezier Segment
        var transformedControl = controlPoint.Transform(Transformation).ToPoint();
        var transformedEnd = endPoint.Transform(Transformation).ToPoint();
        figure.Segments.Add(new QuadraticBezierSegment(transformedControl, transformedEnd, true));

        // 2. Line back to the center of the circle to complete the wedge
        var transformedCenter = centerPoint.Transform(Transformation).ToPoint();
        figure.Segments.Add(new LineSegment(transformedCenter, true));

        DrawingContext.DrawGeometry(_CurrentBrush, _CurrentPen, geo);
    }

    public void DrawText(Vector2d point, string text, double fontSize = 12)
    {
        var p = point.Transform(Transformation).ToPoint();
        

        // var fmtText = new FormattedText(text,
        //     CultureInfo.GetCultureInfo("en-us"), 
        //     FlowDirection.LeftToRight, 
        //     new Typeface("Verdana"), 
        //     12, 
        //     _CurrentBrush);;

        var fmtText = new FormattedText(text,
            CultureInfo.GetCultureInfo("en-us"),
            FlowDirection.LeftToRight,
            new Typeface("Verdana"), fontSize,
            _CurrentBrush,
            1);

        /*var centered = new Point(
            p.X - fmtText.Width / 2,
            p.Y - fmtText.Height / 2);*/

        DrawingContext.DrawText(fmtText, p);
    }
}