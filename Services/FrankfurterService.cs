using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;

public class FrankfurterService
{
    private readonly HttpClient _http = new HttpClient();
    public async Task<double> ConvertAsync(string from, string to, double amount)
    {
        try
        {
            var url = $"https://api.frankfurter.app/latest?amount={amount}&from={from}&to={to}";
            var json = await _http.GetStringAsync(url);
            var data = JsonSerializer.Deserialize<FrankfurterResult>(json);
            if (data?.Rates != null && data.Rates.ContainsKey(to))
                return data.Rates[to];
            return 0;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"FrankfurterService error: {ex.Message}");
            return 0;
        }
    }
}
public class FrankfurterResult
{
    public string Base { get; set; }
    public Dictionary<string, double> Rates { get; set; }
}