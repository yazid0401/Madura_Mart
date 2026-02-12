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
    public partial class rptProducts : Form
    {
        LKS_08Entities db = new LKS_08Entities();

        public rptProducts()
        {
            InitializeComponent();
        }

        private void rptProducts_Load(object sender, EventArgs e)
        {

            this.RptProductsView.RefreshReport();
        }

        private void RptProductsView_Load(object sender, EventArgs e)
        {
            this.RptProductsView.RefreshReport();
            var data = db.Products
                .Select(x => new TransProduct
                {
                    Id = x.ID,
                    Name = x.Name,
                    Specification = x.Specification,
                    Price = (int)x.Price,
                    ImagePath = x.ImagePath
                }).ToList();
            RptProductsView.Reset();
            RptProductsView.LocalReport.ReportEmbeddedResource =
                "LKS_08.RptProducts.rdlc";
            RptProductsView.LocalReport.DataSources.Clear();
            RptProductsView.LocalReport.DataSources.Add(new Microsoft.Reporting.WinForms.ReportDataSource("DataSetProducts", data));
            RptProductsView.RefreshReport();

        }
    }
}
