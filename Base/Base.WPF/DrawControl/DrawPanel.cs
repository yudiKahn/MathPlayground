using System;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Base.WPF.DrawControl;

public class DrawPanel : Panel
{
    public Action<DrawingContext> DrawAction { get; set; }
    public Action<MouseButtonEventArgs> MouseDownAction { get; set; }
    public Action<MouseButtonEventArgs> MouseUpAction { get; set; }
    public Action<MouseEventArgs> MouseMoveAction { get; set; }

    protected override void OnPreviewMouseDown(MouseButtonEventArgs e)
    {
        MouseDownAction?.Invoke(e);
        base.OnPreviewMouseDown(e);
    }

    protected override void OnPreviewMouseUp(MouseButtonEventArgs e)
    {
        MouseUpAction?.Invoke(e);
        base.OnPreviewMouseUp(e);
    }

    //protected override void OnPreviewMouseMove(MouseEventArgs e)
    //{
    //    MouseMoveAction?.Invoke(e);
    //    base.OnPreviewMouseMove(e);
    //}

    protected override void OnRender(DrawingContext dc)
    {
        DrawAction?.Invoke(dc);
    }

}