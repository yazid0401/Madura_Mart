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
            



            //UNCOMMENT CODE DI BAWAH INI JIKA INGIN ADA LOGIC LOGIN

            // 1. Validasi input tidak boleh kosong
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All fields must be filled!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Enkripsi password input ke SHA-256
            string encryptedPassword = HelperFunction.EncryptSHA256(txtPassword.Text);

            // 3. Cari data yang Email DAN Password-nya cocok sekaligus (Sesuai validasi poin 1.b)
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
