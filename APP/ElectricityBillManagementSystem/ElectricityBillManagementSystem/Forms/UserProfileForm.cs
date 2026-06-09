using System;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
using ElectricityBillManagementSystem.Helpers;
using ElectricityBillManagementSystem.Models;
namespace ElectricityBillManagementSystem.Forms
{
    // user profile and password change form
    public class UserProfileForm : Form
    {
        private TextBox txtFullName, txtEmail, txtUsername, txtPhone;
        private TextBox txtCurrentPassword, txtNewPassword, txtConfirmPassword;
        private Label lblMemberSince;
        public UserProfileForm()
        {
            InitializeUI();
            LoadProfile();
        }
        private void InitializeUI()
        {
            this.Text = "My Profile"; this.Size = new Size(520, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 246, 250);
            Panel pnlHeader = new Panel { Dock = DockStyle.Top, Height = 110, BackColor = Color.FromArgb(27, 42, 74) };
            pnlHeader.Controls.Add(new Label { Text = "👤", Font = new Font("Segoe UI", 32f), ForeColor = Color.White, Location = new Point(20, 20), AutoSize = true, BackColor = Color.Transparent });
            Label lblName = new Label { Text = SessionManager.CurrentUser?.FullName ?? "User", Font = new Font("Segoe UI", 14f, FontStyle.Bold), ForeColor = Color.White, Location = new Point(90, 25), AutoSize = true, BackColor = Color.Transparent };
            Label lblEmail = new Label { Text = SessionManager.CurrentUser?.Email ?? "", Font = new Font("Segoe UI", 9f), ForeColor = Color.FromArgb(160, 170, 190), Location = new Point(90, 55), AutoSize = true, BackColor = Color.Transparent };
            Button btnClose = new Button { Text = "✕", Size = new Size(35, 30), Location = new Point(475, 5), FlatStyle = FlatStyle.Flat, ForeColor = Color.White, BackColor = Color.Transparent, Cursor = Cursors.Hand };
            btnClose.FlatAppearance.BorderSize = 0; btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.AddRange(new Control[] { lblName, lblEmail, btnClose });
            GroupBox grpProfile = new GroupBox { Text = "Profile Information", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 120), Size = new Size(475, 210), BackColor = Color.White };
            int x = 20, y = 28, w = 430;
            grpProfile.Controls.Add(new Label { Text = "Full Name:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtFullName = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle }; grpProfile.Controls.Add(txtFullName); y += 55;
            grpProfile.Controls.Add(new Label { Text = "Email (read-only):", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtEmail = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle, ReadOnly = true, BackColor = Color.FromArgb(245, 246, 250) }; grpProfile.Controls.Add(txtEmail); y += 55;
            grpProfile.Controls.Add(new Label { Text = "Username (read-only):", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtUsername = new TextBox { Location = new Point(x, y + 20), Size = new Size(200, 28), Font = new Font("Segoe UI", 10f), ReadOnly = true, BackColor = Color.FromArgb(245, 246, 250), BorderStyle = BorderStyle.FixedSingle }; grpProfile.Controls.Add(txtUsername);
            grpProfile.Controls.Add(new Label { Text = "Phone:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x + 230, y) });
            txtPhone = new TextBox { Location = new Point(x + 230, y + 20), Size = new Size(200, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle }; grpProfile.Controls.Add(txtPhone);
            var btnUpdate = new RoundedButton { Text = "Update Profile", Location = new Point(320, 172), Size = new Size(140, 35), ButtonColor = Color.FromArgb(46, 134, 171), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnUpdate.Click += BtnUpdateProfile_Click;
            grpProfile.Controls.Add(btnUpdate);
            lblMemberSince = new Label { Text = "Member since: -", Font = new Font("Segoe UI", 8f), ForeColor = Color.FromArgb(127, 140, 141), AutoSize = true, Location = new Point(x, 178) };
            grpProfile.Controls.Add(lblMemberSince);
            GroupBox grpPass = new GroupBox { Text = "Change Password", Font = new Font("Segoe UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(44, 62, 80), Location = new Point(15, 340), Size = new Size(475, 220), BackColor = Color.White };
            y = 28;
            grpPass.Controls.Add(new Label { Text = "Current Password:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtCurrentPassword = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' }; grpPass.Controls.Add(txtCurrentPassword); y += 52;
            grpPass.Controls.Add(new Label { Text = "New Password:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtNewPassword = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' }; grpPass.Controls.Add(txtNewPassword); y += 52;
            grpPass.Controls.Add(new Label { Text = "Confirm Password:", Font = new Font("Segoe UI", 9f), AutoSize = true, Location = new Point(x, y) });
            txtConfirmPassword = new TextBox { Location = new Point(x, y + 20), Size = new Size(w, 28), Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle, PasswordChar = '●' }; grpPass.Controls.Add(txtConfirmPassword);
            var btnChangePass = new RoundedButton { Text = "Change Password", Location = new Point(300, 178), Size = new Size(155, 35), ButtonColor = Color.FromArgb(246, 174, 45), Font = new Font("Segoe UI", 9f, FontStyle.Bold) };
            btnChangePass.Click += BtnChangePassword_Click;
            grpPass.Controls.Add(btnChangePass);
            this.Controls.AddRange(new Control[] { pnlHeader, grpProfile, grpPass });
        }
        private void LoadProfile()
        {
            var user = SessionManager.CurrentUser;
            if (user != null)
            {
                txtFullName.Text = user.FullName;
                txtEmail.Text = user.Email;
                txtUsername.Text = user.Username;
                txtPhone.Text = user.Phone;
                lblMemberSince.Text = $"Member since: {user.CreatedAt:dd MMMM yyyy}";
            }
        }
        private void BtnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                var user = SessionManager.CurrentUser;
                user.FullName = txtFullName.Text.Trim();
                user.Phone = txtPhone.Text.Trim();
                new AuthenticationManager().UpdateProfile(user);
                MessageBox.Show("Profile updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                new AuthenticationManager().ChangePassword(SessionManager.CurrentUserID,
                    txtCurrentPassword.Text, txtNewPassword.Text, txtConfirmPassword.Text);
                MessageBox.Show("Password changed!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCurrentPassword.Clear(); txtNewPassword.Clear(); txtConfirmPassword.Clear();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
