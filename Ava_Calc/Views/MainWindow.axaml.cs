using Ava_Calc.Models;
using Ava_Calc.ViewModels;
using Avalonia.Controls;
using System;

namespace Ava_Calc.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is SimpleCalc calc)
        {
            if ((calc.X != null) && (calc.Y != null))
            {
                ISimpleFunct funct = new Dif();
                calc.Answer = funct.funct((double)calc.X, (double)calc.Y);
            }
        }
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is SimpleCalc calc)
        {
            if ((calc.X != null) && (calc.Y != null))
            {
                ISimpleFunct funct = new Sum();
                calc.Answer = funct.funct((double)calc.X, (double)calc.Y);
            }
        }
    }

    private void Button_Click_2(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is SimpleCalc calc)
        {
            if ((calc.X != null) && (calc.Y != null))
            {
                ISimpleFunct funct = new Multi();
                calc.Answer = funct.funct((double)calc.X, (double)calc.Y);
            }
        }
    }

    private void Button_Click_3(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (this.DataContext is SimpleCalc calc)
        {
            if ((calc.X != null) && (calc.Y != null))
            {
                ISimpleFunct funct = new Div();
                try
                {
                    calc.Answer = funct.funct((double)calc.X, (double)calc.Y);
                }
                catch (Exception ex) { calc.Answer = Double.NaN; }
            }
        }
    }

    private void Button_Click_4(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
    }
}