using Microsoft.Maui.Controls;

namespace PocketBudget;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Resources["AppBackgroundColor"] = Colors.White;
        Resources["AppTextColor"] = Colors.Black;
        Resources["AppAccentColor"] = Colors.Green;
        MainPage = new AppShell();
    }
}