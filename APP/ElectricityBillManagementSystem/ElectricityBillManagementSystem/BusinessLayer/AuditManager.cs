using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // handles audit logging
    public class AuditManager : BaseManager
    {
        private AuditRepository _auditRepo;
        public AuditManager() : base(Logger.Instance, null)
        {
            _auditRepo = new AuditRepository();
        }
        public void LogAction(int userId, string action, string tableName,
            int recordId, string oldValue = null, string newValue = null)
        {
            try
            {
                _auditRepo.LogAction(userId, action, tableName, recordId, oldValue, newValue);
            }
            catch (Exception ex) { LogError("AuditManager.LogAction failed", ex); }
        }
        public List<AuditLog> GetAuditHistory(int userId)
        {
            return _auditRepo.GetByUserId(userId);
        }
        public List<AuditLog> GetRecentActivity(int count = 20)
        {
            return _auditRepo.GetRecent(count);
        }
    }
}
