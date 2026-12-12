using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarWashManagementSystem
{
    public partial class Report : Form
    {
        private readonly dbConnect dbcon = new dbConnect();
        private readonly string title = "Car Wash Management System";
        private readonly ReportChartControl topSellingChart = new ReportChartControl("Top services by sales");
        private readonly ReportChartControl revenueChart = new ReportChartControl("Daily revenue");
        private readonly ReportChartControl expenseChart = new ReportChartControl("Expenses by item");

        public Report()
        {
            InitializeComponent();
            ConfigureBoundGrids();
            AddChart(tabPage1, topSellingChart, dgvTopSelling);
            AddChart(tabPage2, revenueChart, dgvRevenus);
            AddChart(tabPage3, expenseChart, dgvCostofGood);
            loadTopSelling();
            loadRevenus();
            loadCostofGood();
            loadGrossProfit();
        }

        private static void AddChart(TabPage page, ReportChartControl chart, DataGridView grid)
        {
            chart.Dock = DockStyle.Bottom;
            chart.Height = 155;
            page.Controls.Add(chart);
            page.Controls.SetChildIndex(chart, 0);
            page.Controls.SetChildIndex(grid, 1);
        }

        private void ConfigureBoundGrids()
        {
            BindColumns(dgvTopSelling, "No", "ServiceName", "Quantity", "Total");
            BindColumns(dgvRevenus, "No", "SaleDate", "Total");
            BindColumns(dgvCostofGood, "No", "Description", "Cost", "ExpenseDate");
        }

        private static void BindColumns(DataGridView grid, params string[] properties)
        {
            grid.AutoGenerateColumns = false;
            for (int i = 0; i < grid.Columns.Count && i < properties.Length; i++)
                grid.Columns[i].DataPropertyName = properties[i];
        }

        private void dtFromTopSelling_ValueChanged(object sender, EventArgs e) { loadTopSelling(); }
        private void dtToTopSelling_ValueChanged(object sender, EventArgs e) { loadTopSelling(); }
        private void dtFromRevenud_ValueChanged(object sender, EventArgs e) { loadRevenus(); }
        private void dtToRevenus_ValueChanged(object sender, EventArgs e) { loadRevenus(); }
        private void dtFromCoG_ValueChanged(object sender, EventArgs e) { loadCostofGood(); }
        private void dtToCoG_ValueChanged(object sender, EventArgs e) { loadCostofGood(); }
        private void dtFromGP_ValueChanged(object sender, EventArgs e) { loadGrossProfit(); }
        private void dtToGP_ValueChanged(object sender, EventArgs e) { loadGrossProfit(); }

        public void loadTopSelling()
        {
            if (!ValidateDateRange(dtFromTopSelling.Value, dtToTopSelling.Value)) return;
            try
            {
                DataTable table = new DataTable();
                using (SqlCommand command = new SqlCommand(
                    "SELECT TOP 10 se.name AS ServiceName, COUNT(ca.sid) AS Quantity, ISNULL(SUM(ca.price),0) AS Total FROM tbCash AS ca JOIN tbService AS se ON ca.sid=se.id WHERE ca.date >= @from AND ca.date < @to AND ca.status=@status GROUP BY se.name ORDER BY Quantity DESC", dbcon.connect()))
                {
                    AddDateRange(command, dtFromTopSelling.Value, dtToTopSelling.Value);
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Sold";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                }
                AddRowNumbers(table);
                dgvTopSelling.DataSource = table;
                topSellingChart.SetData(table.AsEnumerable().Select(row =>
                    new KeyValuePair<string, decimal>(row.Field<string>("ServiceName"), Convert.ToDecimal(row["Quantity"]))));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, title); }
            finally { dbcon.close(); }
        }

        public void loadRevenus()
        {
            if (!ValidateDateRange(dtFromRevenud.Value, dtToRevenus.Value)) return;
            try
            {
                DataTable table = new DataTable();
                using (SqlCommand command = new SqlCommand(
                    "SELECT CAST(date AS date) AS SaleDate, ISNULL(SUM(price),0) AS Total FROM tbCash WHERE date >= @from AND date < @to AND status=@status GROUP BY CAST(date AS date) ORDER BY SaleDate", dbcon.connect()))
                {
                    AddDateRange(command, dtFromRevenud.Value, dtToRevenus.Value);
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Sold";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                }
                AddRowNumbers(table);
                dgvRevenus.DataSource = table;
                decimal total = table.AsEnumerable().Sum(row => Convert.ToDecimal(row["Total"]));
                lblRevenus.Text = total.ToString("#,##0.00");
                revenueChart.SetData(table.AsEnumerable().Select(row =>
                    new KeyValuePair<string, decimal>(Convert.ToDateTime(row["SaleDate"]).ToString("dd/MM"), Convert.ToDecimal(row["Total"]))));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, title); }
            finally { dbcon.close(); }
        }

        public void loadCostofGood()
        {
            if (!ValidateDateRange(dtFromCoG.Value, dtToCoG.Value)) return;
            try
            {
                DataTable table = new DataTable();
                using (SqlCommand command = new SqlCommand(
                    "SELECT costname AS Description, cost AS Cost, date AS ExpenseDate FROM tbCostofGood WHERE date >= @from AND date < @to ORDER BY date DESC", dbcon.connect()))
                {
                    AddDateRange(command, dtFromCoG.Value, dtToCoG.Value);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command)) adapter.Fill(table);
                }
                AddRowNumbers(table);
                dgvCostofGood.DataSource = table;
                lblCoG.Text = table.AsEnumerable().Sum(row => Convert.ToDecimal(row["Cost"])).ToString("#,##0.00");
                expenseChart.SetData(table.AsEnumerable().GroupBy(row => Convert.ToString(row["Description"]))
                    .Select(group => new KeyValuePair<string, decimal>(group.Key, group.Sum(row => Convert.ToDecimal(row["Cost"]))))
                    .OrderByDescending(item => item.Value));
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, title); }
            finally { dbcon.close(); }
        }

        public void loadGrossProfit()
        {
            if (!ValidateDateRange(dtFromGP.Value, dtToGP.Value)) return;
            double revenue = extractData("SELECT ISNULL(SUM(price),0) FROM tbCash WHERE date >= @from AND date < @to AND status=@status", dtFromGP.Value.Date, dtToGP.Value.Date.AddDays(1), true);
            double cost = extractData("SELECT ISNULL(SUM(cost),0) FROM tbCostofGood WHERE date >= @from AND date < @to", dtFromGP.Value.Date, dtToGP.Value.Date.AddDays(1), false);
            txtRevenus.Text = revenue.ToString("#,##0.00");
            txtCoG.Text = cost.ToString("#,##0.00");
            txtGrossProfit.Text = (revenue - cost).ToString("#,##0.00");
            txtGrossProfit.ForeColor = revenue - cost < 0 ? Color.Red : Color.Green;
        }

        public double extractData(string sql, DateTime from, DateTime to, bool soldOnly)
        {
            try
            {
                dbcon.open();
                using (SqlCommand command = new SqlCommand(sql, dbcon.connect()))
                {
                    command.Parameters.Add("@from", SqlDbType.Date).Value = from.Date;
                    command.Parameters.Add("@to", SqlDbType.Date).Value = to.Date;
                    if (soldOnly) command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Sold";
                    return Convert.ToDouble(command.ExecuteScalar());
                }
            }
            catch (Exception ex) { MessageBox.Show("Couldn't calculate the report.\n\n" + ex.Message, title); return 0; }
            finally { dbcon.close(); }
        }

        private static void AddRowNumbers(DataTable table)
        {
            DataColumn number = table.Columns.Add("No", typeof(int));
            number.SetOrdinal(0);
            for (int i = 0; i < table.Rows.Count; i++) table.Rows[i][number] = i + 1;
        }

        private static void AddDateRange(SqlCommand command, DateTime from, DateTime to)
        {
            command.Parameters.Add("@from", SqlDbType.Date).Value = from.Date;
            command.Parameters.Add("@to", SqlDbType.Date).Value = to.Date.AddDays(1);
        }

        private bool ValidateDateRange(DateTime from, DateTime to)
        {
            if (from.Date <= to.Date) return true;
            MessageBox.Show("The start date must be on or before the end date.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }
}
