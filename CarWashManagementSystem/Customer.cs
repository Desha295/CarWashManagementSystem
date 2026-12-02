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
    public partial class Customer : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        public Customer()
        {
            InitializeComponent();
            loadCustomer();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            CustomerModule module = new CustomerModule(this);
            module.btnUpdate.Enabled = false;
            module.ShowDialog();
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvCustomer.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                //to sent employer data to the customer module 
                CustomerModule module = new CustomerModule(this);
                module.lblCid.Text = dgvCustomer.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtName.Text = dgvCustomer.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.txtPhone.Text = dgvCustomer.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.txtEmail.Text = Convert.ToString(dgvCustomer.Rows[e.RowIndex].Cells[9].Value);
                module.txtCarNo.Text = dgvCustomer.Rows[e.RowIndex].Cells[4].Value.ToString();
                module.txtCarModel.Text = dgvCustomer.Rows[e.RowIndex].Cells[5].Value.ToString();
                module.vid = vehicleIdbyName(dgvCustomer.Rows[e.RowIndex].Cells[6].Value.ToString());
                module.txtAddress.Text = dgvCustomer.Rows[e.RowIndex].Cells[7].Value.ToString();
                module.udPoints.Text = dgvCustomer.Rows[e.RowIndex].Cells[8].Value.ToString();

                module.btnSave.Enabled = false;
                module.udPoints.Enabled = true;
                module.ShowDialog();
                
            }
            else if (colName == "Delete") // if you want to delete the record to click the delete icon on the datagridview
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("DELETE FROM tbCustomer WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvCustomer.Rows[e.RowIndex].Cells[1].Value);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Customer data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
                finally { dbcon.close(); }
            }
            loadCustomer();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadCustomer();
        }

        #region method
        public void loadCustomer()
        {
            try
            {
                int i = 0; // to show number for customer list
                dgvCustomer.Rows.Clear();
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT C.id,C.name, phone, carno, carmodel, V.name, address, points, email FROM tbCustomer AS C INNER JOIN tbVehicleType AS V ON C.vid=V.id WHERE CONCAT (C.name,carno,carmodel,address,email) LIKE @search", dbcon.connect()))
                {
                    command.Parameters.Add("@search", SqlDbType.NVarChar, 500).Value = "%" + txtSearch.Text.Trim() + "%";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvCustomer.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), reader[4].ToString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8] == DBNull.Value ? "" : reader[8].ToString());
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }

        public int vehicleIdbyName(string str)
        {
            int i = 0;
            try
            {
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT id FROM tbVehicleType WHERE name=@name", dbcon.connect()))
                {
                    command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = str;
                    object result = command.ExecuteScalar();
                    if (result != null && result != DBNull.Value) i = Convert.ToInt32(result);
                }
            }
            catch (Exception ex) { MessageBox.Show("Couldn't find the customer's vehicle type.\n\n" + ex.Message, title); }
            finally { dbcon.close(); }
            return i;
        }
        #endregion method
    }
}

