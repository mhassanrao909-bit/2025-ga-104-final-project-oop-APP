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
    // main dashboard form
    public class DashboardForm : Form
    {
        private Panel pnlSidebar, pnlMain, pnlTopBar, pnlContentArea;
        private Panel pnlDashboardContent;
        private Label lblPageTitle, lblWelcomeUser, lblDate;
        private DashboardCard cardTotalBills, cardAvgBill, cardHighestBill, cardBudget, cardPredicted;
        private Chart chartMonthly, chartTrend;
        private BillManager _billManager;
        private BudgetManager _budgetManager;
        private Button _activeButton;
        private List<Button> _sidebarButtons = new List<Button>();
        private Color primaryColor = Color.FromArgb(27, 42, 74);
        private Color secondaryColor = Color.FromArgb(46, 134, 171);
        private Color accentColor = Color.FromArgb(246, 174, 45);
        private Color bgColor = Color.FromArgb(245, 246, 250);
        private Color dangerColor = Color.FromArgb(231, 76, 60);
        private Color successColor = Color.FromArgb(46, 204, 113);
        private Color activeColor = Color.FromArgb(35, 55, 95);
        public DashboardForm()
        {
            _billManager = new BillManager();
            _budgetManager = new BudgetManager();
            InitializeUI();
            LoadDashboardData();
        }
        private void InitializeUI()
        {
            this.Text = "Electricity Bill Management System";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = bgColor;
            this.MinimumSize = new Size(1000, 600);
            this.WindowState = FormWindowState.Maximized;
            pnlSidebar = new Panel { Dock = DockStyle.Left, Width = 220, BackColor = primaryColor };
            Panel pnlUserInfo = new Panel
            {
                Dock = DockStyle.Top, Height = 90,
                BackColor = Color.FromArgb(22, 35, 62)
            };
            pnlUserInfo.Controls.Add(new Label { Text = "👤", Font = new Font("Segoe UI", 18f), Location = new Point(20, 20), AutoSize = true, ForeColor = Color.White, BackColor = Color.Transparent });
            pnlUserInfo.Controls.Add(new Label { Text = SessionManager.GetCurrentUsername(), Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(60, 22), AutoSize = true, BackColor = Color.Transparent });
            pnlUserInfo.Controls.Add(new Label { Text = "User", Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(160, 170, 190), Location = new Point(60, 48), AutoSize = true, BackColor = Color.Transparent });
            pnlSidebar.Controls.Add(pnlUserInfo);
            string[] btnTexts = { "📊  Dashboard", "📄  Bill Management", "💰  Budget",
                                  "🔮  Prediction", "📋  Reports", "👤  Profile",
                                  "⚙️  Settings", "ℹ️  About" };
            int btnY = 95;
            for (int i = 0; i < btnTexts.Length; i++)
            {
                Button btn = CreateSidebarButton(btnTexts[i], btnY);
                int idx = i;
                btn.Click += (s, e) => NavigateTo(idx, btn);
                pnlSidebar.Controls.Add(btn);
                _sidebarButtons.Add(btn);
                btnY += 42;
            }
            Button btnLogout = CreateSidebarButton("🚪  Logout", 0);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.Height = 45;
            btnLogout.BackColor = dangerColor;
            btnLogout.Click += BtnLogout_Click;
            pnlSidebar.Controls.Add(btnLogout);
            pnlMain = new Panel { Dock = DockStyle.Fill, BackColor = bgColor };
            pnlTopBar = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White };
            lblPageTitle = new Label
            {
                Text = "Dashboard", Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(15, 12)
            };
            lblDate = new Label
            {
                Text = DateTime.Now.ToString("dddd, dd MMMM yyyy"),
                Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true, Location = new Point(700, 20), Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            lblWelcomeUser = new Label
            {
                Text = $"Welcome, {SessionManager.GetCurrentUsername()}!",
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                ForeColor = secondaryColor, AutoSize = true,
                Location = new Point(550, 20), Anchor = AnchorStyles.Right | AnchorStyles.Top
            };
            pnlTopBar.Controls.AddRange(new Control[] { lblPageTitle, lblWelcomeUser, lblDate });
            pnlContentArea = new Panel { Dock = DockStyle.Fill, BackColor = bgColor, Padding = new Padding(10) };
            BuildDashboardContent();
            pnlMain.Controls.Add(pnlContentArea);
            pnlMain.Controls.Add(pnlTopBar);
            this.Controls.Add(pnlMain);
            this.Controls.Add(pnlSidebar);
            SetActiveButton(_sidebarButtons[0]);
        }
        private void BuildDashboardContent()
        {
            pnlDashboardContent = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            Panel pnlCards = new Panel { Dock = DockStyle.Top, Height = 135, BackColor = Color.Transparent };
            FlowLayoutPanel flowCards = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false, AutoScroll = true, Padding = new Padding(5)
            };
            cardTotalBills = new DashboardCard { Title = "Total Bills", Value = "0", Subtitle = "All time", AccentColor = secondaryColor };
            cardAvgBill = new DashboardCard { Title = "Average Bill", Value = "PKR 0", Subtitle = "Per month", AccentColor = accentColor };
            cardHighestBill = new DashboardCard { Title = "Highest Bill", Value = "PKR 0", Subtitle = "Peak usage", AccentColor = dangerColor };
            cardBudget = new DashboardCard { Title = "Current Budget", Value = "PKR 0", Subtitle = "This month", AccentColor = successColor };
            cardPredicted = new DashboardCard { Title = "Predicted Bill", Value = "PKR 0", Subtitle = "Next month", AccentColor = primaryColor };
            flowCards.Controls.AddRange(new Control[] { cardTotalBills, cardAvgBill, cardHighestBill, cardBudget, cardPredicted });
            pnlCards.Controls.Add(flowCards);
            Panel pnlCharts = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Padding = new Padding(5, 10, 5, 5) };
            TableLayoutPanel tblCharts = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            tblCharts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            chartMonthly = CreateChart("Monthly Consumption (Units)", SeriesChartType.Column, secondaryColor);
            chartTrend = CreateChart("Bill Amount Trend (PKR)", SeriesChartType.Line, accentColor);
            tblCharts.Controls.Add(chartMonthly, 0, 0);
            tblCharts.Controls.Add(chartTrend, 1, 0);
            pnlCharts.Controls.Add(tblCharts);
            pnlDashboardContent.Controls.Add(pnlCharts);
            pnlDashboardContent.Controls.Add(pnlCards);
            pnlContentArea.Controls.Add(pnlDashboardContent);
        }
        // navigate to different pages
        private void NavigateTo(int pageIndex, Button clickedBtn)
        {
            SetActiveButton(clickedBtn);
            pnlContentArea.Controls.Clear();
            string[] titles = { "Dashboard", "Bill Management", "Budget", "Prediction", "Reports", "Profile", "Settings", "About" };
            lblPageTitle.Text = titles[pageIndex];
            switch (pageIndex)
            {
                case 0:
                    BuildDashboardContent();
                    LoadDashboardData();
                    break;
                case 1:
                    EmbedForm(new BillManagementForm());
                    break;
                case 2:
                    EmbedForm(new BudgetForm());
                    break;
                case 3:
                    EmbedForm(new PredictionForm());
                    break;
                case 4:
                    EmbedForm(new ReportsForm());
                    break;
                case 5:
                    EmbedForm(new UserProfileForm());
                    break;
                case 6:
                    EmbedForm(new SettingsForm());
                    break;
                case 7:
                    EmbedForm(new AboutForm());
                    break;
            }
        }
        private void EmbedForm(Form form)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContentArea.Controls.Add(form);
            form.Show();
        }
        private void SetActiveButton(Button btn)
        {
            foreach (var b in _sidebarButtons)
                b.BackColor = Color.Transparent;
            btn.BackColor = activeColor;
            _activeButton = btn;
        }
        private void LoadDashboardData()
        {
            try
            {
                int userId = SessionManager.CurrentUserID;
                int totalBills = _billManager.GetTotalBillCount(userId);
                decimal avgBill = _billManager.GetAverageAmount(userId);
                var highest = _billManager.GetHighestBill(userId);
                var budget = _budgetManager.GetCurrentBudget(userId);
                cardTotalBills.Value = totalBills.ToString();
                cardAvgBill.Value = $"PKR {avgBill:N0}";
                cardHighestBill.Value = highest != null ? $"PKR {highest.TotalAmount:N0}" : "PKR 0";
                cardBudget.Value = budget != null ? $"PKR {budget.BudgetAmount:N0}" : "Not Set";
                try
                {
                    if (totalBills >= 3)
                    {
                        PredictionManager predManager = new PredictionManager(_billManager);
                        var pred = predManager.PredictNextBill(userId, 3);
                        cardPredicted.Value = $"PKR {pred.PredictedAmount:N0}";
                    }
                }
                catch { cardPredicted.Value = "N/A"; }
                LoadCharts(userId);
            }
            catch (Exception ex)
            {
                Helpers.Logger.Instance.LogError("LoadDashboardData failed", ex);
            }
        }
        private void LoadCharts(int userId)
        {
            try
            {
                var bills = _billManager.GetMonthlyBills(userId, DateTime.Now.Year);
                if (bills.Count == 0)
                    bills = _billManager.GetMonthlyBills(userId, DateTime.Now.Year - 1);
                chartMonthly.Series[0].Points.Clear();
                chartTrend.Series[0].Points.Clear();
                foreach (var bill in bills)
                {
                    chartMonthly.Series[0].Points.AddXY(bill.BillMonth.ToString("MMM"), (double)bill.UnitsConsumed);
                    chartTrend.Series[0].Points.AddXY(bill.BillMonth.ToString("MMM"), (double)bill.TotalAmount);
                }
            }
            catch { }
        }
        private Chart CreateChart(string title, SeriesChartType chartType, Color color)
        {
            Chart chart = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
            chart.Titles.Add(new Title(title, Docking.Top, new Font("Segoe UI", 10f, FontStyle.Bold), Color.FromArgb(44, 62, 80)));
            ChartArea area = new ChartArea("Main");
            area.BackColor = Color.White;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(230, 230, 230);
            area.AxisX.LabelStyle.Font = new Font("Segoe UI", 8f);
            area.AxisY.LabelStyle.Font = new Font("Segoe UI", 8f);
            chart.ChartAreas.Add(area);
            Series series = new Series("Data") { ChartType = chartType, Color = color, BorderWidth = 3 };
            if (chartType == SeriesChartType.Column) series.BorderWidth = 0;
            chart.Series.Add(series);
            return chart;
        }
        private Button CreateSidebarButton(string text, int y)
        {
            Button btn = new Button
            {
                Text = text, Location = new Point(0, y),
                Size = new Size(220, 42), FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, Font = new Font("Segoe UI", 10f),
                TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(15, 0, 0, 0),
                BackColor = Color.Transparent, Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.MouseEnter += (s, e) => { if (btn != _activeButton) btn.BackColor = Color.FromArgb(35, 55, 95); };
            btn.MouseLeave += (s, e) => { if (btn != _activeButton) btn.BackColor = Color.Transparent; };
            return btn;
        }
        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Confirm Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AuthenticationManager authManager = new AuthenticationManager();
                authManager.Logout();
                this.Hide();
                LoginForm login = new LoginForm();
                login.FormClosed += (s, args) => this.Close();
                login.Show();
            }
        }
    }
}
