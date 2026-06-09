-- Sample data for testing
USE electricity_bill_db;

INSERT INTO Roles (RoleName, Description) VALUES 
('Admin', 'System Administrator'),
('User', 'Regular User');

-- admin/admin123 and testuser/test123
INSERT INTO Users (FullName, Email, Username, PasswordHash, Phone, IsActive) VALUES 
('Muhammad Ali Khan', 'admin@ebmps.pk', 'admin', SHA2('admin123', 256), '0300-1234567', 1),
('Ahmed Hassan Raza', 'ahmed.raza@gmail.com', 'testuser', SHA2('test123', 256), '0321-9876543', 1);

INSERT INTO UserRoles (UserID, RoleID) VALUES (1, 1), (2, 2);

INSERT INTO Settings (UserID, Theme, Language, NotificationsEnabled, AlertsEnabled, Currency) VALUES 
(1, 'Dark', 'English', 1, 1, 'PKR'),
(2, 'Light', 'English', 1, 1, 'PKR');

-- 12 months of bills for testuser
INSERT INTO Bills (UserID, MeterNumber, BillMonth, UnitsConsumed, CostPerUnit, AdditionalCharges, TotalAmount, BillDate, DueDate, Status) VALUES 
(2, 'MTR-2025-001', '2025-01-01', 180.00, 27.50, 250.00,  5200.00, '2025-01-10', '2025-01-25', 'Paid'),
(2, 'MTR-2025-001', '2025-02-01', 165.00, 26.00, 230.00,  4520.00, '2025-02-10', '2025-02-25', 'Paid'),
(2, 'MTR-2025-001', '2025-03-01', 280.00, 30.00, 300.00,  8700.00, '2025-03-10', '2025-03-25', 'Paid'),
(2, 'MTR-2025-001', '2025-04-01', 320.00, 32.00, 320.00, 10560.00, '2025-04-10', '2025-04-25', 'Paid'),
(2, 'MTR-2025-001', '2025-05-01', 400.00, 35.00, 380.00, 14380.00, '2025-05-10', '2025-05-25', 'Paid'),
(2, 'MTR-2025-001', '2025-06-01', 520.00, 40.00, 450.00, 21250.00, '2025-06-10', '2025-06-25', 'Paid'),
(2, 'MTR-2025-001', '2025-07-01', 580.00, 42.00, 480.00, 24840.00, '2025-07-10', '2025-07-25', 'Paid'),
(2, 'MTR-2025-001', '2025-08-01', 550.00, 41.00, 470.00, 23020.00, '2025-08-10', '2025-08-25', 'Paid'),
(2, 'MTR-2025-001', '2025-09-01', 380.00, 34.00, 350.00, 13270.00, '2025-09-10', '2025-09-25', 'Paid'),
(2, 'MTR-2025-001', '2025-10-01', 290.00, 31.00, 310.00,  9300.00, '2025-10-10', '2025-10-25', 'Paid'),
(2, 'MTR-2025-001', '2025-11-01', 210.00, 28.00, 270.00,  6150.00, '2025-11-10', '2025-11-25', 'Paid'),
(2, 'MTR-2025-001', '2025-12-01', 195.00, 27.00, 260.00,  5525.00, '2025-12-10', '2025-12-25', 'Unpaid');

INSERT INTO ConsumptionRecords (BillID, UserID, RecordMonth, UnitsConsumed, AmountCharged, PreviousUnits, UnitDifference) VALUES 
(1, 2, '2025-01-01', 180.00, 5200.00, 0.00, 180.00),
(2, 2, '2025-02-01', 165.00, 4520.00, 180.00, -15.00),
(3, 2, '2025-03-01', 280.00, 8700.00, 165.00, 115.00),
(4, 2, '2025-04-01', 320.00, 10560.00, 280.00, 40.00),
(5, 2, '2025-05-01', 400.00, 14380.00, 320.00, 80.00),
(6, 2, '2025-06-01', 520.00, 21250.00, 400.00, 120.00),
(7, 2, '2025-07-01', 580.00, 24840.00, 520.00, 60.00),
(8, 2, '2025-08-01', 550.00, 23020.00, 580.00, -30.00),
(9, 2, '2025-09-01', 380.00, 13270.00, 550.00, -170.00),
(10, 2, '2025-10-01', 290.00, 9300.00, 380.00, -90.00),
(11, 2, '2025-11-01', 210.00, 6150.00, 290.00, -80.00),
(12, 2, '2025-12-01', 195.00, 5525.00, 210.00, -15.00);

INSERT INTO Budgets (UserID, BudgetMonth, BudgetAmount, ActualAmount, Status) VALUES 
(2, '2025-06-01', 18000.00, 21250.00, 'Exceeded'),
(2, '2025-07-01', 22000.00, 24840.00, 'Exceeded');

INSERT INTO BudgetHistory (BudgetID, UserID, OldAmount, NewAmount, ChangeReason, ChangedAt) VALUES 
(1, 2, 15000.00, 18000.00, 'Increased due to summer', '2025-06-05 10:30:00');

INSERT INTO Predictions (UserID, PredictionMonth, PredictedUnits, PredictedAmount, ActualUnits, ActualAmount, Method, Accuracy) VALUES 
(2, '2025-11-01', 225.00, 6580.00, 210.00, 6150.00, 'Moving Average', 93.33),
(2, '2025-12-01', 200.00, 5700.00, 195.00, 5525.00, 'Moving Average', 96.83);

INSERT INTO Alerts (UserID, AlertType, AlertMessage, IsRead, CreatedAt) VALUES 
(2, 'Budget', 'Budget exceeded for June 2025', 1, '2025-06-12 14:00:00'),
(2, 'Budget', 'Budget exceeded for July 2025', 1, '2025-07-12 14:00:00'),
(2, 'Consumption', 'High consumption in July 2025 (580 units)', 0, '2025-07-15 09:00:00');

INSERT INTO Notifications (UserID, Title, Message, NotificationType, IsRead, CreatedAt) VALUES 
(2, 'Budget Exceeded', 'Your budget for June 2025 has been exceeded.', 'Warning', 1, '2025-06-12 14:00:00'),
(2, 'Budget Exceeded', 'Your budget for July 2025 has been exceeded.', 'Warning', 1, '2025-07-12 14:00:00'),
(2, 'Energy Tip', 'Switching to inverter AC could save 30% on bills.', 'Info', 0, '2025-08-01 08:00:00');

INSERT INTO Suggestions (UserID, BillID, Category, SuggestionText, Priority, CreatedAt) VALUES 
(2, 7, 'Energy Saving', 'Set AC to 26 degrees to reduce bills by 20%.', 'High', '2025-09-01 10:00:00'),
(2, NULL, 'Cost Optimization', 'Switch to TOU meter to save PKR 3000-5000 in summer.', 'Medium', '2025-09-15 10:00:00');

INSERT INTO LoginHistory (UserID, LoginTime, IPAddress, Status) VALUES 
(1, '2025-06-01 09:00:00', '127.0.0.1', 'Success'),
(2, '2025-06-01 11:00:00', '127.0.0.1', 'Success'),
(2, '2025-07-20 08:00:00', '127.0.0.1', 'Success');
