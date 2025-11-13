using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationnew
{


    public partial class RegistrationForm : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["Student"].ConnectionString;
        public RegistrationForm()
        {
            InitializeComponent();
            LoadRegNumbers();

            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
           


        }

        private void LoadRegNumbers()
        {
            //cmbRegNo.Clear();
            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT regNo FROM Registration ORDER BY regNo", con))
            {
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        //cmbRegNo.Items.Add(rdr.GetInt32(0)); // add each regNo from DB
                    }
                }
            }
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(none.Text.Trim(), out int regNo))
            {
                MessageBox.Show("Please enter a valid registration number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string first = txtFirstName.Text.Trim();
            // (validate other fields as needed)

            string gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(
                @"INSERT INTO Registration (regNo, firstName, lastName, dateOfBirth, gender, address, email, mobilePhone, homePhone, parentName, nic, contactNo)
              VALUES (@regNo,@first,@last,@dob,@gender,@addr,@email,@mobile,@home,@parent,@nic,@contact)", con))
            {
                cmd.Parameters.AddWithValue("@regNo", regNo);
                cmd.Parameters.AddWithValue("@first", first);
                cmd.Parameters.AddWithValue("@last", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.Date);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@mobile", txtMobile.Text.Trim());
                cmd.Parameters.AddWithValue("@home", txtHomePhone.Text.Trim());
                cmd.Parameters.AddWithValue("@parent", txtParentName.Text.Trim());
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim());

                con.Open();
                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Registration successful.", "Registered", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRegNumbers();
                    ClearFields();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(none.Text.Trim(), out int regNo))
            {
                MessageBox.Show("Please select a registration number to update.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string gender = rbMale.Checked ? "Male" : rbFemale.Checked ? "Female" : "";

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE Registration SET firstName=@first,lastName=@last,dateOfBirth=@dob,gender=@gender,address=@addr,email=@email,
              mobilePhone=@mobile,homePhone=@home,parentName=@parent,nic=@nic,contactNo=@contact WHERE regNo=@regNo", con))
            {
                cmd.Parameters.AddWithValue("@regNo", regNo);
                cmd.Parameters.AddWithValue("@first", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@last", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@dob", dtpDOB.Value.Date);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim());
                cmd.Parameters.AddWithValue("@email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@mobile", txtMobile.Text.Trim());
                cmd.Parameters.AddWithValue("@home", txtHomePhone.Text.Trim());
                cmd.Parameters.AddWithValue("@parent", txtParentName.Text.Trim());
                cmd.Parameters.AddWithValue("@nic", txtNIC.Text.Trim());
                cmd.Parameters.AddWithValue("@contact", txtContactNo.Text.Trim());

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Record updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRegNumbers();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Record not found.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(none.Text.Trim(), out int regNo))
            {
                MessageBox.Show("Please select a registration number to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var res = MessageBox.Show("Are you sure you want to delete this record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                using (SqlConnection con = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Registration WHERE regNo=@regNo", con))
                {
                    cmd.Parameters.AddWithValue("@regNo", regNo);
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Record deleted.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadRegNumbers();
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Record not found.", "Delete Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        private void cmbRegNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(none.Text, out int regNo)) return;

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT * FROM Registration WHERE regNo=@regNo", con))
            {
                cmd.Parameters.AddWithValue("@regNo", regNo);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    if (rdr.Read())
                    {
                        txtFirstName.Text = rdr["firstName"].ToString();
                        txtLastName.Text = rdr["lastName"].ToString();
                        dtpDOB.Value = rdr["dateOfBirth"] == DBNull.Value ? DateTime.Today : Convert.ToDateTime(rdr["dateOfBirth"]);
                        string gender = rdr["gender"].ToString();
                        rbMale.Checked = gender == "Male";
                        rbFemale.Checked = gender == "Female";
                        txtAddress.Text = rdr["address"].ToString();
                        txtEmail.Text = rdr["email"].ToString();
                        txtMobile.Text = rdr["mobilePhone"].ToString();
                        txtHomePhone.Text = rdr["homePhone"].ToString();
                        txtParentName.Text = rdr["parentName"].ToString();
                        txtNIC.Text = rdr["nic"].ToString();
                        txtContactNo.Text = rdr["contactNo"].ToString();
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            none.Text = "";
            txtFirstName.Clear();
            txtLastName.Clear();
            dtpDOB.Value = DateTime.Today;
            rbMale.Checked = false;
            rbFemale.Checked = false;
            txtAddress.Clear();
            txtEmail.Clear();
            txtMobile.Clear();
            txtHomePhone.Clear();
            txtParentName.Clear();
            txtNIC.Clear();
            txtContactNo.Clear();
        }

        private void linkLogout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close(); // login form will show again if you wired it in LoginForm
        }

        private void linkExit_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var res = MessageBox.Show("Do you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) Application.Exit();
        }
        private void RegistrationForm_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }
    }
}
