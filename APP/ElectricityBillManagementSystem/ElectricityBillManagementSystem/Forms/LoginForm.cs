using System;
using System.Drawing;
using System.Windows.Forms;
using ElectricityBillManagementSystem.BusinessLayer;
using ElectricityBillManagementSystem.CustomControls;
namespace ElectricityBillManagementSystem.Forms
{
    // login form
    public class LoginForm : Form
    {
        private TextBox txtUsername;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private RoundedButton btnLogin;
        private LinkLabel lnkRegister;
        private Button btnClose;
        public LoginForm()
        {
            InitializeUI();
        }
        private void InitializeUI()
        {
            this.Text = "Login";
            this.Size = new Size(900, 550);
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Left,
                Width = 400,
                BackColor = Color.FromArgb(27, 42, 74)
            };
            Label lblIcon = new Label
            {
                Text = "⚡",
                Font = new Font("Segoe UI", 48f),
                ForeColor = Color.FromArgb(246, 174, 45),
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(165, 120)
            };
            Label lblWelcome = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                BackColor = Color.Transparent,
                Location = new Point(90, 220)
            };
            Label lblDesc = new Label
            {
                Text = "Manage your electricity bills,\ntrack consumption & predict costs",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(160, 170, 190),
                Size = new Size(300, 50),
                BackColor = Color.Transparent,
                Location = new Point(70, 270),
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlLeft.Controls.AddRange(new Control[] { lblIcon, lblWelcome, lblDesc });
            Panel pnlRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            btnClose = new Button
            {
                Text = "✕",
                Size = new Size(40, 40),
                Location = new Point(455, 5),
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.FromArgb(127, 140, 141),
                Font = new Font("Segoe UI", 12f),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Application.Exit();
            Label lblSignIn = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(85, 80)
            };
            Label lblSubtitle = new Label
            {
                Text = "Enter your credentials to continue",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(85, 120)
            };
            Label lblUser = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(85, 170)
            };
            txtUsername = new TextBox
            {
                Size = new Size(320, 35),
                Location = new Point(85, 195),
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle
            };
            Label lblPass = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10f),
                ForeColor = Color.FromArgb(44, 62, 80),
                AutoSize = true,
                Location = new Point(85, 245)
            };
            txtPassword = new TextBox
            {
                Size = new Size(320, 35),
                Location = new Point(85, 270),
                Font = new Font("Segoe UI", 11f),
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };
            chkShowPassword = new CheckBox
            {
                Text = "Show Password",
                Font = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(127, 140, 141),
                AutoSize = true,
                Location = new Point(85, 310)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
                txtPassword.PasswordChar = chkShowPassword.Checked ? '\0' : '●';
            btnLogin = new RoundedButton
            {
                Text = "SIGN IN",
                Size = new Size(320, 45),
                Location = new Point(85, 350),
                ButtonColor = Color.FromArgb(46, 134, 171),
                TextColor = Color.White,
                Font = new Font("Segoe UI", 11f, FontStyle.Bold)
            };
            btnLogin.Click += BtnLogin_Click;
            lnkRegister = new LinkLabel
            {
                Text = "Don't have an account? Register",
                Font = new Font("Segoe UI", 9f),
                AutoSize = true,
                Location = new Point(140, 420),
                LinkColor = Color.FromArgb(46, 134, 171)
            };
            lnkRegister.LinkClicked += (s, e) =>
            {
                this.Hide();
                RegisterForm reg = new RegisterForm();
                reg.FormClosed += (s2, e2) => this.Show();
                reg.Show();
            };
            pnlRight.Controls.AddRange(new Control[] {
                btnClose, lblSignIn, lblSubtitle, lblUser, txtUsername,
                lblPass, txtPassword, chkShowPassword, btnLogin, lnkRegister
            });
            this.Controls.Add(pnlRight);
            this.Controls.Add(pnlLeft);
            this.AcceptButton = btnLogin;
        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter both username and password.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                AuthenticationManager authManager = new AuthenticationManager();
                var user = authManager.Login(txtUsername.Text.Trim(), txtPassword.Text);
                this.Hide();
                DashboardForm dashboard = new DashboardForm();
                dashboard.FormClosed += (s, args) => this.Close();
                dashboard.Show();
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login failed: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
