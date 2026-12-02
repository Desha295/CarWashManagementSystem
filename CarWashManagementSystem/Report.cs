using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    public partial class Report : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        public Report()
        {
            InitializeComponent();
            loadTopSelling();
            loadRevenus();
            loadCostofGood();
            loadGrossProfit();
        }

        #region TopSelling
        
        private void dtFromTopSelling_ValueChanged(object sender, EventArgs e)
        {
            loadTopSelling();
        }

        private void dtToTopSelling_ValueChanged(object sender, EventArgs e)
        {
            loadTopSelling();
        }

        // to load top selling 
        public void loadTopSelling()
        {
            if (!ValidateDateRange(dtFromTopSelling.Value, dtToTopSelling.Value)) return;
            try
            {
                int i = 0;
                dgvTopSelling.Rows.Clear();
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT TOP 10 se.name,count(ca.sid) AS qty, ISNULL(SUM(ca.price),0) AS total FROM tbCash AS ca JOIN tbService AS se ON ca.sid=se.id WHERE ca.date >= @from AND ca.date < @to AND ca.status = @status GROUP BY se.name ORDER BY qty DESC", dbcon.connect()))
                {
                    AddDateRange(command, dtFromTopSelling.Value, dtToTopSelling.Value);
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Sold";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvTopSelling.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), reader[2].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }
        #endregion TopSelling

        #region Revenus
      
        private void dtFromRevenud_ValueChanged(object sender, EventArgs e)
        {
            loadRevenus();
        }

        private void dtToRevenus_ValueChanged(object sender, EventArgs e)
        {
            loadRevenus();
        }

        public void loadRevenus()
        {
            // select query revenus data from the database
            if (!ValidateDateRange(dtFromRevenud.Value, dtToRevenus.Value)) return;
            try
            {
                int i = 0;
                dgvRevenus.Rows.Clear();
                double total = 0;
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT CAST(date AS date),ISNULL(sum(price),0) AS total FROM tbCash WHERE date >= @from AND date < @to AND status = @status GROUP BY CAST(date AS date)", dbcon.connect()))
                {
                    AddDateRange(command, dtFromRevenud.Value, dtToRevenus.Value);
                    command.Parameters.Add("@status", SqlDbType.VarChar, 50).Value = "Sold";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvRevenus.Rows.Add(i, DateTime.Parse(reader[0].ToString()).ToShortDateString(), reader[1].ToString());
                        total += Convert.ToDouble(reader[1]);
                    }
                }
                lblRevenus.Text = total.ToString("#,##0.00");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }
        #endregion Revenus

        #region CostofGood

      
        private void dtFromCoG_ValueChanged(object sender, EventArgs e)
        {
            loadCostofGood();
        }

        private void dtToCoG_ValueChanged(object sender, EventArgs e)
        {
            loadCostofGood();
        }

        public void loadCostofGood()
        {
            if (!ValidateDateRange(dtFromCoG.Value, dtToCoG.Value)) return;
            try
            {
                int i = 0; // to show number for cost of good sole
                dgvCostofGood.Rows.Clear();
                double total = 0;
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT costname,cost,date FROM tbCostofGood WHERE date >= @from AND date < @to", dbcon.connect()))
                {
                    AddDateRange(command, dtFromCoG.Value, dtToCoG.Value);
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvCostofGood.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), DateTime.Parse(reader[2].ToString()).ToShortDateString());
                        total += Convert.ToDouble(reader[1]);
                    }
                }
                lblCoG.Text = total.ToString("#,##0.00");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }
        #endregion CostofGood

        #region GrossProfit
      
        private void dtFromGP_ValueChanged(object sender, EventArgs e)
        {
            loadGrossProfit();
        }

        private void dtToGP_ValueChanged(object sender, EventArgs e)
        {
            loadGrossProfit();
        }
        public void loadGrossProfit()
        {
            if (!ValidateDateRange(dtFromGP.Value, dtToGP.Value)) return;
            txtRevenus.Text = extractData("SELECT ISNULL(SUM(price),0) FROM tbCash WHERE date >= @from AND date < @to AND status=@status", dtFromGP.Value.Date, dtToGP.Value.Date.AddDays(1), true).ToString("#,##0.00");
            txtCoG.Text = extractData("SELECT ISNULL(SUM(cost),0) FROM tbCostofGood WHERE date >= @from AND date < @to", dtFromGP.Value.Date, dtToGP.Value.Date.AddDays(1), false).ToString("#,##0.00");
            txtGrossProfit.Text = (double.Parse(txtRevenus.Text) - double.Parse(txtCoG.Text)).ToString("#,##0.00");
            if (double.Parse(txtGrossProfit.Text) < 0)
                txtGrossProfit.ForeColor = Color.Red;
            else
                txtGrossProfit.ForeColor = Color.Green;
        }

        // now to create a function to exract data from database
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
        #endregion GrossProfit
    }
}

