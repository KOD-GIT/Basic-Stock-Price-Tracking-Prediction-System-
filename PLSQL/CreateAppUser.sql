-- =============================================================
-- CreateAppUser.sql
-- Run this as SYSTEM (or SYSDBA) to create a dedicated
-- application user for the Stock Prediction & Management app.
-- After running this, update App.config with the new credentials.
-- =============================================================

-- -------------------------------------------------------
-- STEP 1: Choose a username and password.
-- Change the values below before running.
-- -------------------------------------------------------
-- Username : stockapp
-- Password : YOUR_PASSWORD_HERE    <-- change this to something strong

-- In Oracle FREE/XE you must prefix the username with C##
-- if you are on a CDB (Container Database). If you get
-- ORA-65096, remove the C## prefix (you are on a PDB).
-- -------------------------------------------------------

CREATE USER C##stockapp IDENTIFIED BY "YOUR_PASSWORD_HERE"
    DEFAULT TABLESPACE USERS
    TEMPORARY TABLESPACE TEMP
    QUOTA UNLIMITED ON USERS;

-- -------------------------------------------------------
-- STEP 2: Grant minimum required privileges
-- -------------------------------------------------------

-- Basic connection
GRANT CREATE SESSION TO C##stockapp;

-- Allow the app to create its own objects if needed
GRANT CREATE TABLE      TO C##stockapp;
GRANT CREATE SEQUENCE   TO C##stockapp;
GRANT CREATE TRIGGER    TO C##stockapp;
GRANT CREATE PROCEDURE  TO C##stockapp;

-- -------------------------------------------------------
-- STEP 3: Grant access to all existing tables
-- (the tables were created under SYSTEM, so we grant
--  object-level privileges to the new user)
-- -------------------------------------------------------

GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Stock          TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.PriceData      TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Users          TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Transaction    TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Prediction     TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Watchlist      TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.MarketNews     TO C##stockapp;
GRANT SELECT, INSERT, UPDATE, DELETE ON SYSTEM.Alert          TO C##stockapp;

-- Grant access to the sequences used for auto-increment
GRANT SELECT ON SYSTEM.TransactionID_Seq  TO C##stockapp;
GRANT SELECT ON SYSTEM.WatchlistID_Seq    TO C##stockapp;
GRANT SELECT ON SYSTEM.PredictionID_Seq   TO C##stockapp;

-- Grant EXECUTE on the InsertPriceData procedure (used by Python script)
GRANT EXECUTE ON SYSTEM.InsertPriceData   TO C##stockapp;

-- -------------------------------------------------------
-- STEP 4: Create public synonyms so the app can refer to
-- tables without the SYSTEM. prefix
-- (Run these as SYSTEM or a DBA user)
-- -------------------------------------------------------

CREATE OR REPLACE PUBLIC SYNONYM Stock         FOR SYSTEM.Stock;
CREATE OR REPLACE PUBLIC SYNONYM PriceData     FOR SYSTEM.PriceData;
CREATE OR REPLACE PUBLIC SYNONYM Users         FOR SYSTEM.Users;
CREATE OR REPLACE PUBLIC SYNONYM Transaction   FOR SYSTEM.Transaction;
CREATE OR REPLACE PUBLIC SYNONYM Prediction    FOR SYSTEM.Prediction;
CREATE OR REPLACE PUBLIC SYNONYM Watchlist     FOR SYSTEM.Watchlist;
CREATE OR REPLACE PUBLIC SYNONYM MarketNews    FOR SYSTEM.MarketNews;
CREATE OR REPLACE PUBLIC SYNONYM Alert         FOR SYSTEM.Alert;
CREATE OR REPLACE PUBLIC SYNONYM InsertPriceData FOR SYSTEM.InsertPriceData;

-- -------------------------------------------------------
-- STEP 5: Verify the user was created
-- -------------------------------------------------------
SELECT username, account_status, default_tablespace
FROM dba_users
WHERE username = 'C##STOCKAPP';
