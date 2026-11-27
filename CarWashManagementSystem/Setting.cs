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
        SqlCommand cm = new SqlCommand();
        dbConnect dbcon = new dbConnect();
        SqlDataReader dr;
        string title = "Car Wash Management System";
        bool hasdetail = false;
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
                        cm = new SqlCommand("DELETE FROM tbVehicleType WHERE id=@id", dbcon.connect());
                        cm.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvVehicleType.Rows[e.RowIndex].Cells[1].Value);
                        dbcon.open();
                        cm.ExecuteNonQuery();
                        dbcon.close();
                        MessageBox.Show("Vehicle type data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
            }
            loadVehicleType();// to reload the vehicle list after update the record
        }
        public void loadVehicleType()
        {
            try
            {
                int i = 0; // to show number for vehicle list
                dgvVehicleType.Rows.Clear();
                cm = new SqlCommand("SELECT * FROM tbVehicleType WHERE CONCAT (name,class) LIKE @search", dbcon.connect());
                cm.Parameters.Add("@search", SqlDbType.NVarChar, 200).Value = "%" + txtSearchVT.Text.Trim() + "%";
                dbcon.open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    // to add data to the datagridview from the database
                    dgvVehicleType.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString());
                }
                dbcon.close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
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
                        cm = new SqlCommand("DELETE FROM tbCostofGood WHERE id=@id", dbcon.connect());
                        cm.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvCostofGoodSold.Rows[e.RowIndex].Cells[1].Value);
                        dbcon.open();
                        cm.ExecuteNonQuery();
                        dbcon.close();
                        MessageBox.Show("Cost of good sold data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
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
                cm = new SqlCommand("SELECT * FROM tbCostofGood WHERE costname LIKE @search", dbcon.connect());
                cm.Parameters.Add("@search", SqlDbType.NVarChar, 200).Value = "%" + txtSearchCoG.Text.Trim() + "%";
                dbcon.open();
                dr = cm.ExecuteReader();
                while (dr.Read())
                {
                    i++;
                    // to add data to the datagridview from the database
                    dgvCostofGoodSold.Rows.Add(i, dr[0].ToString(), dr[1].ToString(), dr[2].ToString(),DateTime.Parse(dr[3].ToString()).ToShortDateString());
                }
                dbcon.close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }
        }
        #endregion CostofGoodSold

        #region Company Detail
        //first we need to load the data from the database
        public void loadCompany()
        {
            try
            {
                dbcon.open();
                cm = new SqlCommand("SELECT * FROM tbCompany", dbcon.connect());
                dr = cm.ExecuteReader();
                dr.Read();
                if(dr.HasRows)
                {
                    hasdetail = true;
                    txtComName.Text = dr["name"].ToString();
                    txtComAddress.Text= dr["address"].ToString();
                }
                else
                {
                    txtComName.Clear();
                    txtComAddress.Clear();
                }
                dr.Close();
                dbcon.close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, title);
            }

        }
       

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if(MessageBox.Show("Save company detail?","Confirm",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {// now we create a function for execute querry only one line 
                    if(hasdetail)
                    {
                        using (SqlCommand save = new SqlCommand("UPDATE tbCompany SET name=@name, address=@address", dbcon.connect()))
                        {
                            save.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtComName.Text.Trim();
                            save.Parameters.Add("@address", SqlDbType.NVarChar, 250).Value = txtComAddress.Text.Trim();
                            dbcon.open(); save.ExecuteNonQuery(); dbcon.close();
                        }
                    }
                    else
                    {
                        using (SqlCommand save = new SqlCommand("INSERT INTO tbCompany (name,address) VALUES (@name,@address)", dbcon.connect()))
                        {
                            save.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = txtComName.Text.Trim();
                            save.Parameters.Add("@address", SqlDbType.NVarChar, 250).Value = txtComAddress.Text.Trim();
                            dbcon.open(); save.ExecuteNonQuery(); dbcon.close();
                            hasdetail = true;
                        }
                    }
                    MessageBox.Show("Company detail has been successfully saved!", "Save Record", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, title);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtComName.Clear();
            txtComAddress.Clear();
        }
        #endregion Company Detail
    }
}

