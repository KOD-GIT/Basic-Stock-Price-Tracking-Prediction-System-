-- =============================================================
-- APEX_Step2_Sequences_Triggers.sql
-- Run AFTER Step 1 tables are created.
-- Adds auto-increment sequences + triggers for:
--   TransactionID, WatchlistID, PredictionID, NewsID, AlertID, StockID
-- =============================================================

-- TransactionID auto-increment
CREATE SEQUENCE TransactionID_Seq START WITH 1 INCREMENT BY 1 NOMAXVALUE;

CREATE OR REPLACE TRIGGER TransactionID_Trigger
    BEFORE INSERT ON Transaction FOR EACH ROW
BEGIN
    IF :NEW.TransactionID IS NULL THEN
        SELECT TransactionID_Seq.NEXTVAL INTO :NEW.TransactionID FROM DUAL;
    END IF;
END;
/

-- WatchlistID auto-increment
CREATE SEQUENCE WatchlistID_Seq START WITH 1 INCREMENT BY 1 NOMAXVALUE;

CREATE OR REPLACE TRIGGER WatchlistID_Trigger
    BEFORE INSERT ON Watchlist FOR EACH ROW
BEGIN
    IF :NEW.WatchlistID IS NULL THEN
        SELECT WatchlistID_Seq.NEXTVAL INTO :NEW.WatchlistID FROM DUAL;
    END IF;
END;
/

-- PredictionID auto-increment
CREATE SEQUENCE PredictionID_Seq START WITH 1 INCREMENT BY 1 NOMAXVALUE;

CREATE OR REPLACE TRIGGER PredictionID_Trigger
    BEFORE INSERT ON Prediction FOR EACH ROW
BEGIN
    IF :NEW.PredictionID IS NULL THEN
        SELECT PredictionID_Seq.NEXTVAL INTO :NEW.PredictionID FROM DUAL;
    END IF;
END;
/

-- NewsID auto-increment
CREATE SEQUENCE NewsID_Seq START WITH 1 INCREMENT BY 1 NOMAXVALUE;

CREATE OR REPLACE TRIGGER NewsID_Trigger
    BEFORE INSERT ON MarketNews FOR EACH ROW
BEGIN
    IF :NEW.NewsID IS NULL THEN
        SELECT NewsID_Seq.NEXTVAL INTO :NEW.NewsID FROM DUAL;
    END IF;
END;
/

-- AlertID auto-increment
CREATE SEQUENCE AlertID_Seq START WITH 1 INCREMENT BY 1 NOMAXVALUE;

CREATE OR REPLACE TRIGGER AlertID_Trigger
    BEFORE INSERT ON Alert FOR EACH ROW
BEGIN
    IF :NEW.AlertID IS NULL THEN
        SELECT AlertID_Seq.NEXTVAL INTO :NEW.AlertID FROM DUAL;
    END IF;
END;
/
