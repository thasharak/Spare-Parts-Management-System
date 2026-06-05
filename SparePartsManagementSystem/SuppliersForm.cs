using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SparePartsManagementSystem
{
    public class SuppliersForm : Form
    {
        private Panel header;
        private Panel content;
        private Button btnClose;
        private Button btnBack;

        // Input Controls
        private TextBox txtSupplierName;
        private TextBox txtContactNumber;
        private TextBox txtAddress;
        private TextBox txtEmail;
        private TextBox txtSearch;

        // Buttons
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;

        // DataGridView
        private DataGridView dgvSuppliers;

        // Database
        private DatabaseConnection db;

        // Selected Supplier ID
        private int selectedSupplierID = -1;

        // Variables for form dragging
        private bool isDragging = false;
        private Point dragStartPoint;

        // Color palette matching MainForm
        private readonly Color vistaBlue = Color.FromArgb(0, 123, 167);   // #0E0929 (Dark Blue)
        private readonly Color blueOxford = Color.FromArgb(234, 224, 200); // #EAE0C8 (Beige)

        public SuppliersForm()
        {
            db = new DatabaseConnection();
            InitializeComponent();
            LoadSuppliersData();
        }

        private void InitializeComponent()
        {
            // ===== FORM =====
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // ===== HEADER =====
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = vistaBlue // Changed to match MainForm
            };
            header.Paint += Header_Paint;

            // Make header draggable
            header.MouseDown += Header_MouseDown;
            header.MouseMove += Header_MouseMove;
            header.MouseUp += Header_MouseUp;

            Label lblTitle = new Label
            {
                Text = "Supplier Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 15),
                BackColor = Color.Transparent
            };

            btnBack = new Button
            {
                Text = "← Back",
                Size = new Size(80, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btnBack.Click += (s, e) => this.Close();

            btnClose = new Button
            {
                Text = "✕",
                Size = new Size(40, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(211, 47, 47);
            btnClose.Click += (s, e) => this.Close();

            header.Controls.Add(lblTitle);
            header.Controls.Add(btnBack);
            header.Controls.Add(btnClose);

            header.Resize += (s, e) =>
            {
                btnBack.Location = new Point(header.Width - 135, 10);
                btnClose.Location = new Point(header.Width - 45, 10);
            };

            // ===== CONTENT PANEL =====
            content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = blueOxford, // Changed to match MainForm
                Padding = new Padding(20)
            };

            // ===== INPUT SECTION =====
            Panel inputPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(400, 400),
                BackColor = Color.White
            };
            inputPanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblInputTitle = new Label
            {
                Text = "Supplier Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Supplier Name
            Label lblSupplierName = new Label
            {
                Text = "Supplier Name:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 55),
                AutoSize = true
            };

            txtSupplierName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 75),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Contact Number
            Label lblContactNumber = new Label
            {
                Text = "Contact Number:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 110),
                AutoSize = true
            };

            txtContactNumber = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 130),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Address
            Label lblAddress = new Label
            {
                Text = "Address:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 165),
                AutoSize = true
            };

            txtAddress = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 185),
                Size = new Size(360, 60),
                Multiline = true,
                BackColor = Color.White
            };

            // Email
            Label lblEmail = new Label
            {
                Text = "Email:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 255),
                AutoSize = true
            };

            txtEmail = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 275),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Buttons
            btnAdd = CreateActionButton("Add", Color.FromArgb(30, 50, 120), 15, 325); // Dark blue variant
            btnUpdate = CreateActionButton("Update", Color.FromArgb(50, 70, 140), 100, 325); // Medium blue variant
            btnDelete = CreateActionButton("Delete", Color.FromArgb(211, 47, 47), 185, 325); // Red for delete
            btnClear = CreateActionButton("Clear", Color.FromArgb(100, 100, 120), 270, 325); // Gray-blue variant

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            inputPanel.Controls.AddRange(new Control[]
            {
                lblInputTitle, lblSupplierName, txtSupplierName,
                lblContactNumber, txtContactNumber, lblAddress, txtAddress,
                lblEmail, txtEmail,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // ===== SEARCH SECTION =====
            Panel searchPanel = new Panel
            {
                Location = new Point(440, 20),
                Size = new Size(520, 60),
                BackColor = Color.White
            };
            searchPanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblSearch = new Label
            {
                Text = "Search Suppliers:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 10),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 30),
                Size = new Size(380, 25),
                BackColor = Color.White
            };

            btnSearch = CreateActionButton("Search", Color.FromArgb(70, 90, 160), 405, 27); // Blue variant
            btnSearch.Click += BtnSearch_Click;

            searchPanel.Controls.Add(lblSearch);
            searchPanel.Controls.Add(txtSearch);
            searchPanel.Controls.Add(btnSearch);

            // ===== DATAGRIDVIEW SECTION =====
            Panel gridPanel = new Panel
            {
                Location = new Point(440, 90),
                Size = new Size(520, 480),
                BackColor = Color.White
            };
            gridPanel.Paint += (s, e) => DrawCardShadow(s, e);

            dgvSuppliers = new DataGridView
            {
                Location = new Point(10, 10),
                Size = new Size(500, 460),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            dgvSuppliers.ColumnHeadersDefaultCellStyle.BackColor = vistaBlue; // Changed to match header
            dgvSuppliers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSuppliers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvSuppliers.EnableHeadersVisualStyles = false;

            dgvSuppliers.CellClick += DgvSuppliers_CellClick;

            gridPanel.Controls.Add(dgvSuppliers);

            // ===== ADD TO CONTENT =====
            content.Controls.Add(inputPanel);
            content.Controls.Add(searchPanel);
            content.Controls.Add(gridPanel);

            // ===== ADD TO FORM =====
            this.Controls.Add(content);
            this.Controls.Add(header);
        }

        // ===== DRAG FUNCTIONALITY =====
        private void Header_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = new Point(e.X, e.Y);
            }
        }

        private void Header_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point currentScreenPosition = PointToScreen(new Point(e.X, e.Y));
                Location = new Point(currentScreenPosition.X - dragStartPoint.X,
                                     currentScreenPosition.Y - dragStartPoint.Y);
            }
        }

        private void Header_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = false;
            }
        }

        // ===== PAINT EVENTS =====
        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                vistaBlue,   // Dark Blue
                Color.FromArgb(30, 25, 60),   // Slightly lighter dark blue
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }
        }

        private void DrawCardShadow(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(shadowBrush, new Rectangle(3, 3, p.Width, p.Height));
            }
            using (SolidBrush bgBrush = new SolidBrush(Color.White))
            {
                e.Graphics.FillRectangle(bgBrush, new Rectangle(0, 0, p.Width - 3, p.Height - 3));
            }
        }

        // ===== HELPER METHODS =====
        private Button CreateActionButton(string text, Color color, int x, int y)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(75, 35),
                Location = new Point(x, y),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ===== DATABASE OPERATIONS =====
        private void LoadSuppliersData()
        {
            try
            {
                string query = "SELECT SupplierID, SupplierName, ContactNumber, Address, Email FROM Suppliers";
                DataTable dt = db.ExecuteQuery(query);
                dgvSuppliers.DataSource = dt;

                if (dgvSuppliers.Columns.Count > 0)
                {
                    dgvSuppliers.Columns["SupplierID"].HeaderText = "ID";
                    dgvSuppliers.Columns["SupplierName"].HeaderText = "Supplier Name";
                    dgvSuppliers.Columns["ContactNumber"].HeaderText = "Contact";
                    dgvSuppliers.Columns["Address"].HeaderText = "Address";
                    dgvSuppliers.Columns["Email"].HeaderText = "Email";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ===== BUTTON EVENTS =====
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation - Supplier Name
                if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
                {
                    MessageBox.Show("Please enter supplier name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSupplierName.Focus();
                    return;
                }

                // Validate supplier name (only letters and spaces)
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtSupplierName.Text.Trim(), @"^[a-zA-Z\s]+$"))
                {
                    MessageBox.Show("Supplier name should contain only letters and spaces.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSupplierName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
                {
                    MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContactNumber.Focus();
                    return;
                }

                // Validate contact number (10 digits)
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtContactNumber.Text, @"^\d{10}$"))
                {
                    MessageBox.Show("Please enter a valid 10-digit contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContactNumber.Focus();
                    return;
                }

                // Email validation (optional but if provided, must be valid)
                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    if (!IsValidEmail(txtEmail.Text))
                    {
                        MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtEmail.Focus();
                        return;
                    }
                }

                // Insert into database
                string email = string.IsNullOrWhiteSpace(txtEmail.Text) ? "NULL" : $"'{txtEmail.Text.Trim()}'";
                string address = string.IsNullOrWhiteSpace(txtAddress.Text) ? "NULL" : $"'{txtAddress.Text.Trim()}'";

                string query = $"INSERT INTO Suppliers (SupplierName, ContactNumber, Address, Email) " +
                               $"VALUES ('{txtSupplierName.Text.Trim()}', '{txtContactNumber.Text.Trim()}', {address}, {email})";

                int result = db.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Supplier added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSuppliersData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSupplierID == -1)
                {
                    MessageBox.Show("Please select a supplier from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validation - Supplier Name
                if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
                {
                    MessageBox.Show("Please enter supplier name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSupplierName.Focus();
                    return;
                }

                // Validate supplier name (only letters and spaces)
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtSupplierName.Text.Trim(), @"^[a-zA-Z\s]+$"))
                {
                    MessageBox.Show("Supplier name should contain only letters and spaces.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSupplierName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
                {
                    MessageBox.Show("Please enter contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContactNumber.Focus();
                    return;
                }

                // Validate contact number
                if (!System.Text.RegularExpressions.Regex.IsMatch(txtContactNumber.Text, @"^\d{10}$"))
                {
                    MessageBox.Show("Please enter a valid 10-digit contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtContactNumber.Focus();
                    return;
                }

                // Email validation
                if (!string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    if (!IsValidEmail(txtEmail.Text))
                    {
                        MessageBox.Show("Please enter a valid email address.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtEmail.Focus();
                        return;
                    }
                }

                // Update database
                string email = string.IsNullOrWhiteSpace(txtEmail.Text) ? "NULL" : $"'{txtEmail.Text.Trim()}'";
                string address = string.IsNullOrWhiteSpace(txtAddress.Text) ? "NULL" : $"'{txtAddress.Text.Trim()}'";

                string query = $"UPDATE Suppliers SET SupplierName='{txtSupplierName.Text.Trim()}', " +
                               $"ContactNumber='{txtContactNumber.Text.Trim()}', Address={address}, Email={email} " +
                               $"WHERE SupplierID={selectedSupplierID}";

                int result = db.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Supplier updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSuppliersData();
                    ClearFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSupplierID == -1)
                {
                    MessageBox.Show("Please select a supplier from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = $"DELETE FROM Suppliers WHERE SupplierID={selectedSupplierID}";
                    int rowsAffected = db.ExecuteNonQuery(query);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Supplier deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSuppliersData();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    LoadSuppliersData();
                    return;
                }

                string query = $"SELECT SupplierID, SupplierName, ContactNumber, Address, Email FROM Suppliers " +
                               $"WHERE SupplierName LIKE '%{txtSearch.Text.Trim()}%' OR ContactNumber LIKE '%{txtSearch.Text.Trim()}%'";

                DataTable dt = db.ExecuteQuery(query);
                dgvSuppliers.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No matching suppliers found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];

                    selectedSupplierID = Convert.ToInt32(row.Cells["SupplierID"].Value);
                    txtSupplierName.Text = row.Cells["SupplierName"].Value.ToString();
                    txtContactNumber.Text = row.Cells["ContactNumber"].Value.ToString();
                    txtAddress.Text = row.Cells["Address"].Value != DBNull.Value ? row.Cells["Address"].Value.ToString() : "";
                    txtEmail.Text = row.Cells["Email"].Value != DBNull.Value ? row.Cells["Email"].Value.ToString() : "";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedSupplierID = -1;
            txtSupplierName.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();
            txtEmail.Clear();
            txtSearch.Clear();
            txtSupplierName.Focus();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}
