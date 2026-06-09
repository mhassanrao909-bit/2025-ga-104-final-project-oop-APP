using System.Collections.Generic;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Interfaces
{
    // user repository interface
    public interface IUserRepository
    {
        User GetById(int userId);
        User GetByUsername(string username);
        User GetByEmail(string email);
        List<User> GetAll();
        void Add(User user);
        void Update(User user);
        void Delete(int userId);
        bool ValidateCredentials(string username, string passwordHash);
        bool UsernameExists(string username);
        bool EmailExists(string email);
        void UpdatePassword(int userId, string newPasswordHash);
    }
}
