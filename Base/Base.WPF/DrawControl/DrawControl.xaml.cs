using Base.WPF.DrawControl.Extensions;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace Base.WPF.DrawControl;

public partial class DrawControl
{
    readonly DrawContext _DrawContext;

    bool _IsInit;
    bool _IsLoaded;

    #region Controller

    public DrawController Controller
    {
        get => (DrawController)GetValue(ControllerProperty);
        set => SetValue(ControllerProperty, value);
    }

    public static readonly DependencyProperty ControllerProperty =
        DependencyProperty.Register("Controller", typeof(DrawController), typeof(DrawControl),
            new FrameworkPropertyMetadata(null, (s, e) => (s as DrawControl)?.SetDrawController()));

    void SetDrawController()
    {
        if (Controller != null)
        {
            Controller.DrawControl = this;

            if (!_IsInit && _IsLoaded)
            {
                _IsInit = true;
                Controller?.Init?.Invoke();
            }

        }
    }

    #endregion

    public DrawControl()
    {
        _DrawContext = new DrawContext();

        InitializeComponent();

        this.Loaded += DrawControl_Loaded;

        panel.DrawAction = dc =>
        {
            if (Controller is null) return;

            _DrawContext.DrawingContext = dc;

            var minX = Controller.MinX;
            var minY = Controller.MinY;
            var maxX = Controller.MaxX;
            var maxY = Controller.MaxY;

            // Is AspectRatio == 1:

            var width = panel.ActualWidth;
            var height = panel.ActualHeight;

            var dx = maxX - minX;
            var dy = maxY - minY;
            var x0 = (maxX + minX) / 2;
            var y0 = (maxY + minY) / 2;
            var r = (float)(width / height);

            // if (width > height)
            // {
            //     dx *= r;
            //     minX = x0 - dx / 2;
            //     maxX = x0 + dx / 2;
            // }
            // else
            // {
            //     dy /= r;
            //     minY = y0 - dy / 2;
            //     maxY = y0 + dy / 2;
            // }

            // var w1 = this.ActualWidth;
            // var h1 = this.ActualHeight;

            _DrawContext.Transformation.SetX(minX, maxX, panel.ActualWidth);
            _DrawContext.Transformation.SetY(minY, maxY, panel.ActualHeight);

            var c0 = _DrawContext.Transformation.Apply(vec2(minX, minY));
            var c1 = _DrawContext.Transformation.Apply(vec2(maxX, maxY));

            dc.PushClip(new RectangleGeometry(new Rect(c0.ToPoint(), c1.ToPoint())));

            Controller.Draw?.Invoke(_DrawContext);

            dc.Pop();
        };

        panel.MouseDownAction = e =>
        {
            var point = e.MouseDevice.GetPosition(this);
            var p = vec2((double)point.X, point.Y);

            var p1 = _DrawContext.Transformation.ApplyInverse(p);

            Controller.MouseDown?.Invoke(e, p1);
        };

        panel.MouseUpAction = e => Controller.MouseUp?.Invoke(e);

        panel.MouseMoveAction = e =>
        {
            var point = e.MouseDevice.GetPosition(this);
            var p = vec2((double)point.X, point.Y);

            var p1 = _DrawContext.Transformation.ApplyInverse(p);

            Controller.MouseMove?.Invoke(e, p1);
        };
    }

    public void Redraw() => panel?.InvalidateVisual();

    void DrawControl_Loaded(object sender, RoutedEventArgs e)
    {
        _IsLoaded = true;

        if (!_IsInit)
        {
            _IsInit = true;
            Controller?.Init?.Invoke();
        }
    }

    void DrawControl_OnPreviewMouseMove(object sender, MouseEventArgs e)
    {
        panel.MouseMoveAction?.Invoke(e);
    }


    void DrawControl_OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (Controller.AspectRatio is not { } ar) return;
        
        var maxW = e.NewSize.Width;
        var maxH = e.NewSize.Height;

        var wBasedH = maxH * ar.X / ar.Y;
        var hBasedW = maxW * ar.Y / ar.X;

        if (wBasedH <= maxW)
        {
            panel.Width = wBasedH;
            panel.Height = maxH;
        }
        else
        {
            panel.Width = maxW;
            panel.Height = hBasedW;
        }
    }
}
