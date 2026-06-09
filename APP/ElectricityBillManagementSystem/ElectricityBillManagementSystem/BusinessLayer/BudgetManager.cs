using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // manages budget operations
    public class BudgetManager : BaseManager
    {
        private BudgetRepository _budgetRepo;
        public BudgetManager() : base(Logger.Instance, null)
        {
            _budgetRepo = new BudgetRepository();
        }
        public void SetBudget(Budget budget)
        {
            try
            {
                if (budget.BudgetAmount <= 0)
                    throw new ArgumentException("Budget amount must be positive.");
                _budgetRepo.Add(budget);
                LogInfo($"Budget set: {budget.BudgetMonth:MMMM yyyy} = PKR {budget.BudgetAmount:N2}");
            }
            catch (Exception ex) { LogError("SetBudget failed", ex); throw; }
        }
        public void UpdateBudget(Budget budget)
        {
            try
            {
                if (budget.BudgetAmount <= 0)
                    throw new ArgumentException("Budget amount must be positive.");
                _budgetRepo.Update(budget);
            }
            catch (Exception ex) { LogError("UpdateBudget failed", ex); throw; }
        }
        public Budget GetCurrentBudget(int userId)
        {
            try
            {
                return _budgetRepo.GetByUserAndMonth(userId, DateTime.Now);
            }
            catch (Exception ex) { LogError("GetCurrentBudget failed", ex); return null; }
        }
        public List<Budget> GetAllBudgets(int userId)
        {
            return _budgetRepo.GetByUserId(userId);
        }
        public List<BudgetHistory> GetBudgetHistory(int userId)
        {
            return _budgetRepo.GetBudgetHistory(userId);
        }
        public bool CheckBudgetAlert(int userId, decimal currentAmount)
        {
            Budget budget = GetCurrentBudget(userId);
            if (budget != null && currentAmount > budget.BudgetAmount)
                return true;
            return false;
        }
        public double GetBudgetUsagePercentage(int userId)
        {
            Budget budget = GetCurrentBudget(userId);
            if (budget != null)
                return budget.GetUsagePercentage();
            return 0;
        }
    }
}
