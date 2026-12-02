using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CarWashManagementSystem
{
    public partial class CustomerModule : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        bool check = false;
        private readonly BindingSource vehicleTypesSource = new BindingSource();
        public int vid=0;
        Customer customer;
        public CustomerModule(Customer cust)
        {
            InitializeComponent();
            customer = cust;            
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                checkField();
                if (check)
                {
                    if (MessageBox.Show("Are you sure you want to register this Customer?", "Customer Registration", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("INSERT INTO tbCustomer(vid,name,phone,carno,carmodel,address,points,email) VALUES(@vid,@name,@phone,@carno,@carmodel,@address,@points,@email)", dbcon.connect()))
                        {
                            AddCustomerParameters(command);
                            command.ExecuteNonQuery();
                        }
                        dbcon.close();
                        MessageBox.Show("Customer has been successfully registered!", title);
                        check = false;
                        Clear();//to clear data field, after data inserted into the database                        
                    }
                }
                customer.loadCustomer();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't save customer information.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                checkField();
                if (check)
                {
                    if (MessageBox.Show("Are you sure you want to edit this Customer?", "Customer Editing", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("UPDATE tbCustomer SET vid=@vid,name=@name,phone=@phone,carno=@carno,carmodel=@carmodel,address=@address,points=@points,email=@email WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(lblCid.Text);
                            AddCustomerParameters(command);
                            if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("The customer record was not found. Reload the list and try again.");
                        }
                        dbcon.close();
                        MessageBox.Show("Customer has been successfully Edited!", title);                                              
                        this.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't update customer information.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        // this is load to start form
        private void CustomerModule_Load(object sender, EventArgs e)
        {
            // to add vehicle list in the combobox
            vehicleTypesSource.DataSource = vehicleType();
            cbCarType.DataSource = vehicleTypesSource;
            cbCarType.DisplayMember = "name";
            cbCarType.ValueMember = "id";
            if (vid > 0)
                cbCarType.SelectedValue = vid;
        }

        #region method
        private void AddCustomerParameters(SqlCommand command)
        {
            command.Parameters.Add("@vid", SqlDbType.Int).Value = Convert.ToInt32(cbCarType.SelectedValue);
            command.Parameters.Add("@name", SqlDbType.VarChar, 50).Value = txtName.Text.Trim();
            command.Parameters.Add("@phone", SqlDbType.VarChar, 50).Value = txtPhone.Text.Trim();
            command.Parameters.Add("@carno", SqlDbType.VarChar, 50).Value = txtCarNo.Text.Trim();
            command.Parameters.Add("@carmodel", SqlDbType.VarChar, 50).Value = txtCarModel.Text.Trim();
            command.Parameters.Add("@address", SqlDbType.Text).Value = txtAddress.Text.Trim();
            command.Parameters.Add("@points", SqlDbType.Int).Value = Convert.ToInt32(udPoints.Value);
            command.Parameters.Add("@email", SqlDbType.NVarChar, 254).Value = String.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim();
        }

        // to create a function vehicle type for return data table of vehicle type
        public DataTable vehicleType()
        {
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlCommand command = new SqlCommand("SELECT id,name,class FROM tbVehicleType ORDER BY name", dbcon.connect()))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    adapter.Fill(dataTable);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Couldn't load vehicle types.\n\n" + ex.Message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { dbcon.close(); }
            return dataTable;
        }


        // to create a function for data field
        public void Clear()
        {
            txtAddress.Clear();
            txtCarModel.Clear();
            txtCarNo.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();

            cbCarType.SelectedIndex = 0;
            udPoints.Value = 0;

            btnSave.Enabled = true;
            btnUpdate.Enabled = false;
        }

        public void checkField()
        {
            check = false;
            if (txtAddress.Text == "" || txtName.Text == "" || txtPhone.Text == "" || txtCarNo.Text == ""|| txtCarModel.Text=="")
            {
                MessageBox.Show("Required data Field!", "Warning");
                return; // return to the data field and form
            }
            if (txtName.Text.Trim().Length > 50 || txtPhone.Text.Trim().Length > 50 || txtCarNo.Text.Trim().Length > 50 || txtCarModel.Text.Trim().Length > 50)
            {
                MessageBox.Show("Name, phone, car number, and car model must each be 50 characters or fewer.", "Warning");
                return;
            }

            string email = txtEmail.Text.Trim();
            if (email.Length > 254)
            {
                MessageBox.Show("Email address cannot exceed 254 characters.", "Warning");
                txtEmail.Focus();
                return;
            }
            if (email.Length > 0)
            {
                try
                {
                    MailAddress parsed = new MailAddress(email);
                    if (!String.Equals(parsed.Address, email, StringComparison.OrdinalIgnoreCase))
                        throw new FormatException();
                }
                catch (FormatException)
                {
                    MessageBox.Show("Enter a valid email address, or leave the field empty.", "Warning");
                    txtEmail.Focus();
                    return;
                }
            }
            
            check = true;
        }
        #endregion method


    }
}

