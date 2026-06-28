using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MathPlayground.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    [ObservableProperty] int _Count;

    [RelayCommand]
    void Increase() => Count++;

    [RelayCommand]
    void Exit() => Application.Current.Shutdown();
}