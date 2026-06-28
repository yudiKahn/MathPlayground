using System.Windows;
using System.Windows.Controls;

namespace MathPlayground.Views.Controls;

public class QuadraticSlider : Slider
{
    #region DependencyProperty: From

    public float From
    {
        get => (float)GetValue(FromProperty);
        set => SetValue(FromProperty, value);
    }

    public static readonly DependencyProperty FromProperty = DependencyProperty.Register(
        nameof(From), typeof(float), typeof(QuadraticSlider),
        new PropertyMetadata());

    #endregion

    #region DependencyProperty: To

    public float To
    {
        get => (float)GetValue(ToProperty);
        set => SetValue(ToProperty, value);
    }

    public static readonly DependencyProperty ToProperty = DependencyProperty.Register(
        nameof(To), typeof(float), typeof(QuadraticSlider),
        new PropertyMetadata());

    #endregion

    #region DependencyProperty: Value

    public new float Value
    {
        get => (float)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public new static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value), typeof(float), typeof(QuadraticSlider),
        new FrameworkPropertyMetadata()
        {
            BindsTwoWayByDefault = true
        });

    #endregion


    public override void BeginInit()
    {
        base.BeginInit();
        Minimum = 0;
        Maximum = 1;
    }

    protected override void OnValueChanged(double oldValue, double newValue)
    {
        base.OnValueChanged(oldValue, newValue);

        var val = (float)(newValue * newValue);
        var actualVal = From * (1 - val) + To * val;
        Value = actualVal;
    }
}