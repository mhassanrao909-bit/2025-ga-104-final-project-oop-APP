using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // manages bill operations
    public class BillManager : BaseManager
    {
        private BillRepository _billRepo;
        private Stack<ElectricityBill> _undoStack;
        private SortedSet<decimal> _billAmounts;
        public BillManager() : base(Logger.Instance, null)
        {
            _billRepo = new BillRepository();
            _undoStack = new Stack<ElectricityBill>();
            _billAmounts = new SortedSet<decimal>();
        }
        public void AddBill(ElectricityBill bill)
        {
            try
            {
                if (bill.UnitsConsumed <= 0)
                    throw new ArgumentException("Units consumed must be a positive number.");
                if (bill.CostPerUnit <= 0)
                    throw new ArgumentException("Cost per unit must be a positive number.");
                if (string.IsNullOrWhiteSpace(bill.MeterNumber))
                    throw new ArgumentException("Meter number is required.");
                bill.TotalAmount = bill.CalculateTotalAmount();
                _billRepo.Add(bill);
                _billAmounts.Add(bill.TotalAmount);
                LogInfo($"Bill added: {bill.BillMonth:MMMM yyyy} - PKR {bill.TotalAmount:N2}");
            }
            catch (Exception ex) { LogError("AddBill failed", ex); throw; }
        }
        public void UpdateBill(ElectricityBill bill)
        {
            try
            {
                if (bill.UnitsConsumed <= 0)
                    throw new ArgumentException("Units consumed must be a positive number.");
                if (bill.CostPerUnit <= 0)
                    throw new ArgumentException("Cost per unit must be a positive number.");
                bill.TotalAmount = bill.CalculateTotalAmount();
                _billRepo.Update(bill);
                LogInfo($"Bill updated: #{bill.Id}");
            }
            catch (Exception ex) { LogError("UpdateBill failed", ex); throw; }
        }
        // save bill before deleting for undo
        public void DeleteBill(int billId)
        {
            try
            {
                ElectricityBill bill = _billRepo.GetById(billId);
                if (bill != null)
                {
                    _undoStack.Push(bill);
                    _billRepo.Delete(billId);
                    LogInfo($"Bill deleted: #{billId} (saved to undo stack)");
                }
            }
            catch (Exception ex) { LogError("DeleteBill failed", ex); throw; }
        }
        public ElectricityBill UndoLastDelete()
        {
            try
            {
                if (_undoStack.Count == 0)
                    throw new InvalidOperationException("No deleted bills to restore.");
                ElectricityBill bill = _undoStack.Pop();
                _billRepo.Add(bill);
                LogInfo($"Bill restored from undo: #{bill.Id}");
                return bill;
            }
            catch (Exception ex) { LogError("UndoLastDelete failed", ex); throw; }
        }
        public List<ElectricityBill> GetAllBills(int userId)
        {
            return _billRepo.GetByUserId(userId);
        }
        public List<ElectricityBill> SearchBills(int userId, DateTime? startDate, DateTime? endDate, string meterNumber)
        {
            return _billRepo.Search(userId, startDate, endDate, meterNumber);
        }
        public ElectricityBill GetHighestBill(int userId)
        {
            return _billRepo.GetHighestBill(userId);
        }
        public ElectricityBill GetLowestBill(int userId)
        {
            return _billRepo.GetLowestBill(userId);
        }
        public decimal GetAverageAmount(int userId)
        {
            return _billRepo.GetAverageAmount(userId);
        }
        public List<ElectricityBill> GetMonthlyBills(int userId, int year)
        {
            return _billRepo.GetMonthlyBills(userId, year);
        }
        public int GetTotalBillCount(int userId)
        {
            return _billRepo.GetByUserId(userId).Count;
        }
        public decimal GetMinFromSorted()
        {
            return _billAmounts.Count > 0 ? _billAmounts.Min : 0;
        }
        public decimal GetMaxFromSorted()
        {
            return _billAmounts.Count > 0 ? _billAmounts.Max : 0;
        }
    }
}
