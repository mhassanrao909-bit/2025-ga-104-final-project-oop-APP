using System.Collections.Generic;
namespace ElectricityBillManagementSystem.Interfaces
{
    // validator interface
    public interface IValidator
    {
        bool Validate(object entity, out List<string> errors);
    }
}
