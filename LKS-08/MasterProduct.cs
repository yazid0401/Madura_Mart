using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LKS_08
{
    public partial class MasterProduct : Form
    {
        LKS_08Entities db = new LKS_08Entities();
        Product Product = new Product();
        private int? selectedID;
        bool isInsert;
        private string selectedFilePath = "";
        public MasterProduct()
        {
            InitializeComponent();
        }

        private void MasterProduct_Load(object sender, EventArgs e)
        {
            FetchData();
            awal();
            txtImagePath.Enabled = false;
        }

        private void FetchData(string search = "")
        {
            var listData = db.Products
                .Where(x =>
                    x.ID.Contains(search) ||
                    x.Name.Contains(search) 
                ).ToList();

            dgvProduct.Rows.Clear();
            foreach (var Product in listData)
            {
                dgvProduct.Rows.Add(Product.ID, Product.Name, Product.Specification, Product.Price);
            }


        }
        private void awal()
        {
            panel1.Enabled = false;
            panel2.Enabled = false;
            panel3.Enabled = true;
            HelperFunction.ClearData(panel1);
        }

        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                MessageBox.Show("Please Select a Data Row", "Information");
                return;
            }

            try
            {
                var cellValue = dgvProduct.Rows[e.RowIndex].Cells[0].Value;
                if (cellValue != null)
                {
                    string id = Convert.ToString(cellValue);
                    Product = db.Products.FirstOrDefault(x => x.ID == id);

                    if (Product != null)
                    {
                        txtID.Text = Product.ID;
                        txtNama.Text = Product.Name;
                        txtSpecification.Text = Product.Specification;
                        nudPrice.Value = (decimal)Product.Price;

                        txtImagePath.Text = Product.ImagePath;

                        if (!string.IsNullOrEmpty(Product.ImagePath))
                        {
                            // Gabungkan path folder aplikasi dengan path dari database
                            string fullPath = Application.StartupPath + Product.ImagePath.Replace("/", "\\");

                            if (File.Exists(fullPath))
                            {
                                pbImage.ImageLocation = fullPath;
                            }
                            else
                            {
                                pbImage.Image = null; // Jika file tidak ditemukan fisik
                            }
                        }
                        else
                        {
                            pbImage.Image = null; // Jika di database kosong
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: "+ ex.Message, "Information");
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            isInsert = true;
            Product = new Product();
            HelperFunction.ClearData(panel1);
            panel1.Enabled = true;
            panel3.Enabled = false;
            panel2.Enabled = true;

            txtID.Text = generateID();
        }

        private string generateID()
        {
            string prefix = "PR";

            var lastHeader = db.Products
                .Where(x => x.ID.StartsWith(prefix))
                .OrderByDescending(x => x.ID)
                .FirstOrDefault();

            int nextSeq = 1;
            if (lastHeader != null)
            {
                string lastSeqStr = lastHeader.ID.Substring(2);
                nextSeq = int.Parse(lastSeqStr) + 1;
            }

            return prefix + nextSeq.ToString().PadLeft(4, '0');
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!HelperFunction.CheckBlank(panel1))
            {
                MessageBox.Show("All Field Cannot Be empty!", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (nudPrice.Value <= 1)
            {
                MessageBox.Show("Price must be greater than 0.\r\n", "Warning!", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                return;
            }
            if (isInsert && string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Please select a product image.", "Warning!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (isInsert)
                {
                    Product = new Product();
                    db.Products.Add(Product);
                }
                else
                {
                    db.Entry(Product).State = System.Data.Entity.EntityState.Modified;
                }
                if (!string.IsNullOrEmpty(selectedFilePath))
                {
                    // Tentukan folder tujuan (folder 'img' di lokasi aplikasi)
                    string folderPath = Path.Combine(Application.StartupPath, "img");
                    if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                    // Beri nama file unik (ID + nama file asli) untuk menghindari duplikasi
                    string fileName = txtID.Text + "_" + Path.GetFileName(selectedFilePath);
                    string destFile = Path.Combine(folderPath, fileName);

                    // Copy file ke folder tujuan (true = overwrite jika file sudah ada)
                    File.Copy(selectedFilePath, destFile, true);

                    // Simpan path relatif ke database agar aplikasi portable
                    Product.ImagePath = "/img/" + fileName;
                }
                Product.ID = txtID.Text;
                Product.Name = txtNama.Text;
                Product.Specification = txtSpecification.Text;
                Product.Price = (int)nudPrice.Value;

                db.SaveChanges();
                MessageBox.Show(isInsert ? "insert Succes" : "Update Succes!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                HelperFunction.ClearData(panel1);
                awal();
                FetchData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            DialogResult confirm = MessageBox.Show($"Deleting product '{Product.Name}' will delete all transaction history associated with this product. Are you sure?",
                                 "Confirmation Delete",
                                 MessageBoxButtons.YesNo,
                                 MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var relatedDetails = db.TransactionDetails.Where(x => x.ProductID == Product.ID).ToList();

                    if (relatedDetails.Count > 0)
                    {
                        db.TransactionDetails.RemoveRange(relatedDetails);
                    }

                    db.Products.Remove(Product);
                    db.SaveChanges();

                    MessageBox.Show("Product data and related transaction history have been successfully deleted!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FetchData();
                    HelperFunction.ClearData(panel1);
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

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Images|*.jpg;*.jpeg;*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog1.FileName; // Path asal (misal di Desktop)
                txtImagePath.Text = openFileDialog1.FileName;

                pbImage.ImageLocation = selectedFilePath;
                //pbImage.Image = Image.FromFile(selectedFilePath); // Tampilkan di PictureBox
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new MasterMain().Show();
            this.Hide();
        }

        private void txtPhoto_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
