using CommunityToolkit.Mvvm.ComponentModel;

namespace Ava_Calc.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string _greeting = "Hello Avalonia!";

    [ObservableProperty]
    private string _prop = "prop";

    private int _count = 0;
}
