using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SparePartsManagementSystem
{
    public class BillingForm : Form
    {
        private Panel header;
        private Panel content;
        private Button btnClose;
        private Button btnBack;

        // Purchase Controls
        private ComboBox cmbSupplier;
        private ComboBox cmbSparePart;
        private TextBox txtQuantity;
        private TextBox txtUnitPrice;
        private Label lblItemTotal;
        private Label lblSubtotal;
        private Label lblFinalTotal;

        // Buttons
        private Button btnAddToInvoice;
        private Button btnRemoveItem;
        private Button btnGenerateInvoice;
        private Button btnClear;
        private Button btnViewInvoices;

        // DataGridView for Purchase Items
        private DataGridView dgvPurchaseItems;

        // Calculator Panel and Controls
        private Panel calculatorPanel;
        private TextBox txtCalculatorDisplay;
        private string calculatorOperation = "";
        private double calculatorValue = 0;
        private bool operationPressed = false;

        // Database
        private DatabaseConnection db;

        // Purchase Data
        private DataTable purchaseItems;
        private int currentInvoiceID = -1;

        // Variables for form dragging
        private bool isDragging = false;
        private Point dragStartPoint;

        // Color palette matching MainForm
        private readonly Color vistaBlue = Color.FromArgb(0, 123, 167);   // #0E0929 (Dark Blue)
        private readonly Color blueOxford = Color.FromArgb(234, 224, 200); // #EAE0C8 (Beige)

        public BillingForm()
        {
            db = new DatabaseConnection();
            InitializePurchaseItemsTable();
            InitializeComponent();
            LoadSuppliersComboBox();
            LoadSparePartsComboBox();
        }

        private void InitializePurchaseItemsTable()
        {
            purchaseItems = new DataTable();
            purchaseItems.Columns.Add("PartID", typeof(int));
            purchaseItems.Columns.Add("PartName", typeof(string));
            purchaseItems.Columns.Add("Quantity", typeof(int));
            purchaseItems.Columns.Add("UnitPrice", typeof(decimal));
            purchaseItems.Columns.Add("ItemTotal", typeof(decimal));
        }

        private void InitializeComponent()
        {
            // ===== FORM =====
            this.Size = new Size(1200, 700);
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
                Text = "Supplier Purchase Invoice",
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

            // ===== PURCHASE INPUT SECTION =====
            Panel purchasePanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(400, 400),
                BackColor = Color.White
            };
            purchasePanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblPurchaseTitle = new Label
            {
                Text = "Purchase Details",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Supplier Selection
            Label lblSupplier = new Label
            {
                Text = "Select Supplier:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 55),
                AutoSize = true
            };

            cmbSupplier = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 75),
                Size = new Size(360, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };

            // Spare Part Selection
            Label lblSparePart = new Label
            {
                Text = "Select Item:",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 110),
                AutoSize = true
            };

            cmbSparePart = new ComboBox
            {
                Font = new Font("Segoe UI", 10),
                Location = new Point(15, 130),
                Size = new Size(360, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };

            // Quantity
            Label lblQuantity = new Label
            {
                Text = "Quantity Purchased:",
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
            txtQuantity.TextChanged += CalculateItemTotal;

            // Unit Price
            Label lblUnitPrice = new Label
            {
                Text = "Purchase Price per Unit (Rs.):",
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
            txtUnitPrice.TextChanged += CalculateItemTotal;

            // Item Total
            Label lblItemTotalLabel = new Label
            {
                Text = "Item Total (Rs.):",
                Font = new Font("Segoe UI", 9),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 275),
                AutoSize = true
            };

            lblItemTotal = new Label
            {
                Text = "0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 50, 120), // Dark blue variant
                Location = new Point(15, 295),
                AutoSize = true
            };

            // Buttons
            btnAddToInvoice = CreateActionButton("Add Item", Color.FromArgb(30, 50, 120), 15, 340); // Dark blue
            btnRemoveItem = CreateActionButton("Remove", Color.FromArgb(211, 47, 47), 110, 340); // Red for remove
            btnClear = CreateActionButton("Clear", Color.FromArgb(100, 100, 120), 205, 340); // Gray-blue

            btnAddToInvoice.Click += BtnAddToInvoice_Click;
            btnRemoveItem.Click += BtnRemoveItem_Click;
            btnClear.Click += BtnClear_Click;

            purchasePanel.Controls.AddRange(new Control[]
            {
                lblPurchaseTitle, lblSupplier, cmbSupplier, lblSparePart, cmbSparePart,
                lblQuantity, txtQuantity, lblUnitPrice, txtUnitPrice,
                lblItemTotalLabel, lblItemTotal,
                btnAddToInvoice, btnRemoveItem, btnClear
            });

            // ===== PURCHASE ITEMS DATAGRIDVIEW =====
            Panel gridPanel = new Panel
            {
                Location = new Point(440, 20),
                Size = new Size(450, 400),
                BackColor = Color.White
            };
            gridPanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblPurchaseItems = new Label
            {
                Text = "Items in This Purchase",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            dgvPurchaseItems = new DataGridView
            {
                Location = new Point(10, 50),
                Size = new Size(430, 340),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9),
                DataSource = purchaseItems
            };

            dgvPurchaseItems.ColumnHeadersDefaultCellStyle.BackColor = vistaBlue; // Changed to match header
            dgvPurchaseItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvPurchaseItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvPurchaseItems.EnableHeadersVisualStyles = false;

            gridPanel.Controls.Add(lblPurchaseItems);
            gridPanel.Controls.Add(dgvPurchaseItems);

            // ===== CALCULATOR =====
            calculatorPanel = CreateCalculator();
            calculatorPanel.Location = new Point(910, 20);

            // ===== INVOICE SUMMARY =====
            Panel summaryPanel = new Panel
            {
                Location = new Point(20, 440),
                Size = new Size(870, 170),
                BackColor = Color.White
            };
            summaryPanel.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblSummaryTitle = new Label
            {
                Text = "Payment Summary",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            // Summary Labels
            Label lblSubtotalLabel = new Label
            {
                Text = "Total Amount to Pay Supplier:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(300, 60),
                AutoSize = true
            };

            lblSubtotal = new Label
            {
                Text = "Rs. 0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(580, 60),
                AutoSize = true
            };

            Label lblFinalTotalLabel = new Label
            {
                Text = "Total Payable:",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(300, 95),
                AutoSize = true
            };

            lblFinalTotal = new Label
            {
                Text = "Rs. 0.00",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(211, 47, 47), // Red for total
                Location = new Point(580, 93),
                AutoSize = true
            };

            // Action Buttons - ONLY Generate Invoice button remains
            btnGenerateInvoice = CreateActionButton("Generate Invoice", Color.FromArgb(50, 70, 140), 15, 110); // Medium blue
            btnGenerateInvoice.Size = new Size(140, 40);
            btnGenerateInvoice.Click += BtnGenerateInvoice_Click;

            // REMOVED: btnViewInvoices button creation and event handler

            summaryPanel.Controls.AddRange(new Control[]
            {
                lblSummaryTitle, lblSubtotalLabel, lblSubtotal,
                lblFinalTotalLabel, lblFinalTotal,
                btnGenerateInvoice  // Only this button remains
            });

            // ===== ADD TO CONTENT =====
            content.Controls.Add(purchasePanel);
            content.Controls.Add(gridPanel);
            content.Controls.Add(calculatorPanel);
            content.Controls.Add(summaryPanel);

            // ===== ADD TO FORM =====
            this.Controls.Add(content);
            this.Controls.Add(header);
        }

        // ===== CALCULATOR CREATION =====
        private Panel CreateCalculator()
        {
            Panel calc = new Panel
            {
                Size = new Size(260, 390),
                BackColor = Color.White
            };
            calc.Paint += (s, e) => DrawCardShadow(s, e);

            Label lblCalcTitle = new Label
            {
                Text = "Calculator",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = vistaBlue, // Changed to match header
                Location = new Point(15, 15),
                AutoSize = true
            };

            txtCalculatorDisplay = new TextBox
            {
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(15, 45),
                Size = new Size(230, 35),
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                Text = "0",
                BackColor = Color.White
            };

            calc.Controls.Add(lblCalcTitle);
            calc.Controls.Add(txtCalculatorDisplay);

            // Calculator Buttons Layout
            string[,] buttons = {
                { "⌫", "CE", "C", "±" },
                { "7", "8", "9", "+" },
                { "4", "5", "6", "-" },
                { "1", "2", "3", "*" },
                { "0", ".", "=", "/" }
            };

            int startY = 90;
            int buttonSize = 50;
            int spacing = 5;

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 4; col++)
                {
                    Button btn = new Button
                    {
                        Text = buttons[row, col],
                        Size = new Size(buttonSize, buttonSize),
                        Location = new Point(15 + col * (buttonSize + spacing), startY + row * (buttonSize + spacing)),
                        Font = new Font("Segoe UI", 12, FontStyle.Bold),
                        FlatStyle = FlatStyle.Flat,
                        Cursor = Cursors.Hand
                    };

                    // Color scheme - updated to match theme
                    if (buttons[row, col] == "=")
                    {
                        btn.BackColor = Color.FromArgb(50, 70, 140); // Medium blue
                        btn.ForeColor = Color.White;
                    }
                    else if ("+-*/".Contains(buttons[row, col]))
                    {
                        btn.BackColor = Color.FromArgb(70, 90, 160); // Blue variant
                        btn.ForeColor = Color.White;
                    }
                    else if (buttons[row, col] == "CE" || buttons[row, col] == "C" || buttons[row, col] == "⌫")
                    {
                        btn.BackColor = Color.FromArgb(211, 47, 47); // Red for clear
                        btn.ForeColor = Color.White;
                    }
                    else
                    {
                        btn.BackColor = Color.FromArgb(240, 240, 240); // Light gray
                        btn.ForeColor = vistaBlue; // Dark blue text
                    }

                    btn.FlatAppearance.BorderSize = 0;
                    btn.Click += CalculatorButton_Click;
                    calc.Controls.Add(btn);
                }
            }

            return calc;
        }

        // ===== CALCULATOR LOGIC =====
        private void CalculatorButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string buttonText = btn.Text;

            if (buttonText == "C" || buttonText == "CE")
            {
                txtCalculatorDisplay.Text = "0";
                calculatorValue = 0;
                calculatorOperation = "";
            }
            else if (buttonText == "⌫")
            {
                if (txtCalculatorDisplay.Text.Length > 1)
                    txtCalculatorDisplay.Text = txtCalculatorDisplay.Text.Substring(0, txtCalculatorDisplay.Text.Length - 1);
                else
                    txtCalculatorDisplay.Text = "0";
            }
            else if (buttonText == "±")
            {
                if (double.TryParse(txtCalculatorDisplay.Text, out double val))
                {
                    txtCalculatorDisplay.Text = (-val).ToString();
                }
            }
            else if (buttonText == "+" || buttonText == "-" || buttonText == "*" || buttonText == "/")
            {
                calculatorValue = double.Parse(txtCalculatorDisplay.Text);
                calculatorOperation = buttonText;
                operationPressed = true;
            }
            else if (buttonText == "=")
            {
                if (!string.IsNullOrEmpty(calculatorOperation))
                {
                    double secondValue = double.Parse(txtCalculatorDisplay.Text);
                    double result = 0;

                    switch (calculatorOperation)
                    {
                        case "+": result = calculatorValue + secondValue; break;
                        case "-": result = calculatorValue - secondValue; break;
                        case "*": result = calculatorValue * secondValue; break;
                        case "/":
                            if (secondValue != 0)
                                result = calculatorValue / secondValue;
                            else
                            {
                                MessageBox.Show("Cannot divide by zero!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                txtCalculatorDisplay.Text = "0";
                                return;
                            }
                            break;
                    }

                    txtCalculatorDisplay.Text = result.ToString();
                    calculatorOperation = "";
                }
            }
            else // Numbers and decimal point
            {
                if (operationPressed || txtCalculatorDisplay.Text == "0")
                {
                    txtCalculatorDisplay.Text = buttonText;
                    operationPressed = false;
                }
                else
                {
                    if (buttonText == "." && txtCalculatorDisplay.Text.Contains("."))
                        return;
                    txtCalculatorDisplay.Text += buttonText;
                }
            }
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
                Size = new Size(85, 35),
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
        private void LoadSuppliersComboBox()
        {
            try
            {
                string query = "SELECT SupplierID, SupplierName FROM Suppliers";
                DataTable dt = db.ExecuteQuery(query);

                cmbSupplier.DataSource = dt;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadSparePartsComboBox()
        {
            try
            {
                string query = "SELECT PartID, PartName FROM SpareParts";
                DataTable dt = db.ExecuteQuery(query);

                cmbSparePart.DataSource = dt;
                cmbSparePart.DisplayMember = "PartName";
                cmbSparePart.ValueMember = "PartID";
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateItemTotal(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtUnitPrice.Text, out decimal price) &&
                int.TryParse(txtQuantity.Text, out int qty))
            {
                decimal total = price * qty;
                lblItemTotal.Text = total.ToString("N2");
            }
            else
            {
                lblItemTotal.Text = "0.00";
            }
        }

        private void CalculateTotals()
        {
            decimal subtotal = 0;

            foreach (DataRow row in purchaseItems.Rows)
            {
                subtotal += Convert.ToDecimal(row["ItemTotal"]);
            }

            lblSubtotal.Text = "Rs. " + subtotal.ToString("N2");
            lblFinalTotal.Text = "Rs. " + subtotal.ToString("N2");
        }

        // ===== BUTTON EVENTS =====
        private void BtnAddToInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSupplier.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbSparePart.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a spare part.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text, out decimal unitPrice) || unitPrice <= 0)
                {
                    MessageBox.Show("Please enter a valid unit price.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DataRowView selectedPart = (DataRowView)cmbSparePart.SelectedItem;
                int partID = Convert.ToInt32(selectedPart["PartID"]);
                string partName = selectedPart["PartName"].ToString();

                // ===== ADDED VALIDATION: Check current stock against MAX_QUANTITY limit =====
                const int MAX_QUANTITY = 200; // Same as in SparePartsForm

                // Get current stock for this part
                string getCurrentStockQuery = $"SELECT Quantity FROM SpareParts WHERE PartID = {partID}";
                object currentStockResult = db.ExecuteScalar(getCurrentStockQuery);

                if (currentStockResult != null)
                {
                    int currentStock = Convert.ToInt32(currentStockResult);
                    int totalAfterPurchase = currentStock + quantity;

                    if (totalAfterPurchase > MAX_QUANTITY)
                    {
                        int maximumAllowedPurchase = MAX_QUANTITY - currentStock;
                        MessageBox.Show($"Cannot purchase {quantity} units of '{partName}'. " +
                                      $"Current stock is {currentStock}. " +
                                      $"Maximum allowed purchase is {maximumAllowedPurchase} units to stay within the {MAX_QUANTITY} limit.",
                                      "Stock Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                // ===== END OF ADDED VALIDATION =====

                decimal itemTotal = unitPrice * quantity;

                // Check if item already exists
                bool itemExists = false;
                foreach (DataRow row in purchaseItems.Rows)
                {
                    if (Convert.ToInt32(row["PartID"]) == partID)
                    {
                        // ===== ADDED VALIDATION: Also check when updating existing item quantity =====
                        int existingQuantity = Convert.ToInt32(row["Quantity"]);
                        int newTotalQuantity = existingQuantity + quantity;

                        // Get current stock again for the updated total
                        object currentStockResult2 = db.ExecuteScalar(getCurrentStockQuery);
                        if (currentStockResult2 != null)
                        {
                            int currentStock = Convert.ToInt32(currentStockResult2);
                            int totalAfterUpdate = currentStock + newTotalQuantity;

                            if (totalAfterUpdate > MAX_QUANTITY)
                            {
                                int maximumAllowedPurchase = MAX_QUANTITY - currentStock;
                                MessageBox.Show($"Cannot add {quantity} more units of '{partName}'. " +
                                              $"Current stock is {currentStock}. " +
                                              $"Maximum allowed purchase is {maximumAllowedPurchase} units to stay within the {MAX_QUANTITY} limit.",
                                              "Stock Limit Exceeded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                        // ===== END OF ADDED VALIDATION =====

                        row["Quantity"] = newTotalQuantity;
                        row["ItemTotal"] = Convert.ToDecimal(row["ItemTotal"]) + itemTotal;
                        itemExists = true;
                        break;
                    }
                }

                if (!itemExists)
                {
                    purchaseItems.Rows.Add(partID, partName, quantity, unitPrice, itemTotal);
                }

                CalculateTotals();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvPurchaseItems.SelectedRows.Count > 0)
                {
                    int rowIndex = dgvPurchaseItems.SelectedRows[0].Index;
                    purchaseItems.Rows.RemoveAt(rowIndex);
                    CalculateTotals();
                }
                else
                {
                    MessageBox.Show("Please select an item to remove.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            purchaseItems.Clear();
            ClearInputs();
            cmbSupplier.SelectedIndex = -1;
            CalculateTotals();
        }

        private void BtnGenerateInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSupplier.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a supplier.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (purchaseItems.Rows.Count == 0)
                {
                    MessageBox.Show("Please add items to the invoice.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int supplierID = Convert.ToInt32(cmbSupplier.SelectedValue);
                decimal totalAmount = decimal.Parse(lblFinalTotal.Text.Replace("Rs. ", "").Replace(",", ""));

                // Insert purchase invoice into SupplierInvoices table
                string invoiceQuery = $"INSERT INTO SupplierInvoices (SupplierID, InvoiceDate, TotalAmount) " +
                                     $"VALUES ({supplierID}, NOW(), {totalAmount})";
                db.ExecuteNonQuery(invoiceQuery);

                // Get the last inserted InvoiceID
                string getIDQuery = "SELECT LAST_INSERT_ID()";
                object result = db.ExecuteScalar(getIDQuery);
                currentInvoiceID = Convert.ToInt32(result);

                // Insert invoice items and update inventory (ADD stock)
                foreach (DataRow row in purchaseItems.Rows)
                {
                    int partID = Convert.ToInt32(row["PartID"]);
                    int quantity = Convert.ToInt32(row["Quantity"]);
                    decimal unitPrice = Convert.ToDecimal(row["UnitPrice"]);
                    decimal itemTotal = Convert.ToDecimal(row["ItemTotal"]);

                    // Insert into InvoiceItems
                    string itemQuery = $"INSERT INTO InvoiceItems (InvoiceID, PartID, Quantity, UnitPrice, ItemTotal) " +
                                     $"VALUES ({currentInvoiceID}, {partID}, {quantity}, {unitPrice}, {itemTotal})";
                    db.ExecuteNonQuery(itemQuery);

                    // Update inventory - ADD stock (because we're buying FROM supplier)
                    string updateQuery = $"UPDATE SpareParts SET Quantity = Quantity + {quantity} WHERE PartID = {partID}";
                    db.ExecuteNonQuery(updateQuery);
                }

                MessageBox.Show($"Purchase Invoice generated successfully!\nInvoice ID: {currentInvoiceID}\nAmount to Pay Supplier: Rs. {totalAmount:N2}",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear invoice
                purchaseItems.Clear();
                ClearInputs();
                cmbSupplier.SelectedIndex = -1;
                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            cmbSparePart.SelectedIndex = -1;
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            lblItemTotal.Text = "0.00";
        }
    }
}