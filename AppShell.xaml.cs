using PocketBudget.Views;

namespace PocketBudget
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("add", typeof(AddTransactionPage));
            Routing.RegisterRoute("transactions", typeof(TransactionsPage));
            Routing.RegisterRoute(nameof(PocketBudget.Views.AddTransactionPage), typeof(PocketBudget.Views.AddTransactionPage));
        }
    }
}