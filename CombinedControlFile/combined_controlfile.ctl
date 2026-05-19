LOAD DATA
-- BUG FIX #3: Path was hardcoded to another user's machine. Updated to the correct path.
INFILE '.\CSV_Files\CSVFiles\combined_price_data.csv'
INTO TABLE PriceData
FIELDS TERMINATED BY ',' OPTIONALLY ENCLOSED BY '"'
(StockID, TradeDate "TO_DATE(:TradeDate, 'YYYY-MM-DD')", OpenPrice, HighPrice, LowPrice, ClosePrice, AdjClosePrice, Volume)