using FinanceTracker.Core.Enums;

namespace FinanceTracker.Core.Models;

public class CategorySpendingReport
{
    public TransactionCategory Category { get; set; }

    public CurrencyCode Currency { get; set; }

    public decimal TotalSpent { get; set; }
}