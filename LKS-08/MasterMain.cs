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
    public partial class MasterMain : Form
    {


        public MasterMain()
        {
            InitializeComponent();

        }
        private void MasterMain_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {Session.LoggedInEmployee.Name} ({Session.LoggedInEmployee.Positionn.Name})";
            SetPermission();
        }

        private void SetPermission()
        {
            menuEmployee.Visible = false;
            menuProduct.Visible = false;
            menuReport.Visible = false;
            menuMember.Visible = false;
            menuTransaction.Visible = false;

            if (Session.LoggedInEmployee != null)
            {
                if (Session.LoggedInEmployee.PositionID == 1)
                {
                    menuMember.Visible = true;
                    menuEmployee.Visible = true;
                    menuModel.Visible = true;
                    menuProduct.Visible = true;
                    menuTransaction.Visible = true;
                    menuReport.Visible = true;

                }
                else if (Session.LoggedInEmployee.PositionID == 2)
                {
                    menuMember.Visible = true;
                    menuTransaction.Visible = true;
                    menuModel.Visible = true;
                    menuEmployee.Visible = false;
                    menuProduct.Visible = false;
                    menuReport.Visible = false;

                }
            }
        }

        private void mToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new MasterMember().Show();
            this.Hide();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            new FormLogin().Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void employeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new MasterEmployee().Show();
            this.Hide();
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new MasterProduct().Show();
            this.Hide();
        }

        private void purchaseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new MasterTransaction().Show();
            this.Hide();
        }

        private void menuReport_Click(object sender, EventArgs e)
        {
            new MasterReport().Show();
            this.Hide();
        }
    }
}
