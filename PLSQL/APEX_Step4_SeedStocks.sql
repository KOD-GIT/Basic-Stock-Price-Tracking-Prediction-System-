-- =============================================================
-- APEX_Step4_SeedStocks.sql
-- Run AFTER Step 1. Seeds the Stock table with all 20 stocks.
-- =============================================================

INSERT INTO Stock VALUES (1,  'Apple Inc.',                         'AAPL',      'Technology');
INSERT INTO Stock VALUES (2,  'Microsoft Corporation',              'MSFT',      'Technology');
INSERT INTO Stock VALUES (3,  'Amazon.com Inc.',                    'AMZN',      'Consumer Discretionary');
INSERT INTO Stock VALUES (4,  'NVIDIA Corporation',                 'NVDA',      'Technology');
INSERT INTO Stock VALUES (5,  'Tesla Inc.',                         'TSLA',      'Consumer Discretionary');
INSERT INTO Stock VALUES (6,  'Alphabet Inc. Google Class A',       'GOOGL',     'Technology');
INSERT INTO Stock VALUES (7,  'Alphabet Inc. Google Class C',       'GOOG',      'Technology');
INSERT INTO Stock VALUES (8,  'Meta Platforms Inc. Facebook',       'META',      'Technology');
INSERT INTO Stock VALUES (9,  'Berkshire Hathaway Inc. Class B',    'BRK.B',     'Finance');
INSERT INTO Stock VALUES (10, 'Visa Inc.',                          'V',         'Finance');
INSERT INTO Stock VALUES (11, 'Johnson and Johnson',                'JNJ',       'Healthcare');
INSERT INTO Stock VALUES (12, 'Walmart Inc.',                       'WMT',       'Consumer Staples');
INSERT INTO Stock VALUES (13, 'Exxon Mobil Corporation',           'XOM',       'Energy');
INSERT INTO Stock VALUES (14, 'Procter and Gamble Co.',             'PG',        'Consumer Staples');
INSERT INTO Stock VALUES (15, 'UnitedHealth Group Incorporated',    'UNH',       'Healthcare');
INSERT INTO Stock VALUES (16, 'JPMorgan Chase and Co.',             'JPM',       'Finance');
INSERT INTO Stock VALUES (17, 'Samsung Electronics Co. Ltd.',       '005930.KQ', 'Technology');
INSERT INTO Stock VALUES (18, 'Toyota Motor Corporation',           'TM',        'Consumer Discretionary');
INSERT INTO Stock VALUES (19, 'Nestle S.A.',                        'NSRGY',     'Consumer Staples');
INSERT INTO Stock VALUES (20, 'Coca-Cola Company',                  'KO',        'Consumer Staples');

COMMIT;
