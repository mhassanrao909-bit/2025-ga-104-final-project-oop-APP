using System;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
namespace ElectricityBillManagementSystem.Forms
{
    // register new user form
    public class RegisterForm : Form
    {
        private TextBox txtFullName, txtEmail, txtUsername, txtPhone, txtPassword, txtConfirmPassword;
        private RoundedButton btnRegister;
        public RegisterForm()
        {
            InitializeUI();
        }
        private void InitializeUI()
        {
            this.Text = "Register";
            this.Size = new Size(500, 680);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top, Height = 80,
                BackColor = Color.FromArgb(27, 42, 74)
            };
            Label lblTitle = new Label
            {
                Text = "⚡ Create Account",
                Font = new Font("Segoe UI", 18f, FontStyle.Bold),
                ForeColor = Color.White, AutoSize = true,
                Location = new Point(130, 25), BackColor = Color.Transparent
            };
            Button btnClose = new Button
            {
                Text = "✕", Size = new Size(40, 40), Location = new Point(455, 5),
                FlatStyle = FlatStyle.Flat, ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f), BackColor = Color.Transparent, Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => this.Close();
            pnlHeader.Controls.AddRange(new Control[] { lblTitle, btnClose });
            Panel pnlForm = new Panel
            {
                Location = new Point(0, 80), Size = new Size(500, 600),
                BackColor = Color.White, AutoScroll = true
            };
            int x = 55, y = 20, w = 380, h = 35, gap = 65;
            txtFullName = AddField(pnlForm, "Full Name", x, y, w, h); y += gap;
            txtEmail = AddField(pnlForm, "Email Address", x, y, w, h); y += gap;
            txtUsername = AddField(pnlForm, "Username", x, y, w, h); y += gap;
            txtPhone = AddField(pnlForm, "Phone Number", x, y, w, h); y += gap;
            txtPassword = AddField(pnlForm, "Password", x, y, w, h, true); y += gap;
            txtConfirmPassword = AddField(pnlForm, "Confirm Password", x, y, w, h, true); y += gap + 5;
            btnRegister = new RoundedButton
            {
                Text = "CREATE ACCOUNT", Size = new Size(380, 45), Location = new Point(x, y),
                ButtonColor = Color.FromArgb(46, 134, 171), TextColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            btnRegister.Click += BtnRegister_Click;
            pnlForm.Controls.Add(btnRegister);
            y += 60;
            LinkLabel lnkLogin = new LinkLabel
            {
                Text = "Already have an account? Login", Font = new Font("Segoe UI", 9f),
                AutoSize = true, Location = new Point(150, y),
                LinkColor = Color.FromArgb(46, 134, 171)
            };
            lnkLogin.LinkClicked += (s, e) => this.Close();
            pnlForm.Controls.Add(lnkLogin);
            this.Controls.Add(pnlForm);
            this.Controls.Add(pnlHeader);
        }
        private TextBox AddField(Panel parent, string label, int x, int y, int w, int h, bool isPassword = false)
        {
            Label lbl = new Label
            {
                Text = label, Font = new Font("Segoe UI", 9.5f),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true, Location = new Point(x, y)
            };
            TextBox txt = new TextBox
            {
                Size = new Size(w, h), Location = new Point(x, y + 22),
                Font = new Font("Segoe UI", 10f), BorderStyle = BorderStyle.FixedSingle
            };
            if (isPassword) txt.PasswordChar = '●';
            parent.Controls.Add(lbl);
            parent.Controls.Add(txt);
            return txt;
        }
        private void BtnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                AuthenticationManager authManager = new AuthenticationManager();
                authManager.Register(
                    txtFullName.Text.Trim(), txtEmail.Text.Trim(),
                    txtUsername.Text.Trim(), txtPassword.Text,
                    txtConfirmPassword.Text, txtPhone.Text.Trim());
                MessageBox.Show("Account created successfully! Please login.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
