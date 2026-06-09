using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Interfaces
{
    // bill repository interface
    public interface IBillRepository
    {
        ElectricityBill GetById(int billId);
        List<ElectricityBill> GetByUserId(int userId);
        List<ElectricityBill> GetAll();
        void Add(ElectricityBill bill);
        void Update(ElectricityBill bill);
        void Delete(int billId);
        List<ElectricityBill> Search(int userId, DateTime? startDate, DateTime? endDate, string meterNumber);
        ElectricityBill GetHighestBill(int userId);
        ElectricityBill GetLowestBill(int userId);
        decimal GetAverageAmount(int userId);
        List<ElectricityBill> GetMonthlyBills(int userId, int year);
    }
}
