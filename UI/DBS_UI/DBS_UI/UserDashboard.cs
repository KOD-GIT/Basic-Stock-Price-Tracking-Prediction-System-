using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.VisualBasic;

namespace DBS_UI
{
    public partial class UserDashboard : Form
    {
        private string username;

        private class StockItem
        {
            public int StockID { get; set; }
            public string StockName { get; set; }
            public override string ToString()
            {
                return StockID + " - " + StockName;
            }
        }

        private class PricePoint
        {
            public DateTime Date { get; set; }
            public float Price { get; set; }
        }

        public UserDashboard(string username)
        {
            InitializeComponent();
            this.username = username;
            WelcomeLabel.Text = "Welcome, " + username;
            PopulateStockComboBox();
        }

        private void PopulateStockComboBox()
        {
            using (OracleConnection conn = new OracleConnection(Form1.DBHelper.ConnectionString))
            {
                conn.Open();
                string query = "SELECT StockID, StockName FROM Stock";
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        comboBox1.Items.Clear();
                        while (reader.Read())
                        {
                            comboBox1.Items.Add(new StockItem
                            {
                                StockID = reader.GetInt32(0),
                                StockName = reader.GetString(1)
                            });
                        }
                    }
                }
                if (comboBox1.Items.Count > 0)
                    comboBox1.SelectedIndex = 0;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a stock!");
                return;
            }

            string fromDate = Microsoft.VisualBasic.Interaction.InputBox("Enter From Date (YYYY-MM-DD):", "Track Stock");
            string toDate = Microsoft.VisualBasic.Interaction.InputBox("Enter To Date (YYYY-MM-DD):", "Track Stock");

            if (string.IsNullOrEmpty(fromDate) || string.IsNullOrEmpty(toDate))
            {
                MessageBox.Show("Please enter both dates!");
                return;
            }

            DateTime from;
            DateTime to;
            try
            {
                from = DateTime.Parse(fromDate);
                to = DateTime.Parse(toDate);
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid date format! Please enter dates in YYYY-MM-DD format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (from > to)
            {
                MessageBox.Show("From Date must be earlier than To Date!");
                return;
            }

            int stockId = ((StockItem)comboBox1.SelectedItem).StockID;

            using (OracleConnection conn = new OracleConnection(Form1.DBHelper.ConnectionString))
            {
                conn.Open();
                string query = "SELECT TradeDate, ClosePrice, Volume FROM PriceData WHERE StockID = :stockId AND TradeDate BETWEEN TO_DATE(:fromDate, 'YYYY-MM-DD') AND TO_DATE(:toDate, 'YYYY-MM-DD') ORDER BY TradeDate";
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add("stockId", OracleDbType.Int32).Value = stockId;
                    cmd.Parameters.Add("fromDate", OracleDbType.Varchar2).Value = fromDate;
                    cmd.Parameters.Add("toDate", OracleDbType.Varchar2).Value = toDate;

                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        StringBuilder result = new StringBuilder("Price Data for StockID " + stockId + " (" + fromDate + " to " + toDate + "):\n");
                        List<PricePoint> priceData = new List<PricePoint>();

                        while (reader.Read())
                        {
                            DateTime tradeDate = reader.GetDateTime(0);
                            float closePrice = (float)reader.GetDouble(1);
                            long volume = reader.GetInt64(2);

                            result.Append("Date: " + tradeDate.ToString("yyyy-MM-dd") + ", Close Price: " + closePrice + ", Volume: " + volume + "\n");
                            priceData.Add(new PricePoint { Date = tradeDate, Price = closePrice });
                        }

                        if (priceData.Count > 0)
                        {
                            DialogResult dialogResult = MessageBox.Show(result.ToString() + "\nWould you like to generate a trend graph?", "Price Data", MessageBoxButtons.YesNo);
                            if (dialogResult == DialogResult.Yes)
                            {
                                GenerateTrendGraph(priceData, "Price Trend for StockID " + stockId);
                            }
                        }
                        else
                        {
                            MessageBox.Show("No data found for the selected stock and date range!");
                        }
                    }
                }
            }
        }

        private void GenerateTrendGraph(List<PricePoint> priceData, string title)
        {
            Form graphForm = new Form
            {
                Text = title,
                Width = 800,
                Height = 600
            };

            Chart chart = new Chart { Dock = DockStyle.Fill };
            chart.ChartAreas.Add(new ChartArea());

            Series series = new Series
            {
                ChartType = SeriesChartType.Line,
                XValueType = ChartValueType.DateTime,
                YValueType = ChartValueType.Single
            };

            foreach (PricePoint data in priceData)
            {
                series.Points.AddXY(data.Date, data.Price);
            }

            chart.Series.Add(series);
            chart.Titles.Add(title);

            graphForm.Controls.Add(chart);
            graphForm.ShowDialog();
        }

        private void btnPredictStock_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a stock!");
                return;
            }

            int stockId = ((StockItem)comboBox1.SelectedItem).StockID;

            using (OracleConnection conn = new OracleConnection(Form1.DBHelper.ConnectionString))
            {
                conn.Open();
                string query = "SELECT TradeDate, ClosePrice FROM PriceData WHERE StockID = :stockId ORDER BY TradeDate";
                using (OracleCommand cmd = new OracleCommand(query, conn))
                {
                    cmd.Parameters.Add("stockId", OracleDbType.Int32).Value = stockId;
                    using (OracleDataReader reader = cmd.ExecuteReader())
                    {
                        List<float> prices = new List<float>();
                        while (reader.Read())
                        {
                            prices.Add((float)reader.GetDouble(1));
                        }

                        if (prices.Count < 30)
                        {
                            MessageBox.Show("Not enough historical data to make a prediction! At least 30 data points are required.");
                            return;
                        }

                        PredictionResult prediction = PredictStockPriceForNextDay(prices);
                        float predictedPrice = prediction.PredictedPrice;

                        string insertQuery = "INSERT INTO Prediction (StockID, PredictedDate, PredictedClosePrice) VALUES (:stockId, TRUNC(SYSDATE), :predictedPrice)";
                        using (OracleCommand insertCmd = new OracleCommand(insertQuery, conn))
                        {
                            insertCmd.Parameters.Add("stockId", OracleDbType.Int32).Value = stockId;
                            insertCmd.Parameters.Add("predictedPrice", OracleDbType.Decimal).Value = predictedPrice;
                            insertCmd.ExecuteNonQuery();
                        }

                        MessageBox.Show(
                            "Price Prediction for StockID " + stockId + ":\n" +
                            "For Next Functioning Date: Predicted Price: " + predictedPrice.ToString("F2") + "\n\n" +
                            "Model: Random Forest Regressor\n" +
                            "SMA(5): " + prediction.Sma5.ToString("F2") + "\n" +
                            "SMA(20): " + prediction.Sma20.ToString("F2") + "\n" +
                            "RSI(14): " + prediction.Rsi14.ToString("F2"));
                    }
                }
            }
        }

        private PredictionResult PredictStockPriceForNextDay(List<float> prices)
        {
            List<ModelRow> rows = BuildTrainingRows(prices);
            if (rows.Count < 10)
            {
                float fallbackPrice = PredictWithSimpleExponentialSmoothing(prices);
                int latestIndex = prices.Count - 1;
                return new PredictionResult
                {
                    PredictedPrice = fallbackPrice,
                    Sma5 = CalculateMovingAverage(prices, latestIndex, 5),
                    Sma20 = CalculateMovingAverage(prices, latestIndex, 20),
                    Rsi14 = CalculateRsi(prices, latestIndex, 14)
                };
            }

            RandomForestRegressor forest = new RandomForestRegressor(treeCount: 80, maxDepth: 8, minLeafSize: 4, seed: 42);
            forest.Fit(rows);

            int currentIndex = prices.Count - 1;
            float[] nextFeatures = BuildFeatures(prices, currentIndex);
            float predictedPrice = forest.Predict(nextFeatures);

            if (float.IsNaN(predictedPrice) || float.IsInfinity(predictedPrice) || predictedPrice <= 0)
            {
                predictedPrice = PredictWithSimpleExponentialSmoothing(prices);
            }

            return new PredictionResult
            {
                PredictedPrice = predictedPrice,
                Sma5 = CalculateMovingAverage(prices, currentIndex, 5),
                Sma20 = CalculateMovingAverage(prices, currentIndex, 20),
                Rsi14 = CalculateRsi(prices, currentIndex, 14)
            };
        }

        private List<ModelRow> BuildTrainingRows(List<float> prices)
        {
            List<ModelRow> rows = new List<ModelRow>();
            for (int i = 20; i < prices.Count - 1; i++)
            {
                rows.Add(new ModelRow
                {
                    Features = BuildFeatures(prices, i),
                    Target = prices[i + 1]
                });
            }
            return rows;
        }

        private float[] BuildFeatures(List<float> prices, int index)
        {
            float currentClose = prices[index];
            float previousClose = prices[index - 1];
            float sma5 = CalculateMovingAverage(prices, index, 5);
            float sma10 = CalculateMovingAverage(prices, index, 10);
            float sma20 = CalculateMovingAverage(prices, index, 20);
            float rsi14 = CalculateRsi(prices, index, 14);
            float oneDayChange = previousClose == 0 ? 0 : (currentClose - previousClose) / previousClose;
            float fiveDayMomentum = prices[index - 5] == 0 ? 0 : (currentClose - prices[index - 5]) / prices[index - 5];

            return new float[]
            {
                currentClose,
                sma5,
                sma10,
                sma20,
                rsi14,
                oneDayChange,
                fiveDayMomentum
            };
        }

        private float CalculateMovingAverage(List<float> prices, int endIndex, int period)
        {
            int startIndex = Math.Max(0, endIndex - period + 1);
            float total = 0;
            int count = 0;

            for (int i = startIndex; i <= endIndex; i++)
            {
                total += prices[i];
                count++;
            }

            return count == 0 ? 0 : total / count;
        }

        private float CalculateRsi(List<float> prices, int endIndex, int period)
        {
            if (endIndex < 1)
            {
                return 50;
            }

            int startIndex = Math.Max(1, endIndex - period + 1);
            float gains = 0;
            float losses = 0;
            int count = 0;

            for (int i = startIndex; i <= endIndex; i++)
            {
                float change = prices[i] - prices[i - 1];
                if (change >= 0)
                {
                    gains += change;
                }
                else
                {
                    losses += Math.Abs(change);
                }
                count++;
            }

            if (count == 0)
            {
                return 50;
            }

            float averageGain = gains / count;
            float averageLoss = losses / count;

            if (averageLoss == 0)
            {
                return 100;
            }

            float relativeStrength = averageGain / averageLoss;
            return 100 - (100 / (1 + relativeStrength));
        }

        private float PredictWithSimpleExponentialSmoothing(List<float> prices)
        {
            float alpha = 0.2f;
            float smoothedValue = prices[0];

            for (int i = 1; i < prices.Count; i++)
            {
                smoothedValue = alpha * prices[i] + (1 - alpha) * smoothedValue;
            }

            return smoothedValue;
        }

        private class PredictionResult
        {
            public float PredictedPrice { get; set; }
            public float Sma5 { get; set; }
            public float Sma20 { get; set; }
            public float Rsi14 { get; set; }
        }

        private class ModelRow
        {
            public float[] Features { get; set; }
            public float Target { get; set; }
        }

        private class RandomForestRegressor
        {
            private readonly int treeCount;
            private readonly int maxDepth;
            private readonly int minLeafSize;
            private readonly Random random;
            private readonly List<RegressionTree> trees = new List<RegressionTree>();

            public RandomForestRegressor(int treeCount, int maxDepth, int minLeafSize, int seed)
            {
                this.treeCount = treeCount;
                this.maxDepth = maxDepth;
                this.minLeafSize = minLeafSize;
                this.random = new Random(seed);
            }

            public void Fit(List<ModelRow> rows)
            {
                trees.Clear();
                if (rows.Count == 0)
                {
                    return;
                }

                for (int i = 0; i < treeCount; i++)
                {
                    List<ModelRow> sample = BootstrapSample(rows);
                    RegressionTree tree = new RegressionTree(maxDepth, minLeafSize, random.Next());
                    tree.Fit(sample);
                    trees.Add(tree);
                }
            }

            public float Predict(float[] features)
            {
                if (trees.Count == 0)
                {
                    return 0;
                }

                float total = 0;
                foreach (RegressionTree tree in trees)
                {
                    total += tree.Predict(features);
                }

                return total / trees.Count;
            }

            private List<ModelRow> BootstrapSample(List<ModelRow> rows)
            {
                List<ModelRow> sample = new List<ModelRow>();
                for (int i = 0; i < rows.Count; i++)
                {
                    sample.Add(rows[random.Next(rows.Count)]);
                }
                return sample;
            }
        }

        private class RegressionTree
        {
            private readonly int maxDepth;
            private readonly int minLeafSize;
            private readonly Random random;
            private TreeNode root;

            public RegressionTree(int maxDepth, int minLeafSize, int seed)
            {
                this.maxDepth = maxDepth;
                this.minLeafSize = minLeafSize;
                this.random = new Random(seed);
            }

            public void Fit(List<ModelRow> rows)
            {
                root = BuildNode(rows, 0);
            }

            public float Predict(float[] features)
            {
                TreeNode node = root;
                while (node != null && !node.IsLeaf)
                {
                    node = features[node.FeatureIndex] <= node.Threshold ? node.Left : node.Right;
                }

                return node == null ? 0 : node.Value;
            }

            private TreeNode BuildNode(List<ModelRow> rows, int depth)
            {
                float currentValue = AverageTarget(rows);
                if (depth >= maxDepth || rows.Count <= minLeafSize * 2)
                {
                    return TreeNode.Leaf(currentValue);
                }

                Split bestSplit = FindBestSplit(rows);
                if (bestSplit == null || bestSplit.Left.Count < minLeafSize || bestSplit.Right.Count < minLeafSize)
                {
                    return TreeNode.Leaf(currentValue);
                }

                return new TreeNode
                {
                    FeatureIndex = bestSplit.FeatureIndex,
                    Threshold = bestSplit.Threshold,
                    Value = currentValue,
                    Left = BuildNode(bestSplit.Left, depth + 1),
                    Right = BuildNode(bestSplit.Right, depth + 1)
                };
            }

            private Split FindBestSplit(List<ModelRow> rows)
            {
                int featureCount = rows[0].Features.Length;
                int featuresToTry = Math.Max(1, (int)Math.Sqrt(featureCount));
                List<int> candidateFeatures = PickRandomFeatures(featureCount, featuresToTry);

                Split bestSplit = null;
                float bestError = float.MaxValue;

                foreach (int featureIndex in candidateFeatures)
                {
                    List<float> thresholds = BuildThresholds(rows, featureIndex);
                    foreach (float threshold in thresholds)
                    {
                        Split split = Partition(rows, featureIndex, threshold);
                        if (split.Left.Count < minLeafSize || split.Right.Count < minLeafSize)
                        {
                            continue;
                        }

                        float error = SumSquaredError(split.Left) + SumSquaredError(split.Right);
                        if (error < bestError)
                        {
                            bestError = error;
                            bestSplit = split;
                        }
                    }
                }

                return bestSplit;
            }

            private List<int> PickRandomFeatures(int featureCount, int count)
            {
                List<int> allFeatures = new List<int>();
                for (int i = 0; i < featureCount; i++)
                {
                    allFeatures.Add(i);
                }

                List<int> selectedFeatures = new List<int>();
                while (selectedFeatures.Count < count && allFeatures.Count > 0)
                {
                    int index = random.Next(allFeatures.Count);
                    selectedFeatures.Add(allFeatures[index]);
                    allFeatures.RemoveAt(index);
                }

                return selectedFeatures;
            }

            private List<float> BuildThresholds(List<ModelRow> rows, int featureIndex)
            {
                List<float> values = new List<float>();
                foreach (ModelRow row in rows)
                {
                    values.Add(row.Features[featureIndex]);
                }

                values.Sort();
                List<float> thresholds = new List<float>();
                int step = Math.Max(1, values.Count / 12);

                for (int i = step; i < values.Count; i += step)
                {
                    float threshold = values[i];
                    if (thresholds.Count == 0 || thresholds[thresholds.Count - 1] != threshold)
                    {
                        thresholds.Add(threshold);
                    }
                }

                return thresholds;
            }

            private Split Partition(List<ModelRow> rows, int featureIndex, float threshold)
            {
                Split split = new Split
                {
                    FeatureIndex = featureIndex,
                    Threshold = threshold,
                    Left = new List<ModelRow>(),
                    Right = new List<ModelRow>()
                };

                foreach (ModelRow row in rows)
                {
                    if (row.Features[featureIndex] <= threshold)
                    {
                        split.Left.Add(row);
                    }
                    else
                    {
                        split.Right.Add(row);
                    }
                }

                return split;
            }

            private float AverageTarget(List<ModelRow> rows)
            {
                if (rows.Count == 0)
                {
                    return 0;
                }

                float total = 0;
                foreach (ModelRow row in rows)
                {
                    total += row.Target;
                }

                return total / rows.Count;
            }

            private float SumSquaredError(List<ModelRow> rows)
            {
                if (rows.Count == 0)
                {
                    return 0;
                }

                float average = AverageTarget(rows);
                float error = 0;
                foreach (ModelRow row in rows)
                {
                    float difference = row.Target - average;
                    error += difference * difference;
                }

                return error;
            }
        }

        private class TreeNode
        {
            public int FeatureIndex { get; set; }
            public float Threshold { get; set; }
            public float Value { get; set; }
            public TreeNode Left { get; set; }
            public TreeNode Right { get; set; }
            public bool IsLeaf
            {
                get { return Left == null && Right == null; }
            }

            public static TreeNode Leaf(float value)
            {
                return new TreeNode { Value = value };
            }
        }

        private class Split
        {
            public int FeatureIndex { get; set; }
            public float Threshold { get; set; }
            public List<ModelRow> Left { get; set; }
            public List<ModelRow> Right { get; set; }
        }

        private void btnInvest_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a stock!");
                return;
            }

            StockItem selectedStock = (StockItem)comboBox1.SelectedItem;
            int stockId = selectedStock.StockID;
            string stockName = selectedStock.StockName;

            InvestForm investForm = new InvestForm(stockId, stockName, username);
            investForm.ShowDialog();
        }

        private void linkLogout_LinkClicked_1(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void checkWatchlistButton_Click(object sender, EventArgs e)
        {
            WatchlistForm watchlistForm = new WatchlistForm(username);
            watchlistForm.ShowDialog();
        }

        private void newsButton_Click(object sender, EventArgs e)
        {
            NewsForm newsForm = new NewsForm();
            newsForm.ShowDialog();
        }

        // Empty event handlers for designer compatibility
        private void UserDashboard_Load(object sender, EventArgs e) { }
        private void WelcomeLabel_Click(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}
