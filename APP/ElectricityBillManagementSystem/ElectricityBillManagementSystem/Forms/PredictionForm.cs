using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Forms
{
    public class PredictionForm : Form
    {
        private ComboBox cmbMonths;
        private RoundedButton btnPredict;
        private DashboardCard cardUnits, cardAmount, cardMethod;
        private Chart chartPrediction;
        private ListBox lstSuggestions;
        private DataGridView dgvHistory;
        private PredictionManager _predManager;
        private SuggestionManager _sugManager;
        private BillManager _billManager;
        public PredictionForm()
        {
            _billManager = new BillManager();
            _predManager = new PredictionManager(_billManager);
            _sugManager = new SuggestionManager();
            InitializeUI();
            LoadHistory();
        }
        private void InitializeUI()
        {
            this.Text = "Bill Prediction";
            this.Size = new Size(950, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(27, 42, 74) };
            pnlHeader.Controls.Add(new Label { Text = "🔮  Bill Prediction", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13), BackColor = Color.Transparent });
            Button btnClose = new Button { Text = "✕", Size = new Size(40, 35), Location = new Point(895, 8), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnClose);
            Panel pnlControls = new Panel { Location = new Point(0, 55), Size = new Size(950, 55), BackColor = Color.White };
            pnlControls.Controls.Add(new Label { Text = "Months to Average:", Font = new Font("Segoe UI", 10f), AutoSize = true, Location = new Point(20, 16) });
            cmbMonths = new ComboBox { Location = new Point(175, 13), Size = new Size(80, 28), Font = new Font("Segoe UI", 10f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbMonths.Items.AddRange(new object[] { "3", "4", "5", "6" });
            cmbMonths.SelectedIndex = 0;
            pnlControls.Controls.Add(cmbMonths);
            btnPredict = new RoundedButton { Text = "⚡ Predict Next Bill", Location = new Point(280, 9), Size = new Size(200, 38), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnPredict.Click += BtnPredict_Click;
            pnlControls.Controls.Add(btnPredict);
            Panel pnlResult = new Panel { Location = new Point(10, 115), Size = new Size(620, 120), BackColor = Color.Transparent };
            FlowLayoutPanel flowCards = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
            cardUnits = new DashboardCard { Title = "Predicted Units", Value = "---", Subtitle = "Next month", AccentColor = Color.FromArgb(46, 134, 171) };
            cardAmount = new DashboardCard { Title = "Predicted Amount", Value = "---", Subtitle = "PKR", AccentColor = Color.FromArgb(246, 174, 45) };
            cardMethod = new DashboardCard { Title = "Method", Value = "Moving Avg", Subtitle = "Algorithm", AccentColor = Color.FromArgb(46, 204, 113) };
            flowCards.Controls.AddRange(new Control[] { cardUnits, cardAmount, cardMethod });
            pnlResult.Controls.Add(flowCards);
            // suggestions list
            GroupBox grpSuggestions = new GroupBox
            {
                Text = "💡 Energy Saving Suggestions", Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(640, 115),
                Size = new Size(295, 290), BackColor = Color.White
            };
            lstSuggestions = new ListBox
            {
                Location = new Point(10, 22), Size = new Size(275, 258),
                Font = new Font("Segoe UI", 9f), BorderStyle = BorderStyle.None,
                BackColor = Color.White, ForeColor = Color.FromArgb(44, 62, 80)
            };
            grpSuggestions.Controls.Add(lstSuggestions);
            chartPrediction = new Chart { Location = new Point(10, 240), Size = new Size(620, 165), BackColor = Color.White };
            chartPrediction.Titles.Add(new Title("Actual vs Predicted", Docking.Top, new Font("Segoe UI", 10f, FontStyle.Bold), Color.FromArgb(44, 62, 80)));
            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            chartPrediction.ChartAreas.Add(area);
            Series sActual = new Series("Actual") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(46, 134, 171) };
            Series sPredicted = new Series("Predicted") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(246, 174, 45) };
            chartPrediction.Series.Add(sActual);
            chartPrediction.Series.Add(sPredicted);
            chartPrediction.Legends.Add(new Legend { Docking = Docking.Bottom, Font = new Font("Segoe UI", 8f) });
            GroupBox grpHistory = new GroupBox
            {
                Text = "Prediction History", Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Location = new Point(10, 415), Size = new Size(920, 220), BackColor = Color.White
            };
            dgvHistory = new DataGridView
            {
                Location = new Point(10, 22), Size = new Size(900, 190),
                ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };
            dgvHistory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 42, 74);
            dgvHistory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvHistory.ColumnHeadersHeight = 32;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { Name = "Month", HeaderText = "Month" },
                new DataGridViewTextBoxColumn { Name = "PredUnits", HeaderText = "Predicted Units" },
                new DataGridViewTextBoxColumn { Name = "PredAmt", HeaderText = "Predicted Amt" },
                new DataGridViewTextBoxColumn { Name = "ActUnits", HeaderText = "Actual Units" },
                new DataGridViewTextBoxColumn { Name = "ActAmt", HeaderText = "Actual Amt" },
                new DataGridViewTextBoxColumn { Name = "Method", HeaderText = "Method" },
                new DataGridViewTextBoxColumn { Name = "Accuracy", HeaderText = "Accuracy" }
            });
            grpHistory.Controls.Add(dgvHistory);
            this.Controls.AddRange(new Control[] { pnlHeader, pnlControls, pnlResult, grpSuggestions, chartPrediction, grpHistory });
        }
        private void BtnPredict_Click(object sender, EventArgs e)
        {
            try
            {
                int months = int.Parse(cmbMonths.SelectedItem.ToString());
                int uid = SessionManager.CurrentUserID;
                Prediction pred = _predManager.PredictNextBill(uid, months);
                cardUnits.Value = pred.PredictedUnits.ToString("N0");
                cardAmount.Value = $"PKR {pred.PredictedAmount:N0}";
                var bills = _billManager.GetAllBills(uid);
                chartPrediction.Series["Actual"].Points.Clear();
                chartPrediction.Series["Predicted"].Points.Clear();
                int count = Math.Min(6, bills.Count);
                for (int i = count - 1; i >= 0; i--)
                {
                    chartPrediction.Series["Actual"].Points.AddXY(bills[i].BillMonth.ToString("MMM"), (double)bills[i].TotalAmount);
                    chartPrediction.Series["Predicted"].Points.AddXY(bills[i].BillMonth.ToString("MMM"), 0);
                }
                chartPrediction.Series["Actual"].Points.AddXY(pred.PredictionMonth.ToString("MMM"), 0);
                chartPrediction.Series["Predicted"].Points.AddXY(pred.PredictionMonth.ToString("MMM"), (double)pred.PredictedAmount);
                var budget = new BudgetManager().GetCurrentBudget(uid);
                decimal budgetAmt = budget?.BudgetAmount ?? 0;
                decimal actualAmt = budget?.ActualAmount ?? 0;
                var suggestions = _sugManager.GenerateSuggestions(uid, pred.PredictedUnits, budgetAmt, actualAmt);
                lstSuggestions.Items.Clear();
                foreach (var s in suggestions)
                    lstSuggestions.Items.Add($"[{s.Priority}] {s.Category}: {s.SuggestionText}");
                LoadHistory();
                MessageBox.Show($"Prediction Complete!\n\nPredicted Units: {pred.PredictedUnits:N0}\nPredicted Amount: PKR {pred.PredictedAmount:N2}\nMethod: Moving Average ({months} months)", "Prediction Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Prediction Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void LoadHistory()
        {
            try
            {
                dgvHistory.Rows.Clear();
                var preds = _predManager.GetPredictionHistory(SessionManager.CurrentUserID);
                foreach (var p in preds)
                    dgvHistory.Rows.Add(p.PredictionMonth.ToString("MMM yyyy"), p.PredictedUnits.ToString("N0"), p.PredictedAmount.ToString("N2"), p.ActualUnits?.ToString("N0") ?? "N/A", p.ActualAmount?.ToString("N2") ?? "N/A", p.Method, p.Accuracy?.ToString("N1") + "%" ?? "N/A");
            }
            catch { }
        }
    }
}
