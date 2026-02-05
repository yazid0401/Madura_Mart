using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public partial class MasterTransaction : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        Product product = new Product();
        DataTable dtCart = new DataTable();
        private int? selectedID;
        bool isInsert;
        public MasterTransaction()
        {
            InitializeComponent();
        }

        private void MasterTransaction_Load(object sender, EventArgs e)
        {
            FetchData();
            FetchDataDetail();
            awal();
        }


        private void FetchData(string search = "")
        {
            var listData = db.Products
                .Where(x =>
                    x.ID.Contains(search) ||
                    x.Name.Contains(search)
                ).ToList();

            dgvTransaction.Rows.Clear();
            foreach (var Transaction in listData)
            {
                dgvTransaction.Rows.Add(Transaction.ID, Transaction.Name, Transaction.Specification, Transaction.Price);
            }
        }

        private void FetchDataDetail ()
        {
            if (dtCart.Columns.Count == 0)
            {
                dtCart.Columns.Add("ProductID");
                dtCart.Columns.Add("Name");
                dtCart.Columns.Add("Qty", typeof(int));
                dtCart.Columns.Add("Price", typeof(int));
                dtCart.Columns.Add("SubTotal", typeof(int), "Qty * Price");
            }
            dgvTransactionDetail.DataSource = dtCart;
        }
        private void awal()
        {
            txtProduct.Enabled = false;
            txtPrice.Enabled = false;
            txtQty.Enabled = false;

            btnAdd.Enabled = false;
            btnRemove.Enabled = false;
            btnBuy.Enabled = dtCart.Rows.Count > 0;

            btnAdd.Text = "Add";

            HelperFunction.ClearData(panel1);
        }
        

        private void dgvTransaction_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("Silakan pilih baris data.", "Informasi");
                return;
            }

            try
            {
                var cellValue = dgvTransaction.Rows[e.RowIndex].Cells[0].Value;
                if(cellValue != null)
                {
                    string id = Convert.ToString(cellValue);
                    product = db.Products.FirstOrDefault(x => x.ID == id);
                    if (product != null)
                    {
                        txtProduct.Text = product.Name;
                        txtPrice.Text = product.Price.ToString();
                        txtQty.Text = "1";

                        btnAdd.Text = "Add";
                        isInsert = true;

                        txtQty.Enabled = true;
                        btnAdd.Enabled = true;
                        btnRemove.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Terjadi Kesalahan " + ex.Message, "Informasi");
            }
        }
        private void dgvTransactionDetail_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("Silakan pilih baris data.", "Informasi");
                return;
            }

            string id = dgvTransactionDetail.Rows[e.RowIndex].Cells["ProductID"].Value.ToString();

            DataRow row = dtCart.AsEnumerable().FirstOrDefault(x => x.Field<string>("ProductID") == id);

            if (row != null)
            {
                txtProduct.Text = row["ProductID"].ToString();
                txtQty.Text = row["Qty"].ToString();
                txtPrice.Text = row["Price"].ToString();

                isInsert = false;
                btnAdd.Text = "Edit";

                txtQty.Enabled = true;
                btnAdd.Enabled = true;
                btnRemove.Enabled = true;
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            HelperFunction.ClearData(panel1);
            panel1.Enabled = true;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            HelperFunction.ClearData(panel1);
            awal();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FetchData(txtSearch.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All Field Cannot Be empty!", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (int.Parse(txtQty.Text) <= 0)
            {
                MessageBox.Show("Qty must be greater than 0.", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string prodID = txtProduct.Text; 
                int qty = int.Parse(txtQty.Text);
                int price = int.Parse(txtPrice.Text);

                if (isInsert)
                {
                    DataRow existingRow = dtCart.AsEnumerable()
                        .FirstOrDefault(x => x.Field<string>("ProductID") == prodID);

                    if (existingRow != null)
                    {
                        existingRow["Qty"] = (int)existingRow["Qty"] + qty;
                    }
                    else
                    {
                        if (product != null)
                        {
                            dtCart.Rows.Add(product.ID, product.Name, qty, price);
                        }
                    }
                }
                else
                {
                    DataRow editRow = dtCart.AsEnumerable()
                        .FirstOrDefault(x => x.Field<string>("ProductID") == prodID);

                    if (editRow != null)
                    {
                        editRow["Qty"] = qty;
                    }
                }

                UpdateTotal();
                HelperFunction.ClearData(panel1);
                awal(); 
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvTransactionDetail.CurrentRow != null)
            {
                string id = dgvTransactionDetail.CurrentRow.Cells["ProductID"].Value.ToString();
                DataRow dr = dtCart.AsEnumerable().FirstOrDefault(x => x.Field<string>("ProductID") == id);

                if (dr != null)
                {
                    dtCart.Rows.Remove(dr);
                }

                UpdateTotal();
                awal();
            }
        }
        private void UpdateTotal()
        {
            int total = 0;
            foreach (DataRow row in dtCart.Rows)
            {
                total += Convert.ToInt32(row["SubTotal"]);
            }
            lblTotal.Text = total.ToString("N0"); 
            btnBuy.Enabled = dtCart.Rows.Count > 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new MasterMain().Show();
            this.Hide();
        }

        private void btnBuy_Click(object sender, EventArgs e)
        {
            int total = int.Parse(lblTotal.Text.Replace(".", ""));
            string id = dgvTransactionDetail.CurrentRow.Cells["ProductID"].Value.ToString();

            MasterPayment payment = new MasterPayment(total, dtCart, id);
            payment.Show();
            this.Hide();
        }
    }
}
