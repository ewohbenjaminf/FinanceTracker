
using System.Text.Json;
using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Interfaces;
using FinanceTracker.Core.Models;

namespace FinanceTracker.Infrastructure.Repositories;

public class JsonBudgetRepository : IBudgetRepository
{
    private readonly string _filePath;

    public JsonBudgetRepository(string filePath)
    {
        _filePath = filePath;

        string? directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }
    }

    public void Add(Budget budget)
    {
        var budgets = GetAll();

        if (budgets.Any(b =>
            b.Month == budget.Month &&
            b.Year == budget.Year &&
            b.Currency == budget.Currency))
        {
            throw new InvalidOperationException(
                "A budget already exists for this month, year and currency.");
        }

        budgets.Add(budget);
        SaveAll(budgets);
    }

    public List<Budget> GetAll()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Budget>();
        }

        string json = File.ReadAllText(_filePath);

        return JsonSerializer.Deserialize<List<Budget>>(json)
               ?? new List<Budget>();
    }

    public Budget? GetByMonthAndYear(
        int month,
        int year,
        CurrencyCode currency)
    {
        return GetAll().FirstOrDefault(b =>
            b.Month == month &&
            b.Year == year &&
            b.Currency == currency);
    }

    public void Update(Budget budget)
    {
        var budgets = GetAll();

        var existing = budgets.FirstOrDefault(b =>
            b.Month == budget.Month &&
            b.Year == budget.Year &&
            b.Currency == budget.Currency);

        if (existing == null)
        {
            throw new InvalidOperationException("Budget not found.");
        }

        existing.Amount = budget.Amount;

        SaveAll(budgets);
    }

    public void Delete(
        int month,
        int year,
        CurrencyCode currency)
    {
        var budgets = GetAll();

        var budget = budgets.FirstOrDefault(b =>
            b.Month == month &&
            b.Year == year &&
            b.Currency == currency);

        if (budget != null)
        {
            budgets.Remove(budget);
            SaveAll(budgets);
        }
    }

    private void SaveAll(List<Budget> budgets)
    {
        string json = JsonSerializer.Serialize(
            budgets,
            new JsonSerializerOptions { WriteIndented = true });

        File.WriteAllText(_filePath, json);
    }
}
