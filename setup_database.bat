@echo off
echo ===================================================
echo Oracle Database Setup for Stock Prediction System
echo ===================================================
echo.
echo Did you install Oracle 23ai Free or Oracle 21c XE?
echo [1] Oracle 23ai Free
echo [2] Oracle 21c XE
set /p DBVER="Enter 1 or 2 (default is 1): "

if "%DBVER%"=="2" (
    set DBSERVICE=XE
) else (
    set DBSERVICE=FREE
)

echo.
set /p DBPASS="Enter the database password you set during installation: "

echo.
echo Running Step 1: Creating Tables...
echo connect system/"%DBPASS%"@localhost:1521/%DBSERVICE% > run_step.sql
echo @"c:\Users\vinay_9sw88ap\Desktop\Project\PLSQL\APEX_Step1_Tables.sql" >> run_step.sql
echo exit >> run_step.sql
sqlplus /nolog @run_step.sql

echo.
echo Running Step 2: Creating Sequences and Triggers...
echo connect system/"%DBPASS%"@localhost:1521/%DBSERVICE% > run_step.sql
echo @"c:\Users\vinay_9sw88ap\Desktop\Project\PLSQL\APEX_Step2_Sequences_Triggers.sql" >> run_step.sql
echo exit >> run_step.sql
sqlplus /nolog @run_step.sql

echo.
echo Running Step 3: Creating Procedures...
echo connect system/"%DBPASS%"@localhost:1521/%DBSERVICE% > run_step.sql
echo @"c:\Users\vinay_9sw88ap\Desktop\Project\PLSQL\APEX_Step3_InsertPriceData.sql" >> run_step.sql
echo exit >> run_step.sql
sqlplus /nolog @run_step.sql

echo.
echo Running Step 4: Seeding Initial Stocks...
echo connect system/"%DBPASS%"@localhost:1521/%DBSERVICE% > run_step.sql
echo @"c:\Users\vinay_9sw88ap\Desktop\Project\PLSQL\APEX_Step4_SeedStocks.sql" >> run_step.sql
echo exit >> run_step.sql
sqlplus /nolog @run_step.sql

del run_step.sql

echo.
echo ===================================================
echo Setup Complete! 
echo If there were no errors above, your database is ready!
echo ===================================================
pause
