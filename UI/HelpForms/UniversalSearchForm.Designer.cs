namespace AlRowad_ERP.HelpForms
{
    partial class UniversalSearchForm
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
            this.txt_البحث_الفوري = new System.Windows.Forms.TextBox();
            this.grid_نتائج_البحث = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.btn_إلغاء = new System.Windows.Forms.Button();
            this.btn_تأكيد = new System.Windows.Forms.Button();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_نتائج_البحث)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.Controls.Add(this.txt_البحث_الفوري);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(4);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(18, 13, 18, 11);
            this.pnlTop.Size = new System.Drawing.Size(1056, 68);
            this.pnlTop.TabIndex = 0;
            // 
            // txt_البحث_الفوري
            // 
            this.txt_البحث_الفوري.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txt_البحث_الفوري.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txt_البحث_الفوري.Location = new System.Drawing.Point(18, 13);
            this.txt_البحث_الفوري.Margin = new System.Windows.Forms.Padding(4);
            this.txt_البحث_الفوري.Name = "txt_البحث_الفوري";
            this.txt_البحث_الفوري.Size = new System.Drawing.Size(1020, 37);
            this.txt_البحث_الفوري.TabIndex = 0;
            // 
            // grid_نتائج_البحث
            // 
            this.grid_نتائج_البحث.AllowUserToAddRows = false;
            this.grid_نتائج_البحث.AllowUserToDeleteRows = false;
            this.grid_نتائج_البحث.AllowUserToResizeRows = false;
            this.grid_نتائج_البحث.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid_نتائج_البحث.BackgroundColor = System.Drawing.Color.White;
            this.grid_نتائج_البحث.ColumnHeadersHeight = 38;
            this.grid_نتائج_البحث.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid_نتائج_البحث.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid_نتائج_البحث.Location = new System.Drawing.Point(0, 68);
            this.grid_نتائج_البحث.Margin = new System.Windows.Forms.Padding(4);
            this.grid_نتائج_البحث.MultiSelect = false;
            this.grid_نتائج_البحث.Name = "grid_نتائج_البحث";
            this.grid_نتائج_البحث.ReadOnly = true;
            this.grid_نتائج_البحث.RowHeadersVisible = false;
            this.grid_نتائج_البحث.RowHeadersWidth = 62;
            this.grid_نتائج_البحث.RowTemplate.Height = 30;
            this.grid_نتائج_البحث.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid_نتائج_البحث.Size = new System.Drawing.Size(1056, 489);
            this.grid_نتائج_البحث.TabIndex = 1;
            // 
            // pnlBottom
            // 
            this.pnlBottom.Controls.Add(this.lblCount);
            this.pnlBottom.Controls.Add(this.btn_إلغاء);
            this.pnlBottom.Controls.Add(this.btn_تأكيد);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 557);
            this.pnlBottom.Margin = new System.Windows.Forms.Padding(4);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlBottom.Size = new System.Drawing.Size(1056, 76);
            this.pnlBottom.TabIndex = 2;
            // 
            // lblCount
            // 
            this.lblCount.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCount.Location = new System.Drawing.Point(18, 18);
            this.lblCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCount.Name = "lblCount";
            this.lblCount.Size = new System.Drawing.Size(645, 39);
            this.lblCount.TabIndex = 2;
            this.lblCount.Text = "جاري التحميل...";
            this.lblCount.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_إلغاء
            // 
            this.btn_إلغاء.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_إلغاء.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn_إلغاء.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btn_إلغاء.Location = new System.Drawing.Point(681, 12);
            this.btn_إلغاء.Margin = new System.Windows.Forms.Padding(4);
            this.btn_إلغاء.Name = "btn_إلغاء";
            this.btn_إلغاء.Size = new System.Drawing.Size(172, 53);
            this.btn_إلغاء.TabIndex = 1;
            this.btn_إلغاء.Text = "إلغاء";
            this.btn_إلغاء.UseVisualStyleBackColor = true;
            // 
            // btn_تأكيد
            // 
            this.btn_تأكيد.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_تأكيد.BackColor = System.Drawing.Color.LightBlue;
            this.btn_تأكيد.Enabled = false;
            this.btn_تأكيد.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_تأكيد.Location = new System.Drawing.Point(866, 12);
            this.btn_تأكيد.Margin = new System.Windows.Forms.Padding(4);
            this.btn_تأكيد.Name = "btn_تأكيد";
            this.btn_تأكيد.Size = new System.Drawing.Size(172, 53);
            this.btn_تأكيد.TabIndex = 0;
            this.btn_تأكيد.Text = "موافق";
            this.btn_تأكيد.UseVisualStyleBackColor = false;
            // 
            // UniversalSearchForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btn_إلغاء;
            this.ClientSize = new System.Drawing.Size(1056, 633);
            this.Controls.Add(this.grid_نتائج_البحث);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(889, 561);
            this.Name = "UniversalSearchForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "البحث في النظام";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid_نتائج_البحث)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblCount;

        public System.Windows.Forms.TextBox txt_البحث_الفوري;
        public System.Windows.Forms.DataGridView grid_نتائج_البحث;
        public System.Windows.Forms.Button btn_تأكيد;
        public System.Windows.Forms.Button btn_إلغاء;
    }
}