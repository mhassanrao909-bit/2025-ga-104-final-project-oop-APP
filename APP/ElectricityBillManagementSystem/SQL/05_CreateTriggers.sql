-- Triggers
USE electricity_bill_db;

DROP TRIGGER IF EXISTS trg_after_bill_insert;
DROP TRIGGER IF EXISTS trg_budget_status_update;
DROP TRIGGER IF EXISTS trg_audit_bill_delete;

DELIMITER //

CREATE TRIGGER trg_after_bill_insert
AFTER INSERT ON Bills
FOR EACH ROW
BEGIN
    IF NEW.UnitsConsumed > 500 THEN
        INSERT INTO Alerts (UserID, AlertType, AlertMessage, IsRead, CreatedAt)
        VALUES (NEW.UserID, 'Consumption', CONCAT('High consumption alert: ', NEW.UnitsConsumed, ' units in ', DATE_FORMAT(NEW.BillMonth, '%M %Y')), FALSE, NOW());
    END IF;
END //

CREATE TRIGGER trg_budget_status_update
AFTER UPDATE ON Budgets
FOR EACH ROW
BEGIN
    IF NEW.ActualAmount > NEW.BudgetAmount AND OLD.ActualAmount <= OLD.BudgetAmount THEN
        UPDATE Budgets SET Status = 'Exceeded' WHERE BudgetID = NEW.BudgetID;
        INSERT INTO Alerts (UserID, AlertType, AlertMessage, IsRead, CreatedAt)
        VALUES (NEW.UserID, 'Budget', CONCAT('Budget exceeded for ', DATE_FORMAT(NEW.BudgetMonth, '%M %Y'), '. Budget: ', NEW.BudgetAmount, ', Actual: ', NEW.ActualAmount), FALSE, NOW());
    END IF;
END //

CREATE TRIGGER trg_audit_bill_delete
BEFORE DELETE ON Bills
FOR EACH ROW
BEGIN
    INSERT INTO AuditLogs (UserID, Action, TableName, RecordID, Details, CreatedAt)
    VALUES (OLD.UserID, 'DELETE', 'Bills', OLD.BillID, CONCAT('Deleted bill for ', DATE_FORMAT(OLD.BillMonth, '%M %Y'), ', Amount: ', OLD.TotalAmount), NOW());
END //

DELIMITER ;
