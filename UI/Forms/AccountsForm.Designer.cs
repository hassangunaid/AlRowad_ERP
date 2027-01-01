using System.Windows.Forms;

namespace AlRowad_ERP.Forms
{
    partial class AccountsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    // دالة تدمير الكائنات وتطهير الذاكرة عند إغلاق الشاشة لمنع تسريب موارد النظام
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose(); // سيتم التعرف عليها الآن بنجاح 100%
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label acc_IDLabel;
            System.Windows.Forms.Label acc_NameLabel;
            System.Windows.Forms.Label acc_Name_EnLabel;
            System.Windows.Forms.Label parent_IDLabel;
            System.Windows.Forms.Label account_LevelLabel;
            System.Windows.Forms.Label acc_TypeLabel;
            System.Windows.Forms.Label acc_NatureLabel;
            System.Windows.Forms.Label report_TypeLabel;
            System.Windows.Forms.Label is_StoppedLabel;
            System.Windows.Forms.Label label1;
            System.Windows.Forms.Label label2;
            System.Windows.Forms.Label label3;
            System.Windows.Forms.Label label4;
            this.acc_ID = new System.Windows.Forms.TextBox();
            this.acc_Name = new System.Windows.Forms.TextBox();
            this.acc_Name_En = new System.Windows.Forms.TextBox();
            this.parent_ID = new System.Windows.Forms.TextBox();
            this.account_Level = new System.Windows.Forms.TextBox();
            this.acc_Type = new System.Windows.Forms.ComboBox();
            this.report_Type = new System.Windows.Forms.ComboBox();
            this.is_Stopped = new System.Windows.Forms.CheckBox();
            this.treeAccounts = new System.Windows.Forms.TreeView();
            this.alRowadToolBar = new AlRowad_ERP.UI.Controls.AlRowadToolBar();
            this.GrBox_currencies = new System.Windows.Forms.GroupBox();
            this.dgv_currencies = new System.Windows.Forms.DataGridView();
            this.Is_Active = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_Name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Is_Default = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Is_Frozen = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Cur_ID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.acc_Nature = new System.Windows.Forms.ComboBox();
            this.btnCollapseAll = new System.Windows.Forms.Button();
            this.btnExpandAll = new System.Windows.Forms.Button();
            this.Refresh = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.iconToolStripButton1 = new FontAwesome.Sharp.IconToolStripButton();
            this.txt_CreatedAt = new System.Windows.Forms.TextBox();
            this.txt_CreatedBy = new System.Windows.Forms.TextBox();
            this.txt_UpdatedAt = new System.Windows.Forms.TextBox();
            this.txt_UpdatedBy = new System.Windows.Forms.TextBox();
            System.Windows.Forms.Panel pnlAuditBar = new System.Windows.Forms.Panel();
            acc_IDLabel = new System.Windows.Forms.Label();
            acc_NameLabel = new System.Windows.Forms.Label();
            acc_Name_EnLabel = new System.Windows.Forms.Label();
            parent_IDLabel = new System.Windows.Forms.Label();
            account_LevelLabel = new System.Windows.Forms.Label();
            acc_TypeLabel = new System.Windows.Forms.Label();
            acc_NatureLabel = new System.Windows.Forms.Label();
            report_TypeLabel = new System.Windows.Forms.Label();
            is_StoppedLabel = new System.Windows.Forms.Label();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            this.GrBox_currencies.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).BeginInit();
            pnlAuditBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // acc_IDLabel
            // 
            acc_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_IDLabel.Cursor = System.Windows.Forms.Cursors.Default;
            acc_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_IDLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            acc_IDLabel.Location = new System.Drawing.Point(14, 71);
            acc_IDLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            acc_IDLabel.Name = "acc_IDLabel";
            acc_IDLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            acc_IDLabel.Size = new System.Drawing.Size(96, 20);
            acc_IDLabel.TabIndex = 23;
            acc_IDLabel.Text = "رقم الحساب:";
            acc_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_NameLabel
            // 
            acc_NameLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_NameLabel.Cursor = System.Windows.Forms.Cursors.Default;
            acc_NameLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_NameLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            acc_NameLabel.Location = new System.Drawing.Point(14, 101);
            acc_NameLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            acc_NameLabel.Name = "acc_NameLabel";
            acc_NameLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            acc_NameLabel.Size = new System.Drawing.Size(96, 20);
            acc_NameLabel.TabIndex = 25;
            acc_NameLabel.Text = "اسم الحساب:";
            acc_NameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_Name_EnLabel
            // 
            acc_Name_EnLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_Name_EnLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_Name_EnLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            acc_Name_EnLabel.Location = new System.Drawing.Point(14, 131);
            acc_Name_EnLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            acc_Name_EnLabel.Name = "acc_Name_EnLabel";
            acc_Name_EnLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            acc_Name_EnLabel.Size = new System.Drawing.Size(96, 20);
            acc_Name_EnLabel.TabIndex = 27;
            acc_Name_EnLabel.Text = "الاسم الإنجليزي:";
            acc_Name_EnLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // parent_IDLabel
            // 
            parent_IDLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            parent_IDLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            parent_IDLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            parent_IDLabel.Location = new System.Drawing.Point(324, 71);
            parent_IDLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            parent_IDLabel.Name = "parent_IDLabel";
            parent_IDLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            parent_IDLabel.Size = new System.Drawing.Size(134, 20);
            parent_IDLabel.TabIndex = 29;
            parent_IDLabel.Text = "رقم الحساب الرئيسي:";
            parent_IDLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // account_LevelLabel
            // 
            account_LevelLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            account_LevelLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            account_LevelLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            account_LevelLabel.Location = new System.Drawing.Point(466, 131);
            account_LevelLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            account_LevelLabel.Name = "account_LevelLabel";
            account_LevelLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            account_LevelLabel.Size = new System.Drawing.Size(92, 20);
            account_LevelLabel.TabIndex = 31;
            account_LevelLabel.Text = "مستوى الحساب:";
            account_LevelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_TypeLabel
            // 
            acc_TypeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_TypeLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_TypeLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            acc_TypeLabel.Location = new System.Drawing.Point(324, 161);
            acc_TypeLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            acc_TypeLabel.Name = "acc_TypeLabel";
            acc_TypeLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            acc_TypeLabel.Size = new System.Drawing.Size(82, 20);
            acc_TypeLabel.TabIndex = 33;
            acc_TypeLabel.Text = "نوع الحساب:";
            acc_TypeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_NatureLabel
            // 
            acc_NatureLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            acc_NatureLabel.Cursor = System.Windows.Forms.Cursors.Default;
            acc_NatureLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            acc_NatureLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            acc_NatureLabel.Location = new System.Drawing.Point(14, 161);
            acc_NatureLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            acc_NatureLabel.Name = "acc_NatureLabel";
            acc_NatureLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            acc_NatureLabel.Size = new System.Drawing.Size(96, 20);
            acc_NatureLabel.TabIndex = 35;
            acc_NatureLabel.Text = "طبيعة الحساب:";
            acc_NatureLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // report_TypeLabel
            // 
            report_TypeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            report_TypeLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            report_TypeLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            report_TypeLabel.Location = new System.Drawing.Point(14, 191);
            report_TypeLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            report_TypeLabel.Name = "report_TypeLabel";
            report_TypeLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            report_TypeLabel.Size = new System.Drawing.Size(96, 20);
            report_TypeLabel.TabIndex = 37;
            report_TypeLabel.Text = "نوع التقرير:";
            report_TypeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // is_StoppedLabel
            // 
            is_StoppedLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            is_StoppedLabel.Cursor = System.Windows.Forms.Cursors.Default;
            is_StoppedLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            is_StoppedLabel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            is_StoppedLabel.Location = new System.Drawing.Point(466, 101);
            is_StoppedLabel.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            is_StoppedLabel.Name = "is_StoppedLabel";
            is_StoppedLabel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            is_StoppedLabel.Size = new System.Drawing.Size(54, 20);
            is_StoppedLabel.TabIndex = 39;
            is_StoppedLabel.Tag = "Is_Stopped";
            is_StoppedLabel.Text = "إيقاف:";
            is_StoppedLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // acc_ID
            // 
            this.acc_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_ID.Location = new System.Drawing.Point(116, 68);
            this.acc_ID.Margin = new System.Windows.Forms.Padding(3);
            this.acc_ID.Name = "acc_ID";
            this.acc_ID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.acc_ID.Size = new System.Drawing.Size(192, 24);
            this.acc_ID.TabIndex = 24;
            this.acc_ID.Tag = "Acc_ID";
            // 
            // acc_Name
            // 
            this.acc_Name.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_Name.Location = new System.Drawing.Point(116, 98);
            this.acc_Name.Margin = new System.Windows.Forms.Padding(3);
            this.acc_Name.Name = "acc_Name";
            this.acc_Name.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.acc_Name.Size = new System.Drawing.Size(340, 24);
            this.acc_Name.TabIndex = 26;
            this.acc_Name.Tag = "Acc_Name";
            // 
            // acc_Name_En
            // 
            this.acc_Name_En.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_Name_En.Location = new System.Drawing.Point(116, 128);
            this.acc_Name_En.Margin = new System.Windows.Forms.Padding(3);
            this.acc_Name_En.Name = "acc_Name_En";
            this.acc_Name_En.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.acc_Name_En.Size = new System.Drawing.Size(340, 24);
            this.acc_Name_En.TabIndex = 28;
            this.acc_Name_En.Tag = "Acc_Name_En";
            // 
            // parent_ID
            // 
            this.parent_ID.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.parent_ID.Location = new System.Drawing.Point(466, 68);
            this.parent_ID.Margin = new System.Windows.Forms.Padding(3);
            this.parent_ID.Name = "parent_ID";
            this.parent_ID.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.parent_ID.Size = new System.Drawing.Size(188, 24);
            this.parent_ID.TabIndex = 30;
            this.parent_ID.Tag = "Parent_ID";
            // 
            // account_Level
            // 
            this.account_Level.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.account_Level.Location = new System.Drawing.Point(564, 128);
            this.account_Level.Margin = new System.Windows.Forms.Padding(3);
            this.account_Level.Name = "account_Level";
            this.account_Level.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.account_Level.Size = new System.Drawing.Size(90, 24);
            this.account_Level.TabIndex = 32;
            this.account_Level.Tag = "Account_Level";
            // 
            // acc_Type
            // 
            this.acc_Type.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_Type.Location = new System.Drawing.Point(412, 158);
            this.acc_Type.Margin = new System.Windows.Forms.Padding(3);
            this.acc_Type.Name = "acc_Type";
            this.acc_Type.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.acc_Type.Size = new System.Drawing.Size(242, 24);
            this.acc_Type.TabIndex = 34;
            this.acc_Type.Tag = "Acc_Type";
            // 
            // report_Type
            // 
            this.report_Type.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.report_Type.Location = new System.Drawing.Point(116, 188);
            this.report_Type.Margin = new System.Windows.Forms.Padding(3);
            this.report_Type.Name = "report_Type";
            this.report_Type.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.report_Type.Size = new System.Drawing.Size(192, 24);
            this.report_Type.TabIndex = 38;
            this.report_Type.Tag = "Report_Type";
            // 
            // is_Stopped
            // 
            this.is_Stopped.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.is_Stopped.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.is_Stopped.Location = new System.Drawing.Point(526, 98);
            this.is_Stopped.Margin = new System.Windows.Forms.Padding(3);
            this.is_Stopped.Name = "is_Stopped";
            this.is_Stopped.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.is_Stopped.Size = new System.Drawing.Size(24, 24);
            this.is_Stopped.TabIndex = 40;
            this.is_Stopped.UseVisualStyleBackColor = true;
            // 
            // treeAccounts
            // 
            this.treeAccounts.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.treeAccounts.Location = new System.Drawing.Point(670, 102);
            this.treeAccounts.Margin = new System.Windows.Forms.Padding(3);
            this.treeAccounts.Name = "treeAccounts";
            this.treeAccounts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.treeAccounts.Size = new System.Drawing.Size(496, 512);
            this.treeAccounts.TabIndex = 22;
            // 
            // alRowadToolBar
            // 
            this.alRowadToolBar.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.alRowadToolBar.BackColor = System.Drawing.Color.Transparent;
            this.alRowadToolBar.Cursor = System.Windows.Forms.Cursors.PanNW;
            this.alRowadToolBar.Location = new System.Drawing.Point(98, 6);
            this.alRowadToolBar.Margin = new System.Windows.Forms.Padding(3);
            this.alRowadToolBar.Name = "alRowadToolBar";
            this.alRowadToolBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.alRowadToolBar.Size = new System.Drawing.Size(984, 53);
            this.alRowadToolBar.TabIndex = 21;
            // 
            // GrBox_currencies
            // 
            this.GrBox_currencies.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.GrBox_currencies.Controls.Add(this.dgv_currencies);
            this.GrBox_currencies.Location = new System.Drawing.Point(14, 222);
            this.GrBox_currencies.Name = "GrBox_currencies";
            this.GrBox_currencies.Padding = new System.Windows.Forms.Padding(4);
            this.GrBox_currencies.Size = new System.Drawing.Size(640, 392);
            this.GrBox_currencies.TabIndex = 43;
            this.GrBox_currencies.TabStop = false;
            this.GrBox_currencies.Text = "العملات";
            // 
            // dgv_currencies
            // 
            this.dgv_currencies.AllowUserToAddRows = false;
            this.dgv_currencies.ColumnHeadersHeight = 32;
            this.dgv_currencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgv_currencies.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Is_Active,
            this.Cur_Name,
            this.Is_Default,
            this.Is_Frozen,
            this.Cur_ID});
            this.dgv_currencies.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_currencies.Location = new System.Drawing.Point(4, 20);
            this.dgv_currencies.Name = "dgv_currencies";
            this.dgv_currencies.RowHeadersVisible = false;
            this.dgv_currencies.RowHeadersWidth = 42;
            this.dgv_currencies.RowTemplate.Height = 26;
            this.dgv_currencies.Size = new System.Drawing.Size(632, 368);
            this.dgv_currencies.TabIndex = 2;
            // 
            // Is_Active
            // 
            this.Is_Active.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Is_Active.DataPropertyName = "Is_Active";
            this.Is_Active.HeaderText = "▣";
            this.Is_Active.MinimumWidth = 8;
            this.Is_Active.Name = "Is_Active";
            this.Is_Active.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Is_Active.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Is_Active.Width = 56;
            // 
            // Cur_Name
            // 
            this.Cur_Name.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Cur_Name.DataPropertyName = "Cur_Name";
            this.Cur_Name.HeaderText = "اسم العملة";
            this.Cur_Name.MinimumWidth = 8;
            this.Cur_Name.Name = "Cur_Name";
            // 
            // Is_Default
            // 
            this.Is_Default.DataPropertyName = "Is_Default";
            this.Is_Default.HeaderText = "العملة الافتراضية ";
            this.Is_Default.MinimumWidth = 8;
            this.Is_Default.Name = "Is_Default";
            this.Is_Default.Width = 135;
            // 
            // Is_Frozen
            // 
            this.Is_Frozen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Is_Frozen.DataPropertyName = "Is_Frozen";
            this.Is_Frozen.HeaderText = "توقيف";
            this.Is_Frozen.MinimumWidth = 8;
            this.Is_Frozen.Name = "Is_Frozen";
            this.Is_Frozen.Width = 65;
            // 
            // Cur_ID
            // 
            this.Cur_ID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.Cur_ID.DataPropertyName = "Cur_ID";
            this.Cur_ID.HeaderText = "رقم العملة";
            this.Cur_ID.MinimumWidth = 8;
            this.Cur_ID.Name = "Cur_ID";
            this.Cur_ID.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Cur_ID.Visible = false;
            this.Cur_ID.Width = 120;
            // 
            // acc_Nature
            // 
            this.acc_Nature.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.acc_Nature.FormattingEnabled = true;
            this.acc_Nature.Location = new System.Drawing.Point(116, 158);
            this.acc_Nature.Name = "acc_Nature";
            this.acc_Nature.Size = new System.Drawing.Size(192, 24);
            this.acc_Nature.TabIndex = 43;
            this.acc_Nature.Tag = "Acc_Nature";
            // 
            // btnCollapseAll
            // 
            this.btnCollapseAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCollapseAll.Location = new System.Drawing.Point(764, 68);
            this.btnCollapseAll.Name = "btnCollapseAll";
            this.btnCollapseAll.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnCollapseAll.Size = new System.Drawing.Size(86, 28);
            this.btnCollapseAll.TabIndex = 44;
            this.btnCollapseAll.Text = "طي";
            this.btnCollapseAll.UseCompatibleTextRendering = false;
            this.btnCollapseAll.UseVisualStyleBackColor = true;
            this.btnCollapseAll.Click += new System.EventHandler(this.btnCollapseAll_Click);
            // 
            // btnExpandAll
            // 
            this.btnExpandAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnExpandAll.Location = new System.Drawing.Point(670, 68);
            this.btnExpandAll.Name = "btnExpandAll";
            this.btnExpandAll.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.btnExpandAll.Size = new System.Drawing.Size(86, 28);
            this.btnExpandAll.TabIndex = 45;
            this.btnExpandAll.Text = "توسيع";
            this.btnExpandAll.UseCompatibleTextRendering = false;
            this.btnExpandAll.UseVisualStyleBackColor = true;
            this.btnExpandAll.Click += new System.EventHandler(this.btnExpandAll_Click);
            // 
            // Refresh
            // 
            this.Refresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.Refresh.Location = new System.Drawing.Point(858, 68);
            this.Refresh.Name = "Refresh";
            this.Refresh.Padding = new System.Windows.Forms.Padding(4, 1, 4, 1);
            this.Refresh.Size = new System.Drawing.Size(86, 28);
            this.Refresh.TabIndex = 46;
            this.Refresh.Text = "تحديث";
            this.Refresh.UseCompatibleTextRendering = false;
            this.Refresh.UseVisualStyleBackColor = true;
            this.Refresh.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // iconToolStripButton1
            // 
            this.iconToolStripButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            this.iconToolStripButton1.IconColor = System.Drawing.Color.Black;
            this.iconToolStripButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconToolStripButton1.Name = "iconToolStripButton1";
            this.iconToolStripButton1.Size = new System.Drawing.Size(23, 23);
            this.iconToolStripButton1.Text = "iconToolStripButton1";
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
            pnlAuditBar.TabIndex = 55;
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
            // AccountsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1180, 680);
            this.Controls.Add(pnlAuditBar);
            this.Controls.Add(this.Refresh);
            this.Controls.Add(this.btnExpandAll);
            this.Controls.Add(this.btnCollapseAll);
            this.Controls.Add(this.acc_Nature);
            this.Controls.Add(this.GrBox_currencies);
            this.Controls.Add(acc_IDLabel);
            this.Controls.Add(this.acc_ID);
            this.Controls.Add(acc_NameLabel);
            this.Controls.Add(this.acc_Name);
            this.Controls.Add(acc_Name_EnLabel);
            this.Controls.Add(this.acc_Name_En);
            this.Controls.Add(parent_IDLabel);
            this.Controls.Add(this.parent_ID);
            this.Controls.Add(account_LevelLabel);
            this.Controls.Add(this.account_Level);
            this.Controls.Add(acc_TypeLabel);
            this.Controls.Add(this.acc_Type);
            this.Controls.Add(acc_NatureLabel);
            this.Controls.Add(report_TypeLabel);
            this.Controls.Add(this.report_Type);
            this.Controls.Add(is_StoppedLabel);
            this.Controls.Add(this.is_Stopped);
            this.Controls.Add(this.treeAccounts);
            this.Controls.Add(this.alRowadToolBar);
            this.Margin = new System.Windows.Forms.Padding(3);
            this.MinimumSize = new System.Drawing.Size(1060, 560);
            this.Name = "AccountsForm";
            this.Text = "الدليل المحاسبي (شجرة الحسابات)";
            this.Load += new System.EventHandler(this.AccountsForm_Load);
            this.GrBox_currencies.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_currencies)).EndInit();
            pnlAuditBar.ResumeLayout(false);
            pnlAuditBar.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private AlRowad_ERPDataSet alRowad_ERPDataSet;
        private BindingSource accountsBindingSource;
        private BindingNavigator accountsBindingNavigator;
        private ToolStripButton bindingNavigatorAddNewItem;
        private ToolStripLabel bindingNavigatorCountItem;
        private ToolStripButton bindingNavigatorDeleteItem;
        private ToolStripButton bindingNavigatorMoveFirstItem;
        private ToolStripButton bindingNavigatorMovePreviousItem;
        private ToolStripSeparator bindingNavigatorSeparator;
        private ToolStripTextBox bindingNavigatorPositionItem;
        private ToolStripSeparator bindingNavigatorSeparator1;
        private ToolStripButton bindingNavigatorMoveNextItem;
        private ToolStripButton bindingNavigatorMoveLastItem;
        private ToolStripSeparator bindingNavigatorSeparator2;
        private ToolStripButton accountsBindingNavigatorSaveItem;


        private System.Windows.Forms.TextBox acc_ID;
        private System.Windows.Forms.TextBox acc_Name;
        private System.Windows.Forms.TextBox acc_Name_En;
        private System.Windows.Forms.TextBox parent_ID;
        private System.Windows.Forms.TextBox account_Level;
        private System.Windows.Forms.ComboBox acc_Type;
        private System.Windows.Forms.ComboBox report_Type;
        private System.Windows.Forms.CheckBox is_Stopped;
        private System.Windows.Forms.TreeView treeAccounts;
        private AlRowad_ERP.UI.Controls.AlRowadToolBar alRowadToolBar;
        private GroupBox GrBox_currencies;
        private ComboBox acc_Nature;
        private Button btnCollapseAll;
        private Button btnExpandAll;
        private Button Refresh;
        private ToolTip toolTip1;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButton1;
        private TextBox txt_CreatedAt;
        private TextBox txt_CreatedBy;
        private TextBox txt_UpdatedAt;
        private TextBox txt_UpdatedBy;
        private DataGridView dgv_currencies;
        private DataGridViewCheckBoxColumn Is_Active;
        private DataGridViewTextBoxColumn Cur_Name;
        private DataGridViewCheckBoxColumn Is_Default;
        private DataGridViewCheckBoxColumn Is_Frozen;
        private DataGridViewTextBoxColumn Cur_ID;
        // 🚀 أسطر حجز كائنات وأدوات الخلفية (Data Binding & TableAdapters)
        // الصق هذه الأسطر في أسفل الكلاس لتختفي الأخطاء فوراً
    }
}