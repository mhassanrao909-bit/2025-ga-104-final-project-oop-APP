using System;
namespace ElectricityBillManagementSystem.Models
{
    // audit log model
    public class AuditLog : BaseEntity
    {
        private int _userId;
        private string _action;
        private string _tableName;
        private int _recordId;
        private string _oldValue;
        private string _newValue;
        private DateTime _actionDate;
        public int UserID { get => _userId; set => _userId = value; }
        public string Action { get => _action; set => _action = value; }
        public string TableName { get => _tableName; set => _tableName = value; }
        public int RecordID { get => _recordId; set => _recordId = value; }
        public string OldValue { get => _oldValue; set => _oldValue = value; }
        public string NewValue { get => _newValue; set => _newValue = value; }
        public DateTime ActionDate { get => _actionDate; set => _actionDate = value; }
        public AuditLog()
        {
            _actionDate = DateTime.Now;
        }
        public override string ToString()
        {
            return $"[{_actionDate:dd/MM/yyyy HH:mm}] {_action} on {_tableName} (Record #{_recordId})";
        }
    }
}
