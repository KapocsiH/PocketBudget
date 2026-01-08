using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PocketBudget.Models;
using PocketBudget.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PocketBudget.ViewModels.AddTransactionViewModel;

namespace PocketBudget.ViewModels;

public partial class DashboardViewModel : MainViewModel
{
    private readonly DatabaseService _db;

    public ObservableCollection<Transaction> Transactions { get; } = new ObservableCollection<Transaction>();

    [ObservableProperty]
    decimal totalIncome;

    [ObservableProperty]
    decimal totalExpense;

    public decimal Balance => TotalIncome - TotalExpense;

    public DashboardViewModel(DatabaseService db)
    {
        _db = db;
        WeakReferenceMessenger.Default.Register<TransactionAddedMessage>(this, (r, m) =>
        {
            Transactions.Add(m.Transaction);
            UpdateBalance();
            OnPropertyChanged(nameof(Balance));
        });
        LoadCommand.Execute(null);
    }

    [RelayCommand]
    async Task Load()
    {
        if (IsBusy) return;
        IsBusy = true;
        Transactions.Clear();
        TotalIncome = 0;
        TotalExpense = 0;
        var items = await _db.GetTransactionsAsync();
        foreach (var t in items)
        {
            Transactions.Add(t);
            if (t.Type == "Income")
                TotalIncome += t.Amount;
            else
                TotalExpense += t.Amount;
        }
        OnPropertyChanged(nameof(Balance));
        IsBusy = false;
    }

    [RelayCommand]
    async Task GoToAdd()
    {
        await Shell.Current.GoToAsync("add");
    }

    private void UpdateBalance()
    {
        TotalIncome = Transactions.Where(t => t.Type == "Income").Sum(t => t.Amount);
        TotalExpense = Transactions.Where(t => t.Type == "Expense").Sum(t => t.Amount);
    }
}