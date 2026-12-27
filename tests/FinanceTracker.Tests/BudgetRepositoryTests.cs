
using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Models;
using FinanceTracker.Infrastructure.Repositories;

namespace FinanceTracker.Tests;

public class BudgetRepositoryTests : IDisposable
{
    private readonly string _filePath;
    private readonly JsonBudgetRepository _repository;

    public BudgetRepositoryTests()
    {
        _filePath = Path.Combine(
            Path.GetTempPath(),
            Guid.NewGuid().ToString(),
            "budgets.json");

        _repository = new JsonBudgetRepository(_filePath);
    }

    [Fact]
    public void Add_ShouldSaveBudget()
    {
        var budget = new Budget
        {
            Year = 2026,
            Month = 12,
            Amount = 50000,
            Currency = CurrencyCode.NGN
        };

        _repository.Add(budget);

        var result = _repository.GetByMonthAndYear(
            12, 2026, CurrencyCode.NGN);

        Assert.NotNull(result);
        Assert.Equal(50000, result.Amount);
    }

    [Fact]
    public void GetAll_ShouldReturnAllBudgets()
    {
        _repository.Add(new Budget
        {
            Year = 2026,
            Month = 12,
            Amount = 50000,
            Currency = CurrencyCode.NGN
        });

        _repository.Add(new Budget
        {
            Year = 2027,
            Month = 1,
            Amount = 60000,
            Currency = CurrencyCode.NGN
        });

        var result = _repository.GetAll();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void Add_ShouldRejectDuplicateBudget()
    {
        var budget = new Budget
        {
            Year = 2026,
            Month = 12,
            Amount = 50000,
            Currency = CurrencyCode.NGN
        };

        _repository.Add(budget);

        Assert.Throws<InvalidOperationException>(
            () => _repository.Add(budget));
    }

    [Fact]
    public void Update_ShouldChangeBudgetAmount()
    {
        var budget = new Budget
        {
            Year = 2026,
            Month = 12,
            Amount = 50000,
            Currency = CurrencyCode.NGN
        };

        _repository.Add(budget);

        budget.Amount = 75000;
        _repository.Update(budget);

        var result = _repository.GetByMonthAndYear(
            12, 2026, CurrencyCode.NGN);

        Assert.NotNull(result);
        Assert.Equal(75000, result.Amount);
    }

    [Fact]
    public void Delete_ShouldRemoveBudget()
    {
        var budget = new Budget
        {
            Year = 2026,
            Month = 12,
            Amount = 50000,
            Currency = CurrencyCode.NGN
        };

        _repository.Add(budget);

        _repository.Delete(12, 2026, CurrencyCode.NGN);

        var result = _repository.GetByMonthAndYear(
            12, 2026, CurrencyCode.NGN);

        Assert.Null(result);
    }

    [Fact]
    public void GetAll_ShouldReturnEmptyListWhenFileDoesNotExist()
    {
        var result = _repository.GetAll();

        Assert.Empty(result);
    }

    public void Dispose()
    {
        var directory = Path.GetDirectoryName(_filePath);

        if (directory != null && Directory.Exists(directory))
        {
            Directory.Delete(directory, true);
        }
    }
}
