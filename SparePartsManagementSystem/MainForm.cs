using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic;

namespace SparePartsManagementSystem
{
    public class MainForm : Form
    {
        private Panel sidebar;
        private Panel header;
        private Panel content;

        private Button btnDashboard;
        private Button btnSpareParts;
        private Button btnSuppliers;
        private Button btnBilling;
        private Button btnCustomerBilling;
        private Button btnLogout;

        private Button btnClose;
        private Button btnMinimize;

        private string currentUser;
        private string userRole;

        // Dashboard Service
        private DashboardService dashboardService;

        // Variables for form dragging
        private bool isDragging = false;
        private Point dragStartPoint;

        // Color palette from your request
        private readonly Color vistaBlue = Color.FromArgb(0, 123, 167);   // #92ACFF (header and sidebar)
        private readonly Color blueOxford = Color.FromArgb(215, 205, 172);     // #0E0929 (content panel)

        public MainForm(string username, string role)
        {
            currentUser = username;
            userRole = role;
            dashboardService = new DashboardService();
            InitializeComponent();
        }

        public MainForm() : this("Guest", "User") { }

        private void InitializeComponent()
        {
            // ===== FORM =====
            this.Size = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // ===== HEADER =====
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = vistaBlue // Changed to vista blue
            };
            header.Paint += Header_Paint;

            // Make header draggable
            header.MouseDown += Header_MouseDown;
            header.MouseMove += Header_MouseMove;
            header.MouseUp += Header_MouseUp;

            Label lblTitle = new Label
            {
                Text = $"Dashboard - {currentUser} ({userRole})",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 15),
                BackColor = Color.Transparent
            };

            btnMinimize = new Button
            {
                Text = "—",
                Size = new Size(40, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            btnMinimize.FlatAppearance.BorderSize = 0;
            btnMinimize.FlatAppearance.MouseOverBackColor = Color.FromArgb(50, 255, 255, 255);
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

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
            btnClose.Click += (s, e) => Application.Exit();

            header.Controls.Add(lblTitle);
            header.Controls.Add(btnMinimize);
            header.Controls.Add(btnClose);

            header.Resize += (s, e) =>
            {
                btnMinimize.Location = new Point(header.Width - 90, 10);
                btnClose.Location = new Point(header.Width - 45, 10);
            };

            // ===== SIDEBAR =====
            sidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 200,
                BackColor = vistaBlue // Changed to vista blue
            };
            sidebar.Paint += Sidebar_Paint;

            btnDashboard = CreateSidebarButton("Dashboard", 80);
            btnSpareParts = CreateSidebarButton("Spare Parts", 130);
            btnSuppliers = CreateSidebarButton("Suppliers", 180);
            btnBilling = CreateSidebarButton("Billing", 230);
            btnCustomerBilling = CreateSidebarButton("Customer Billing", 280);
            btnLogout = CreateSidebarButton("Logout", 350);

            btnDashboard.Click += (s, e) => ShowDashboard();

            btnSpareParts.Click += (s, e) =>
            {
                this.Hide();  // Hide MainForm
                SparePartsForm spForm = new SparePartsForm();
                spForm.ShowDialog();
                this.Show();  // Show MainForm again when SparePartsForm closes
                ShowDashboard(); // Refresh dashboard data
            };

            btnSuppliers.Click += (s, e) =>
            {
                this.Hide();
                SuppliersForm suppForm = new SuppliersForm();
                suppForm.ShowDialog();
                this.Show();
                ShowDashboard(); // Refresh dashboard data
            };

            btnBilling.Click += (s, e) =>
            {
                this.Hide();
                BillingForm billForm = new BillingForm();
                billForm.ShowDialog();
                this.Show();
                ShowDashboard(); // Refresh dashboard data
            };

            btnCustomerBilling.Click += (s, e) =>
            {
                this.Hide();
                CustomerBillingForm customerBillForm = new CustomerBillingForm();
                customerBillForm.ShowDialog();
                this.Show();
                ShowDashboard(); // Refresh dashboard data
            };
            btnLogout.Click += BtnLogout_Click;

            sidebar.Controls.AddRange(new Control[]
{
    btnDashboard, btnSpareParts, btnSuppliers, btnBilling, btnCustomerBilling, btnLogout
});

            // ===== CONTENT =====
            content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = blueOxford // Changed to blue oxford (dark blue-black)
            };

            // ===== ADD =====
            this.Controls.Add(content);
            this.Controls.Add(header);
            this.Controls.Add(sidebar);

            ShowDashboard();
        }

        // ===== DRAG FUNCTIONALITY METHODS =====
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

        // Gradient for Header - using vista blue variations
        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                vistaBlue,   // Vista Blue
                Color.FromArgb(130, 160, 245),   // Slightly darker vista blue
                LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }
        }

        // Gradient for Sidebar - using vista blue variations
        private void Sidebar_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                vistaBlue,   // Vista Blue
                Color.FromArgb(110, 140, 230),   // Darker vista blue
                LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(brush, panel.ClientRectangle);
            }
        }

        private Button CreateSidebarButton(string text, int top)
        {
            // Icon mapping
            string icon = "";
            switch (text)
            {
                case "Dashboard":
                    icon = "📊 ";
                    break;
                case "Spare Parts":
                    icon = "🔧 ";
                    break;
                case "Suppliers":
                    icon = "🏢 ";
                    break;
                case "Billing":
                    icon = "💰 ";
                    break;
                case "Customer Billing":
                    icon = "🧾 ";
                    break;
                case "Logout":
                    icon = "🚪 ";
                    break;
            }

            Button btn = new Button
            {
                Text = icon + text,
                Size = new Size(180, 40),
                Location = new Point(10, top),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.White, // White text on vista blue background
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(80, 110, 200); // Darker blue for hover
            btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 90, 180); // Even darker blue for click

            return btn;
        }

        // ===== DASHBOARD WITH DYNAMIC CARDS =====
        private void ShowDashboard()
        {
            content.Controls.Clear();

            Label lbl = new Label
            {
                Text = "Overview",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 110, 200), // White text on dark blue-oxford background
                Location = new Point(20, 20),
                AutoSize = true
            };
            content.Controls.Add(lbl);

            try
            {
                // Fetch dynamic data
                int totalParts = dashboardService.GetTotalPartsCount();
                int totalSuppliers = dashboardService.GetTotalSuppliersCount();
                int lowStock = dashboardService.GetLowStockCount();
                decimal todaySales = dashboardService.GetTodaySales();

                // Create cards with dynamic data
                content.Controls.Add(CreateCard("Total Parts", totalParts.ToString(), vistaBlue, 20, 70));
                content.Controls.Add(CreateCard("Suppliers", totalSuppliers.ToString(), Color.FromArgb(110, 140, 230), 240, 70));
                content.Controls.Add(CreateCard("Low Stock", lowStock.ToString(), Color.FromArgb(80, 110, 200), 460, 70));
                content.Controls.Add(CreateCard("Today Sales", "Rs. " + todaySales.ToString("N2"), Color.FromArgb(130, 160, 245), 20, 190));

                // Add sales chart
                content.Controls.Add(CreateSalesChart(240, 190));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Show default cards if error occurs
                content.Controls.Add(CreateCard("Total Parts", "Error", vistaBlue, 20, 70));
                content.Controls.Add(CreateCard("Suppliers", "Error", Color.FromArgb(110, 140, 230), 240, 70));
                content.Controls.Add(CreateCard("Low Stock", "Error", Color.FromArgb(80, 110, 200), 460, 70));
                content.Controls.Add(CreateCard("Today Sales", "Error", Color.FromArgb(130, 160, 245), 20, 190));
            }
        }

        private Panel CreateCard(string title, string value, Color accent, int x, int y)
        {
            Panel card = new Panel
            {
                Size = new Size(200, 90),
                Location = new Point(x, y),
                BackColor = Color.White
            };

            // Add shadow effect
            card.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                // Draw subtle shadow
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(shadowBrush, new Rectangle(3, 3, p.Width, p.Height));
                }
                // Draw white background
                using (SolidBrush bgBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(bgBrush, new Rectangle(0, 0, p.Width - 3, p.Height - 3));
                }
            };

            Panel bar = new Panel
            {
                Size = new Size(6, 90),
                Location = new Point(0, 0),
                BackColor = accent
            };
            bar.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    p.ClientRectangle,
                    accent,
                    ControlPaint.Light(accent, 0.3f),
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, p.ClientRectangle);
                }
            };

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10, FontStyle.Bold), // Changed to Bold
                ForeColor = Color.FromArgb(100, 100, 100), // Gray for card titles
                Location = new Point(20, 15),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50), // Dark gray for card values
                Location = new Point(20, 40),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            card.Controls.Add(bar);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            return card;
        }

        // ===== SALES CHART =====
        private Panel CreateSalesChart(int x, int y)
        {
            Panel chartPanel = new Panel
            {
                Size = new Size(420, 260),
                Location = new Point(x, y),
                BackColor = Color.White
            };

            // Add shadow effect
            chartPanel.Paint += (s, e) =>
            {
                Panel p = s as Panel;
                // Draw subtle shadow
                using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(shadowBrush, new Rectangle(3, 3, p.Width, p.Height));
                }
                // Draw white background
                using (SolidBrush bgBrush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(bgBrush, new Rectangle(0, 0, p.Width - 3, p.Height - 3));
                }
            };

            Label lblChartTitle = new Label
            {
                Text = "Sales Trend (Last 7 Days)",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(80, 110, 200),
                Location = new Point(15, 15),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Create custom chart panel
            Panel chart = new Panel
            {
                Location = new Point(15, 50),
                Size = new Size(390, 195),
                BackColor = Color.White
            };

            chart.Paint += (s, e) => DrawSalesChart(e.Graphics, chart.Width, chart.Height);

            chartPanel.Controls.Add(lblChartTitle);
            chartPanel.Controls.Add(chart);

            return chartPanel;
        }

        private void DrawSalesChart(Graphics g, int width, int height)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Get last 7 days sales data
            Dictionary<string, decimal> salesData = GetLast7DaysSales();

            // Chart dimensions
            int padding = 40;
            int chartWidth = width - (padding * 2);
            int chartHeight = height - (padding * 2);

            // Find max value for scaling
            decimal maxSales = 1; // Default minimum
            foreach (var sale in salesData.Values)
            {
                if (sale > maxSales) maxSales = sale;
            }

            // Draw axes
            using (Pen axisPen = new Pen(Color.FromArgb(200, 200, 200), 2))
            {
                // Y-axis
                g.DrawLine(axisPen, padding, padding, padding, height - padding);
                // X-axis
                g.DrawLine(axisPen, padding, height - padding, width - padding, height - padding);
            }

            // Draw grid lines
            using (Pen gridPen = new Pen(Color.FromArgb(240, 240, 240), 1))
            {
                for (int i = 0; i <= 5; i++)
                {
                    int y = padding + (chartHeight * i / 5);
                    g.DrawLine(gridPen, padding, y, width - padding, y);
                }
            }

            // Draw bars
            int barCount = salesData.Count;
            int barWidth = (chartWidth / barCount) - 20;
            int x = padding + 10;
            int index = 0;

            using (Font labelFont = new Font("Segoe UI", 8))
            using (Font valueFont = new Font("Segoe UI", 8, FontStyle.Bold))
            {
                foreach (var item in salesData)
                {
                    // Calculate bar height
                    int barHeight = maxSales > 0 ? (int)((item.Value / maxSales) * chartHeight) : 0;
                    int barY = height - padding - barHeight;

                    // Create gradient for bar
                    Color barColor = Color.FromArgb(0, 123, 167);
                    Rectangle barRect = new Rectangle(x, barY, barWidth, barHeight);

                    if (barHeight > 0)
                    {
                        using (LinearGradientBrush barBrush = new LinearGradientBrush(
                            barRect,
                            Color.FromArgb(130, 160, 245),
                            barColor,
                            LinearGradientMode.Vertical))
                        {
                            g.FillRectangle(barBrush, barRect);
                        }

                        // Draw border
                        using (Pen borderPen = new Pen(barColor, 1))
                        {
                            g.DrawRectangle(borderPen, barRect);
                        }

                        // Draw value on top of bar
                        string valueText = "Rs." + item.Value.ToString("N0");
                        SizeF valueSize = g.MeasureString(valueText, valueFont);
                        using (SolidBrush textBrush = new SolidBrush(Color.FromArgb(50, 50, 50)))
                        {
                            g.DrawString(valueText, valueFont, textBrush,
                                x + (barWidth / 2) - (valueSize.Width / 2),
                                barY - 20);
                        }
                    }

                    // Draw day label
                    using (SolidBrush labelBrush = new SolidBrush(Color.FromArgb(100, 100, 100)))
                    {
                        SizeF labelSize = g.MeasureString(item.Key, labelFont);
                        g.DrawString(item.Key, labelFont, labelBrush,
                            x + (barWidth / 2) - (labelSize.Width / 2),
                            height - padding + 5);
                    }

                    x += barWidth + 20;
                    index++;
                }
            }

            // Draw Y-axis labels
            using (Font axisFont = new Font("Segoe UI", 7))
            using (SolidBrush axisBrush = new SolidBrush(Color.FromArgb(100, 100, 100)))
            {
                for (int i = 0; i <= 5; i++)
                {
                    decimal value = maxSales * (5 - i) / 5;
                    string label = value.ToString("N0");
                    SizeF labelSize = g.MeasureString(label, axisFont);
                    int y = padding + (chartHeight * i / 5);
                    g.DrawString(label, axisFont, axisBrush, padding - labelSize.Width - 5, y - 7);
                }
            }
        }

        private Dictionary<string, decimal> GetLast7DaysSales()
        {
            Dictionary<string, decimal> salesData = new Dictionary<string, decimal>();

            try
            {
                // Get sales for last 7 days
                string query = @"
                    SELECT 
                        DATE(InvoiceDate) as SaleDate,
                        IFNULL(SUM(TotalAmount), 0) as Total
                    FROM CustomerInvoices
                    WHERE InvoiceDate >= DATE_SUB(CURDATE(), INTERVAL 6 DAY)
                    GROUP BY DATE(InvoiceDate)
                    ORDER BY SaleDate ASC";

                var dt = dashboardService.ExecuteQuery(query);

                // Initialize last 7 days with 0
                for (int i = 6; i >= 0; i--)
                {
                    DateTime date = DateTime.Now.AddDays(-i);
                    string dayLabel = date.ToString("ddd"); // Mon, Tue, etc.
                    salesData[dayLabel] = 0;
                }

                // Fill with actual data
                foreach (System.Data.DataRow row in dt.Rows)
                {
                    DateTime saleDate = Convert.ToDateTime(row["SaleDate"]);
                    string dayLabel = saleDate.ToString("ddd");
                    decimal total = Convert.ToDecimal(row["Total"]);

                    if (salesData.ContainsKey(dayLabel))
                    {
                        salesData[dayLabel] = total;
                    }
                }
            }
            catch
            {
                // If error, return sample data
                salesData["Mon"] = 0;
                salesData["Tue"] = 0;
                salesData["Wed"] = 0;
                salesData["Thu"] = 0;
                salesData["Fri"] = 0;
                salesData["Sat"] = 0;
                salesData["Sun"] = 0;
            }

            return salesData;
        }

        private void ShowPlaceholder(string title)
        {
            content.Controls.Clear();

            Label lbl = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White, // White text on dark blue-oxford background
                Location = new Point(30, 30),
                AutoSize = true
            };
            content.Controls.Add(lbl);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}


