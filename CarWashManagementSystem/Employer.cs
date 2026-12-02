using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace CarWashManagementSystem
{
    public partial class Employer : Form
    {
        dbConnect dbcon = new dbConnect();
        string title = "Car Wash Management System";
        public Employer()
        {
            InitializeComponent();
            loadEmployer();// to call this function , this form starting
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployerModule module = new EmployerModule(this);
            module.btnUpdate.Enabled = false;// this is for save not for update
            module.ShowDialog();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadEmployer();
        }
        private void dgvEmployer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvEmployer.Columns[e.ColumnIndex].Name;
            if(colName=="Edit")
            {
                //to sent employer data to the employer module 
                EmployerModule module = new EmployerModule(this);
                module.lblEid.Text = dgvEmployer.Rows[e.RowIndex].Cells[1].Value.ToString();
                module.txtName.Text = dgvEmployer.Rows[e.RowIndex].Cells[2].Value.ToString();
                module.txtPhone.Text = dgvEmployer.Rows[e.RowIndex].Cells[3].Value.ToString();
                module.txtAddress.Text = dgvEmployer.Rows[e.RowIndex].Cells[4].Value.ToString();
                module.dtDob.Text = dgvEmployer.Rows[e.RowIndex].Cells[5].Value.ToString();
                module.rdMale.Checked = dgvEmployer.Rows[e.RowIndex].Cells[6].Value.ToString()=="Male"?true:false;//like if condition
                module.cbRole.Text = dgvEmployer.Rows[e.RowIndex].Cells[7].Value.ToString();
                module.txtSalary.Text = dgvEmployer.Rows[e.RowIndex].Cells[8].Value.ToString();
                module.txtPassword.Text = dgvEmployer.Rows[e.RowIndex].Cells[9].Value.ToString();

                module.btnSave.Enabled = false;
                module.ShowDialog();
            }
            else if(colName=="Delete") // if you want to delete the record to click the delete icon on the datagridview
            {
                try
                {
                    if(MessageBox.Show("Are you sure you want to delete this record?","Delete Record",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                    {
                        dbcon.open();
                        using (SqlCommand command = new SqlCommand("DELETE FROM tbEmployer WHERE id=@id", dbcon.connect()))
                        {
                            command.Parameters.Add("@id", SqlDbType.Int).Value = Convert.ToInt32(dgvEmployer.Rows[e.RowIndex].Cells[1].Value);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Employer data has been successfully removed!", title, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, title);
                }
                finally { dbcon.close(); }
                loadEmployer();
            }
        }
        #region method
        //query employer list data form the database to the datagridview 
        public void loadEmployer()
        {
            try
            {
                int i = 0; // to show number for employer list
                dgvEmployer.Rows.Clear();
                dbcon.open();
                using (SqlCommand command = new SqlCommand("SELECT * FROM tbEmployer WHERE CONCAT (name,address,role) LIKE @search", dbcon.connect()))
                {
                    command.Parameters.Add("@search", SqlDbType.VarChar, 160).Value = "%" + txtSearch.Text.Trim() + "%";
                    using (SqlDataReader reader = command.ExecuteReader())
                    while (reader.Read())
                    {
                        i++;
                        dgvEmployer.Rows.Add(i, reader[0].ToString(), reader[1].ToString(), reader[2].ToString(), reader[3].ToString(), DateTime.Parse(reader[4].ToString()).ToShortDateString(), reader[5].ToString(), reader[6].ToString(), reader[7].ToString(), reader[8].ToString());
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
        #endregion method

        
    }
}

