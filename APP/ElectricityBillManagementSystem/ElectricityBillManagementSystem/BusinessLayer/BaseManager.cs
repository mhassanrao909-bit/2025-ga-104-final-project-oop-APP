using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Helpers;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // base class for business managers
    public abstract class BaseManager
    {
        protected ILogger _logger;
        protected IValidator _validator;
        protected BaseManager(ILogger logger, IValidator validator)
        {
            _logger = logger ?? Logger.Instance;
            _validator = validator;
        }
        protected bool ValidateEntity(object entity, out List<string> errors)
        {
            errors = new List<string>();
            if (_validator != null)
                return _validator.Validate(entity, out errors);
            return true;
        }
        protected void LogInfo(string message)
        {
            _logger?.LogInfo(message);
        }
        protected void LogError(string message, Exception ex)
        {
            _logger?.LogError(message, ex);
        }
    }
}
