using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Globalization;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    public partial class ManageCostofGoodSold : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        Setting setting;
        bool check = false;
        public ManageCostofGoodSold(Setting sett)
        {
            InitializeComponent();
            setting = sett;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal amount;
                checkField(out amount);
                if(check)
                {
                    if (MessageBox.Show("Are you sure you want to register this cost of good sold?", "Cost of Good Sold Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("INSERT INTO tbCostofGood(costname,cost,date) VALUES(@costname,@cost,@date)", dbcon.connect()))
                        {
                            AddCostParameters(command, amount);
                            command.ExecuteNonQuery();
                        }
                        dbcon.close();
                        MessageBox.Show("Cost of good sold has been successfully registered!", title);
                        Clear();//to clear data field, after data inserted into the database
                        setting.loadCostofGood();
                        setting.RefreshMainDashboard();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't save the expense.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal amount;
                checkField(out amount);
                if (check)
                {
                    if (MessageBox.Show("Are you sure you want to edit this cost of good sold?", "Cost of Good Sold Editing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("UPDATE tbCostofGood SET costname=@costname,cost=@cost,date=@date WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(lblCid.Text);
                            AddCostParameters(command, amount);
                            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("The expense record was not found. Reload the list and try again.");
                        }
                        dbcon.close();
                        MessageBox.Show("Cost of good sold has been successfully Edited!", title);
                        Clear();//to clear data field, after data inserted into the database
                        this.Dispose();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't update the expense.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void txtCost_KeyPress(object sender, KeyPressEventArgs e)
        {
            // only allow digit number
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }
            // only allow one decimal 
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        #region method

        private bool checkField(out decimal amount)
        {
            check = false;
            if (String.IsNullOrWhiteSpace(txtCostName.Text) || txtCostName.Text.Trim().Length > 50 || !Decimal.TryParse(txtCost.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount) || amount < 0m)
            {
                amount = 0m;
                MessageBox.Show("Enter an expense name (50 characters or fewer) and a valid non-negative amount.", "Warning");
                return false;
            }
            check = true;
            return true;
        }

        private void AddCostParameters(SqlCommand command, decimal amount)
        {
            command.Parameters.Add("@costname", SqlDbType.VarChar, 50).Value = txtCostName.Text.Trim();
            SqlParameter cost = command.Parameters.Add("@cost", SqlDbType.Decimal);
            cost.Precision = 18; cost.Scale = 2; cost.Value = amount;
            command.Parameters.Add("@date", SqlDbType.Date).Value = dtCoG.Value.Date;
        }

        public void Clear()
        {
            txtCost.Clear();
            txtCostName.Clear();
            dtCoG.Value = DateTime.Now;

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }
        #endregion method

        
    }
}

