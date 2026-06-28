using System.Windows;
using System.Windows.Media;
using Base.WPF.DrawControl;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MathPlayground.Views.Controls;

partial class IntegralContext : ObservableObject
{
    [ObservableProperty] float _PI;
}

public partial class RiemannIntegralControl
{
    IntegralContext _Ctx;
    
    public RiemannIntegralControl()
    {
        InitializeComponent();
        grid.DataContext = _Ctx = new();
        drawControl.Controller = new DrawController()
        {
            MinX = -1, 
            MaxX = 1,
            MinY = -1,
            MaxY = 1,
            Draw = Draw
        };
    }

    float f(float x)
    {
        return sqrt(abs(1.0f - x * x));
    }

    void Draw(DrawContext dc)
    {
        var center = vec2(0, 0);
        var radius = vec2(1, 1);

        dc.FillColor = Colors.Red;
        dc.LineColor = Colors.Red;
        dc.LineWidth = 1;

        //Circle
        dc.DrawEllipse(center, radius);

        //dr for quarter circle
        dc.FillColor = Colors.Blue;
        dc.LineColor = Colors.Blue;
        var minX = center.X;
        var maxX = center.X + radius.X;
        var drValue = (float)dr.Value;
        var dx = (maxX - minX) / drValue;

        var sumArea = 0f;
        
        for (var i = 0; i < drValue; i++)
        {
            var x1 = minX + dx * i;
            var x2 = minX + dx * (i + 1);
            var midX = (x1 + x2) / 2f;
            var y = f(midX);
            
            sumArea += y * dx;

            dc.DrawRect(vec2(midX,  y / 2), dx, y);
        }

        _Ctx.PI = sumArea * 4.0f;

        //Console.WriteLine($"PI: {sumArea * 4.0}");
    }

    void OnSizeChanged(object sender, SizeChangedEventArgs e)
    {
        var size = min(e.NewSize.Height, e.NewSize.Width);
        drawControl.Width = drawControl.Height = size;
    }

    void Dr_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        drawControl.Controller?.Redraw();
    }
}