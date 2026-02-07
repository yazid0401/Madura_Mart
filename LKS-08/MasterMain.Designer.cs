namespace LKS_08
{
    partial class MasterMain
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
            this.menuModel = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.btnExit = new System.Windows.Forms.ToolStripMenuItem();
            this.manageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMember = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.menuProduct = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTransaction = new System.Windows.Forms.ToolStripMenuItem();
            this.menuPurchase = new System.Windows.Forms.ToolStripMenuItem();
            this.menuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.menuModel.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuModel
            // 
            this.menuModel.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuModel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.manageToolStripMenuItem,
            this.menuTransaction});
            this.menuModel.Location = new System.Drawing.Point(0, 0);
            this.menuModel.Name = "menuModel";
            this.menuModel.Size = new System.Drawing.Size(1150, 28);
            this.menuModel.TabIndex = 0;
            this.menuModel.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnLogout,
            this.btnExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(46, 24);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // btnLogout
            // 
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(141, 26);
            this.btnLogout.Text = "LogOut";
            this.btnLogout.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // btnExit
            // 
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(141, 26);
            this.btnExit.Text = "Exit";
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // manageToolStripMenuItem
            // 
            this.manageToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuMember,
            this.menuEmployee,
            this.menuProduct});
            this.manageToolStripMenuItem.Name = "manageToolStripMenuItem";
            this.manageToolStripMenuItem.Size = new System.Drawing.Size(77, 24);
            this.manageToolStripMenuItem.Text = "Manage";
            // 
            // menuMember
            // 
            this.menuMember.Name = "menuMember";
            this.menuMember.Size = new System.Drawing.Size(158, 26);
            this.menuMember.Text = "Member";
            this.menuMember.Click += new System.EventHandler(this.mToolStripMenuItem_Click);
            // 
            // menuEmployee
            // 
            this.menuEmployee.Name = "menuEmployee";
            this.menuEmployee.Size = new System.Drawing.Size(158, 26);
            this.menuEmployee.Text = "Employee";
            this.menuEmployee.Click += new System.EventHandler(this.employeeToolStripMenuItem_Click);
            // 
            // menuProduct
            // 
            this.menuProduct.Name = "menuProduct";
            this.menuProduct.Size = new System.Drawing.Size(158, 26);
            this.menuProduct.Text = "Product";
            this.menuProduct.Click += new System.EventHandler(this.productToolStripMenuItem_Click);
            // 
            // menuTransaction
            // 
            this.menuTransaction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuPurchase,
            this.menuReport});
            this.menuTransaction.Name = "menuTransaction";
            this.menuTransaction.Size = new System.Drawing.Size(98, 24);
            this.menuTransaction.Text = "Transaction";
            // 
            // menuPurchase
            // 
            this.menuPurchase.Name = "menuPurchase";
            this.menuPurchase.Size = new System.Drawing.Size(224, 26);
            this.menuPurchase.Text = "Purchase";
            this.menuPurchase.Click += new System.EventHandler(this.purchaseToolStripMenuItem_Click);
            // 
            // menuReport
            // 
            this.menuReport.Name = "menuReport";
            this.menuReport.Size = new System.Drawing.Size(224, 26);
            this.menuReport.Text = "Report";
            this.menuReport.Click += new System.EventHandler(this.menuReport_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(870, 9);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(171, 16);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Welcome, (name) (position)";
            // 
            // MasterMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 757);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.menuModel);
            this.MainMenuStrip = this.menuModel;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "MasterMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MasterMain";
            this.Load += new System.EventHandler(this.MasterMain_Load);
            this.menuModel.ResumeLayout(false);
            this.menuModel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuModel;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem btnLogout;
        private System.Windows.Forms.ToolStripMenuItem btnExit;
        private System.Windows.Forms.ToolStripMenuItem manageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuMember;
        private System.Windows.Forms.ToolStripMenuItem menuEmployee;
        private System.Windows.Forms.ToolStripMenuItem menuProduct;
        private System.Windows.Forms.ToolStripMenuItem menuTransaction;
        private System.Windows.Forms.ToolStripMenuItem menuPurchase;
        private System.Windows.Forms.ToolStripMenuItem menuReport;
        private System.Windows.Forms.Label lblWelcome;
    }
}