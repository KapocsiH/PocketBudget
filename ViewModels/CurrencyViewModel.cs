using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System;
using System.Text.Json.Serialization;

namespace PocketBudget.ViewModels;

public partial class CurrencyViewModel : ObservableObject
{
    private readonly FrankfurterService _service;

    [ObservableProperty]
    double amount;

    [ObservableProperty]
    string fromCurrency;

    [ObservableProperty]
    string toCurrency;

    [ObservableProperty]
    string result;

    [ObservableProperty]
    bool isHuf;

    public List<string> Currencies { get; } = new() { "EUR", "USD", "GBP", "HUF" };

    public CurrencyViewModel()
    {
        _service = new FrankfurterService();
        FromCurrency = Currencies[0];
        ToCurrency = Currencies[2];
        Result = "0";
    }

    [RelayCommand]
    async Task Convert()
    {
        if (Amount <= 0 || string.IsNullOrEmpty(FromCurrency) || string.IsNullOrEmpty(ToCurrency))
            return;
        try
        {
            double converted = await _service.ConvertAsync(
                FromCurrency.Trim(),
                ToCurrency.Trim(),
                Amount
            );
            Result = converted.ToString("F2");
            IsHuf = ToCurrency.Trim().ToUpper() == "HUF";
        }
        catch (Exception ex)
        {
            Result = "Error";
            await Application.Current.MainPage.DisplayAlert("Error", ex.Message, "OK");
        }
        if (Application.Current.MainPage is ContentPage page)
            page.Focus();
    }

    [RelayCommand]
    async Task GoToAddTransaction()
    {
        if (ToCurrency.Trim().ToUpper() != "HUF")
            return;
        var navParam = new Dictionary<string, object>
    {
        { "DefaultAmount", Result }
    };
        await Shell.Current.GoToAsync(nameof(Views.AddTransactionPage), navParam);
    }
}

public class FrankfurterResult
{
    [JsonPropertyName("base")]
    public string Base { get; set; }

    [JsonPropertyName("rates")]
    public Dictionary<string, double> Rates { get; set; }
}

public class FrankfurterService
{
    private readonly HttpClient _http = new();
    public async Task<double> ConvertAsync(string from, string to, double amount)
    {
        var url = $"https://api.frankfurter.app/latest?amount={amount}&from={from}&to={to}";
        var json = await _http.GetStringAsync(url);
        var data = JsonSerializer.Deserialize<FrankfurterResult>(json);
        if (data?.Rates != null)
        {
            foreach (var kvp in data.Rates)
            {
                if (string.Equals(kvp.Key.Trim(), to.Trim(), StringComparison.OrdinalIgnoreCase))
                    return kvp.Value;
            }
        }
        return 0;
    }
}