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
    public partial class ServiceModule : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        Service service;
        public ServiceModule(Service ser)
        {
            InitializeComponent();
            service = ser;
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal parsedPrice;
                if (String.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length > 50 || !TryReadPrice(out parsedPrice))
                {
                    MessageBox.Show("Enter a service name (50 characters or fewer) and a valid non-negative price.", "Warning");
                    return; // return to the data field and form
                }
                if (MessageBox.Show("Are you sure you want to register this service?", "Service Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dbcon.open();
                    using (SqlCommand command = new SqlCommand("INSERT INTO tbService(name,price) VALUES(@name,@price)", dbcon.connect()))
                    {
                        command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
                        AddPriceParameter(command, parsedPrice);
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Service has been successfully registered!", title);
                    Clear();//to clear data field, after data inserted into the database
                    service.loadService();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't save the service.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                decimal parsedPrice;
                if (String.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length > 50 || !TryReadPrice(out parsedPrice) || String.IsNullOrWhiteSpace(lblSid.Text))
                {
                    MessageBox.Show("Select a service, enter its name, and enter a valid non-negative price.", "Warning");
                    return; // return to the data field and form
                }
                if (MessageBox.Show("Are you sure you want to edit this service?", "Service Editing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dbcon.open();
                    using (SqlCommand command = new SqlCommand("UPDATE tbService SET name=@name, price=@price WHERE id=@id", dbcon.connect()))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(lblSid.Text);
                        command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
                        AddPriceParameter(command, parsedPrice);
                        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("The service record was not found. Reload the list and try again.");
                    }
                    MessageBox.Show("Service has been successfully edited!", title);
                    this.Dispose();                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't update the service.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        #region method
        private bool TryReadPrice(out decimal price)
        {
            return Decimal.TryParse(txtPrice.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price) && price >= 0m;
        }

        private static void AddPriceParameter(SqlCommand command, decimal price)
        {
            SqlParameter parameter = command.Parameters.Add("@price", SqlDbType.Decimal);
            parameter.Precision = 18;
            parameter.Scale = 2;
            parameter.Value = price;
        }

        public void Clear()
        {
            txtName.Clear();
            txtPrice.Clear();

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
                
        }
        #endregion method
    }
}

