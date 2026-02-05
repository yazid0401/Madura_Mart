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
            
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            new MasterMain().Show();
            this.Hide();


            //UNCOMMENT CODE DI BAWAH INI JIKA INGIN ADA LOGIC LOGIN

            //if (!HelperFunction.CheckBlank(panel1))
            //{
            //    MessageBox.Show("Tolong isi semua field!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //    return;
            //}

            //var dataCheck = db.Employees.FirstOrDefault(x => x.Email == txtEmail.Text);

            //if (dataCheck != null)
            //{
            //    bool isPasswordMatch = HelperFunction.VerifySHA256(txtPassword.Text, dataCheck.Password);
            //    if (isPasswordMatch)
            //    {
            //        if (dataCheck.PositionID == 1)
            //        {
            //            MessageBox.Show("Login Berhasil!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            //            new MasterMain().Show();
            //            this.Hide();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Anda tidak memiliki akses ke halaman ini.", "Akses Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            //        }
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Email tidak terdaftar!", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}
        }
    }
}
