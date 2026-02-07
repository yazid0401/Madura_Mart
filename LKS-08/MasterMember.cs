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
    public partial class MasterMember : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        Member member = new Member();
        bool isInsert;
        public MasterMember()
        {
            InitializeComponent();
        }

        private void MasterMember_Load(object sender, EventArgs e)
        {
            FetchData();
            awal();
        }

        private void FetchData(string search = "")
        {
            var listData = db.Members
                .Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.PhoneNumber.Contains(search)
                ).ToList();

            dgvMember.Rows.Clear();
            foreach (var member in listData)
            {
                dgvMember.Rows.Add(member.ID, member.Name, member.Email, member.PhoneNumber);
            }

        }
        private void awal ()
        {
            panel1.Enabled = false;
            panel2.Enabled = false;
            panel3.Enabled = true;
        }

        private void dgvMember_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("Please select a data row.", "Information");
                return;
            }

            try
            {
                var cellValue = dgvMember.Rows[e.RowIndex].Cells[0].Value;
                if(cellValue != null)
                {
                    string id = Convert.ToString(cellValue);
                    member = db.Members.FirstOrDefault(x => x.ID == id);

                    if(member != null)
                    {
                        txtID.Text = member.ID;
                        txtNama.Text = member.Name;
                        txtEmail.Text = member.Email;
                        txtPhoneNumber.Text = member.PhoneNumber;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            isInsert = true; 
            member = new Member(); 
            HelperFunction.ClearData(panel1);
            panel1.Enabled= true;
            panel3.Enabled = false;
            panel2.Enabled= true;
            txtID.Text = generateID();
        }
        private string generateID()
        {
            string prefix = "M" + DateTime.Now.Year.ToString();

            var lastHeader = db.Members
                .Where(x => x.ID.StartsWith(prefix))
                .OrderByDescending(x => x.ID)
                .FirstOrDefault();

            int nextSeq = 1;
            if (lastHeader != null)
            {
                string lastSeqStr = lastHeader.ID.Substring(5);
                nextSeq = int.Parse(lastSeqStr) + 1;
            }

            return prefix + nextSeq.ToString().PadLeft(5, '0');
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All Field Cannot Be empty!", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (!txtEmail.Text.Contains("@") || !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Email must be valid format.", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (!txtPhoneNumber.Text.StartsWith("+"))
            {
                MessageBox.Show("Phone number must start with '+'", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (isInsert)
                {
                    member = new Member();
                    db.Members.Add(member);
                }
                else
                {
                    db.Entry(member).State = System.Data.Entity.EntityState.Modified;
                }

                member.ID = txtID.Text;
                member.Name = txtNama.Text;
                member.Email = txtEmail.Text;
                member.PhoneNumber = txtPhoneNumber.Text;

                db.SaveChanges();
                MessageBox.Show(isInsert ? "insert Succes" : "Update Succes!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HelperFunction.ClearData(panel1);
                awal();
                FetchData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            HelperFunction.ClearData(panel1);
            awal();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtID.Text == string.Empty)
            {
                MessageBox.Show("Please select data from the table first to change.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            isInsert = false;
            panel1.Enabled = true;
            panel3.Enabled = false;
            panel2.Enabled = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtID.Text == string.Empty)
            {
                MessageBox.Show("Please select data from the table first to change.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete the member '{member.Name}'?",
                                         "Confirmation Delete",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    db.Members.Remove(member);
                    db.SaveChanges();

                    MessageBox.Show("Data deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FetchData();
                    awal();
                    HelperFunction.ClearData(panel1);
                }
                catch (Exception)
                {

                    MessageBox.Show("Failed to delete data. This data may already be used in another transaction.\n\nDetail: ",
                                    "Error Database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FetchData(txtSearch.Text);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new MasterMain().Show(); 
            this.Close();
        }

        private void method()
        {

        }
    }
}
