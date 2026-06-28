using System.Windows;
using MathPlayground.Views;

namespace MathPlayground;

public partial class App
{
    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        
    }

    protected override Window CreateShell() => Container.Resolve<MainWindow>();
}