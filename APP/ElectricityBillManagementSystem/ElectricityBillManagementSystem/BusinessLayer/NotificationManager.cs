using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Interfaces;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.BusinessLayer
{
    // manages notifications using queue
    public class NotificationManager : BaseManager
    {
        private Queue<Notification> _notificationQueue;
        public NotificationManager() : base(Logger.Instance, null)
        {
            _notificationQueue = new Queue<Notification>();
        }
        public void AddNotification(Notification notification)
        {
            try
            {
                _notificationQueue.Enqueue(notification);
                DatabaseHelper.ExecuteNonQuery(
                    @"INSERT INTO Notifications (UserID, Title, Message, NotificationType, IsRead)
                      VALUES (@uid, @title, @msg, @type, 0)",
                    new MySqlParameter("@uid", notification.UserID),
                    new MySqlParameter("@title", notification.Title),
                    new MySqlParameter("@msg", notification.Message),
                    new MySqlParameter("@type", notification.NotificationType));
            }
            catch (Exception ex) { LogError("AddNotification failed", ex); }
        }
        public Notification ProcessNextNotification()
        {
            if (_notificationQueue.Count > 0)
                return _notificationQueue.Dequeue();
            return null;
        }
        public int GetPendingCount()
        {
            return _notificationQueue.Count;
        }
        public List<Notification> GetUnreadNotifications(int userId)
        {
            List<Notification> notifications = new List<Notification>();
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(
                    "SELECT * FROM Notifications WHERE UserID = @uid AND IsRead = 0 ORDER BY CreatedAt DESC",
                    new MySqlParameter("@uid", userId));
                foreach (DataRow row in dt.Rows)
                {
                    notifications.Add(new Notification
                    {
                        Id = Convert.ToInt32(row["NotificationID"]),
                        UserID = Convert.ToInt32(row["UserID"]),
                        Title = row["Title"].ToString(),
                        Message = row["Message"].ToString(),
                        NotificationType = row["NotificationType"].ToString(),
                        IsRead = Convert.ToBoolean(row["IsRead"]),
                        CreatedAt = Convert.ToDateTime(row["CreatedAt"])
                    });
                }
            }
            catch (Exception ex) { LogError("GetUnreadNotifications failed", ex); }
            return notifications;
        }
        public void MarkAsRead(int notificationId)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Notifications SET IsRead = 1 WHERE NotificationID = @id",
                    new MySqlParameter("@id", notificationId));
            }
            catch (Exception ex) { LogError("MarkAsRead failed", ex); }
        }
        public void MarkAllAsRead(int userId)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    "UPDATE Notifications SET IsRead = 1 WHERE UserID = @uid",
                    new MySqlParameter("@uid", userId));
            }
            catch (Exception ex) { LogError("MarkAllAsRead failed", ex); }
        }
    }
}
