using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
using ElectricityBillManagementSystem.Helpers;
namespace ElectricityBillManagementSystem.Forms
{
    // reports form
    public class ReportsForm : Form
    {
        private ComboBox cmbReportType;
        private DateTimePicker dtpStartDate, dtpEndDate;
        private RoundedButton btnGenerate, btnExportPDF;
        private DataGridView dgvReport;
        private Label lblSummary;
        private ReportManager _reportManager;
        private DataTable _currentData;
        public ReportsForm()
        {
            _reportManager = new ReportManager();
            InitializeUI();
        }
        private void InitializeUI()
        {
            this.Text = "Reports";
            this.Size = new Size(950, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(27, 42, 74) };
            pnlHeader.Controls.Add(new Label { Text = "📋  Reports", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13), BackColor = Color.Transparent });
            Button btnClose = new Button { Text = "✕", Size = new Size(40, 35), Location = new Point(895, 8), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnClose);
            Panel pnlControls = new Panel { Location = new Point(0, 55), Size = new Size(950, 60), BackColor = Color.White };
            pnlControls.Controls.Add(new Label { Text = "Report Type:", Font = new Font("Segoe UI", 10f), AutoSize = true, Location = new Point(15, 18) });
            cmbReportType = new ComboBox { Location = new Point(115, 15), Size = new Size(180, 28), Font = new Font("Segoe UI", 10f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbReportType.Items.AddRange(new[] { "Monthly Report", "Yearly Report", "Budget Report", "Prediction Report" });
            cmbReportType.SelectedIndex = 0;
            pnlControls.Controls.Add(cmbReportType);
            pnlControls.Controls.Add(new Label { Text = "From:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(310, 19) });
            dtpStartDate = new DateTimePicker { Location = new Point(350, 15), Size = new Size(130, 28), Font = new Font("Segoe UI", 9f), Format = DateTimePickerFormat.Short };
            dtpStartDate.Value = new DateTime(DateTime.Now.Year, 1, 1);
            pnlControls.Controls.Add(dtpStartDate);
            pnlControls.Controls.Add(new Label { Text = "To:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(490, 19) });
            dtpEndDate = new DateTimePicker { Location = new Point(515, 15), Size = new Size(130, 28), Font = new Font("Segoe UI", 9f), Format = DateTimePickerFormat.Short };
            pnlControls.Controls.Add(dtpEndDate);
            btnGenerate = new RoundedButton { Text = "Generate", Location = new Point(665, 10), Size = new Size(120, 38), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnGenerate.Click += BtnGenerate_Click;
            pnlControls.Controls.Add(btnGenerate);
            btnExportPDF = new RoundedButton { Text = "Export PDF", Location = new Point(800, 10), Size = new Size(130, 38), ButtonColor = Color.FromArgb(46, 204, 113), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnExportPDF.Click += BtnExportPDF_Click;
            pnlControls.Controls.Add(btnExportPDF);
            lblSummary = new Label
            {
                Text = "Select a report type and click Generate.",
                Font = new Font("Segoe UI", 10f), ForeColor = Color.FromArgb(127, 140, 141),
                Location = new Point(15, 125), AutoSize = true
            };
            dgvReport = new DataGridView
            {
                Location = new Point(10, 155), Size = new Size(920, 445),
                ReadOnly = true, AllowUserToAddRows = false, RowHeadersVisible = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f), SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            dgvReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 42, 74);
            dgvReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvReport.ColumnHeadersHeight = 35;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            this.Controls.AddRange(new Control[] { pnlHeader, pnlControls, lblSummary, dgvReport });
        }
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int uid = SessionManager.CurrentUserID;
                string type = cmbReportType.SelectedItem.ToString();
                switch (type)
                {
                    case "Monthly Report":
                        _currentData = _reportManager.GenerateMonthlyReport(uid, dtpStartDate.Value.Year, dtpStartDate.Value.Month);
                        break;
                    case "Yearly Report":
                        _currentData = _reportManager.GenerateYearlyReport(uid, dtpStartDate.Value.Year);
                        break;
                    case "Budget Report":
                        _currentData = _reportManager.GenerateBudgetReport(uid);
                        break;
                    case "Prediction Report":
                        _currentData = _reportManager.GeneratePredictionReport(uid);
                        break;
                }
                dgvReport.DataSource = _currentData;
                lblSummary.Text = $"Report: {type} | Records: {_currentData.Rows.Count} | Generated: {DateTime.Now:dd/MM/yyyy HH:mm}";
                lblSummary.ForeColor = Color.FromArgb(44, 62, 80);
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message, "Report Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void BtnExportPDF_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentData == null || _currentData.Rows.Count == 0)
                { MessageBox.Show("Generate a report first."); return; }
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "PDF Files|*.pdf",
                    Title = "Export Report to PDF",
                    FileName = $"Report_{cmbReportType.Text.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    _reportManager.ExportToPDF(_currentData, sfd.FileName, cmbReportType.Text);
                    _reportManager.SaveReportRecord(SessionManager.CurrentUserID, cmbReportType.Text,
                        dtpStartDate.Value, dtpEndDate.Value, sfd.FileName);
                    MessageBox.Show("PDF exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex) { MessageBox.Show("Export failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
