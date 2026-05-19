-- =============================================================
-- APEX_Step1_Tables.sql
-- Run in APEX SQL Workshop > SQL Scripts > Run
-- Creates all 8 tables from scratch.
-- =============================================================

-- Stock table
CREATE TABLE Stock (
    StockID   INT PRIMARY KEY,
    StockName VARCHAR(100) NOT NULL,
    StockSymbol VARCHAR(10) UNIQUE NOT NULL,
    Sector    VARCHAR(50) NOT NULL
);

-- PriceData table
CREATE TABLE PriceData (
    StockID       INT NOT NULL,
    TradeDate     DATE NOT NULL,
    OpenPrice     DECIMAL(10,2) NOT NULL,
    HighPrice     DECIMAL(10,2) NOT NULL,
    LowPrice      DECIMAL(10,2) NOT NULL,
    ClosePrice    DECIMAL(10,2) NOT NULL,
    AdjClosePrice DECIMAL(10,2) NOT NULL,
    Volume        NUMBER(20) NOT NULL,
    PRIMARY KEY (StockID, TradeDate),
    FOREIGN KEY (StockID) REFERENCES Stock(StockID) ON DELETE CASCADE
);

-- Users table
CREATE TABLE Users (
    UserID       NUMBER GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    Username     VARCHAR(50) UNIQUE NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    Email        VARCHAR(100) NULL,
    Role         VARCHAR(20) DEFAULT 'User' CHECK (Role IN ('Admin', 'User')) NOT NULL
);

-- Transaction table (no composite PK — TransactionID added in Step 2)
CREATE TABLE Transaction (
    TransactionID   NUMBER,
    StockID         INT,
    UserID          INT,
    TransactionDate DATE DEFAULT SYSDATE,
    TransactionType VARCHAR(5) CHECK (TransactionType IN ('Buy', 'Sell')),
    TransactionAmount NUMBER NOT NULL,
    Shares          NUMBER DEFAULT 0 NOT NULL,
    PRIMARY KEY (TransactionID),
    FOREIGN KEY (StockID) REFERENCES Stock(StockID) ON DELETE CASCADE,
    FOREIGN KEY (UserID)  REFERENCES Users(UserID)  ON DELETE CASCADE
);

-- Prediction table
CREATE TABLE Prediction (
    PredictionID        INT PRIMARY KEY,
    StockID             INT NOT NULL,
    PredictedDate       DATE NOT NULL,
    PredictedClosePrice DECIMAL(10,2) NOT NULL,
    FOREIGN KEY (StockID) REFERENCES Stock(StockID) ON DELETE CASCADE
);

-- Watchlist table
CREATE TABLE Watchlist (
    WatchlistID INT PRIMARY KEY,
    UserID      INT NOT NULL,
    StockID     INT NOT NULL,
    DateAdded   TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (UserID)  REFERENCES Users(UserID)  ON DELETE CASCADE,
    FOREIGN KEY (StockID) REFERENCES Stock(StockID) ON DELETE CASCADE
);

-- MarketNews table
CREATE TABLE MarketNews (
    NewsID      INT PRIMARY KEY,
    Title       VARCHAR(255) NOT NULL,
    Content     CLOB NOT NULL,
    Source      VARCHAR(100) NOT NULL,
    PublishDate TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Alert table
CREATE TABLE Alert (
    AlertID    INT PRIMARY KEY,
    UserID     INT NOT NULL,
    StockID    INT NOT NULL,
    AlertType  VARCHAR(20) CHECK (AlertType IN ('Price Above', 'Price Below')) NOT NULL,
    AlertValue DECIMAL(10,2) NOT NULL,
    IsActive   NUMBER(1) DEFAULT 1,
    FOREIGN KEY (UserID)  REFERENCES Users(UserID)  ON DELETE CASCADE,
    FOREIGN KEY (StockID) REFERENCES Stock(StockID) ON DELETE CASCADE
);
