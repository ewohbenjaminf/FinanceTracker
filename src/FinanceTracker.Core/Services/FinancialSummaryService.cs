using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Models;

namespace FinanceTracker.Core.Services;

public class FinancialSummaryService
{
    public decimal CalculateTotalIncome(List<Transaction> transactions)
    {
        return transactions
            .Where(transaction => transaction.Type == TransactionType.Income)
            .Sum(transaction => transaction.Amount);
    }
public List<CategorySpendingReport> GetSpendingByCategory(
    List<Transaction> transactions)
{
    return transactions
        .Where(transaction => transaction.Type == TransactionType.Expense)
        .GroupBy(transaction => new
        {
            transaction.Category,
            transaction.Currency
        })
        .Select(group => new CategorySpendingReport
        {
            Category = group.Key.Category,
            Currency = group.Key.Currency,
            TotalSpent = group.Sum(transaction => transaction.Amount)
        })
        .OrderByDescending(report => report.TotalSpent)
        .ToList();
}

    public decimal CalculateTotalExpenses(List<Transaction> transactions)
    {
        return transactions
            .Where(transaction => transaction.Type == TransactionType.Expense)
            .Sum(transaction => transaction.Amount);
    }

    public decimal CalculateBalance(List<Transaction> transactions)
    {
        decimal income = CalculateTotalIncome(transactions);
        decimal expenses = CalculateTotalExpenses(transactions);

        return income - expenses;
    }

    public List<Transaction> GetTransactionsForMonth(
        List<Transaction> transactions,
        int year,
        int month)
    {
        return transactions
            .Where(transaction =>
                transaction.Date.Year == year &&
                transaction.Date.Month == month)
            .ToList();
    }

    public decimal CalculateSavingsRate(List<Transaction> transactions)
    {
        decimal income = CalculateTotalIncome(transactions);
        decimal expenses = CalculateTotalExpenses(transactions);

        if (income == 0)
        {
            return 0;
        }

        return ((income - expenses) / income) * 100;
    }
}