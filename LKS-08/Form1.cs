using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public partial class FormLogin : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        Employee employee = new Employee();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            txtEmail.Text = "yasit@lks.com";
            txtPassword.Text = "yasit123";
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All fields must be filled!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string encryptedPassword = HelperFunction.EncryptSHA256(txtPassword.Text);

            var employee = db.Employees.FirstOrDefault(x => x.Email == txtEmail.Text && x.Password == encryptedPassword);


            if (employee != null)
            {
                MessageBox.Show("Login Success!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Session.LoggedInEmployee = employee;

                MasterMain main = new MasterMain();
                main.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Please Try Again, Your Data is not Valid!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
