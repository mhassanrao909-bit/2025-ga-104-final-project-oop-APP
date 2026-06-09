-- Views for reports and dashboards
USE electricity_bill_db;

DROP VIEW IF EXISTS vw_UserBillSummary;
DROP VIEW IF EXISTS vw_MonthlyConsumption;
DROP VIEW IF EXISTS vw_BudgetStatus;
DROP VIEW IF EXISTS vw_UserDashboard;
DROP VIEW IF EXISTS vw_BillDetails;

CREATE VIEW vw_UserBillSummary AS
SELECT u.UserID, u.FullName, u.Username,
    COUNT(b.BillID) AS TotalBills,
    COALESCE(SUM(b.TotalAmount), 0) AS TotalSpent,
    COALESCE(AVG(b.TotalAmount), 0) AS AvgBill,
    COALESCE(MAX(b.TotalAmount), 0) AS HighestBill,
    COALESCE(MIN(b.TotalAmount), 0) AS LowestBill
FROM Users u
LEFT JOIN Bills b ON u.UserID = b.UserID
GROUP BY u.UserID, u.FullName, u.Username;

CREATE VIEW vw_MonthlyConsumption AS
SELECT b.UserID, b.BillMonth, b.UnitsConsumed, b.TotalAmount, b.CostPerUnit,
    cr.PreviousUnits, cr.UnitDifference
FROM Bills b
LEFT JOIN ConsumptionRecords cr ON b.BillID = cr.BillID
ORDER BY b.BillMonth DESC;

CREATE VIEW vw_BudgetStatus AS
SELECT bg.BudgetID, bg.UserID, bg.BudgetMonth, bg.BudgetAmount, bg.ActualAmount,
    (bg.BudgetAmount - bg.ActualAmount) AS RemainingAmount,
    CASE 
        WHEN bg.ActualAmount > bg.BudgetAmount THEN 'Exceeded'
        WHEN bg.ActualAmount > (bg.BudgetAmount * 0.8) THEN 'Warning'
        ELSE 'On Track'
    END AS BudgetStatus,
    ROUND((bg.ActualAmount / bg.BudgetAmount) * 100, 2) AS UsagePercentage
FROM Budgets bg;

CREATE VIEW vw_UserDashboard AS
SELECT u.UserID, u.FullName,
    (SELECT COUNT(*) FROM Bills WHERE UserID = u.UserID) AS TotalBills,
    (SELECT COALESCE(AVG(TotalAmount), 0) FROM Bills WHERE UserID = u.UserID) AS AvgBillAmount,
    (SELECT COALESCE(MAX(TotalAmount), 0) FROM Bills WHERE UserID = u.UserID) AS MaxBillAmount,
    (SELECT BudgetAmount FROM Budgets WHERE UserID = u.UserID ORDER BY BudgetMonth DESC LIMIT 1) AS CurrentBudget
FROM Users u;

CREATE VIEW vw_BillDetails AS
SELECT b.BillID, b.UserID, u.FullName, b.MeterNumber, b.BillMonth,
    b.UnitsConsumed, b.CostPerUnit, b.AdditionalCharges, b.TotalAmount,
    b.BillDate, b.DueDate, b.Status
FROM Bills b
INNER JOIN Users u ON b.UserID = u.UserID;
