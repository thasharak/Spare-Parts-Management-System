using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using OfficeOpenXml;

namespace SparePartsManagementSystem
{
    public class SparePartsForm : Form
    {
        private Panel header;
        private Panel content;
        private Button btnClose;
        private Button btnBack;

        // Input Controls
        private TextBox txtPartName;
        private ComboBox cmbCategory;
        private TextBox txtQuantity;
        private TextBox txtUnitPrice;
        private TextBox txtSearch;

        // Buttons
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnSearch;
        private Button btnExportCSV;

        // DataGridView
        private DataGridView dgvSpareParts;

        // Database
        private DatabaseConnection db;

        // Selected Part ID
        private int selectedPartID = -1;

        // Maximum quantity limit
        private const int MAX_QUANTITY = 200;

        // Variables for form dragging
        private bool isDragging = false;
        private Point dragStartPoint;

        // Color palette matching MainForm
        private readonly Color vistaBlue = Color.FromArgb(0, 123, 167);   // #0E0929 (Dark Blue)
        private readonly Color blueOxford = Color.FromArgb(234, 224, 200); // #EAE0C8 (Beige)

        public SparePartsForm()
        {
            db = new DatabaseConnection();
            InitializeComponent();
            LoadSparePartsData();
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
                Text = "Spare Parts Management",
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
                Size = new Size(400, 350),
                BackColor = Color.White
            };
            inputPanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblInputTitle = new Label
            {
                Text = "Part Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Part Name
            Label lblPartName = new Label
            {
                Text = "Part Name:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 55),
                AutoSize = true
            };

            txtPartName = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 75),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Category
            Label lblCategory = new Label
            {
                Text = "Category:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 110),
                AutoSize = true
            };

            cmbCategory = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 130),
                Size = new Size(360, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbCategory.Items.AddRange(new string[] { "Engine", "Brake", "Electrical", "Transmission", "Suspension", "Other" });

            // Quantity
            Label lblQuantity = new Label
            {
                Text = "Quantity (Max: 200):",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 165),
                AutoSize = true
            };

            txtQuantity = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 185),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Unit Price
            Label lblUnitPrice = new Label
            {
                Text = "Unit Price (Rs.):",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 220),
                AutoSize = true
            };

            txtUnitPrice = new TextBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 240),
                Size = new Size(360, 25),
                BackColor = Color.White
            };

            // Buttons - using vista blue for consistency
            btnAdd = CreateActionButton("Add", Color.FromArgb(30, 50, 120), 15, 285); // Dark blue variant
            btnUpdate = CreateActionButton("Update", Color.FromArgb(50, 70, 140), 100, 285); // Medium blue variant
            btnDelete = CreateActionButton("Delete", Color.FromArgb(211, 47, 47), 185, 285); // Red for delete
            btnClear = CreateActionButton("Clear", Color.FromArgb(100, 100, 120), 270, 285); // Gray-blue variant

            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            //export section
            btnExportCSV = CreateActionButton("Export CSV", Color.FromArgb(50, 70, 140), 300, 285);
            btnExportCSV.Click += BtnExportCSV_Click;

            inputPanel.Controls.AddRange(new Control[]
            {
                lblInputTitle, lblPartName, txtPartName,
                lblCategory, cmbCategory, lblQuantity, txtQuantity,
                lblUnitPrice, txtUnitPrice,
                btnAdd, btnUpdate, btnDelete, btnClear,
                btnExportCSV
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
                Text = "Search Parts:",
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

            dgvSpareParts = new DataGridView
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

            dgvSpareParts.ColumnHeadersDefaultCellStyle.BackColor = vistaBlue; // Changed to match header
            dgvSpareParts.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvSpareParts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvSpareParts.EnableHeadersVisualStyles = false;

            dgvSpareParts.CellClick += DgvSpareParts_CellClick;

            gridPanel.Controls.Add(dgvSpareParts);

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
        private void LoadSparePartsData()
        {
            try
            {
                string query = "SELECT PartID, PartName, Category, Quantity, UnitPrice FROM SpareParts";
                DataTable dt = db.ExecuteQuery(query);
                dgvSpareParts.DataSource = dt;

                if (dgvSpareParts.Columns.Count > 0)
                {
                    dgvSpareParts.Columns["PartID"].HeaderText = "ID";
                    dgvSpareParts.Columns["PartName"].HeaderText = "Part Name";
                    dgvSpareParts.Columns["Category"].HeaderText = "Category";
                    dgvSpareParts.Columns["Quantity"].HeaderText = "Stock";
                    dgvSpareParts.Columns["UnitPrice"].HeaderText = "Price (Rs.)";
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
                // Validation
                if (string.IsNullOrWhiteSpace(txtPartName.Text))
                {
                    MessageBox.Show("Please enter part name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPartName.Focus();
                    return;
                }

                if (cmbCategory.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCategory.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    MessageBox.Show("Please enter quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Please enter a valid quantity (0 or positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                // Check maximum limit
                if (quantity > MAX_QUANTITY)
                {
                    MessageBox.Show($"Quantity cannot exceed {MAX_QUANTITY} units.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUnitPrice.Text))
                {
                    MessageBox.Show("Please enter unit price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUnitPrice.Focus();
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) || unitPrice < 0)
                {
                    MessageBox.Show("Please enter a valid unit price (0 or positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUnitPrice.Focus();
                    return;
                }

                // Insert into database
                string query = $"INSERT INTO SpareParts (PartName, Category, Quantity, UnitPrice) " +
                               $"VALUES ('{txtPartName.Text.Trim()}', '{cmbCategory.SelectedItem}', {quantity}, {unitPrice})";

                int result = db.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Spare part added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSparePartsData();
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
                if (selectedPartID == -1)
                {
                    MessageBox.Show("Please select a spare part from the list to update.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validation
                if (string.IsNullOrWhiteSpace(txtPartName.Text))
                {
                    MessageBox.Show("Please enter part name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPartName.Focus();
                    return;
                }

                if (cmbCategory.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbCategory.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtQuantity.Text))
                {
                    MessageBox.Show("Please enter quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
                {
                    MessageBox.Show("Please enter a valid quantity (0 or positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                // Check maximum limit
                if (quantity > MAX_QUANTITY)
                {
                    MessageBox.Show($"Quantity cannot exceed {MAX_QUANTITY} units.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtUnitPrice.Text))
                {
                    MessageBox.Show("Please enter unit price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUnitPrice.Focus();
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) || unitPrice < 0)
                {
                    MessageBox.Show("Please enter a valid unit price (0 or positive number).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtUnitPrice.Focus();
                    return;
                }

                // Update database
                string query = $"UPDATE SpareParts SET PartName='{txtPartName.Text.Trim()}', " +
                               $"Category='{cmbCategory.SelectedItem}', Quantity={quantity}, UnitPrice={unitPrice} " +
                               $"WHERE PartID={selectedPartID}";

                int result = db.ExecuteNonQuery(query);

                if (result > 0)
                {
                    MessageBox.Show("Spare part updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSparePartsData();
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
                if (selectedPartID == -1)
                {
                    MessageBox.Show("Please select a spare part from the list to delete.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show("Are you sure you want to delete this spare part?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    string query = $"DELETE FROM SpareParts WHERE PartID={selectedPartID}";
                    int rowsAffected = db.ExecuteNonQuery(query);

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Spare part deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadSparePartsData();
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
                    LoadSparePartsData();
                    return;
                }

                string query = $"SELECT PartID, PartName, Category, Quantity, UnitPrice FROM SpareParts " +
                               $"WHERE PartName LIKE '%{txtSearch.Text.Trim()}%' OR Category LIKE '%{txtSearch.Text.Trim()}%'";

                DataTable dt = db.ExecuteQuery(query);
                dgvSpareParts.DataSource = dt;

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("No matching spare parts found.", "Search Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvSpareParts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvSpareParts.Rows[e.RowIndex];

                    selectedPartID = Convert.ToInt32(row.Cells["PartID"].Value);
                    txtPartName.Text = row.Cells["PartName"].Value.ToString();
                    cmbCategory.SelectedItem = row.Cells["Category"].Value.ToString();
                    txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
                    txtUnitPrice.Text = row.Cells["UnitPrice"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            selectedPartID = -1;
            txtPartName.Clear();
            cmbCategory.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            txtSearch.Clear();
            txtPartName.Focus();
        }

        // Export method - Updated for Excel format
        private void BtnExportCSV_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "Excel Files (*.xlsx)|*.xlsx|CSV Files (*.csv)|*.csv";
                saveDialog.FileName = "SpareParts_Export.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    // Check the selected file extension
                    if (saveDialog.FileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
                    {
                        // Export to Excel using EPPlus (you need to add the EPPlus NuGet package)
                        ExportToExcel(saveDialog.FileName);
                    }
                    else
                    {
                        // Export to CSV (original functionality)
                        ExportToCSV(saveDialog.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToExcel(string filePath)
        {
            try
            {
                // Check if EPPlus is available
                try
                {
                    // This requires EPPlus NuGet package
                    using (var package = new OfficeOpenXml.ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add("SpareParts");

                        // Add headers
                        worksheet.Cells[1, 1].Value = "PartID";
                        worksheet.Cells[1, 2].Value = "Part Name";
                        worksheet.Cells[1, 3].Value = "Category";
                        worksheet.Cells[1, 4].Value = "Stock";
                        worksheet.Cells[1, 5].Value = "Price (Rs.)";

                        // Style the header
                        using (var range = worksheet.Cells[1, 1, 1, 5])
                        {
                            range.Style.Font.Bold = true;
                            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                            range.Style.Fill.BackgroundColor.SetColor(Color.FromArgb(0, 123, 167));
                            range.Style.Font.Color.SetColor(Color.White);
                        }

                        // Add data
                        int row = 2;
                        foreach (DataGridViewRow dgvRow in dgvSpareParts.Rows)
                        {
                            if (dgvRow.IsNewRow) continue;

                            worksheet.Cells[row, 1].Value = dgvRow.Cells["PartID"].Value;
                            worksheet.Cells[row, 2].Value = dgvRow.Cells["PartName"].Value;
                            worksheet.Cells[row, 3].Value = dgvRow.Cells["Category"].Value;
                            worksheet.Cells[row, 4].Value = dgvRow.Cells["Quantity"].Value;
                            worksheet.Cells[row, 5].Value = dgvRow.Cells["UnitPrice"].Value;
                            row++;
                        }

                        // Auto-fit columns
                        worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                        // Save the file
                        package.SaveAs(new System.IO.FileInfo(filePath));
                    }

                    MessageBox.Show("Data exported to Excel successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (System.IO.FileNotFoundException)
                {
                    // EPPlus not available, fall back to CSV
                    MessageBox.Show("Excel export requires EPPlus library. Exporting as CSV instead.",
                        "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ExportToCSV(filePath.Replace(".xlsx", ".csv"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to Excel: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            try
            {
                
                string csv = "PartID,PartName,Category,Quantity,UnitPrice\n";

                foreach (DataGridViewRow row in dgvSpareParts.Rows)
                {
                    if (row.IsNewRow) continue;

                    csv += $"{row.Cells["PartID"].Value}," +
                           $"{row.Cells["PartName"].Value}," +
                           $"{row.Cells["Category"].Value}," +
                           $"{row.Cells["Quantity"].Value}," +
                           $"{row.Cells["UnitPrice"].Value}\n";
                }

                System.IO.File.WriteAllText(filePath, csv);
                MessageBox.Show("Data exported to CSV successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting to CSV: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
