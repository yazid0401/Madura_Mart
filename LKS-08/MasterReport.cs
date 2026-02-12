using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LKS_08
{
    public partial class MasterReport : Form
    {
        LKS_08Entities db = new LKS_08Entities();

        string[] monthNames = {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

        public MasterReport()
        {
            InitializeComponent();
        }

        private void MasterReport_Load(object sender, EventArgs e)
        {
            cboFrom.DataSource = monthNames.Clone();
            cboTo.DataSource = monthNames.Clone();

            setUpChart();
        }

        private void setUpChart()
        {
            chart1.Series.Clear();
            var series = new Series("Income");
            series.ChartType = SeriesChartType.Column;
            chart1.Series.Add(series);
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int startMonth = cboFrom.SelectedIndex + 1;
            int endMonth = cboTo.SelectedIndex + 1;

            if (startMonth > endMonth)
            {
                MessageBox.Show("Invalid month range selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int targetYear = 2025;

            try
            {
                var reportData = (from t in db.TransactionDetails
                                  join h in db.TransactionHeaders on t.HeaderID equals h.ID
                              where h.Date != null &&
                                        h.Date.Value.Month >= startMonth &&
                                        h.Date.Value.Month <= endMonth &&
                                        h.Date.Value.Year == targetYear
                              select new { t, h })
                              .ToList()
                              .GroupBy(x => x.h.Date.Value.Month)
                              .Select(g => new
                              {
                                  monthIndex = g.Key,
                                  monthName = monthNames[g.Key - 1],
                                  TotalIncome = g.Sum(x => (int?)x.t.Qty * x.t.Price) ?? 0
                              })
                              .OrderBy(x => x.monthIndex)
                              .ToList();

                dataGridView1.Rows.Clear();
                chart1.Series["Income"].Points.Clear();


                if (reportData.Count == 0)
                {
                    MessageBox.Show("No data found for year " + targetYear + " in this month range.", "Info");
                    return;
                }

                foreach (var item in reportData)
                {
                    decimal incomeValue = Convert.ToDecimal(item.TotalIncome);

                    dataGridView1.Rows.Add(item.monthName, incomeValue.ToString("N0"));
                    chart1.Series["Income"].Points.AddXY(item.monthName, incomeValue);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new MasterMain().Show();
            this.Hide();
        }

        private void txtReport_Click(object sender, EventArgs e)
        {
            new rptProducts().Show();

        }
    }
}
