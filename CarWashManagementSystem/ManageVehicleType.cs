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
    public partial class ManageVehicleType : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        Setting setting;
        public ManageVehicleType(Setting sett)
        {
            InitializeComponent();
            setting = sett;
            cbClass.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {    if(String.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length > 50)
                {
                    MessageBox.Show("Required vehicle type name!", "Warning");
                    return; // return to the data field and form
                }
                 if (MessageBox.Show("Are you sure you want to register this vehicle type?", "Vehicle Type Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                 {
                    dbcon.open();
                    using (SqlCommand command = new SqlCommand("INSERT INTO tbVehicleType(name,class) VALUES(@name,@class)", dbcon.connect()))
                    {
                        AddVehicleParameters(command);
                        command.ExecuteNonQuery();
                    }
                    dbcon.close();
                    MessageBox.Show("Vehicle type has been successfully registered!", title);
                    Clear();//to clear data field, after data inserted into the database
                    setting.loadVehicleType();                                    
                 }                   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't save the vehicle type.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(txtName.Text) || txtName.Text.Trim().Length > 50)
                {
                    MessageBox.Show("Required vehicle type name!", "Warning");
                    return; // return to the data field and form
                }
                if (MessageBox.Show("Are you sure you want to edit this vehicle type?", "Vehicle Type Editing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dbcon.open();
                    using (SqlCommand command = new SqlCommand("UPDATE tbVehicleType SET name=@name,class=@class WHERE id=@id", dbcon.connect()))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(lblVid.Text);
                        AddVehicleParameters(command);
                        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("The vehicle type record was not found. Reload the list and try again.");
                    }
                    dbcon.close();
                    MessageBox.Show("Vehicle type has been successfully Edited!", title);
                    Clear();//to clear data field, after data inserted into the database                                           
                    this.Dispose(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't update the vehicle type.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        #region method
        private void AddVehicleParameters(SqlCommand command)
        {
            command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
            command.Parameters.Add("@class", SqlDbType.VarChar, 50).Value = cbClass.Text;
        }

        public void Clear()
        {
            txtName.Clear();
            cbClass.SelectedIndex = 0;

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }
        #endregion method
    }
}

