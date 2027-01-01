using System;
using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    partial class UnitsForm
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

        private void InitializeComponent()
        {
            System.Windows.Forms.Label unit_IDLabel;
            System.Windows.Forms.Label unit_NameLabel;
            System.Windows.Forms.Label conversion_FactorLabel;
            System.Windows.Forms.Label label4;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            this.unit_IDTextBox = new System.Windows.Forms.TextBox();
            this.unit_NameTextBox = new System.Windows.Forms.TextBox();
            this.conversion_FactorTextBox = new System.Windows.Forms.TextBox();
            this.unitsDataGridView = new System.Windows.Forms.DataGridView();
            this.alRowadToolBar1 = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            unit_IDLabel = new System.Windows.Forms.Label();
            unit_NameLabel = new System.Windows.Forms.Label();
            conversion_FactorLabel = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.unitsDataGridView)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // alRowadToolBar1
            // 
            this.alRowadToolBar1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar1.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar1.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar1.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar1.Name = "alRowadToolBar1";
            this.alRowadToolBar1.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar1.TabIndex = 0;
            // 
            // unit_IDLabel
            // 
            unit_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            unit_IDLabel.Location = new System.Drawing.Point(14, 73);
            unit_IDLabel.Name = "unit_IDLabel";
            unit_IDLabel.Size = new System.Drawing.Size(96, 20);
            unit_IDLabel.TabIndex = 1;
            unit_IDLabel.Text = "رقم الوحدة :";
            unit_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // unit_IDTextBox
            // 
            this.unit_IDTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.unit_IDTextBox.Location = new System.Drawing.Point(116, 70);
            this.unit_IDTextBox.Name = "unit_IDTextBox";
            this.unit_IDTextBox.Size = new System.Drawing.Size(160, 24);
            this.unit_IDTextBox.TabIndex = 2;
            // 
            // unit_NameLabel
            // 
            unit_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            unit_NameLabel.Location = new System.Drawing.Point(300, 73);
            unit_NameLabel.Name = "unit_NameLabel";
            unit_NameLabel.Size = new System.Drawing.Size(96, 20);
            unit_NameLabel.TabIndex = 3;
            unit_NameLabel.Text = "اسم الوحدة :";
            unit_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // unit_NameTextBox
            // 
            this.unit_NameTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.unit_NameTextBox.Location = new System.Drawing.Point(402, 70);
            this.unit_NameTextBox.Name = "unit_NameTextBox";
            this.unit_NameTextBox.Size = new System.Drawing.Size(260, 24);
            this.unit_NameTextBox.TabIndex = 4;
            // 
            // conversion_FactorLabel
            // 
            conversion_FactorLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            conversion_FactorLabel.Location = new System.Drawing.Point(686, 73);
            conversion_FactorLabel.Name = "conversion_FactorLabel";
            conversion_FactorLabel.Size = new System.Drawing.Size(102, 20);
            conversion_FactorLabel.TabIndex = 5;
            conversion_FactorLabel.Text = "معامل التحويل:";
            conversion_FactorLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // conversion_FactorTextBox
            // 
            this.conversion_FactorTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.conversion_FactorTextBox.Location = new System.Drawing.Point(794, 70);
            this.conversion_FactorTextBox.Name = "conversion_FactorTextBox";
            this.conversion_FactorTextBox.Size = new System.Drawing.Size(160, 24);
            this.conversion_FactorTextBox.TabIndex = 6;
            // 
            // unitsDataGridView
            // 
            this.unitsDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.unitsDataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.unitsDataGridView.ColumnHeadersHeight = 34;
            this.unitsDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.unitsDataGridView.Location = new System.Drawing.Point(14, 106);
            this.unitsDataGridView.Name = "unitsDataGridView";
            this.unitsDataGridView.RowHeadersVisible = false;
            this.unitsDataGridView.RowHeadersWidth = 42;
            this.unitsDataGridView.RowTemplate.Height = 26;
            this.unitsDataGridView.Size = new System.Drawing.Size(1152, 508);
            this.unitsDataGridView.TabIndex = 7;
            // 
            // pnlAuditBar
            // 
            pnlAuditBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            pnlAuditBar.BackColor = System.Drawing.Color.FromArgb(238, 242, 247);
            pnlAuditBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlAuditBar.Controls.Add(label3);
            pnlAuditBar.Controls.Add(this.txt_CreatedBy);
            pnlAuditBar.Controls.Add(label1);
            pnlAuditBar.Controls.Add(this.txt_CreatedAt);
            pnlAuditBar.Controls.Add(label2);
            pnlAuditBar.Controls.Add(this.txt_UpdatedBy);
            pnlAuditBar.Controls.Add(label4);
            pnlAuditBar.Controls.Add(this.txt_UpdatedAt);
            pnlAuditBar.Location = new System.Drawing.Point(0, 622);
            pnlAuditBar.Margin = new System.Windows.Forms.Padding(0);
            pnlAuditBar.Name = "pnlAuditBar";
            pnlAuditBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            pnlAuditBar.Size = new System.Drawing.Size(1180, 58);
            pnlAuditBar.TabIndex = 63;
            pnlAuditBar.Tag = "ONYX_AUDIT_FOOTER";
            // 
            // label3 (CreatedBy)
            // 
            label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label3.Location = new System.Drawing.Point(1070, 8);
            label3.Name = "label3";
            label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label3.Size = new System.Drawing.Size(94, 22);
            label3.TabIndex = 0;
            label3.Text = "مدخل السجل";
            label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedBy
            // 
            this.txt_CreatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_CreatedBy.Location = new System.Drawing.Point(802, 5);
            this.txt_CreatedBy.Name = "txt_CreatedBy";
            this.txt_CreatedBy.ReadOnly = true;
            this.txt_CreatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedBy.TabIndex = 1;
            this.txt_CreatedBy.Tag = "Created_By";
            // 
            // label1 (CreatedAt)
            // 
            label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label1.Location = new System.Drawing.Point(1070, 34);
            label1.Name = "label1";
            label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label1.Size = new System.Drawing.Size(94, 22);
            label1.TabIndex = 2;
            label1.Text = "تاريخ الإدخال";
            label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_CreatedAt
            // 
            this.txt_CreatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_CreatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_CreatedAt.Location = new System.Drawing.Point(802, 31);
            this.txt_CreatedAt.Name = "txt_CreatedAt";
            this.txt_CreatedAt.ReadOnly = true;
            this.txt_CreatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_CreatedAt.TabIndex = 3;
            this.txt_CreatedAt.Tag = "Created_At";
            // 
            // label2 (UpdatedBy)
            // 
            label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label2.Location = new System.Drawing.Point(680, 8);
            label2.Name = "label2";
            label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label2.Size = new System.Drawing.Size(96, 22);
            label2.TabIndex = 4;
            label2.Text = "معدل السجل";
            label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedBy
            // 
            this.txt_UpdatedBy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedBy.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_UpdatedBy.Location = new System.Drawing.Point(412, 5);
            this.txt_UpdatedBy.Name = "txt_UpdatedBy";
            this.txt_UpdatedBy.ReadOnly = true;
            this.txt_UpdatedBy.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedBy.TabIndex = 5;
            this.txt_UpdatedBy.Tag = "Updated_By";
            // 
            // label4 (UpdatedAt)
            // 
            label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            label4.Location = new System.Drawing.Point(680, 34);
            label4.Name = "label4";
            label4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            label4.Size = new System.Drawing.Size(96, 22);
            label4.TabIndex = 6;
            label4.Text = "تاريخ التعديل";
            label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_UpdatedAt
            // 
            this.txt_UpdatedAt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_UpdatedAt.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.txt_UpdatedAt.Location = new System.Drawing.Point(412, 31);
            this.txt_UpdatedAt.Name = "txt_UpdatedAt";
            this.txt_UpdatedAt.ReadOnly = true;
            this.txt_UpdatedAt.Size = new System.Drawing.Size(262, 22);
            this.txt_UpdatedAt.TabIndex = 7;
            this.txt_UpdatedAt.Tag = "Updated_At";
            // 
            // UnitsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(this.alRowadToolBar1);
            this.Controls.Add(this.unitsDataGridView);
            this.Controls.Add(unit_IDLabel);
            this.Controls.Add(this.unit_IDTextBox);
            this.Controls.Add(unit_NameLabel);
            this.Controls.Add(this.unit_NameTextBox);
            this.Controls.Add(conversion_FactorLabel);
            this.Controls.Add(this.conversion_FactorTextBox);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "UnitsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "تعريف الوحدات";
            this.Load += new System.EventHandler(this.UnitsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.unitsDataGridView)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.TextBox unit_IDTextBox;
        private System.Windows.Forms.TextBox unit_NameTextBox;
        private System.Windows.Forms.TextBox conversion_FactorTextBox;
        private System.Windows.Forms.DataGridView unitsDataGridView;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar1;
        private TextBox txt_UpdatedAt;
        private TextBox txt_UpdatedBy;
        private TextBox txt_CreatedBy;
        private TextBox txt_CreatedAt;
    }
}
