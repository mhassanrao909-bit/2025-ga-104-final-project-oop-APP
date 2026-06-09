-- Tables for Electricity Bill Management System

USE electricity_bill_db;

DROP TABLE IF EXISTS `LoginHistory`;
DROP TABLE IF EXISTS `Suggestions`;
DROP TABLE IF EXISTS `Notifications`;
DROP TABLE IF EXISTS `Alerts`;
DROP TABLE IF EXISTS `Predictions`;
DROP TABLE IF EXISTS `Reports`;
DROP TABLE IF EXISTS `AuditLogs`;
DROP TABLE IF EXISTS `Settings`;
DROP TABLE IF EXISTS `BudgetHistory`;
DROP TABLE IF EXISTS `Budgets`;
DROP TABLE IF EXISTS `ConsumptionRecords`;
DROP TABLE IF EXISTS `Bills`;
DROP TABLE IF EXISTS `UserRoles`;
DROP TABLE IF EXISTS `Roles`;
DROP TABLE IF EXISTS `Users`;

CREATE TABLE `Users` (
    `UserID`       INT           AUTO_INCREMENT PRIMARY KEY,
    `FullName`     VARCHAR(100)  NOT NULL,
    `Email`        VARCHAR(100)  NOT NULL UNIQUE,
    `Username`     VARCHAR(50)   NOT NULL UNIQUE,
    `PasswordHash` VARCHAR(255)  NOT NULL,
    `Phone`        VARCHAR(20),
    `CreatedAt`    DATETIME      DEFAULT CURRENT_TIMESTAMP,
    `UpdatedAt`    DATETIME      DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    `IsActive`     TINYINT(1)    DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

CREATE TABLE `Roles` (
    `RoleID`      INT          AUTO_INCREMENT PRIMARY KEY,
    `RoleName`    VARCHAR(50)  NOT NULL UNIQUE,
    `Description` VARCHAR(200)
) ENGINE=InnoDB;

CREATE TABLE `UserRoles` (
    `UserRoleID` INT AUTO_INCREMENT PRIMARY KEY,
    `UserID`     INT NOT NULL,
    `RoleID`     INT NOT NULL,
    `AssignedAt` DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE,
    FOREIGN KEY (`RoleID`) REFERENCES `Roles`(`RoleID`) ON DELETE CASCADE,
    UNIQUE KEY `uk_user_role` (`UserID`, `RoleID`)
) ENGINE=InnoDB;

CREATE TABLE `Bills` (
    `BillID`            INT            AUTO_INCREMENT PRIMARY KEY,
    `UserID`            INT            NOT NULL,
    `MeterNumber`       VARCHAR(50)    NOT NULL,
    `BillMonth`         DATE           NOT NULL,
    `UnitsConsumed`     DECIMAL(10,2)  NOT NULL,
    `CostPerUnit`       DECIMAL(10,2)  NOT NULL,
    `AdditionalCharges` DECIMAL(10,2)  DEFAULT 0.00,
    `TotalAmount`       DECIMAL(12,2)  NOT NULL,
    `BillDate`          DATE           NOT NULL,
    `DueDate`           DATE           NOT NULL,
    `Status`            VARCHAR(20)    DEFAULT 'Unpaid',
    `CreatedAt`         DATETIME       DEFAULT CURRENT_TIMESTAMP,
    `UpdatedAt`         DATETIME       DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `ConsumptionRecords` (
    `RecordID`       INT            AUTO_INCREMENT PRIMARY KEY,
    `BillID`         INT            NOT NULL,
    `UserID`         INT            NOT NULL,
    `RecordMonth`    DATE           NOT NULL,
    `UnitsConsumed`  DECIMAL(10,2)  NOT NULL,
    `AmountCharged`  DECIMAL(12,2)  NOT NULL,
    `PreviousUnits`  DECIMAL(10,2)  DEFAULT 0.00,
    `UnitDifference` DECIMAL(10,2)  DEFAULT 0.00,
    FOREIGN KEY (`BillID`) REFERENCES `Bills`(`BillID`) ON DELETE CASCADE,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Budgets` (
    `BudgetID`     INT            AUTO_INCREMENT PRIMARY KEY,
    `UserID`       INT            NOT NULL,
    `BudgetMonth`  DATE           NOT NULL,
    `BudgetAmount` DECIMAL(12,2)  NOT NULL,
    `ActualAmount` DECIMAL(12,2)  DEFAULT 0.00,
    `Status`       VARCHAR(20)    DEFAULT 'Active',
    `CreatedAt`    DATETIME       DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE,
    UNIQUE KEY `uk_user_month` (`UserID`, `BudgetMonth`)
) ENGINE=InnoDB;

CREATE TABLE `BudgetHistory` (
    `HistoryID`    INT            AUTO_INCREMENT PRIMARY KEY,
    `BudgetID`     INT            NOT NULL,
    `UserID`       INT            NOT NULL,
    `OldAmount`    DECIMAL(12,2)  NOT NULL,
    `NewAmount`    DECIMAL(12,2)  NOT NULL,
    `ChangeReason` VARCHAR(255),
    `ChangedAt`    DATETIME       DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`BudgetID`) REFERENCES `Budgets`(`BudgetID`) ON DELETE CASCADE,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Predictions` (
    `PredictionID`    INT            AUTO_INCREMENT PRIMARY KEY,
    `UserID`          INT            NOT NULL,
    `PredictionMonth` DATE           NOT NULL,
    `PredictedUnits`  DECIMAL(10,2),
    `PredictedAmount` DECIMAL(12,2),
    `ActualUnits`     DECIMAL(10,2),
    `ActualAmount`    DECIMAL(12,2),
    `Method`          VARCHAR(50)    DEFAULT 'Moving Average',
    `Accuracy`        DECIMAL(5,2),
    `CreatedAt`       DATETIME       DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Alerts` (
    `AlertID`      INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`       INT          NOT NULL,
    `AlertType`    VARCHAR(50)  NOT NULL,
    `AlertMessage` TEXT         NOT NULL,
    `IsRead`       TINYINT(1)   DEFAULT 0,
    `CreatedAt`    DATETIME     DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Notifications` (
    `NotificationID`   INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`           INT          NOT NULL,
    `Title`            VARCHAR(100) NOT NULL,
    `Message`          TEXT         NOT NULL,
    `NotificationType` VARCHAR(50)  DEFAULT 'Info',
    `IsRead`           TINYINT(1)   DEFAULT 0,
    `CreatedAt`        DATETIME     DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Reports` (
    `ReportID`   INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`     INT          NOT NULL,
    `ReportType` VARCHAR(50)  NOT NULL,
    `StartDate`  DATE,
    `EndDate`    DATE,
    `FilePath`   VARCHAR(500),
    `CreatedAt`  DATETIME     DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `Suggestions` (
    `SuggestionID`   INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`         INT          NOT NULL,
    `BillID`         INT,
    `Category`       VARCHAR(50),
    `SuggestionText` TEXT         NOT NULL,
    `Priority`       VARCHAR(20)  DEFAULT 'Medium',
    `CreatedAt`      DATETIME     DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE,
    FOREIGN KEY (`BillID`) REFERENCES `Bills`(`BillID`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE `AuditLogs` (
    `LogID`     INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`    INT,
    `Action`    VARCHAR(100) NOT NULL,
    `TableName` VARCHAR(50),
    `RecordID`  INT,
    `Details`   TEXT,
    `CreatedAt` DATETIME     DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE SET NULL
) ENGINE=InnoDB;

CREATE TABLE `Settings` (
    `SettingID`            INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`               INT          NOT NULL UNIQUE,
    `Theme`                VARCHAR(20)  DEFAULT 'Light',
    `Language`             VARCHAR(20)  DEFAULT 'English',
    `NotificationsEnabled` TINYINT(1)   DEFAULT 1,
    `AlertsEnabled`        TINYINT(1)   DEFAULT 1,
    `Currency`             VARCHAR(10)  DEFAULT 'PKR',
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE `LoginHistory` (
    `LoginID`   INT          AUTO_INCREMENT PRIMARY KEY,
    `UserID`    INT          NOT NULL,
    `LoginTime` DATETIME     DEFAULT CURRENT_TIMESTAMP,
    `IPAddress` VARCHAR(50),
    `Status`    VARCHAR(20)  DEFAULT 'Success',
    FOREIGN KEY (`UserID`) REFERENCES `Users`(`UserID`) ON DELETE CASCADE
) ENGINE=InnoDB;
