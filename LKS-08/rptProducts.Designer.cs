namespace LKS_08
{
    partial class rptProducts
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.RptProductsView = new Microsoft.Reporting.WinForms.ReportViewer();
            this.SuspendLayout();
            // 
            // RptProductsView
            // 
            this.RptProductsView.Location = new System.Drawing.Point(12, 25);
            this.RptProductsView.Name = "RptProductsView";
            this.RptProductsView.ServerReport.BearerToken = null;
            this.RptProductsView.Size = new System.Drawing.Size(1099, 540);
            this.RptProductsView.TabIndex = 0;
            this.RptProductsView.Load += new System.EventHandler(this.RptProductsView_Load);
            // 
            // rptProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1123, 577);
            this.Controls.Add(this.RptProductsView);
            this.Name = "rptProducts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "rptProducts";
            this.Load += new System.EventHandler(this.rptProducts_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer RptProductsView;
    }
}