using System;

namespace SparePartsManagementSystem
{
    public class DashboardService
    {
        private DatabaseConnection db;

        public DashboardService()
        {
            db = new DatabaseConnection();
        }

        // Get total count of spare parts
        public int GetTotalPartsCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM SpareParts";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching total parts count: " + ex.Message);
            }
        }

        // Get total count of suppliers
        public int GetTotalSuppliersCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM Suppliers";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching total suppliers count: " + ex.Message);
            }
        }

        // Get count of low stock items (quantity < 20)
        public int GetLowStockCount()
        {
            try
            {
                string query = "SELECT COUNT(*) FROM SpareParts WHERE Quantity < 20";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching low stock count: " + ex.Message);
            }
        }

        // Get today's total sales from CustomerInvoices
        public decimal GetTodaySales()
        {
            try
            {
                string query = "SELECT IFNULL(SUM(TotalAmount), 0) FROM CustomerInvoices WHERE DATE(InvoiceDate) = CURDATE()";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching today's sales: " + ex.Message);
            }
        }

        // Optional: Get total value of inventory
        public decimal GetTotalInventoryValue()
        {
            try
            {
                string query = "SELECT IFNULL(SUM(Quantity * UnitPrice), 0) FROM SpareParts";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching inventory value: " + ex.Message);
            }
        }

        // Optional: Get this month's sales
        public decimal GetMonthSales()
        {
            try
            {
                string query = "SELECT IFNULL(SUM(TotalAmount), 0) FROM CustomerInvoices WHERE MONTH(InvoiceDate) = MONTH(CURDATE()) AND YEAR(InvoiceDate) = YEAR(CURDATE())";
                object result = db.ExecuteScalar(query);
                return result != null ? Convert.ToDecimal(result) : 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Error fetching month sales: " + ex.Message);
            }
        }

        // Execute query for chart data
        public System.Data.DataTable ExecuteQuery(string query)
        {
            try
            {
                return db.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Error executing query: " + ex.Message);
            }
        }
    }
}

