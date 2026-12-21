namespace AlRowad_ERP.Forms
{
    partial class Frm_ShipmentHelperEngine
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
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.cmbViewMode = new System.Windows.Forms.ComboBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.pnlLegend = new System.Windows.Forms.Panel();
            this.lblLegend = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.lblShipmentsHeader = new System.Windows.Forms.Label();
            this.dgv_Shipments = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.lblLinesHeader = new System.Windows.Forms.Label();
            this.dgv_Lines = new AlRowad_ERP.UI.Controls.AlRowadDataGridView();
            this.pnlActions = new System.Windows.Forms.Panel();
            this.lblSelectedInfo = new System.Windows.Forms.Label();
            this.lblReason = new System.Windows.Forms.Label();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.btnResetEvaluation = new System.Windows.Forms.Button();
            this.btnCancelShipment = new System.Windows.Forms.Button();
            this.btnRestoreShipment = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();

            this.pnlTop.SuspendLayout();
            this.pnlLegend.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Shipments)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Lines)).BeginInit();
            this.pnlActions.SuspendLayout();
            this.SuspendLayout();

            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.btnRefresh);
            this.pnlTop.Controls.Add(this.txtSearch);
            this.pnlTop.Controls.Add(this.lblSearch);
            this.pnlTop.Controls.Add(this.cmbViewMode);
            this.pnlTop.Controls.Add(this.lblMode);
            this.pnlTop.Controls.Add(this.lblTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1280, 92);
            this.pnlTop.TabIndex = 0;

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(25, 65, 115);
            this.lblTitle.Location = new System.Drawing.Point(16, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 28);
            this.lblTitle.Text = "المحرك المساعد — مركز التحكم الرقابي وإلغاء واستعادة الحمولات";

            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblMode.Location = new System.Drawing.Point(16, 52);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(80, 21);
            this.lblMode.Text = "نطاق العرض:";

            // 
            // cmbViewMode
            // 
            this.cmbViewMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbViewMode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbViewMode.Location = new System.Drawing.Point(110, 48);
            this.cmbViewMode.Name = "cmbViewMode";
            this.cmbViewMode.Size = new System.Drawing.Size(270, 29);
            this.cmbViewMode.TabIndex = 1;

            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(400, 52);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(110, 21);
            this.lblSearch.Text = "بحث (رقم / سائق):";

            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSearch.Location = new System.Drawing.Point(525, 48);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 29);
            this.txtSearch.TabIndex = 2;

            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(805, 46);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 33);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "تحديث (F5)";
            this.btnRefresh.UseVisualStyleBackColor = false;

            // 
            // pnlLegend
            // 
            this.pnlLegend.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlLegend.Controls.Add(this.lblLegend);
            this.pnlLegend.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLegend.Location = new System.Drawing.Point(0, 92);
            this.pnlLegend.Name = "pnlLegend";
            this.pnlLegend.Size = new System.Drawing.Size(1280, 32);
            this.pnlLegend.TabIndex = 1;

            // 
            // lblLegend
            // 
            this.lblLegend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLegend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegend.ForeColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.lblLegend.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblLegend.Text = "دليل الألوان:   [الأصفر] تقديري — قابل للإلغاء/الأرشفة   |   [الأزرق] مُقيّم فعلياً — قابل لفك التقييم فقط (الإلغاء محظور)   |   [الأخضر] مفوتر — محظور الإلغاء وفك التقييم   |   [الوردي] مؤرشف/ملغى — قابل للاستعادة";
            this.lblLegend.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // pnlActions
            // 
            this.pnlActions.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.pnlActions.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlActions.Controls.Add(this.btnClose);
            this.pnlActions.Controls.Add(this.btnRestoreShipment);
            this.pnlActions.Controls.Add(this.btnCancelShipment);
            this.pnlActions.Controls.Add(this.btnResetEvaluation);
            this.pnlActions.Controls.Add(this.txtReason);
            this.pnlActions.Controls.Add(this.lblReason);
            this.pnlActions.Controls.Add(this.lblSelectedInfo);
            this.pnlActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlActions.Location = new System.Drawing.Point(0, 580);
            this.pnlActions.Name = "pnlActions";
            this.pnlActions.Size = new System.Drawing.Size(1280, 140);
            this.pnlActions.TabIndex = 2;

            // 
            // lblSelectedInfo
            // 
            this.lblSelectedInfo.AutoSize = true;
            this.lblSelectedInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSelectedInfo.ForeColor = System.Drawing.Color.DarkSlateBlue;
            this.lblSelectedInfo.Location = new System.Drawing.Point(16, 10);
            this.lblSelectedInfo.Name = "lblSelectedInfo";
            this.lblSelectedInfo.Size = new System.Drawing.Size(320, 21);
            this.lblSelectedInfo.Text = "لم يتم تحديد حمولة بعد.";

            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblReason.ForeColor = System.Drawing.Color.DarkRed;
            this.lblReason.Location = new System.Drawing.Point(16, 44);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(210, 21);
            this.lblReason.Text = "السبب الإجباري للتوثيق الرقابي * :";

            // 
            // txtReason
            // 
            this.txtReason.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtReason.Location = new System.Drawing.Point(245, 40);
            this.txtReason.MaxLength = 400;
            this.txtReason.Name = "txtReason";
            this.txtReason.Size = new System.Drawing.Size(1010, 29);
            this.txtReason.TabIndex = 4;

            // 
            // btnResetEvaluation
            // 
            this.btnResetEvaluation.BackColor = System.Drawing.Color.FromArgb(230, 126, 34);
            this.btnResetEvaluation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetEvaluation.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetEvaluation.ForeColor = System.Drawing.Color.White;
            this.btnResetEvaluation.Location = new System.Drawing.Point(16, 84);
            this.btnResetEvaluation.Name = "btnResetEvaluation";
            this.btnResetEvaluation.Size = new System.Drawing.Size(230, 40);
            this.btnResetEvaluation.TabIndex = 5;
            this.btnResetEvaluation.Text = "فك التقييم الفعلي (إعادة لتقديري)";
            this.btnResetEvaluation.UseVisualStyleBackColor = false;

            // 
            // btnCancelShipment
            // 
            this.btnCancelShipment.BackColor = System.Drawing.Color.FromArgb(192, 57, 43);
            this.btnCancelShipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelShipment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelShipment.ForeColor = System.Drawing.Color.White;
            this.btnCancelShipment.Location = new System.Drawing.Point(260, 84);
            this.btnCancelShipment.Name = "btnCancelShipment";
            this.btnCancelShipment.Size = new System.Drawing.Size(220, 40);
            this.btnCancelShipment.TabIndex = 6;
            this.btnCancelShipment.Text = "إلغاء / أرشفة الحمولة التقديرية";
            this.btnCancelShipment.UseVisualStyleBackColor = false;

            // 
            // btnRestoreShipment
            // 
            this.btnRestoreShipment.BackColor = System.Drawing.Color.FromArgb(39, 174, 96);
            this.btnRestoreShipment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestoreShipment.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRestoreShipment.ForeColor = System.Drawing.Color.White;
            this.btnRestoreShipment.Location = new System.Drawing.Point(494, 84);
            this.btnRestoreShipment.Name = "btnRestoreShipment";
            this.btnRestoreShipment.Size = new System.Drawing.Size(210, 40);
            this.btnRestoreShipment.TabIndex = 7;
            this.btnRestoreShipment.Text = "استعادة الحمولة من الأرشيف";
            this.btnRestoreShipment.UseVisualStyleBackColor = false;

            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(1145, 84);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(110, 40);
            this.btnClose.TabIndex = 8;
            this.btnClose.Text = "إغلاق";
            this.btnClose.UseVisualStyleBackColor = false;

            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 124);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitMain.Panel1.Controls.Add(this.dgv_Shipments);
            this.splitMain.Panel1.Controls.Add(this.lblShipmentsHeader);
            this.splitMain.Panel2.Controls.Add(this.dgv_Lines);
            this.splitMain.Panel2.Controls.Add(this.lblLinesHeader);
            this.splitMain.Size = new System.Drawing.Size(1280, 456);
            this.splitMain.SplitterDistance = 250;
            this.splitMain.TabIndex = 3;

            // 
            // lblShipmentsHeader
            // 
            this.lblShipmentsHeader.BackColor = System.Drawing.Color.FromArgb(230, 236, 245);
            this.lblShipmentsHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblShipmentsHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblShipmentsHeader.Height = 28;
            this.lblShipmentsHeader.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblShipmentsHeader.Text = "قائمة الحمولات:";
            this.lblShipmentsHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgv_Shipments
            // 
            this.dgv_Shipments.AllowUserToAddRows = false;
            this.dgv_Shipments.AllowUserToDeleteRows = false;
            this.dgv_Shipments.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Shipments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Shipments.MultiSelect = false;
            this.dgv_Shipments.Name = "dgv_Shipments";
            this.dgv_Shipments.ReadOnly = true;
            this.dgv_Shipments.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv_Shipments.RowHeadersVisible = false;
            this.dgv_Shipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Shipments.TabIndex = 0;

            // 
            // lblLinesHeader
            // 
            this.lblLinesHeader.BackColor = System.Drawing.Color.FromArgb(230, 236, 245);
            this.lblLinesHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLinesHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLinesHeader.Height = 28;
            this.lblLinesHeader.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblLinesHeader.Text = "معاينة سطور الحمولة المحددة (للقراءة فقط قبل اتخاذ أي إجراء):";
            this.lblLinesHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // dgv_Lines
            // 
            this.dgv_Lines.AllowUserToAddRows = false;
            this.dgv_Lines.AllowUserToDeleteRows = false;
            this.dgv_Lines.BackgroundColor = System.Drawing.Color.White;
            this.dgv_Lines.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_Lines.MultiSelect = false;
            this.dgv_Lines.Name = "dgv_Lines";
            this.dgv_Lines.ReadOnly = true;
            this.dgv_Lines.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgv_Lines.RowHeadersVisible = false;
            this.dgv_Lines.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_Lines.TabIndex = 0;

            // 
            // Frm_ShipmentHelperEngine
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlActions);
            this.Controls.Add(this.pnlLegend);
            this.Controls.Add(this.pnlTop);
            this.Name = "Frm_ShipmentHelperEngine";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المحرك المساعد — إدارة وإلغاء واستعادة الحمولات";

            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlLegend.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Shipments)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_Lines)).EndInit();
            this.pnlActions.ResumeLayout(false);
            this.pnlActions.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.ComboBox cmbViewMode;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Panel pnlLegend;
        private System.Windows.Forms.Label lblLegend;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Label lblShipmentsHeader;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgv_Shipments;
        private System.Windows.Forms.Label lblLinesHeader;
        private AlRowad_ERP.UI.Controls.AlRowadDataGridView dgv_Lines;
        private System.Windows.Forms.Panel pnlActions;
        private System.Windows.Forms.Label lblSelectedInfo;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Button btnResetEvaluation;
        private System.Windows.Forms.Button btnCancelShipment;
        private System.Windows.Forms.Button btnRestoreShipment;
        private System.Windows.Forms.Button btnClose;
    }
}