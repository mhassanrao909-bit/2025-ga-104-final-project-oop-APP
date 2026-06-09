using System;
using System.Collections.Generic;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // validates different entity types
    public class ValidationManager : BaseManager, IValidator
    {
        private HashSet<string> _validatedFields;
        public ValidationManager() : base(Logger.Instance, null)
        {
            _validatedFields = new HashSet<string>();
        }
        public bool Validate(object entity, out List<string> errors)
        {
            errors = new List<string>();
            _validatedFields.Clear();
            if (entity == null)
            {
                errors.Add("Entity cannot be null.");
                return false;
            }
            if (entity is ElectricityBill bill)
                return ValidateBill(bill, out errors);
            else if (entity is User user)
                return ValidateUser(user, out errors);
            else if (entity is Budget budget)
                return ValidateBudget(budget, out errors);
            return true;
        }
        public bool ValidateBill(ElectricityBill bill, out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrWhiteSpace(bill.MeterNumber))
                errors.Add("Meter number is required.");
            else
                _validatedFields.Add("MeterNumber");
            if (bill.UnitsConsumed <= 0)
                errors.Add("Units consumed must be greater than 0.");
            else
                _validatedFields.Add("UnitsConsumed");
            if (bill.CostPerUnit <= 0)
                errors.Add("Cost per unit must be greater than 0.");
            else
                _validatedFields.Add("CostPerUnit");
            if (bill.BillDate == DateTime.MinValue)
                errors.Add("Bill date is required.");
            else
                _validatedFields.Add("BillDate");
            if (bill.DueDate < bill.BillDate)
                errors.Add("Due date must be after bill date.");
            else
                _validatedFields.Add("DueDate");
            if (bill.BillMonth > DateTime.Now.AddMonths(1))
                errors.Add("Bill month cannot be in the far future.");
            else
                _validatedFields.Add("BillMonth");
            return errors.Count == 0;
        }
        public bool ValidateUser(User user, out List<string> errors)
        {
            errors = new List<string>();
            if (string.IsNullOrWhiteSpace(user.FullName))
                errors.Add("Full name is required.");
            else
                _validatedFields.Add("FullName");
            if (!ValidationHelper.IsValidEmail(user.Email))
                errors.Add("Valid email address is required.");
            else
                _validatedFields.Add("Email");
            if (string.IsNullOrWhiteSpace(user.Username) || user.Username.Length < 3)
                errors.Add("Username must be at least 3 characters.");
            else
                _validatedFields.Add("Username");
            if (!string.IsNullOrEmpty(user.Phone) && !ValidationHelper.IsPhoneValid(user.Phone))
                errors.Add("Invalid phone number format.");
            else
                _validatedFields.Add("Phone");
            return errors.Count == 0;
        }
        public bool ValidateBudget(Budget budget, out List<string> errors)
        {
            errors = new List<string>();
            if (budget.BudgetAmount <= 0)
                errors.Add("Budget amount must be greater than 0.");
            else
                _validatedFields.Add("BudgetAmount");
            if (budget.BudgetMonth == DateTime.MinValue)
                errors.Add("Budget month is required.");
            else
                _validatedFields.Add("BudgetMonth");
            return errors.Count == 0;
        }
        public bool ValidatePassword(string password, string confirmPassword, out List<string> errors)
        {
            errors = new List<string>();
            if (!ValidationHelper.IsPasswordValid(password))
                errors.Add("Password must be at least 6 characters.");
            if (password != confirmPassword)
                errors.Add("Passwords do not match.");
            return errors.Count == 0;
        }
        public int GetValidatedFieldCount()
        {
            return _validatedFields.Count;
        }
    }
}
