-- =============================================================
-- APEX_Step3_InsertPriceData.sql
-- Run AFTER Step 1 and Step 2.
-- Creates the InsertPriceData stored procedure.
-- =============================================================

CREATE OR REPLACE PROCEDURE InsertPriceData (
    p_StockID       IN INT,
    p_TradeDate     IN DATE,
    p_OpenPrice     IN DECIMAL,
    p_HighPrice     IN DECIMAL,
    p_LowPrice      IN DECIMAL,
    p_ClosePrice    IN DECIMAL,
    p_AdjClosePrice IN DECIMAL,
    p_Volume        IN NUMBER
) AS
BEGIN
    INSERT INTO PriceData (StockID, TradeDate, OpenPrice, HighPrice, LowPrice, ClosePrice, AdjClosePrice, Volume)
    VALUES (p_StockID, p_TradeDate, p_OpenPrice, p_HighPrice, p_LowPrice, p_ClosePrice, p_AdjClosePrice, p_Volume);
    COMMIT;
EXCEPTION
    WHEN OTHERS THEN
        ROLLBACK;
        RAISE;
END InsertPriceData;
/
