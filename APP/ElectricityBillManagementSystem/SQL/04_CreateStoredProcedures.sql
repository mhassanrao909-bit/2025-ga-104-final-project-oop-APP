-- Stored Procedures
USE electricity_bill_db;

DROP PROCEDURE IF EXISTS sp_AddBill;
DELIMITER //
CREATE PROCEDURE sp_AddBill(
    IN p_UserID INT, IN p_MeterNumber VARCHAR(50), IN p_BillMonth DATE,
    IN p_UnitsConsumed DECIMAL(10,2), IN p_CostPerUnit DECIMAL(10,2),
    IN p_AdditionalCharges DECIMAL(10,2), IN p_BillDate DATE, IN p_DueDate DATE
)
BEGIN
    DECLARE v_TotalAmount DECIMAL(12,2);
    DECLARE v_PreviousUnits DECIMAL(10,2);
    DECLARE v_UnitDifference DECIMAL(10,2);
    DECLARE v_NewBillID INT;
    DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Error adding bill'; END;

    SET v_TotalAmount = (p_UnitsConsumed * p_CostPerUnit) + p_AdditionalCharges;
    START TRANSACTION;

    INSERT INTO Bills (UserID, MeterNumber, BillMonth, UnitsConsumed, CostPerUnit, AdditionalCharges, TotalAmount, BillDate, DueDate, Status)
    VALUES (p_UserID, p_MeterNumber, p_BillMonth, p_UnitsConsumed, p_CostPerUnit, p_AdditionalCharges, v_TotalAmount, p_BillDate, p_DueDate, 'Unpaid');

    SET v_NewBillID = LAST_INSERT_ID();
    SET v_PreviousUnits = COALESCE((SELECT UnitsConsumed FROM Bills WHERE UserID = p_UserID AND BillID != v_NewBillID ORDER BY BillMonth DESC LIMIT 1), 0);
    SET v_UnitDifference = p_UnitsConsumed - v_PreviousUnits;

    INSERT INTO ConsumptionRecords (UserID, BillID, RecordMonth, UnitsConsumed, AmountCharged, PreviousUnits, UnitDifference)
    VALUES (p_UserID, v_NewBillID, p_BillMonth, p_UnitsConsumed, v_TotalAmount, v_PreviousUnits, v_UnitDifference);

    UPDATE Budgets SET ActualAmount = ActualAmount + v_TotalAmount WHERE UserID = p_UserID AND BudgetMonth = p_BillMonth;
    COMMIT;
    SELECT v_NewBillID AS BillID, v_TotalAmount AS TotalAmount, v_UnitDifference AS UnitDifference;
END //
DELIMITER ;


DROP PROCEDURE IF EXISTS sp_UpdateBill;
DELIMITER //
CREATE PROCEDURE sp_UpdateBill(
    IN p_BillID INT, IN p_MeterNumber VARCHAR(50), IN p_UnitsConsumed DECIMAL(10,2),
    IN p_CostPerUnit DECIMAL(10,2), IN p_AdditionalCharges DECIMAL(10,2),
    IN p_BillDate DATE, IN p_DueDate DATE, IN p_Status VARCHAR(20)
)
BEGIN
    DECLARE v_TotalAmount DECIMAL(12,2);
    SET v_TotalAmount = (p_UnitsConsumed * p_CostPerUnit) + p_AdditionalCharges;
    UPDATE Bills SET MeterNumber=p_MeterNumber, UnitsConsumed=p_UnitsConsumed, CostPerUnit=p_CostPerUnit, AdditionalCharges=p_AdditionalCharges, TotalAmount=v_TotalAmount, BillDate=p_BillDate, DueDate=p_DueDate, Status=p_Status WHERE BillID=p_BillID;
    UPDATE ConsumptionRecords SET UnitsConsumed=p_UnitsConsumed, AmountCharged=v_TotalAmount WHERE BillID=p_BillID;
    SELECT p_BillID AS BillID, v_TotalAmount AS TotalAmount, 'Bill updated' AS Message;
END //
DELIMITER ;


DROP PROCEDURE IF EXISTS sp_DeleteBill;
DELIMITER //
CREATE PROCEDURE sp_DeleteBill(IN p_BillID INT)
BEGIN
    DELETE FROM Bills WHERE BillID = p_BillID;
    SELECT p_BillID AS DeletedBillID, 'Deleted' AS Message;
END //
DELIMITER ;


DROP PROCEDURE IF EXISTS sp_SetBudget;
DELIMITER //
CREATE PROCEDURE sp_SetBudget(IN p_UserID INT, IN p_BudgetMonth DATE, IN p_BudgetAmount DECIMAL(12,2))
BEGIN
    DECLARE v_ExistingBudgetID INT DEFAULT NULL;
    DECLARE v_OldAmount DECIMAL(12,2) DEFAULT NULL;
    DECLARE EXIT HANDLER FOR SQLEXCEPTION BEGIN ROLLBACK; SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Error setting budget'; END;

    START TRANSACTION;
    SELECT BudgetID, BudgetAmount INTO v_ExistingBudgetID, v_OldAmount FROM Budgets WHERE UserID=p_UserID AND BudgetMonth=p_BudgetMonth LIMIT 1;

    IF v_ExistingBudgetID IS NOT NULL THEN
        INSERT INTO BudgetHistory (BudgetID, UserID, OldAmount, NewAmount, ChangeReason, ChangedAt) VALUES (v_ExistingBudgetID, p_UserID, v_OldAmount, p_BudgetAmount, 'Budget updated', NOW());
        UPDATE Budgets SET BudgetAmount=p_BudgetAmount WHERE BudgetID=v_ExistingBudgetID;
        SELECT v_ExistingBudgetID AS BudgetID, 'Updated' AS Message;
    ELSE
        INSERT INTO Budgets (UserID, BudgetMonth, BudgetAmount, ActualAmount, Status) VALUES (p_UserID, p_BudgetMonth, p_BudgetAmount, 0.00, 'Active');
        SELECT LAST_INSERT_ID() AS BudgetID, 'Created' AS Message;
    END IF;
    COMMIT;
END //
DELIMITER ;


DROP PROCEDURE IF EXISTS sp_PredictNextBill;
DELIMITER //
CREATE PROCEDURE sp_PredictNextBill(IN p_UserID INT, IN p_MonthsToAverage INT)
BEGIN
    DECLARE v_PredictedUnits DECIMAL(10,2);
    DECLARE v_AvgCostPerUnit DECIMAL(10,2);
    DECLARE v_AvgAdditionalCharges DECIMAL(10,2);
    DECLARE v_PredictedAmount DECIMAL(12,2);
    DECLARE v_PredictionMonth DATE;
    DECLARE v_NewPredictionID INT;

    SELECT AVG(UnitsConsumed) INTO v_PredictedUnits FROM (SELECT UnitsConsumed FROM Bills WHERE UserID=p_UserID ORDER BY BillMonth DESC LIMIT p_MonthsToAverage) AS t;
    SELECT AVG(CostPerUnit) INTO v_AvgCostPerUnit FROM (SELECT CostPerUnit FROM Bills WHERE UserID=p_UserID ORDER BY BillMonth DESC LIMIT p_MonthsToAverage) AS t;
    SELECT AVG(AdditionalCharges) INTO v_AvgAdditionalCharges FROM (SELECT AdditionalCharges FROM Bills WHERE UserID=p_UserID ORDER BY BillMonth DESC LIMIT p_MonthsToAverage) AS t;

    SET v_PredictedAmount = (v_PredictedUnits * v_AvgCostPerUnit) + v_AvgAdditionalCharges;
    SET v_PredictionMonth = (SELECT DATE_ADD(MAX(BillMonth), INTERVAL 1 MONTH) FROM Bills WHERE UserID=p_UserID);

    INSERT INTO Predictions (UserID, PredictionMonth, PredictedUnits, PredictedAmount) VALUES (p_UserID, v_PredictionMonth, v_PredictedUnits, v_PredictedAmount);
    SET v_NewPredictionID = LAST_INSERT_ID();

    SELECT v_NewPredictionID AS PredictionID, p_UserID AS UserID, v_PredictionMonth AS PredictionMonth, v_PredictedUnits AS PredictedUnits, v_AvgCostPerUnit AS AvgCostPerUnit, v_AvgAdditionalCharges AS AvgAdditionalCharges, v_PredictedAmount AS PredictedAmount;
END //
DELIMITER ;


DROP PROCEDURE IF EXISTS sp_GenerateAlert;
DELIMITER //
CREATE PROCEDURE sp_GenerateAlert(IN p_UserID INT, IN p_AlertType VARCHAR(50), IN p_AlertMessage TEXT)
BEGIN
    INSERT INTO Alerts (UserID, AlertType, AlertMessage, IsRead, CreatedAt) VALUES (p_UserID, p_AlertType, p_AlertMessage, FALSE, NOW());
    INSERT INTO Notifications (UserID, Title, Message, IsRead, CreatedAt) VALUES (p_UserID, CONCAT('Alert: ', p_AlertType), p_AlertMessage, FALSE, NOW());
    SELECT LAST_INSERT_ID() AS AlertID, 'Alert created' AS Message;
END //
DELIMITER ;
