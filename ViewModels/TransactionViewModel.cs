using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PocketBudget.Models;
using PocketBudget.Services;
using System.Collections.ObjectModel;

namespace PocketBudget.ViewModels;

public partial class TransactionsViewModel : MainViewModel
{
    private readonly DatabaseService _db;

    public ObservableCollection<Transaction> Transactions { get; } = new();

    public TransactionsViewModel(DatabaseService db)
    {
        _db = db;
        LoadCommand.Execute(null);
    }

    [RelayCommand]
    async Task Load()
    {
        if (IsBusy) return;
        IsBusy = true;
        Transactions.Clear();
        var items = await _db.GetTransactionsAsync();
        foreach (var t in items)
            Transactions.Add(t);
        IsBusy = false;
    }

    [RelayCommand]
    async Task Delete(Transaction t)
    {
        await _db.DeleteTransactionAsync(t);
        Transactions.Remove(t);
    }
}