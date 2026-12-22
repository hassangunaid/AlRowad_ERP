namespace AlRowad_ERP.Reports.Form
{
    partial class Frm_ReportViewer
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlReportHost = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            //
            // pnlReportHost
            //
            this.pnlReportHost.BackColor = System.Drawing.Color.White;
            this.pnlReportHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlReportHost.Location = new System.Drawing.Point(0, 0);
            this.pnlReportHost.Name = "pnlReportHost";
            this.pnlReportHost.Padding = new System.Windows.Forms.Padding(2);
            this.pnlReportHost.Size = new System.Drawing.Size(1100, 720);
            this.pnlReportHost.TabIndex = 0;
            //
            // Frm_ReportViewer
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1100, 720);
            this.Controls.Add(this.pnlReportHost);
            this.Name = "Frm_ReportViewer";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "عارض التقارير المركزي - نظام الرواد ERP";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlReportHost;
    }
}