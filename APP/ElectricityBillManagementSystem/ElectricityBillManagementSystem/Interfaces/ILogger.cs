using System;
namespace ElectricityBillManagementSystem.Interfaces
{
    // logger interface
    public interface ILogger
    {
        void LogInfo(string message);
        void LogError(string message, Exception ex);
        void LogWarning(string message);
        void LogDebug(string message);
    }
}
