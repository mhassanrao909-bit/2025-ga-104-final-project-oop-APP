using System;
namespace ElectricityBillManagementSystem.Models
{
    // report model
    public class Report : BaseEntity
    {
        private int _userId;
        private string _reportType;
        private DateTime _startDate;
        private DateTime _endDate;
        private string _filePath;
        public int UserID { get => _userId; set => _userId = value; }
        public string ReportType { get => _reportType; set => _reportType = value; }
        public DateTime StartDate { get => _startDate; set => _startDate = value; }
        public DateTime EndDate { get => _endDate; set => _endDate = value; }
        public string FilePath { get => _filePath; set => _filePath = value; }
        public Report() { }
        public override string ToString()
        {
            return $"Report: {_reportType} ({_startDate:dd/MM/yyyy} - {_endDate:dd/MM/yyyy})";
        }
    }
}
