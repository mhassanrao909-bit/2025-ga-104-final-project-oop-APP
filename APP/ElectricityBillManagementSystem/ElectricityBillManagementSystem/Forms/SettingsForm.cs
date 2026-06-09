using System;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using ElectricityBillManagementSystem.DataLayer;
using ElectricityBillManagementSystem.CustomControls;
using ElectricityBillManagementSystem.Helpers;
namespace ElectricityBillManagementSystem.Forms
{
    // settings form
    public class SettingsForm : Form
    {
        private ComboBox cmbTheme, cmbLanguage, cmbCurrency;
        private CheckBox chkNotifications, chkAlerts;
        public SettingsForm()
        {
            InitializeUI();
            LoadSettings();
        }
        private void InitializeUI()
        {
            this.Text = "Settings"; this.Size = new Size(480, 440);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(27, 42, 74) };
            pnlHeader.Controls.Add(new Label { Text = "⚙️  Settings", Font = new Font("Segoe UI", 15f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(15, 13), BackColor = Color.Transparent });
            Button btnClose = new Button { Text = "✕", Size = new Size(35, 30), Location = new Point(435, 8), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0; btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.Add(btnClose);
            GroupBox grpApp = new GroupBox { Text = "Appearance", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 65), Size = new Size(435, 80), BackColor = Color.White };
            grpApp.Controls.Add(new Label { Text = "Theme:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(20, 30) });
            cmbTheme = new ComboBox { Location = new Point(80, 27), Size = new Size(130, 25), Font = new Font("Segoe UI", 9f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbTheme.Items.AddRange(new[] { "Light", "Dark" }); cmbTheme.SelectedIndex = 0;
            grpApp.Controls.Add(cmbTheme);
            grpApp.Controls.Add(new Label { Text = "Language:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(230, 30) });
            cmbLanguage = new ComboBox { Location = new Point(305, 27), Size = new Size(110, 25), Font = new Font("Segoe UI", 9f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbLanguage.Items.AddRange(new[] { "English", "Urdu" }); cmbLanguage.SelectedIndex = 0;
            grpApp.Controls.Add(cmbLanguage);
            GroupBox grpNotif = new GroupBox { Text = "Notifications", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 155), Size = new Size(435, 80), BackColor = Color.White };
            chkNotifications = new CheckBox { Text = "Enable Notifications", Font = new Font("Segoe UI", 10f), AutoSize = true, Location = new Point(20, 28), Checked = true };
            chkAlerts = new CheckBox { Text = "Enable Budget Alerts", Font = new Font("Segoe UI", 10f), AutoSize = true, Location = new Point(230, 28), Checked = true };
            grpNotif.Controls.AddRange(new Control[] { chkNotifications, chkAlerts });
            GroupBox grpCurr = new GroupBox { Text = "Currency", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 245), Size = new Size(435, 70), BackColor = Color.White };
            grpCurr.Controls.Add(new Label { Text = "Currency:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(20, 30) });
            cmbCurrency = new ComboBox { Location = new Point(90, 27), Size = new Size(100, 25), Font = new Font("Segoe UI", 9f), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCurrency.Items.AddRange(new[] { "PKR", "USD", "EUR" }); cmbCurrency.SelectedIndex = 0;
            grpCurr.Controls.Add(cmbCurrency);
            var btnSave = new RoundedButton { Text = "Save Settings", Location = new Point(15, 330), Size = new Size(210, 42), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnSave.Click += BtnSave_Click;
            var btnReset = new RoundedButton { Text = "Reset Defaults", Location = new Point(240, 330), Size = new Size(210, 42), ButtonColor = Color.FromArgb(127, 140, 141), Font = new Font("Segoe UI", 10f, FontStyle.Bold) };
            btnReset.Click += (s, e) => { cmbTheme.SelectedIndex = 0; cmbLanguage.SelectedIndex = 0; cmbCurrency.SelectedIndex = 0; chkNotifications.Checked = true; chkAlerts.Checked = true; };
            this.Controls.AddRange(new Control[] { pnlHeader, grpApp, grpNotif, grpCurr, btnSave, btnReset });
        }
        private void LoadSettings()
        {
            try
            {
                var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Settings WHERE UserID = @uid", new MySqlParameter("@uid", SessionManager.CurrentUserID));
                if (dt.Rows.Count > 0)
                {
                    var row = dt.Rows[0];
                    cmbTheme.Text = row["Theme"].ToString();
                    cmbLanguage.Text = row["Language"].ToString();
                    cmbCurrency.Text = row["Currency"].ToString();
                    chkNotifications.Checked = Convert.ToBoolean(row["NotificationsEnabled"]);
                    chkAlerts.Checked = Convert.ToBoolean(row["AlertsEnabled"]);
                }
            }
            catch { }
        }
        // save settings to database
        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                DatabaseHelper.ExecuteNonQuery(
                    @"UPDATE Settings SET Theme=@theme, Language=@lang, Currency=@curr,
                      NotificationsEnabled=@notif, AlertsEnabled=@alerts WHERE UserID=@uid",
                    new MySqlParameter("@theme", cmbTheme.Text),
                    new MySqlParameter("@lang", cmbLanguage.Text),
                    new MySqlParameter("@curr", cmbCurrency.Text),
                    new MySqlParameter("@notif", chkNotifications.Checked ? 1 : 0),
                    new MySqlParameter("@alerts", chkAlerts.Checked ? 1 : 0),
                    new MySqlParameter("@uid", SessionManager.CurrentUserID));
                MessageBox.Show("Settings saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
