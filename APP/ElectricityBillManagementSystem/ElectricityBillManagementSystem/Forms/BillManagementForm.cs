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
    // bill management form
    public class BillManagementForm : Form
    {
        private TextBox txtMeterNumber, txtUnitsConsumed, txtCostPerUnit, txtAdditionalCharges, txtTotalAmount;
        private TextBox txtSearchMeter;
        private DateTimePicker dtpBillMonth, dtpBillDate, dtpDueDate, dtpSearchStart, dtpSearchEnd;
        private ComboBox cmbStatus;
        private DataGridView dgvBills;
        private RoundedButton btnAdd, btnUpdate, btnDelete, btnClear, btnUndo, btnSearch, btnClearSearch;
        private BillManager _billManager;
        private int _selectedBillId = -1;
        public BillManagementForm()
        {
            _billManager = new BillManager();
            InitializeUI();
            LoadBills();
        }
        private void InitializeUI()
        {
            this.Text = "Bill Management";
            this.Size = new Size(1050, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(27, 42, 74) };
            Label lblTitle = new Label
            {
                Text = "📄  Bill Management", Font = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13),
                BackColor = Color.Transparent
            };
            Button btnClose = new Button
            {
                Text = "✕", Size = new Size(40, 35), Location = new Point(995, 8),
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 11f), Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnClose });
            GroupBox grpBill = new GroupBox
            {
                Text = "Bill Information", Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(10, 60),
                Size = new Size(1020, 210), BackColor = Color.White
            };
            int col1X = 20, col2X = 270, col3X = 520, col4X = 770;
            int row1Y = 30, row2Y = 85, row3Y = 140;
            AddLabel(grpBill, "Meter Number:", col1X, row1Y);
            txtMeterNumber = AddTextBox(grpBill, col1X, row1Y + 22, 220);
            AddLabel(grpBill, "Bill Month:", col2X, row1Y);
            dtpBillMonth = new DateTimePicker { Location = new Point(col2X, row1Y + 22), Size = new Size(220, 30), Format = DateTimePickerFormat.Custom, CustomFormat = "MMMM yyyy", Font = new Font("Segoe UI", 10f) };
            grpBill.Controls.Add(dtpBillMonth);
            AddLabel(grpBill, "Units Consumed:", col3X, row1Y);
            txtUnitsConsumed = AddTextBox(grpBill, col3X, row1Y + 22, 220);
            txtUnitsConsumed.TextChanged += (s, e) => CalculateTotal();
            AddLabel(grpBill, "Cost/Unit (PKR):", col4X, row1Y);
            txtCostPerUnit = AddTextBox(grpBill, col4X, row1Y + 22, 220);
            txtCostPerUnit.TextChanged += (s, e) => CalculateTotal();
            AddLabel(grpBill, "Additional Charges:", col1X, row2Y);
            txtAdditionalCharges = AddTextBox(grpBill, col1X, row2Y + 22, 220);
            txtAdditionalCharges.Text = "0";
            txtAdditionalCharges.TextChanged += (s, e) => CalculateTotal();
            AddLabel(grpBill, "Total Amount:", col2X, row2Y);
            txtTotalAmount = AddTextBox(grpBill, col2X, row2Y + 22, 220);
            txtTotalAmount.ReadOnly = true;
            txtTotalAmount.BackColor = Color.FromArgb(245, 246, 250);
            AddLabel(grpBill, "Bill Date:", col3X, row2Y);
            dtpBillDate = new DateTimePicker { Location = new Point(col3X, row2Y + 22), Size = new Size(220, 30), Font = new Font("Segoe UI", 10f) };
            grpBill.Controls.Add(dtpBillDate);
            AddLabel(grpBill, "Due Date:", col4X, row2Y);
            dtpDueDate = new DateTimePicker { Location = new Point(col4X, row2Y + 22), Size = new Size(220, 30), Font = new Font("Segoe UI", 10f) };
            dtpDueDate.Value = DateTime.Now.AddDays(15);
            grpBill.Controls.Add(dtpDueDate);
            AddLabel(grpBill, "Status:", col1X, row3Y);
            cmbStatus = new ComboBox { Location = new Point(col1X, row3Y + 22), Size = new Size(150, 30), Font = new Font("Segoe UI", 10f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbStatus.Items.AddRange(new[] { "Unpaid", "Paid", "Overdue" });
            cmbStatus.SelectedIndex = 0;
            grpBill.Controls.Add(cmbStatus);
            btnAdd = CreateBtn("Add Bill", col2X, row3Y + 18, Color.FromArgb(46, 204, 113));
            btnUpdate = CreateBtn("Update", col2X + 130, row3Y + 18, Color.FromArgb(46, 134, 171));
            btnDelete = CreateBtn("Delete", col3X, row3Y + 18, Color.FromArgb(231, 76, 60));
            btnClear = CreateBtn("Clear", col3X + 130, row3Y + 18, Color.FromArgb(127, 140, 141));
            btnUndo = CreateBtn("Undo Delete", col4X, row3Y + 18, Color.FromArgb(246, 174, 45));
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += (s, e) => ClearFields();
            btnUndo.Click += BtnUndo_Click;
            grpBill.Controls.AddRange(new Control[] { btnAdd, btnUpdate, btnDelete, btnClear, btnUndo });
            Panel pnlSearch = new Panel { Location = new Point(10, 275), Size = new Size(1020, 50), BackColor = Color.White };
            Label lblSearch = new Label { Text = "Search:", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(10, 14) };
            txtSearchMeter = new TextBox { Location = new Point(75, 12), Size = new Size(150, 28), Font = new Font("Segoe UI", 9f), BorderStyle = BorderStyle.FixedSingle };
            txtSearchMeter.Text = "Meter Number";
            txtSearchMeter.ForeColor = Color.Gray;
            txtSearchMeter.GotFocus += (s, ev) => { if (txtSearchMeter.Text == "Meter Number") { txtSearchMeter.Text = ""; txtSearchMeter.ForeColor = Color.Black; } };
            txtSearchMeter.LostFocus += (s, ev) => { if (string.IsNullOrWhiteSpace(txtSearchMeter.Text)) { txtSearchMeter.Text = "Meter Number"; txtSearchMeter.ForeColor = Color.Gray; } };
            dtpSearchStart = new DateTimePicker { Location = new Point(240, 12), Size = new Size(170, 28), Font = new Font("Segoe UI", 9f), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            dtpSearchEnd = new DateTimePicker { Location = new Point(420, 12), Size = new Size(170, 28), Font = new Font("Segoe UI", 9f), Format = DateTimePickerFormat.Short, ShowCheckBox = true, Checked = false };
            btnSearch = CreateBtn("Search", 610, 8, Color.FromArgb(46, 134, 171));
            btnSearch.Size = new Size(100, 32);
            btnClearSearch = CreateBtn("Clear", 720, 8, Color.FromArgb(127, 140, 141));
            btnClearSearch.Size = new Size(80, 32);
            btnSearch.Click += BtnSearch_Click;
            btnClearSearch.Click += (s, e) => { txtSearchMeter.Clear(); dtpSearchStart.Checked = false; dtpSearchEnd.Checked = false; LoadBills(); };
            pnlSearch.Controls.AddRange(new Control[] { lblSearch, txtSearchMeter, dtpSearchStart, dtpSearchEnd, btnSearch, btnClearSearch });
            dgvBills = new DataGridView
            {
                Location = new Point(10, 330), Size = new Size(1020, 345),
                ReadOnly = true, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9f),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvBills.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 42, 74);
            dgvBills.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBills.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvBills.ColumnHeadersHeight = 35;
            dgvBills.EnableHeadersVisualStyles = false;
            dgvBills.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvBills.CellClick += DgvBills_CellClick;
            this.Controls.AddRange(new Control[] { pnlHeader, grpBill, pnlSearch, dgvBills });
        }
        private void LoadBills()
        {
            try
            {
                var bills = _billManager.GetAllBills(SessionManager.CurrentUserID);
                dgvBills.DataSource = null;
                dgvBills.Columns.Clear();
                dgvBills.Columns.Add("BillID", "ID");
                dgvBills.Columns.Add("Month", "Month");
                dgvBills.Columns.Add("Meter", "Meter No.");
                dgvBills.Columns.Add("Units", "Units");
                dgvBills.Columns.Add("CostPerUnit", "Cost/Unit");
                dgvBills.Columns.Add("Additional", "Additional");
                dgvBills.Columns.Add("Total", "Total (PKR)");
                dgvBills.Columns.Add("Status", "Status");
                dgvBills.Columns.Add("BillDate", "Bill Date");
                dgvBills.Columns.Add("DueDate", "Due Date");
                dgvBills.Columns["BillID"].Width = 40;
                dgvBills.Rows.Clear();
                foreach (var bill in bills)
                {
                    dgvBills.Rows.Add(bill.Id, bill.BillMonth.ToString("MMM yyyy"),
                        bill.MeterNumber, bill.UnitsConsumed.ToString("N0"),
                        bill.CostPerUnit.ToString("N2"), bill.AdditionalCharges.ToString("N2"),
                        bill.TotalAmount.ToString("N2"), bill.Status,
                        bill.BillDate.ToString("dd/MM/yyyy"), bill.DueDate.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading bills: " + ex.Message); }
        }
        private void DgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvBills.Rows[e.RowIndex];
                _selectedBillId = Convert.ToInt32(row.Cells["BillID"].Value);
                txtMeterNumber.Text = row.Cells["Meter"].Value.ToString();
                txtUnitsConsumed.Text = row.Cells["Units"].Value.ToString().Replace(",", "");
                txtCostPerUnit.Text = row.Cells["CostPerUnit"].Value.ToString();
                txtAdditionalCharges.Text = row.Cells["Additional"].Value.ToString();
                txtTotalAmount.Text = row.Cells["Total"].Value.ToString();
                cmbStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ElectricityBill bill = new ElectricityBill
                {
                    UserID = SessionManager.CurrentUserID,
                    MeterNumber = txtMeterNumber.Text.Trim(),
                    BillMonth = dtpBillMonth.Value,
                    UnitsConsumed = decimal.Parse(txtUnitsConsumed.Text),
                    CostPerUnit = decimal.Parse(txtCostPerUnit.Text),
                    AdditionalCharges = decimal.Parse(txtAdditionalCharges.Text),
                    BillDate = dtpBillDate.Value,
                    DueDate = dtpDueDate.Value,
                    Status = cmbStatus.Text
                };
                _billManager.AddBill(bill);
                MessageBox.Show("Bill added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
                LoadBills();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBillId <= 0) { MessageBox.Show("Please select a bill to update."); return; }
                ElectricityBill bill = new ElectricityBill
                {
                    Id = _selectedBillId, UserID = SessionManager.CurrentUserID,
                    MeterNumber = txtMeterNumber.Text.Trim(),
                    BillMonth = dtpBillMonth.Value,
                    UnitsConsumed = decimal.Parse(txtUnitsConsumed.Text),
                    CostPerUnit = decimal.Parse(txtCostPerUnit.Text),
                    AdditionalCharges = decimal.Parse(txtAdditionalCharges.Text),
                    BillDate = dtpBillDate.Value, DueDate = dtpDueDate.Value,
                    Status = cmbStatus.Text
                };
                _billManager.UpdateBill(bill);
                MessageBox.Show("Bill updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields(); LoadBills();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedBillId <= 0) { MessageBox.Show("Please select a bill."); return; }
                if (MessageBox.Show("Delete this bill?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    _billManager.DeleteBill(_selectedBillId);
                    MessageBox.Show("Bill deleted! You can click 'Undo Delete' to restore.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields(); LoadBills();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void BtnUndo_Click(object sender, EventArgs e)
        {
            try
            {
                _billManager.UndoLastDelete();
                MessageBox.Show("Last deleted bill restored!", "Undo Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBills();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Undo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime? start = dtpSearchStart.Checked ? dtpSearchStart.Value : (DateTime?)null;
                DateTime? end = dtpSearchEnd.Checked ? dtpSearchEnd.Value : (DateTime?)null;
                string meter = txtSearchMeter.Text.Trim();
                var results = _billManager.SearchBills(SessionManager.CurrentUserID, start, end, meter);
                dgvBills.Rows.Clear();
                foreach (var bill in results)
                {
                    dgvBills.Rows.Add(bill.Id, bill.BillMonth.ToString("MMM yyyy"),
                        bill.MeterNumber, bill.UnitsConsumed.ToString("N0"),
                        bill.CostPerUnit.ToString("N2"), bill.AdditionalCharges.ToString("N2"),
                        bill.TotalAmount.ToString("N2"), bill.Status,
                        bill.BillDate.ToString("dd/MM/yyyy"), bill.DueDate.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void CalculateTotal()
        {
            try
            {
                decimal units = 0, cost = 0, additional = 0;
                decimal.TryParse(txtUnitsConsumed.Text, out units);
                decimal.TryParse(txtCostPerUnit.Text, out cost);
                decimal.TryParse(txtAdditionalCharges.Text, out additional);
                txtTotalAmount.Text = ((units * cost) + additional).ToString("N2");
            }
            catch { }
        }
        private void ClearFields()
        {
            txtMeterNumber.Clear(); txtUnitsConsumed.Clear(); txtCostPerUnit.Clear();
            txtAdditionalCharges.Text = "0"; txtTotalAmount.Clear();
            cmbStatus.SelectedIndex = 0; _selectedBillId = -1;
        }
        private void AddLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label { Text = text, Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(44, 62, 80), AutoSize = true, Location = new Point(x, y) });
        }
        private TextBox AddTextBox(Control parent, int x, int y, int w)
        {
            TextBox t = new TextBox { Location = new Point(x, y), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle };
            parent.Controls.Add(t);
            return t;
        }
        private RoundedButton CreateBtn(string text, int x, int y, Color color)
        {
            return new RoundedButton { Text = text, Location = new Point(x, y), Size = new Size(120, 35), ButtonColor = color, TextColor = Color.White, Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
        }
    }
}
