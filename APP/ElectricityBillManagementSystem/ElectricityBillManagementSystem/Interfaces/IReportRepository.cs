using System.Collections.Generic;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Interfaces
{
    // report repository interface
    public interface IReportRepository
    {
        Report GetById(int reportId);
        List<Report> GetByUserId(int userId);
        void Add(Report report);
        List<Report> GetByType(int userId, string reportType);
    }
}
