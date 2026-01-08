using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace PocketBudget.Models;

public class Transaction
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string? Type { get; set; }
    public string? Category { get; set; }
    public DateTime Date { get; set; }
}