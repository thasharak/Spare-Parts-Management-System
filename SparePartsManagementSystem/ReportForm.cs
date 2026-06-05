using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SparePartsManagementSystem
{
    public class ReportForm : Form
    {
        private Panel header;
        private Panel content;
        private Button btnClose;
        private DataGridView dgvReports;
        private Label lblTotalSales;
        private DatabaseConnection db;

        private bool isDragging = false;
        private Point dragStartPoint;

        public ReportForm()
        {
            db = new DatabaseConnection();
            InitializeComponent();
            LoadReports();
        }

        private void InitializeComponent()
        {
            // ===== FORM =====
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.White;

            // ===== HEADER =====
            header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(99, 39, 120)
            };
            header.Paint += Header_Paint;
            header.MouseDown += Header_MouseDown;
            header.MouseMove += Header_MouseMove;
            header.MouseUp += Header_MouseUp;

            Label lblTitle = new Label
            {
                Text = "Billing Reports",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(15, 15),
                BackColor = Color.Transparent
            };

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
            header.Controls.Add(btnClose);
            header.Resize += (s, e) => btnClose.Location = new Point(header.Width - 45, 10);

            // ===== CONTENT =====
            content = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(250, 250, 252),
                Padding = new Padding(20)
            };

            Panel reportPanel = new Panel
            {
                Location = new Point(20, 20),
                Size = new Size(840, 500),
                BackColor = Color.White
            };
            reportPanel.Paint += DrawCardShadow;

            Label lblReportTitle = new Label
            {
                Text = "All Bills",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(15, 15),
                AutoSize = true
            };

            dgvReports = new DataGridView
            {
                Location = new Point(15, 50),
                Size = new Size(810, 380),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9)
            };

            dgvReports.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(26, 35, 126);
            dgvReports.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvReports.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            dgvReports.EnableHeadersVisualStyles = false;

            Label lblTotalLabel = new Label
            {
                Text = "Total Sales:",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Location = new Point(600, 445),
                AutoSize = true
            };

            lblTotalSales = new Label
            {
                Text = "Rs. 0.00",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 150, 136),
                Location = new Point(700, 443),
                AutoSize = true
            };

            reportPanel.Controls.Add(lblReportTitle);
            reportPanel.Controls.Add(dgvReports);
            reportPanel.Controls.Add(lblTotalLabel);
            reportPanel.Controls.Add(lblTotalSales);

            content.Controls.Add(reportPanel);

            this.Controls.Add(content);
            this.Controls.Add(header);
        }

        private void LoadReports()
        {
            try
            {
                string query = "SELECT BillID, DATE_FORMAT(BillDate, '%Y-%m-%d %H:%i') AS BillDateFormatted, TotalAmount FROM Bills ORDER BY BillID DESC";
                DataTable dt = db.ExecuteQuery(query);
                dgvReports.DataSource = dt;

                if (dgvReports.Columns.Count > 0)
                {
                    dgvReports.Columns["BillID"].HeaderText = "Bill ID";
                    dgvReports.Columns["BillDate"].HeaderText = "Date & Time";
                    dgvReports.Columns["TotalAmount"].HeaderText = "Total (Rs.)";
                }

                // Calculate total sales
                string totalQuery = "SELECT SUM(TotalAmount) FROM Bills";
                object result = db.ExecuteScalar(totalQuery);
                if (result != DBNull.Value && result != null)
                {
                    lblTotalSales.Text = "Rs. " + Convert.ToDecimal(result).ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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

        private void Header_Paint(object sender, PaintEventArgs e)
        {
            Panel panel = sender as Panel;
            using (LinearGradientBrush brush = new LinearGradientBrush(
                panel.ClientRectangle,
                Color.FromArgb(99, 39, 120),
                Color.FromArgb(26, 35, 126),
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
    }
}
