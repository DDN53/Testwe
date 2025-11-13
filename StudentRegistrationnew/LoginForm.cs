using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationnew
{
    public partial class LoginForm : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["Student"].ConnectionString;

        public LoginForm()
        {
            InitializeComponent();
            txtUsername.Focus();

            this.btnLogin.Click += new EventHandler(this.btnLogin_Click);
            this.btnClear.Click += new EventHandler(this.btnClear_Click);
            this.btnExit.Click += new EventHandler(this.btnExit_Click);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtUsername.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Do you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes) Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text; // for demo only

            using (SqlConnection con = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(1) FROM Logins WHERE Username=@u AND PasswordHash=@p", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);

                con.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count == 1)
                {
                    // login success: open RegistrationForm
                    this.Hide();
                    var regForm = new RegistrationForm();
                    regForm.FormClosed += (s, args) => this.Show(); // show login again on logout/close
                    regForm.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtUsername.Focus();
                }
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            string connStr = @"Data Source=DESKTOP-AIPH2QJ\SQLEXPRESS;Initial Catalog=Student;Integrated Security=True";

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    lblStatus.Text = "✅ Connected to Database";
                    lblStatus.ForeColor = Color.Green;
                }
            }
            catch
            {
                lblStatus.Text = "❌ Database connection failed";
                lblStatus.ForeColor = Color.Red;
            }
        }
    }
}
