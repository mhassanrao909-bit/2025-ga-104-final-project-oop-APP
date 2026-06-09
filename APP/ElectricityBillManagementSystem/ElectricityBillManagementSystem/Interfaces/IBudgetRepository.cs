using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Interfaces
{
    // budget repository interface
    public interface IBudgetRepository
    {
        Budget GetById(int budgetId);
        List<Budget> GetByUserId(int userId);
        Budget GetByUserAndMonth(int userId, DateTime month);
        void Add(Budget budget);
        void Update(Budget budget);
        void Delete(int budgetId);
        List<BudgetHistory> GetBudgetHistory(int userId);
    }
}
