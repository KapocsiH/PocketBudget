using PocketBudget.Models;

namespace PocketBudget.Messages
{
    public class TransactionAddedMessage
    {
        public Transaction Transaction { get; }
        public TransactionAddedMessage(Transaction transaction) => Transaction = transaction;
    }
}