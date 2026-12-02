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
    public partial class Setting : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        int? companyId;
        private readonly MainForm mainForm;
        public Setting(MainForm parent)
        {
            InitializeComponent();
            mainForm = parent;
            loadVehicleType();
            loadCostofGood();
            loadCompany();
        }

        #region VehicleType

        private void txtSearchVT_TextChanged(object sender, EventArgs e)
        {
            loadVehicleType();
        }

        private void btnAddVT_Click(object sender, EventArgs e)
        {
            ManageVehicleType module = new ManageVehicleType(this);
            module.btnUpdate.Enabled = false;
            module.ShowDialog();
        }

        private void dgvVehicleType_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvVehicleType.Columns[e.ColumnIndex].Name;
            if (colName == "Edit")
            {
                //to sent vehicle data to the vehicle module 
                ManageVehicleType module = new ManageVehicleType(this);
                module.lblVid.Text = dgvVehicleType.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtName.Text = dgvVehicleType.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.cbClass.Text = dgvVehicleType.Rows[e.RowIndex].Cells[3].Value.ToString();
               

                module.btnSave.Enabled = false;
                module.ShowDialog();
            }
            else if (colName == "Delete") // if you want to delete the record to click the delete icon on the datagridview
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("DELETE FROM tbVehicleType WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvVehicleType.Rows[e.RowIndex].Cells[1].Value);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Vehicle type data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
                finally { dbcon.close(); }
            }
            loadVehicleType();// to reload the vehicle list after update the record
        }
        public void loadVehicleType()
        {
            try
            {
                int i = 0; // to show number for vehicle list
                dgvVehicleType.Rows.Clear();
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT * FROM tbVehicleType WHERE CONCAT (name,class) LIKE @search", dbcon.connect()))
                {
                    command.Parameters.Add("@search", SqlDbType.VarChar, 110).Value = "%" + txtSearchVT.Text.Trim() + "%";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvVehicleType.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), reader[2].ToString());
                    }
                }
                dbcon.close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }


        #endregion VehicleType


        #region CostofGoodSold
        private void btnAddCoG_Click(object sender, EventArgs e)
        {
            ManageCostofGoodSold module = new ManageCostofGoodSold(this);
            module.btnUpdate.Enabled = false;
            module.ShowDialog();
        }

        private void txtSearchCoG_TextChanged(object sender, EventArgs e)
        {
            loadCostofGood();
        }

        private void dgvCostofGoodSold_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvCostofGoodSold.Columns[e.ColumnIndex].Name;
            if (colName == "EditCoG")
            {
                //to sent cost of good sold data to the manage cost of good sold module 
                ManageCostofGoodSold module = new ManageCostofGoodSold(this);
                module.lblCid.Text = dgvCostofGoodSold.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtCostName.Text = dgvCostofGoodSold.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.txtCost.Text = dgvCostofGoodSold.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.dtCoG.Text = dgvCostofGoodSold.Rows[e.RowIndex].Cells[4].Value.ToString();


                module.btnSave.Enabled = false;
                module.ShowDialog();
            }
            else if (colName == "DeleteCoG") // if you want to delete the record to click the delete icon on the datagridview
            {
                try
                {
                    if (MessageBox.Show("Are you sure you want to delete this record?", "Delete Record", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("DELETE FROM tbCostofGood WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvCostofGoodSold.Rows[e.RowIndex].Cells[1].Value);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Cost of good sold data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
                finally { dbcon.close(); }
            }
            loadCostofGood();// to reload the cost of good sold list after edit and update the record
            RefreshMainDashboard();
        }

        public void RefreshMainDashboard()
        {
            if (mainForm != null && !mainForm.IsDisposed)
                mainForm.loadGrossProfit();
        }

        public void loadCostofGood()
        {
            try
            {
                int i = 0; // to show number for cost of good sole
                dgvCostofGoodSold.Rows.Clear();
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT * FROM tbCostofGood WHERE costname LIKE @search OR CONVERT(nvarchar(10),date,23) LIKE @search", dbcon.connect()))
                {
                    command.Parameters.Add("@search", SqlDbType.VarChar, 200).Value = "%" + txtSearchCoG.Text.Trim() + "%";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvCostofGoodSold.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), reader[2].ToString(),DateTime.Parse(reader[3].ToString()).ToShortDateString());
                    }
                }
                dbcon.close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }
        #endregion CostofGoodSold

        #region Company Detail
        //first we need to load the data from the database
        public void loadCompany()
        {
            try
            {
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT TOP 1 id,name,address FROM tbCompany ORDER BY id", dbcon.connect()))
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        companyId = Convert.ToInt32(reader["id"]);
                        txtComName.Text = Convert.ToString(reader["name"]);
                        txtComAddress.Text = Convert.ToString(reader["address"]);
                    }
                    else
                    {
                        companyId = null;
                        txtComName.Clear();
                        txtComAddress.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }

        }
       

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(txtComName.Text) || String.IsNullOrWhiteSpace(txtComAddress.Text) || txtComName.Text.Trim().Length > 50 || txtComAddress.Text.Trim().Length > 50)
                {
                    MessageBox.Show("Enter a company name and address of 50 characters or fewer.", title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if(MessageBox.Show("Save company detail?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {// now we create a function for execute querry only one line 
                    if(companyId.HasValue)
                    {
                        using (SqlCommand save = new SqlCommand("UPDATE tbCompany SET name=@name, address=@address WHERE id=@id", dbcon.connect()))
                        {
                            save.Parameters.Add("@id", SqlDbType.Int).Value = companyId.Value;
                            save.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtComName.Text.Trim();
                            save.Parameters.Add("@address", SqlDbType.VarChar, 50).Value = txtComAddress.Text.Trim();
                            dbcon.open();
                            if (save.ExecuteNonQuery() != 1) throw new InvalidOperationException("The company record was not found. Reload company details and try again.");
                            dbcon.close();
                        }
                    }
                    else
                    {
                        using (SqlCommand save = new SqlCommand("INSERT INTO tbCompany (name,address) VALUES (@name,@address)", dbcon.connect()))
                        {
                            save.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtComName.Text.Trim();
                            save.Parameters.Add("@address", SqlDbType.VarChar, 50).Value = txtComAddress.Text.Trim();
                            dbcon.open();
                            save.ExecuteNonQuery();
                            dbcon.close();
                            loadCompany();
                        }
                    }
                    MessageBox.Show("Company detail has been successfully saved!", "Save Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, title);
            }
            finally { dbcon.close(); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtComName.Clear();
            txtComAddress.Clear();
        }
        #endregion Company Detail
    }
}

