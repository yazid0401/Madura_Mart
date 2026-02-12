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
        Member SelectedMember = null;

        public MasterPayment(decimal total, DataTable cart)
        {
            InitializeComponent();
            this.totalToPay = total;
            this.dtCart = cart;
        }


        private void MasterPayment_Load(object sender, EventArgs e)
        {
            awal();
        }

        private void awal()
        {
            lblTotal.Text = totalToPay.ToString("N0");
            btnPay.Enabled = false;
            txtID.Clear();

            rbCash.Checked = true;
            txtCard.Enabled = false;
            txtCard.Clear();

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            string inputName = txtID.Text.Trim();

            if (string.IsNullOrEmpty(inputName))
            {
                MessageBox.Show("Please enter Member Name first!", "Warning");
                return;
            }

            SelectedMember = db.Members.FirstOrDefault(x => x.Name == inputName);

            if (SelectedMember == null)
            {
                MessageBox.Show("Member Name not found!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnPay.Enabled = false;
            }
            else
            {
                MessageBox.Show("Member Found: " + SelectedMember.ID, "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnPay.Enabled = true; 
            }
        }

        private string generateID()
        {
            string prefix = "2025" + DateTime.Now.ToString("MM");

            var lastHeader = db.TransactionHeaders
                .Where(x => x.ID.StartsWith(prefix))
                .OrderByDescending(x =>  x.ID)
                .FirstOrDefault();

            int nextSeq = 1;
            if (lastHeader != null)
            {
                string lastSeqStr = lastHeader.ID.Substring(6);
                nextSeq = int.Parse(lastSeqStr) + 1;
            }

            return prefix + nextSeq.ToString().PadLeft(5, '0');
        }
        private void btnPay_Click(object sender, EventArgs e)
        {
            if (rbCard.Checked)
            {
                if (txtCard.Text == string.Empty)
                {
                    MessageBox.Show("Card Field Cannot Be empty!", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    return;
                }
                if(!long.TryParse(txtCard.Text, out _))
                {
                    MessageBox.Show("Card Number must be numeric.", "Warning");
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
                    EmployeeID = Session.LoggedInEmployee.ID,
                    Date = DateTime.Now,
                    PaymentType = rbCash.Checked ? "CASH" : "CARD",
                    CardNumber = rbCard.Checked ? txtCard.Text : ""
                };
                db.TransactionHeaders.Add(header);

                foreach(DataRow row in dtCart.Rows)
                {
                    TransactionDetail detail = new TransactionDetail
                    {
                        HeaderID = newID,
                        ProductID = row["ProductID"].ToString(),
                        Qty = Convert.ToInt32(row["Qty"]),
                        Price = Convert.ToInt32(row["Price"])
                    };
                    db.TransactionDetails.Add(detail);
                }

                db.SaveChanges();
                MessageBox.Show("Transaction saved successfully! ID: " + newID, "Success");

                this.Close();
            }
            catch (Exception ex)
            {
                var innerException = ex.InnerException;
                while (innerException?.InnerException != null)
                {
                    innerException = innerException.InnerException;
                }

                string msg = innerException != null ? innerException.Message : ex.Message;
                MessageBox.Show("Database Error: " + msg, "Error Detail");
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
