using PocketBudget.ViewModels;

namespace PocketBudget.Views;

public partial class AddTransactionPage : ContentPage
{
    public AddTransactionPage(AddTransactionViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}