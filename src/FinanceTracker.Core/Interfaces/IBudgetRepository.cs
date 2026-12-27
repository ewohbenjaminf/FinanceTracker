using FinanceTracker.Core.Enums;
using FinanceTracker.Core.Models;

namespace FinanceTracker.Core.Interfaces;

public interface IBudgetRepository
{
    void Add(Budget budget);

    List<Budget> GetAll();

    Budget? GetByMonthAndYear(int month, int year, CurrencyCode currency);

    void Update(Budget budget);

    void Delete(int month, int year, CurrencyCode currency);
}
