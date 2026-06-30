using Base.WPF.DrawControl;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace MathPlayground.Views.Controls;

partial class SliderGraphContext : ObservableObject
{
    //[ObservableProperty] SliderEffect _Effect;

    //public SliderEffect[] Effects { get; } = Enum.GetValues<SliderEffect>();
}

public partial class SliderGraphControl
{
    SliderGraphContext _Ctx;

    public SliderGraphControl()
    {
        InitializeComponent();
        grid.DataContext = _Ctx = new SliderGraphContext();
        drawControl.Controller = new DrawController()
        {
            MinX = -1,
            MaxX = 1,
            MinY = -1,
            MaxY = 1,
            AspectRatio = vec2(1,1),
            Draw = Draw
        };
    }

    void Draw(DrawContext dc)
    {
        dc.FillColor = Colors.Black;
        dc.LineColor = Colors.Black;
        dc.LineWidth = 1;
        
        dc.DrawLines(vec2(-1, 0), vec2(1,0));
        dc.DrawLines(vec2(0, -1), vec2(0,1));


        dc.FillColor = Colors.Red;
        dc.LineColor = Colors.Red;

        var x = slider.Value;
        //var y = Apply(x);
        var y = x * x;
        dc.DrawEllipse(vec2(x,y), vec2(0.05, 0.05));
    }

    void RangeBase_OnValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        drawControl.Controller.Redraw();
    }

    //float Apply(float x)
    //{
    //    return _Ctx.Effect switch
    //    {
    //        SliderEffect.Linear => x,
    //        SliderEffect.Quadratic => x * x,
    //        _ => throw new ArgumentOutOfRangeException()
    //    };
    //}
}