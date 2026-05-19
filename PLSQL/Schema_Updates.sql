-- Run this after creating the base tables in Tables.txt.
-- It aligns the database with the current WinForms code.

ALTER TABLE Users MODIFY Email NULL;
ALTER TABLE Users MODIFY Role DEFAULT 'User';

-- BUG FIX #4: The original Transaction table uses a composite PK
-- (StockID, UserID, TransactionDate) which only allows one trade per stock per user per day.
-- Drop that PK first, then add TransactionID as the single-column primary key.
ALTER TABLE Transaction DROP PRIMARY KEY;
ALTER TABLE Transaction ADD TransactionID NUMBER;
ALTER TABLE Transaction ADD Shares NUMBER DEFAULT 0 NOT NULL;
ALTER TABLE Transaction ADD CONSTRAINT Transaction_PK PRIMARY KEY (TransactionID);

CREATE SEQUENCE TransactionID_Seq
    START WITH 1
    INCREMENT BY 1
    NOMAXVALUE;

CREATE OR REPLACE TRIGGER TransactionID_Trigger
    BEFORE INSERT ON Transaction
    FOR EACH ROW
BEGIN
    IF :NEW.TransactionID IS NULL THEN
        SELECT TransactionID_Seq.NEXTVAL INTO :NEW.TransactionID FROM DUAL;
    END IF;
END;
/

CREATE SEQUENCE WatchlistID_Seq
    START WITH 1
    INCREMENT BY 1
    NOMAXVALUE;

CREATE OR REPLACE TRIGGER WatchlistID_Trigger
    BEFORE INSERT ON Watchlist
    FOR EACH ROW
BEGIN
    IF :NEW.WatchlistID IS NULL THEN
        SELECT WatchlistID_Seq.NEXTVAL INTO :NEW.WatchlistID FROM DUAL;
    END IF;
END;
/

-- BUG FIX #1: Prediction table has no auto-increment for PredictionID.
-- The C# INSERT omits PredictionID, so without this it raises ORA-01400.
CREATE SEQUENCE PredictionID_Seq
    START WITH 1
    INCREMENT BY 1
    NOMAXVALUE;

CREATE OR REPLACE TRIGGER PredictionID_Trigger
    BEFORE INSERT ON Prediction
    FOR EACH ROW
BEGIN
    IF :NEW.PredictionID IS NULL THEN
        SELECT PredictionID_Seq.NEXTVAL INTO :NEW.PredictionID FROM DUAL;
    END IF;
END;
/
