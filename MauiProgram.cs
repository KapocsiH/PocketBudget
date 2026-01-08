using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using PocketBudget.Services;
using PocketBudget.ViewModels;
using PocketBudget.Views;

namespace PocketBudget
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "budget.db");
            var builder = MauiApp.CreateBuilder();
            builder.UseMauiApp<App>().ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            }).UseMauiCommunityToolkit();
            builder.Services.AddSingleton(new DatabaseService(dbPath));
            builder.Services.AddSingleton<DashboardViewModel>();
            builder.Services.AddSingleton<DashboardPage>();
            builder.Services.AddSingleton<AddTransactionViewModel>();
            builder.Services.AddSingleton<AddTransactionPage>();
            builder.Services.AddSingleton<TransactionsViewModel>();
            builder.Services.AddSingleton<TransactionsPage>();
            builder.Services.AddSingleton<FrankfurterService>();
            builder.Services.AddTransient<CurrencyViewModel>();
            builder.Services.AddTransient<CurrencyPage>();
#if DEBUG
            builder.Logging.AddDebug();
#endif
            return builder.Build();
        }
    }
}