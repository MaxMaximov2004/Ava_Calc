using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ava_Calc.ViewModels;

    public partial class SimpleCalc:ViewModelBase
    {
        [ObservableProperty]
        double? x = null;

        [ObservableProperty]
        double? y = null;

        [ObservableProperty]
        double? answer = null;
}

