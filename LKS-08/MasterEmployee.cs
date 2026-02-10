using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public partial class MasterEmployee : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        Employee employee = new Employee();
        bool isInsert;
        public MasterEmployee()
        {
            InitializeComponent();
        }

        private void MasterEmployee_Load(object sender, EventArgs e)
        {
            FetchData();
            comboBox();
            awal();
        }

        private void FetchData(string search = "")
        {
            var listData = db.Employees
                .Where(x =>
                    x.Name.Contains(search) ||
                    x.Email.Contains(search) ||
                    x.PhoneNumber.Contains(search)
                ).ToList();

            dgvEmployee.Rows.Clear();
            foreach (var employee in listData)
            {
                dgvEmployee.Rows.Add(employee.ID, employee.Name, employee.Email, employee.PhoneNumber, employee.PositionID, employee.BirthDate?.ToString("dd-MM-yyyy"));
            }

        }
        private void awal()
        {
            panel1.Enabled = false;
            panel2.Enabled = false;
            panel3.Enabled = true;
            panel4.Enabled = false;
            HelperFunction.ClearData(panel1);
        }
        private void comboBox ()
        {
            var item = db.Positionns.Select(x => new {x.ID, x.Name}).ToList();
            cboPosition.DataSource = item;
            cboPosition.ValueMember = "ID";
            cboPosition.DisplayMember = "Name";
        }

        private void dgvEmployee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("Please Select a Data Row", "Information");
                return;
            }

            try
            {
                var cellValue = dgvEmployee.Rows[e.RowIndex].Cells[0].Value;
                if (cellValue != null)
                {
                    int id = Convert.ToInt32(cellValue);
                    employee = db.Employees.FirstOrDefault(x => x.ID == id);

                    if (employee != null)
                    {
                        txtID.Text = employee.ID.ToString();
                        txtNama.Text = employee.Name;
                        txtEmail.Text = employee.Email;
                        txtPassword.Text = "";
                        txtPasword2.Text = "";
                        txtPhoneNumber.Text = employee.PhoneNumber;

                        if (employee.BirthDate != null)
                            dtpBirthDate.Value =  ((DateTime)employee.BirthDate).Date;

                        cboPosition.SelectedValue = employee.PositionID;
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
            employee = new Employee();
            HelperFunction.ClearData(panel1);
            HelperFunction.ClearData(panel4);
            panel1.Enabled = true;
            panel4.Enabled = true;
            panel3.Enabled = false;
            panel2.Enabled = true;

            txtID.Text = generateID();
        }
        private string generateID()
        {
            var lastHeader = db.Employees
                .Where(x => x.ID == x.ID)
                .OrderByDescending(x => x.ID)
                .FirstOrDefault();

            int nextSeq = 1;
            if (lastHeader != null)
            {
                string lastSeqStr = lastHeader.ID.ToString();
                nextSeq = int.Parse(lastSeqStr) + 1;
            }

            return nextSeq.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All Field Cannot Be empty!", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (!txtEmail.Text.Contains("@") && !txtEmail.Text.Contains("."))
            {
                MessageBox.Show("Email must be valid format.\r\n", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (!txtPhoneNumber.Text.StartsWith("+"))
            {
                MessageBox.Show("Phone number must be start with \"+\" and another with digit", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (txtPasword2.Text != txtPassword.Text)
            {
                MessageBox.Show("Please confirm the right password", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            try
            {
                if (isInsert)
                {
                    employee = new Employee();  
                    
                    string encrypted = HelperFunction.EncryptSHA256(txtPassword.Text);
                    employee.Password = encrypted;

                    db.Employees.Add(employee);
                }
                else
                {
                    if (!string.IsNullOrWhiteSpace(txtPassword.Text))
                    {
                        if (txtPassword.Text != txtPasword2.Text)
                        {
                            MessageBox.Show("Password Confirmation Is Not Match!");
                            return;
                        }
                        employee.Password = HelperFunction.EncryptSHA256(txtPassword.Text);
                    }
                    else
                    {
                        employee.Password = HelperFunction.EncryptSHA256(txtPassword.Text);
                    }

                    //db.Entry(employee).State = System.Data.Entity.EntityState.Modified;
                }
                employee.ID = int.Parse(txtID.Text);
                employee.PositionID = Convert.ToInt32(cboPosition.SelectedValue);
                employee.Email = txtEmail.Text;
                employee.PhoneNumber = txtPhoneNumber.Text;
                employee.Name = txtNama.Text;
                employee.BirthDate = dtpBirthDate.Value;
                
                db.SaveChanges();
                MessageBox.Show(isInsert ? "insert Succes" : "Update Succes!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            panel4.Enabled = true;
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
            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete the employee? '{employee.Name}'?",
                                         "Confirm Delete",
                                         MessageBoxButtons.YesNo,
                                         MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    db.Employees.Remove(employee);
                    db.SaveChanges();

                    MessageBox.Show("Data deleted successfully!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FetchData();
                    awal();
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
            this.Hide();
        }
    }
}
