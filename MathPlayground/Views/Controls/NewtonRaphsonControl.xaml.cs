using Base.WPF.DrawControl;
using System.Windows.Media;
using Base;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MathPlayground.Views.Controls;


partial class NewtonRaphsonContext : ObservableObject
{
    public int MaxValue => 10;

    [ObservableProperty] int _Z;
    [ObservableProperty] float _X1;
    [ObservableProperty] float _X2;
    
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(CalculateCommand))]
    bool _AllowNextStep = true;
    
    [ObservableProperty]
    List<(float x, float y, float x2)> _Xs = [];


    public event EventHandler? TriggerUiUpdate;
    
    [RelayCommand(CanExecute = nameof(AllowNextStep))]
    void Calculate()
    {
        var (x, y, x2) = DoCalc();
        Xs.Add((x,y, x2));

        X2 = x2;

        var (_,_, nextX) = DoCalc();
        AllowNextStep = abs(nextX - x2) > 0.0001;
        TriggerUiUpdate?.Invoke(this, EventArgs.Empty);
    }

    (float x, float y, float x2) DoCalc()
    {
        var x = Xs.Any() ? Xs.Last().x2 : X1;
        var y = x * x - Z;

        var slope = 2 * x;
        var x2 = x - y / slope;

        return (x, y, x2);
    }

    partial void OnZChanged(int value) => Reset();

    partial void OnX1Changed(float value) => Reset();

    void Reset()
    {
        Xs = [];
        X2 = 0;
        AllowNextStep = true;
        TriggerUiUpdate?.Invoke(this, EventArgs.Empty);
    }
}

public partial class NewtonRaphsonControl
{
    NewtonRaphsonContext _Ctx;

    public NewtonRaphsonControl()
    {
        InitializeComponent();
        grid.DataContext = _Ctx = new();
        drawControl.Controller = new DrawController()
        {
            MinX = -_Ctx.MaxValue,
            MaxX = _Ctx.MaxValue,
            MinY = -_Ctx.MaxValue,
            MaxY = _Ctx.MaxValue,
            AspectRatio = vec2(1, 1),
            Draw = Draw
        };

        _Ctx.TriggerUiUpdate += (_, _) => drawControl.Redraw();
    }

    void Draw(DrawContext dc)
    {
        dc.FillColor = Colors.Black;
        dc.LineColor = Colors.Black;
        dc.LineWidth = 1;

        var s = _Ctx.MaxValue;

        //axis
        dc.DrawLines(vec2(-s, 0), vec2(s, 0));
        dc.DrawLines(vec2(0, -s), vec2(0, s));
        
        //ticks
        var ticks = _Ctx.MaxValue;
        var tSize = s / 50.0f;
        for (var i = 1; i <= ticks; i++)
        {
            var t = i;
            //x
            dc.DrawLines(vec2(t, 0), vec2(t, -tSize));
            dc.DrawLines(vec2(-t, 0), vec2(-t, -tSize));
            //y
            dc.DrawLines(vec2(0, -t), vec2(-tSize, -t));
            dc.DrawLines(vec2(0, t), vec2(-tSize, t));
        }
        
        //parabola f(x) = x^2 - z
        var dotRadius = vec2(tSize / 2, tSize / 2);
        for (var i = (float)-_Ctx.MaxValue; i <= _Ctx.MaxValue; i += 0.1f)
        {
            var x = i;
            var y = x * x - _Ctx.Z;
            dc.DrawEllipse(vec2(x,y), dotRadius);
        }
        

        //dots
        dc.FillColor = Colors.Red;
        dc.DrawEllipse(vec2(_Ctx.Z, 0), vec2(tSize, tSize));
        
        dc.FillColor = Colors.Purple;
        dc.DrawEllipse(vec2(_Ctx.X1, 0), vec2(tSize, tSize));
        
        //steps
        foreach (var step in _Ctx.Xs)
        {
            dc.DrawLines(vec2(step.x, 0), vec2(step.x, step.y));
            dc.DrawLines(vec2(step.x, step.y), vec2(step.x2, 0));
        }
    }
}