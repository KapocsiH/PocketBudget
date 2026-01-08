using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using PocketBudget.Models;

namespace PocketBudget.Services;

public class DatabaseService
{
    private readonly SQLiteAsyncConnection _db;
    public DatabaseService(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<Transaction>().Wait();
    }
    public Task<List<Transaction>> GetTransactionsAsync() => _db.Table<Transaction>().OrderByDescending(t => t.Date).ToListAsync();
    public Task<int> AddTransactionAsync(Transaction transaction) => _db.InsertAsync(transaction);
    public Task<int> DeleteTransactionAsync(Transaction transaction) => _db.DeleteAsync(transaction);
}