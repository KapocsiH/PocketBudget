using Microsoft.Maui.Controls;
using PocketBudget.ViewModels;

namespace PocketBudget.Views;

public partial class CurrencyPage : ContentPage
{
    public CurrencyPage()
    {
        InitializeComponent();
        BindingContext = new CurrencyViewModel();
    }
}