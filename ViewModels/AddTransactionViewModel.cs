using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using Microsoft.Maui.Controls;
using PocketBudget.Models;
using PocketBudget.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PocketBudget.ViewModels;

[QueryProperty(nameof(DefaultAmount), "DefaultAmount")]
public partial class AddTransactionViewModel : ObservableObject
{
    private readonly DatabaseService _db;

    [ObservableProperty]
    string defaultAmount;

    partial void OnDefaultAmountChanged(string value)
    {
        if (!string.IsNullOrEmpty(value))
            Amount = decimal.Parse(value);
    }

    [ObservableProperty]
    decimal amount;

    [ObservableProperty]
    string type;

    [ObservableProperty]
    string category;

    public List<string> Categories { get; private set; } = new();

    public AddTransactionViewModel(DatabaseService db)
    {
        _db = db;
        Type = "Expense";
        UpdateCategories();
        if (!string.IsNullOrEmpty(DefaultAmount))
            Amount = decimal.Parse(DefaultAmount);
    }

    partial void OnTypeChanged(string value)
    {
        UpdateCategories();
    }

    void UpdateCategories()
    {
        if (Type == "Expense")
        {
            Categories = new List<string>
            {
                "Bills",
                "Food",
                "Housing",
                "Subscriptions",
                "Transport",
                "Other"
            };
        }
        else
        {
            Categories = new List<string>
            {
                "Paycheck",
                "Returns",
                "Other"
            };
        }
        Categories = Categories.OrderBy(x => x).ToList();
        Category = Categories.First();
        OnPropertyChanged(nameof(Categories));
    }

    [RelayCommand]
    async Task Save()
    {
        if (Amount <= 0 || string.IsNullOrWhiteSpace(Category))
            return;
        try
        {
            var t = new Transaction
            {
                Amount = Amount,
                Type = Type,
                Category = Category,
                Date = DateTime.Now
            };
            await _db.AddTransactionAsync(t);
            WeakReferenceMessenger.Default.Send(new TransactionAddedMessage(t));
            await Shell.Current.GoToAsync("..");
            await Application.Current.MainPage.DisplayAlert("Success", "Transaction saved!", "OK");
        }
        catch (Exception ex)
        {
            await Application.Current.MainPage.DisplayAlert("Error", $"Save failed: {ex.Message}", "OK");
        }
    }
    public class TransactionAddedMessage
    {
        public Transaction Transaction { get; }
        public TransactionAddedMessage(Transaction transaction) => Transaction = transaction;
    }
}