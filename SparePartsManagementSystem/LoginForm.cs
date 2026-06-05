using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SparePartsManagementSystem
{
    public class LoginForm : Form
    {
        // Controls declarations with null-forgiving operator
        private Panel leftPanel = null!;
        private PictureBox logoPictureBox = null!;
        private Label appNameLabel = null!;
        private Label taglineLabel = null!;
        private Panel rightPanel = null!;
        private Label loginTitleLabel = null!;
        private Label usernameLabel = null!;
        private TextBox txtUsername = null!;
        private Label passwordLabel = null!;
        private TextBox txtPassword = null!;
        private CheckBox chkRemember = null!;
        private Button btnLogin = null!;
        private Button btnCancel = null!;
        private Label lblForgotPassword = null!;
        private Label lblRegister = null!;
        private Label versionLabel = null!;
        private Label subtitleLabel = null!;

        // Steelblue + Dim Gray + Frostine + Lavender Gray Color Palette
        private readonly Color color1 = Color.FromArgb(105, 105, 105);   // #696969 - Dim Gray (for dark background)
        private readonly Color color2 = Color.FromArgb(70, 130, 180);    // #4682b4 - Steelblue (primary color)
        private readonly Color color3 = Color.FromArgb(196, 196, 216);   // #c4c4d8 - Lavender Gray (secondary)
        private readonly Color color4 = Color.FromArgb(70, 130, 180);    // #4682b4 - Steelblue (accent - same as color2)
        private readonly Color color5 = Color.FromArgb(224, 240, 255);   // #e0f0ff - Frostine (light background)

        public LoginForm()
        {
            InitializeForm();
            InitializeControls();
            CenterToScreen();
        }

        private void InitializeForm()
        {
            this.Text = "Spare Parts Management System - Login";
            this.Size = new Size(900, 530);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
        }

        private void InitializeControls()
        {
            // Left Panel (Solid Dim Gray Background)
            leftPanel = new Panel
            {
                BackColor = color1, // Dim Gray
                Size = new Size(360, 500),
                Location = new Point(0, 0)
            };
            this.Controls.Add(leftPanel);

            // Logo with Modern Design
            logoPictureBox = new PictureBox
            {
                Size = new Size(120, 120),
                Location = new Point(120, 80),
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent
            };

            // Create modern circular logo with gradient
            Bitmap logo = new Bitmap(120, 120);
            using (Graphics g = Graphics.FromImage(logo))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Outer circle with gradient
                Rectangle outerCircle = new Rectangle(5, 5, 110, 110);
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    outerCircle, color4, Color.FromArgb(100, 149, 237), 45f)) // Lighter steelblue variant
                {
                    g.FillEllipse(brush, outerCircle);
                }

                // Inner circle
                Rectangle innerCircle = new Rectangle(25, 25, 70, 70);
                g.FillEllipse(new SolidBrush(color2), innerCircle); // Steelblue

                // Gear icon using text
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("⚙️", new Font("Segoe UI", 32),
                    Brushes.White, innerCircle, sf);
            }
            logoPictureBox.Image = logo;
            leftPanel.Controls.Add(logoPictureBox);

            // App Name - FIXED: Transparent background, no white box
            appNameLabel = new Label
            {
                Text = "SPARE PARTS\nMANAGEMENT",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.White,
                Size = new Size(320, 100),
                Location = new Point(20, 220),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent // This is the fix!
            };
            leftPanel.Controls.Add(appNameLabel);

            // Tagline with accent color
            taglineLabel = new Label
            {
                Text = "Advanced Inventory Control System",
                Font = new Font("Segoe UI", 11),
                ForeColor = color5, // Frostine
                Size = new Size(320, 30),
                Location = new Point(20, 320),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            leftPanel.Controls.Add(taglineLabel);

            // Decorative line
            Panel decorativeLine = new Panel
            {
                BackColor = color4, // Steelblue
                Size = new Size(200, 2),
                Location = new Point(80, 360)
            };
            leftPanel.Controls.Add(decorativeLine);

            // Version info
            versionLabel = new Label
            {
                Text = "Version 2.0 | Secure Login",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(180, 180, 200), // Lighter lavender gray
                Size = new Size(320, 20),
                Location = new Point(20, 380),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            leftPanel.Controls.Add(versionLabel);

            // Copyright
            Label copyrightLabel = new Label
            {
                Text = "© 2024 Spare Parts Management Inc.",
                Font = new Font("Segoe UI", 8),
                ForeColor = Color.FromArgb(150, 150, 180), // Muted lavender gray
                Size = new Size(320, 20),
                Location = new Point(20, 400),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            leftPanel.Controls.Add(copyrightLabel);

            // Right Panel (Clean White Background)
            rightPanel = new Panel
            {
                BackColor = Color.White,
                Size = new Size(540, 500),
                Location = new Point(360, 0)
            };
            this.Controls.Add(rightPanel);

            // Welcome Message
            loginTitleLabel = new Label
            {
                Text = "Welcome Back",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = color2, // Steelblue
                Size = new Size(400, 50),
                Location = new Point(70, 50),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(loginTitleLabel);

            // Subtitle
            subtitleLabel = new Label
            {
                Text = "Sign in to continue to your dashboard",
                Font = new Font("Segoe UI", 11),
                ForeColor = Color.FromArgb(100, 100, 100), // Gray
                Size = new Size(400, 30),
                Location = new Point(70, 100),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(subtitleLabel);

            // Username Section
            usernameLabel = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = color3, // Lavender Gray
                Size = new Size(150, 25),
                Location = new Point(70, 150),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(usernameLabel);

            // Username TextBox with styling
            Panel usernamePanel = new Panel
            {
                Size = new Size(400, 40),
                Location = new Point(70, 175),
                BackColor = color5, // Frostine (light background)
                BorderStyle = BorderStyle.FixedSingle
            };

            txtUsername = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(380, 36),
                Location = new Point(10, 2),
                BorderStyle = BorderStyle.None,
                BackColor = color5 // Frostine
            };
            usernamePanel.Controls.Add(txtUsername);
            rightPanel.Controls.Add(usernamePanel);

            // Password Section
            passwordLabel = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = color3, // Lavender Gray
                Size = new Size(150, 25),
                Location = new Point(70, 230),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(passwordLabel);

            // Password TextBox with styling
            Panel passwordPanel = new Panel
            {
                Size = new Size(400, 40),
                Location = new Point(70, 255),
                BackColor = color5, // Frostine
                BorderStyle = BorderStyle.FixedSingle
            };

            txtPassword = new TextBox
            {
                Font = new Font("Segoe UI", 11),
                Size = new Size(380, 36),
                Location = new Point(10, 2),
                BorderStyle = BorderStyle.None,
                BackColor = color5, // Frostine
                PasswordChar = '●'
            };
            passwordPanel.Controls.Add(txtPassword);
            rightPanel.Controls.Add(passwordPanel);

            // Remember Me Checkbox
            chkRemember = new CheckBox
            {
                Text = " Remember my login",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100), // Gray
                Size = new Size(200, 25),
                Location = new Point(70, 310),
                Checked = true,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(chkRemember);

            // Forgot Password Link
            lblForgotPassword = new Label
            {
                Text = "Forgot Password?",
                Font = new Font("Segoe UI", 9, FontStyle.Underline),
                ForeColor = color4, // Steelblue
                Size = new Size(150, 25),
                Location = new Point(320, 310),
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand,
                BackColor = Color.Transparent
            };
            lblForgotPassword.Click += (s, e) =>
                MessageBox.Show("Please contact your system administrator for password reset.",
                    "Password Assistance", MessageBoxButtons.OK, MessageBoxIcon.Information);
            rightPanel.Controls.Add(lblForgotPassword);

            // Login Button - Properly positioned
            btnLogin = new Button
            {
                Text = "SIGN IN",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = color4, // Steelblue
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = { BorderSize = 0 },
                Size = new Size(400, 42),
                Location = new Point(70, 350), // Moved up
                Cursor = Cursors.Hand
            };
            btnLogin.Click += BtnLogin_Click;
            rightPanel.Controls.Add(btnLogin);

            // Cancel Button - Properly positioned with enough space
            btnCancel = new Button
            {
                Text = "CANCEL",
                Font = new Font("Segoe UI", 10),
                ForeColor = color3, // Lavender Gray
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                FlatAppearance = {
                    BorderColor = color3, // Lavender Gray
                    BorderSize = 1
                },
                Size = new Size(400, 38),
                Location = new Point(70, 400), // Moved up, not at bottom
                Cursor = Cursors.Hand
            };
            btnCancel.Click += (s, e) => Application.Exit();
            rightPanel.Controls.Add(btnCancel);

            // Help/Register Link - Positioned properly
            lblRegister = new Label
            {
                Text = "Don't have an account? Contact administrator",
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.Gray,
                Size = new Size(400, 20),
                Location = new Point(70, 450), // Within bounds
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            rightPanel.Controls.Add(lblRegister);

            // Add hover effects
            AddHoverEffects();

            // Set focus to username field
            txtUsername.Focus();

            // Set placeholder text
            SetPlaceholderText();
        }

        private void AddHoverEffects()
        {
            // Login button hover
            btnLogin.MouseEnter += (s, e) => btnLogin.BackColor = Color.FromArgb(100, 149, 237); // Lighter steelblue
            btnLogin.MouseLeave += (s, e) => btnLogin.BackColor = color4; // Steelblue

            // Cancel button hover
            btnCancel.MouseEnter += (s, e) =>
            {
                btnCancel.BackColor = color5; // Frostine
                btnCancel.ForeColor = color2; // Steelblue
                btnCancel.FlatAppearance.BorderColor = color2; // Steelblue
            };
            btnCancel.MouseLeave += (s, e) =>
            {
                btnCancel.BackColor = Color.White;
                btnCancel.ForeColor = color3; // Lavender Gray
                btnCancel.FlatAppearance.BorderColor = color3; // Lavender Gray
            };

            // Forgot password hover
            lblForgotPassword.MouseEnter += (s, e) =>
            {
                lblForgotPassword.ForeColor = Color.FromArgb(100, 149, 237); // Lighter steelblue
                lblForgotPassword.Font = new Font("Segoe UI", 9, FontStyle.Underline | FontStyle.Bold);
            };
            lblForgotPassword.MouseLeave += (s, e) =>
            {
                lblForgotPassword.ForeColor = color4; // Steelblue
                lblForgotPassword.Font = new Font("Segoe UI", 9, FontStyle.Underline);
            };

            // TextBox panel hover effects
            txtUsername.Enter += (s, e) =>
            {
                if (txtUsername.Parent is Panel panel)
                {
                    panel.BackColor = Color.White;
                    panel.BorderColor = color4; // Steelblue
                }
            };
            txtUsername.Leave += (s, e) =>
            {
                if (txtUsername.Parent is Panel panel)
                {
                    panel.BackColor = color5; // Frostine
                    panel.BorderColor = Color.Gray;
                }
            };

            txtPassword.Enter += (s, e) =>
            {
                if (txtPassword.Parent is Panel panel)
                {
                    panel.BackColor = Color.White;
                    panel.BorderColor = color4; // Steelblue
                }
            };
            txtPassword.Leave += (s, e) =>
            {
                if (txtPassword.Parent is Panel panel)
                {
                    panel.BackColor = color5; // Frostine
                    panel.BorderColor = Color.Gray;
                }
            };
        }

        private void SetPlaceholderText()
        {
            // Set initial placeholder text
            txtUsername.Text = "Enter your username";
            txtUsername.ForeColor = Color.Gray;

            txtPassword.Text = "Enter your password";
            txtPassword.ForeColor = Color.Gray;
            txtPassword.PasswordChar = '\0';

            // Username placeholder behavior
            txtUsername.Enter += (s, e) =>
            {
                if (txtUsername.Text == "Enter your username")
                {
                    txtUsername.Text = "";
                    txtUsername.ForeColor = Color.Black;
                }
            };

            txtUsername.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text))
                {
                    txtUsername.Text = "Enter your username";
                    txtUsername.ForeColor = Color.Gray;
                }
            };

            // Password placeholder behavior
            txtPassword.Enter += (s, e) =>
            {
                if (txtPassword.Text == "Enter your password")
                {
                    txtPassword.Text = "";
                    txtPassword.ForeColor = Color.Black;
                    txtPassword.PasswordChar = '●';
                }
            };

            txtPassword.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    txtPassword.Text = "Enter your password";
                    txtPassword.ForeColor = Color.Gray;
                    txtPassword.PasswordChar = '\0';
                }
            };
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Check if placeholder text is still there
            if (username == "Enter your username" || string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Please enter your username", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (password == "Enter your password" || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter your password", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                btnLogin.Text = "LOGGING IN...";
                btnLogin.Enabled = false;
                Application.DoEvents();

                // For testing without database (remove when database is ready)
                if (username == "admin" && password == "admin123")
                {
                    MessageBox.Show("Welcome back, System Administrator!\nRole: Admin",
                        "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open main form
                    this.Hide();
                    MainForm mainForm = new MainForm("System Administrator", "Admin");
                    mainForm.Show();
                    return;
                }

                DatabaseConnection db = new DatabaseConnection();
                string query = $"SELECT FullName, Role FROM Users WHERE Username = '{username}' AND Password = '{password}'";
                DataTable result = db.ExecuteQuery(query);

                if (result.Rows.Count > 0)
                {
                    string fullName = result.Rows[0]["FullName"].ToString() ?? "User";
                    string role = result.Rows[0]["Role"].ToString() ?? "User";

                    MessageBox.Show($"Welcome back, {fullName}!\nRole: {role}",
                        "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Open main form
                    this.Hide();
                    MainForm mainForm = new MainForm(fullName, role);
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password", "Login Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Text = "SIGN IN";
                btnLogin.Enabled = true;
            }
        }

        // Keyboard shortcuts
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter)
            {
                BtnLogin_Click(null, EventArgs.Empty);
                return true;
            }
            else if (keyData == Keys.Escape)
            {
                Application.Exit();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
    }

    // Custom Panel class for border color control
    public class Panel : System.Windows.Forms.Panel
    {
        private Color borderColor = Color.Gray;

        public Color BorderColor
        {
            get { return borderColor; }
            set { borderColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle,
                borderColor, 1, ButtonBorderStyle.Solid,
                borderColor, 1, ButtonBorderStyle.Solid,
                borderColor, 1, ButtonBorderStyle.Solid,
                borderColor, 1, ButtonBorderStyle.Solid);
        }
    }
}