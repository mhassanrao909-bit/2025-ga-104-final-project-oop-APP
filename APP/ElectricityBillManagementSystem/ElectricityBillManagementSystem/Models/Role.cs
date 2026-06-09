using System;
namespace ElectricityBillManagementSystem.Models
{
    // role model
    public class Role : BaseEntity
    {
        private string _roleName;
        private string _description;
        public string RoleName { get => _roleName; set => _roleName = value; }
        public string Description { get => _description; set => _description = value; }
        public Role() { }
        public Role(string roleName, string description)
        {
            _roleName = roleName;
            _description = description;
        }
        public override string ToString()
        {
            return $"Role: {_roleName}";
        }
    }
}
