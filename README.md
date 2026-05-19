# Stock Prediction And Management System

This project is a stock prediction and portfolio management system built for Database Systems coursework. It lets users log in, browse stocks, view historical price trends, maintain a watchlist, record buy/sell transactions, read market news, and generate short-term stock price predictions.

## Features

- User and admin login through a C# WinForms desktop app.
- Stock tracking with historical close-price charts.
- Portfolio actions for buying, selling, and reviewing transaction history.
- Watchlist tracking with performance comparison.
- Market news viewer backed by the Oracle `MarketNews` table.
- Stock prediction using moving averages, RSI, momentum, and a random forest regressor.
- Python scripts for combining CSV files and fetching daily Alpha Vantage data.
- Oracle SQL, PL/SQL, triggers, and SQL Loader support for database setup and ingestion.

## Technology Stack

- Frontend: C# WinForms targeting .NET Framework 4.7.2
- Database: Oracle SQL / PL/SQL
- Data scripts: Python, pandas, requests, cx_Oracle
- Prediction features: SMA(5), SMA(10), SMA(20), RSI(14), one-day change, five-day momentum
- Prediction model: in-app random forest regressor with SES fallback

## Project Structure

- `UI/DBS_UI`: WinForms application and Oracle client dependencies.
- `Python`: data-fetching and CSV-combining scripts.
- `CSV_Files/CSVFiles`: individual and combined stock price CSV files.
- `PLSQL`: stored procedures and schema update scripts.
- `CombinedControlFile`: SQL Loader control file for bulk price import.
- `Tables.txt`: original table design notes.
- `Triggers.txt`: prediction sequence and trigger notes.

## Setup Notes

1. Run the APEX scripts in the `PLSQL` folder in order (`APEX_Step1_Tables.sql`, `APEX_Step2_Sequences_Triggers.sql`, `APEX_Step3_InsertPriceData.sql`, `APEX_Step4_SeedStocks.sql`) to set up the database schema and seed initial data.
2. (Optional) Run `PLSQL/CreateAppUser.sql` if you want to use a dedicated application database user instead of SYSTEM.
3. Update the Oracle connection string in `UI/DBS_UI/DBS_UI/App.config` with your database credentials.
4. Open `UI/DBS_UI/DBS_UI.sln` in Visual Studio and build the project.

For Python data updates, set these environment variables before running `Python/dailyDataAlphaX.py`:

- `ALPHA_VANTAGE_API_KEY`
- `ORACLE_USER`
- `ORACLE_PASSWORD`
- `ORACLE_DSN`

## Prediction Method

The prediction button trains on historical close prices for the selected stock. It creates technical indicators from recent history, trains a small random forest regressor inside the C# app, and predicts the next available close price. If there is not enough usable data or the model returns an invalid result, the app falls back to Simple Exponential Smoothing.
