using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public partial class MasterPayment : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        decimal totalToPay;
        DataTable dtCart;
        string passedMember;
        Member SelectedMember = null;

        public MasterPayment(decimal total, DataTable cart, string MemberID)
        {
            InitializeComponent();
            this.totalToPay = total;
            this.dtCart = cart;
            this.passedMember = MemberID;
        }


        private void MasterPayment_Load(object sender, EventArgs e)
        {
            awal();
        }

        private void awal()
        {
            txtID.Text = passedMember;
            lblTotal.Text = totalToPay.ToString("N0");
            btnPay.Enabled = false;

            rbCash.Checked = true;
            txtCard.Enabled = false;
            txtCard.Clear();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string id = txtID.Text.Trim();
            SelectedMember = db.Members.FirstOrDefault(x => x.ID == id);

            if (SelectedMember == null)
            {
                MessageBox.Show("Member ID not found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnPay.Enabled = false;
            }
            else
            {
                MessageBox.Show("Member found!" + SelectedMember.Name, "Information");
                btnPay.Enabled = true;
            }
        }

        private string generateID()
        {
            string prefix = DateTime.Now.ToString("yyyyMM");

            var lastHeader = db.TransactionHeaders
                .Where(x => x.ID.StartsWith(prefix))
                .OrderByDescending(x =>  x.ID)
                .FirstOrDefault();

            int nextSeq = 1;
            if (lastHeader != null)
            {
                string lastSeqStr = lastHeader.ID.Substring(6);
                nextSeq = int.Parse(lastSeqStr);
            }                

            return prefix + nextSeq;
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (rbCard.Checked)
            {
                if (string.IsNullOrEmpty(txtCard.Text))
                {
                    MessageBox.Show("Card Number field must be filled.", "Warning");
                    return;
                }
                if (txtCard.Text.Length != 16)
                {
                    MessageBox.Show("Card Number length must be 16-digit long.", "Warning");
                    return;
                }
            }
            try
            {
                string newID = generateID();

                TransactionHeader header = new TransactionHeader
                {
                    ID = newID,
                    MemberID = SelectedMember.ID,
                    Date = DateTime.Now,
                    PaymentType = rbCash.Checked ? "Cash" : "Card",
                    CardNumber = rbCard.Checked ? txtCard.Text : null
                };
                db.TransactionHeaders.Add(header);

                foreach(DataRow row in dtCart.Rows)
                {
                    TransactionDetail detail = new TransactionDetail
                    {
                        HeaderID = newID,
                        ProductID = row["ProductID"].ToString(),
                        Qty = (int)row["Qty"],
                        Price = (int)row["Price"]
                    };
                    db.TransactionDetails.Add(detail);
                }

                db.SaveChanges();
                MessageBox.Show("Transaction saved successfully! ID: " + newID, "Success");

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.Message, "Database error");
            }
        }

        private void rbCard_CheckedChanged(object sender, EventArgs e)
        {
            txtCard.Enabled = rbCard.Checked;
            if (!rbCard.Checked) txtCard.Clear();
        }

        private void rbCash_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCash.Checked)
            {
                txtCard.Enabled = false;
                txtCard.Clear();
            }
        }
    }
}
