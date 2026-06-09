using System;
namespace ElectricityBillManagementSystem.Models
{
    // base class for all models
    public abstract class BaseEntity
    {
        private int _id;
        private DateTime _createdAt;
        private DateTime _updatedAt;
        public int Id { get => _id; set => _id = value; }
        public DateTime CreatedAt { get => _createdAt; set => _createdAt = value; }
        public DateTime UpdatedAt { get => _updatedAt; set => _updatedAt = value; }
        protected BaseEntity()
        {
            _createdAt = DateTime.Now;
            _updatedAt = DateTime.Now;
        }
        public abstract override string ToString();
    }
}
