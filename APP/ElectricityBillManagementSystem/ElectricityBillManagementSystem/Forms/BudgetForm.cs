using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Forms
{
    public class BudgetForm : Form
    {
        private DateTimePicker dtpBudgetMonth;
        private TextBox txtBudgetAmount;
        private RoundedButton btnSetBudget, btnUpdateBudget;
        private Label lblBudgetAmt, lblActualAmt, lblRemaining, lblStatus;
        private ProgressBar prgBudget;
        private DataGridView dgvBudgets, dgvHistory;
        private BudgetManager _budgetManager;
        public BudgetForm()
        {
            _budgetManager = new BudgetManager();
            InitializeUI();
            LoadData();
        }
        private void InitializeUI()
        {
            this.Text = "Budget Management";
            this.Size = new Size(900, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(27, 42, 74) };
            pnlHeader.Controls.Add(new Label { Text = "💰  Budget Management", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13), BackColor = Color.Transparent });
            Button btnClose = new Button { Text = "✕", Size = new Size(40, 35), Location = new Point(845, 8), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent, Font = new Font("Segoe UI", 11f), Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnClose);
            GroupBox grpSet = new GroupBox
            {
                Text = "Set / Update Budget", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(10, 65),
                Size = new Size(430, 160), BackColor = Color.White
            };
            grpSet.Controls.Add(new Label { Text = "Budget Month:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(20, 30) });
            dtpBudgetMonth = new DateTimePicker { Location = new Point(20, 52), Size = new Size(180, 28), Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", Font = new Font("Segoe UI", 10f) };
            grpSet.Controls.Add(dtpBudgetMonth);
            grpSet.Controls.Add(new Label { Text = "Budget Amount (PKR):", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(220, 30) });
            txtBudgetAmount = new TextBox { Location = new Point(220, 52), Size = new Size(180, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle };
            grpSet.Controls.Add(txtBudgetAmount);
            btnSetBudget = new RoundedButton { Text = "Set Budget", Location = new Point(20, 100), Size = new Size(180, 38), ButtonColor = Color.FromArgb(46, 204, 113), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnSetBudget.Click += BtnSetBudget_Click;
            btnUpdateBudget = new RoundedButton { Text = "Update Budget", Location = new Point(220, 100), Size = new Size(180, 38), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnUpdateBudget.Click += BtnSetBudget_Click;
            grpSet.Controls.AddRange(new Control[] { btnSetBudget, btnUpdateBudget });
            GroupBox grpStatus = new GroupBox
            {
                Text = "Current Budget Status", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(450, 65),
                Size = new Size(430, 160), BackColor = Color.White
            };
            lblBudgetAmt = new Label { Text = "Budget: PKR 0", Font = new Font("Segoe UI", 11f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(20, 30) };
            lblActualAmt = new Label { Text = "Actual: PKR 0", Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(20, 55) };
            lblRemaining = new Label { Text = "Remaining: PKR 0", Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(46, 204, 113), AutoSize = true, Location = new Point(20, 80) };
            prgBudget = new ProgressBar { Location = new Point(20, 110), Size = new Size(390, 15), Style = ProgressBarStyle.Continuous };
            lblStatus = new Label { Text = "Status: N/A", Font = new Font("Segoe UI", 9f, FontStyle.Bold), AutoSize = true, Location = new Point(20, 130) };
            grpStatus.Controls.AddRange(new Control[] { lblBudgetAmt, lblActualAmt, lblRemaining, prgBudget, lblStatus });
            GroupBox grpHistory = new GroupBox
            {
                Text = "Budget History", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(10, 235), Size = new Size(870, 170), BackColor = Color.White
            };
            dgvHistory = CreateGrid(new Point(10, 22), new Size(850, 140));
            dgvHistory.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { Name = "Month", HeaderText = "Month", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "OldAmt", HeaderText = "Old Amount", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "NewAmt", HeaderText = "New Amount", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Reason", HeaderText = "Reason", Width = 200 },
                new DataGridViewTextBoxColumn { Name = "Date", HeaderText = "Changed On", Width = 150 }
            });
            grpHistory.Controls.Add(dgvHistory);
            GroupBox grpAll = new GroupBox
            {
                Text = "All Budgets", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(10, 415), Size = new Size(870, 190), BackColor = Color.White
            };
            dgvBudgets = CreateGrid(new Point(10, 22), new Size(850, 160));
            dgvBudgets.Columns.AddRange(new DataGridViewColumn[] {
                new DataGridViewTextBoxColumn { Name = "ID", HeaderText = "ID", Width = 50 },
                new DataGridViewTextBoxColumn { Name = "Month", HeaderText = "Month", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "BudgetAmt", HeaderText = "Budget (PKR)", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "ActualAmt", HeaderText = "Actual (PKR)", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Remaining", HeaderText = "Remaining", Width = 150 },
                new DataGridViewTextBoxColumn { Name = "Status", HeaderText = "Status", Width = 100 }
            });
            grpAll.Controls.Add(dgvBudgets);
            this.Controls.AddRange(new Control[] { pnlHeader, grpSet, grpStatus, grpHistory, grpAll });
        }
        // load budget data
        private void LoadData()
        {
            try
            {
                int uid = SessionManager.CurrentUserID;
                var budget = _budgetManager.GetCurrentBudget(uid);
                if (budget != null)
                {
                    lblBudgetAmt.Text = $"Budget: PKR {budget.BudgetAmount:N2}";
                    lblActualAmt.Text = $"Actual: PKR {budget.ActualAmount:N2}";
                    lblRemaining.Text = $"Remaining: PKR {budget.GetRemainingAmount():N2}";
                    lblRemaining.ForeColor = budget.IsExceeded() ? Color.FromArgb(231, 76, 60) : Color.FromArgb(46, 204, 113);
                    int pct = Math.Min((int)budget.GetUsagePercentage(), 100);
                    prgBudget.Value = pct;
                    lblStatus.Text = $"Status: {budget.Status} ({pct}% used)";
                    lblStatus.ForeColor = pct > 80 ? Color.FromArgb(231, 76, 60) : pct > 60 ? Color.FromArgb(246, 174, 45) : Color.FromArgb(46, 204, 113);
                }
                dgvBudgets.Rows.Clear();
                foreach (var b in _budgetManager.GetAllBudgets(uid))
                    dgvBudgets.Rows.Add(b.Id, b.BudgetMonth.ToString("MMM yyyy"), b.BudgetAmount.ToString("N2"), b.ActualAmount.ToString("N2"), b.GetRemainingAmount().ToString("N2"), b.Status);
                dgvHistory.Rows.Clear();
                foreach (var h in _budgetManager.GetBudgetHistory(uid))
                    dgvHistory.Rows.Add(h.ChangedAt.ToString("MMM yyyy"), h.OldAmount.ToString("N2"), h.NewAmount.ToString("N2"), h.ChangeReason, h.ChangedAt.ToString("dd/MM/yyyy HH:mm"));
            }
            catch (Exception ex) { Helpers.Logger.Instance.LogError("BudgetForm.LoadData", ex); }
        }
        private void BtnSetBudget_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBudgetAmount.Text))
                { MessageBox.Show("Enter budget amount."); return; }
                Budget budget = new Budget
                {
                    UserID = SessionManager.CurrentUserID,
                    BudgetMonth = dtpBudgetMonth.Value,
                    BudgetAmount = decimal.Parse(txtBudgetAmount.Text)
                };
                _budgetManager.SetBudget(budget);
                MessageBox.Show("Budget saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBudgetAmount.Clear();
                LoadData();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private DataGridView CreateGrid(Point loc, Size size)
        {
            var dgv = new DataGridView
            {
                Location = loc, Size = size, ReadOnly = true, AllowUserToAddRows = false,
                RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, Font = new Font("Segoe UI", 9f)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 42, 74);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.EnableHeadersVisualStyles = false;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            return dgv;
        }
    }
}
