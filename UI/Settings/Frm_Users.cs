using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Constants;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    /// <summary>
    /// شاشة إدارة بيانات المستخدمين وتغيير كلمات المرور (PBKDF2-HMAC-SHA256).
    /// تتبع المعمارية النظيفة: لا تحتوي على استعلامات SQL أو DataTable/DataRow.
    /// </summary>
    public class Frm_Users : BaseEntryForm
    {
        private readonly UserRepository _userRepo = new UserRepository();

        private List<UserListItemDto> _users = new List<UserListItemDto>();
        private UserListItemDto _selectedUser;
        private bool _isLoadingGrid = false;

        // عناصر الواجهة
        private DataGridView _dgvUsers;
        private TextBox txt_UserId;
        private TextBox _txtUsername;
        private TextBox _txtFullName;
        private TextBox _txtPassword;
        private TextBox _txtConfirmPassword;
        private CheckBox _chkShowPassword;
        private CheckBox _chkIsActive;
        private CheckBox _chkIsSuperAdmin;
        private Label _lblPasswordHint;
        private Label _lblEncryptionBadge;
        private Label _lblAuditInfo;
        private Label _lblRoleBanner;

        private Button _btnNew;
        private Button _btnEdit;
        private Button _btnSave;
        private Button _btnCancel;
        private Button _btnChangePassword;
        private Button _btnRefresh;
        private Button _btnClose;

        private bool IsInDesignMode =>
            LicenseManager.UsageMode == LicenseUsageMode.Designtime || this.DesignMode;

        protected override bool EnableCentralizedAuditLog => false;

        public Frm_Users()
        {
            MainTableName = SystemConstants.Tables.Users;
            PrimaryIdFieldName = "txt_UserId";

            BuildLayout();
            this.Load -= Frm_Users_Load;
            this.Load += Frm_Users_Load;
        }

        #region بناء الواجهة (RTL Arabic Layout)

        private void BuildLayout()
        {
            this.Text = "بيانات المستخدمين وإدارة كلمات المرور";
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(1060, 650);
            this.MinimumSize = new Size(920, 560);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(245, 247, 250);

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(12)
            };
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // 1. شريط العنوان ومعلومات الصلاحية
            var headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                Padding = new Padding(8, 6, 8, 10),
                BackColor = Color.FromArgb(26, 58, 95)
            };

            var lblTitle = new Label
            {
                Text = "إدارة بيانات المستخدمين وتشفير كلمات المرور (PBKDF2-HMAC-SHA256)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Dock = DockStyle.Top
            };

            _lblRoleBanner = new Label
            {
                Text = string.Empty,
                ForeColor = Color.FromArgb(215, 232, 248),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                AutoSize = true,
                Dock = DockStyle.Bottom,
                Padding = new Padding(0, 4, 0, 0)
            };

            headerPanel.Controls.Add(_lblRoleBanner);
            headerPanel.Controls.Add(lblTitle);

            // 2. الجسم الرئيسي: قائمة المستخدمين + بطاقة التفاصيل
            var body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0, 10, 0, 10)
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            // جدول المستخدمين
            var grpList = new GroupBox
            {
                Text = "قائمة المستخدمين وحالة تشفير كلمات المرور",
                Dock = DockStyle.Fill,
                Padding = new Padding(8),
                ForeColor = Color.FromArgb(30, 50, 80)
            };

            _dgvUsers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false
            };
            _dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(41, 79, 122);
            _dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            _dgvUsers.ColumnHeadersHeight = 34;
            _dgvUsers.RowTemplate.Height = 30;
            _dgvUsers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);

            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(UserListItemDto.UserId),
                HeaderText = "المعرف",
                FillWeight = 45
            });
            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(UserListItemDto.Username),
                HeaderText = "اسم المستخدم",
                FillWeight = 85
            });
            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(UserListItemDto.FullName),
                HeaderText = "الاسم الكامل",
                FillWeight = 120
            });
            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(UserListItemDto.RoleText),
                HeaderText = "الصلاحية",
                FillWeight = 70
            });
            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(UserListItemDto.StatusText),
                HeaderText = "الحالة",
                FillWeight = 55
            });
            _dgvUsers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPasswordStatus",
                DataPropertyName = nameof(UserListItemDto.PasswordStatusText),
                HeaderText = "حالة كلمة المرور",
                FillWeight = 100
            });

            _dgvUsers.SelectionChanged += DgvUsers_SelectionChanged;
            _dgvUsers.CellFormatting += DgvUsers_CellFormatting;
            grpList.Controls.Add(_dgvUsers);

            // بطاقة تفاصيل المستخدم
            var grpDetails = new GroupBox
            {
                Text = "بيانات الحساب",
                Dock = DockStyle.Fill,
                Padding = new Padding(12),
                ForeColor = Color.FromArgb(30, 50, 80)
            };

            var detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10
            };
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            txt_UserId = new TextBox
            {
                Name = "txt_UserId",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.FromArgb(238, 241, 245)
            };
            _txtUsername = new TextBox
            {
                Name = "txt_Username",
                Dock = DockStyle.Fill,
                MaxLength = 100
            };
            _txtFullName = new TextBox
            {
                Name = "txt_FullName",
                Dock = DockStyle.Fill,
                MaxLength = 250
            };
            _txtPassword = new TextBox
            {
                Name = "txt_Password",
                Dock = DockStyle.Fill,
                MaxLength = 128,
                UseSystemPasswordChar = true
            };
            _txtConfirmPassword = new TextBox
            {
                Name = "txt_ConfirmPassword",
                Dock = DockStyle.Fill,
                MaxLength = 128,
                UseSystemPasswordChar = true
            };
            _chkShowPassword = new CheckBox
            {
                Text = "إظهار كلمة المرور",
                AutoSize = true
            };
            _chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool show = _chkShowPassword.Checked;
                _txtPassword.UseSystemPasswordChar = !show;
                _txtConfirmPassword.UseSystemPasswordChar = !show;
            };

            _lblPasswordHint = new Label
            {
                Text = "عند التعديل: اترك حقول كلمة المرور فارغة للإبقاء على الحالية.",
                ForeColor = Color.FromArgb(95, 106, 119),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                AutoSize = true,
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 2, 0, 6)
            };

            _chkIsActive = new CheckBox
            {
                Text = "الحساب نشط (يسمح بتسجيل الدخول)",
                AutoSize = true,
                Checked = true
            };
            _chkIsSuperAdmin = new CheckBox
            {
                Text = "صلاحية مدير نظام كامل (SuperAdmin)",
                AutoSize = true
            };

            _lblEncryptionBadge = new Label
            {
                Text = "—",
                AutoSize = false,
                Height = 30,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                BackColor = Color.FromArgb(232, 236, 241),
                ForeColor = Color.FromArgb(55, 65, 81),
                BorderStyle = BorderStyle.FixedSingle
            };

            _lblAuditInfo = new Label
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(90, 102, 115),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                Padding = new Padding(0, 6, 0, 0)
            };

            AddRow(detailsLayout, 0, "رقم المستخدم:", txt_UserId);
            AddRow(detailsLayout, 1, "اسم المستخدم:", _txtUsername);
            AddRow(detailsLayout, 2, "الاسم الكامل:", _txtFullName);
            AddRow(detailsLayout, 3, "كلمة المرور:", _txtPassword);
            AddRow(detailsLayout, 4, "تأكيد كلمة المرور:", _txtConfirmPassword);
            detailsLayout.Controls.Add(_chkShowPassword, 1, 5);
            detailsLayout.Controls.Add(_lblPasswordHint, 0, 6);
            detailsLayout.SetColumnSpan(_lblPasswordHint, 2);
            detailsLayout.Controls.Add(_chkIsActive, 1, 7);
            detailsLayout.Controls.Add(_chkIsSuperAdmin, 1, 8);
            AddRow(detailsLayout, 9, "حالة التشفير:", _lblEncryptionBadge);

            var detailsContainer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2
            };
            detailsContainer.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsContainer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            detailsContainer.Controls.Add(detailsLayout, 0, 0);
            detailsContainer.Controls.Add(_lblAuditInfo, 0, 1);

            grpDetails.Controls.Add(detailsContainer);

            body.Controls.Add(grpList, 0, 0);
            body.Controls.Add(grpDetails, 1, 0);

            // 3. شريط الأزرار
            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true,
                WrapContents = true,
                Padding = new Padding(0, 4, 0, 0)
            };

            _btnNew = CreateActionButton("مستخدم جديد", Color.FromArgb(41, 128, 185));
            _btnEdit = CreateActionButton("تعديل البيانات", Color.FromArgb(52, 152, 219));
            _btnSave = CreateActionButton("حفظ", Color.FromArgb(39, 174, 96));
            _btnCancel = CreateActionButton("إلغاء", Color.FromArgb(127, 140, 141));
            _btnChangePassword = CreateActionButton("تغيير كلمة المرور", Color.FromArgb(142, 68, 173), 150);
            _btnRefresh = CreateActionButton("تحديث", Color.FromArgb(44, 62, 80));
            _btnClose = CreateActionButton("إغلاق", Color.FromArgb(192, 57, 43));

            _btnNew.Click += (s, e) => OnNew();
            _btnEdit.Click += (s, e) => OnEdit();
            _btnSave.Click += (s, e) => OnSave();
            _btnCancel.Click += (s, e) => OnCancel();
            _btnChangePassword.Click += async (s, e) => await OpenChangePasswordDialogAsync();
            _btnRefresh.Click += async (s, e) => await LoadUsersAsync(_selectedUser?.UserId ?? 0);
            _btnClose.Click += (s, e) => OnClose();

            footer.Controls.AddRange(new Control[]
            {
                _btnNew,
                _btnEdit,
                _btnSave,
                _btnCancel,
                _btnChangePassword,
                _btnRefresh,
                _btnClose
            });

            root.Controls.Add(headerPanel, 0, 0);
            root.Controls.Add(body, 0, 1);
            root.Controls.Add(footer, 0, 2);

            this.Controls.Add(root);
        }

        private static void AddRow(TableLayoutPanel table, int rowIndex, string labelText, Control control)
        {
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            var lbl = new Label
            {
                Text = labelText,
                AutoSize = true,
                Anchor = AnchorStyles.Right,
                TextAlign = ContentAlignment.MiddleRight,
                Margin = new Padding(4, 8, 4, 8)
            };
            control.Margin = new Padding(4, 5, 4, 5);
            table.Controls.Add(lbl, 0, rowIndex);
            table.Controls.Add(control, 1, rowIndex);
        }

        private static Button CreateActionButton(string text, Color backColor, int width = 120)
        {
            return new Button
            {
                Text = text,
                Width = width,
                Height = 38,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = new Padding(4)
            };
        }

        #endregion

        #region التحميل وإدارة الحالة

        private async void Frm_Users_Load(object sender, EventArgs e)
        {
            if (IsInDesignMode) return;

            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            _lblRoleBanner.Text = isAdmin
                ? "الصلاحية الحالية: مدير نظام كامل — يمكنك إدارة جميع الحسابات وتشفير/إعادة تعيين كلمات المرور."
                : "الصلاحية الحالية: مستخدم قياسي — يمكنك تغيير كلمة المرور الخاصة بحسابك فقط.";

            await LoadUsersAsync(ActiveUser?.UserID ?? 0);
        }

        private async Task LoadUsersAsync(int selectUserId)
        {
            try
            {
                _isLoadingGrid = true;
                ShowLoading();

                bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
                List<UserListItemDto> rows;

                if (isAdmin)
                {
                    rows = await _userRepo.GetAllUsersAsync();
                }
                else
                {
                    rows = new List<UserListItemDto>();
                    var self = await _userRepo.GetUserByIdAsync(ActiveUser?.UserID ?? 0);
                    if (self != null) rows.Add(self);
                }

                _users = rows;
                _dgvUsers.DataSource = null;
                _dgvUsers.DataSource = _users;

                UserListItemDto target = _users.FirstOrDefault(u => u.UserId == selectUserId) ?? _users.FirstOrDefault();
                if (target != null)
                {
                    SelectGridRowByUserId(target.UserId);
                    DisplayUser(target);
                    ChangeFormMode(FormMode.RecordSelected);
                }
                else
                {
                    ClearEditor();
                    ChangeFormMode(FormMode.View);
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_Users.LoadUsersAsync");
                MessageBox.Show($"تعذر تحميل بيانات المستخدمين:\n{ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingGrid = false;
                HideLoading();
            }
        }

        private void SelectGridRowByUserId(int userId)
        {
            if (_dgvUsers == null) return;
            foreach (DataGridViewRow row in _dgvUsers.Rows)
            {
                if (row.DataBoundItem is UserListItemDto item && item.UserId == userId)
                {
                    row.Selected = true;
                    _dgvUsers.CurrentCell = row.Cells[0];
                    break;
                }
            }
        }

        private void DisplayUser(UserListItemDto user)
        {
            _selectedUser = user;
            if (user == null)
            {
                ClearEditor();
                return;
            }

            txt_UserId.Text = user.UserId.ToString();
            _txtUsername.Text = user.Username;
            _txtFullName.Text = user.FullName;
            _txtPassword.Clear();
            _txtConfirmPassword.Clear();
            _chkIsActive.Checked = user.IsActive;
            _chkIsSuperAdmin.Checked = user.IsSuperAdmin;

            UpdateEncryptionBadge(user.IsPasswordHashed);

            string created = user.CreatedAt.HasValue ? user.CreatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            string updated = user.UpdatedAt.HasValue ? user.UpdatedAt.Value.ToString("yyyy-MM-dd HH:mm") : "-";
            _lblAuditInfo.Text =
                $"الإنشاء: {(string.IsNullOrWhiteSpace(user.CreatedByName) ? "-" : user.CreatedByName)} ({created})\n" +
                $"آخر تعديل: {(string.IsNullOrWhiteSpace(user.UpdatedByName) ? "-" : user.UpdatedByName)} ({updated})";
        }

        private void ClearEditor()
        {
            _selectedUser = null;
            txt_UserId.Clear();
            _txtUsername.Clear();
            _txtFullName.Clear();
            _txtPassword.Clear();
            _txtConfirmPassword.Clear();
            _chkIsActive.Checked = true;
            _chkIsSuperAdmin.Checked = false;
            _lblEncryptionBadge.Text = "ستُشفّر تلقائياً (PBKDF2)";
            _lblEncryptionBadge.BackColor = Color.FromArgb(230, 240, 252);
            _lblEncryptionBadge.ForeColor = Color.FromArgb(26, 82, 118);
            _lblAuditInfo.Text = string.Empty;
        }

        private void UpdateEncryptionBadge(bool isHashed)
        {
            if (isHashed)
            {
                _lblEncryptionBadge.Text = "مشفر وآمن (PBKDF2-HMAC-SHA256)";
                _lblEncryptionBadge.BackColor = Color.FromArgb(212, 239, 223);
                _lblEncryptionBadge.ForeColor = Color.FromArgb(20, 90, 50);
            }
            else
            {
                _lblEncryptionBadge.Text = "غير مشفر (نص قديم) — غيّر كلمة المرور لتشفيره";
                _lblEncryptionBadge.BackColor = Color.FromArgb(250, 219, 216);
                _lblEncryptionBadge.ForeColor = Color.FromArgb(146, 43, 33);
            }
        }

        private void DgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (_isLoadingGrid) return;
            if (CurrentMode == FormMode.New || CurrentMode == FormMode.Edit) return;

            if (_dgvUsers.CurrentRow?.DataBoundItem is UserListItemDto item)
            {
                DisplayUser(item);
                ChangeFormMode(FormMode.RecordSelected);
            }
        }

        private void DgvUsers_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (_dgvUsers.Columns[e.ColumnIndex].Name != "colPasswordStatus") return;

            if (_dgvUsers.Rows[e.RowIndex].DataBoundItem is UserListItemDto item)
            {
                if (item.IsPasswordHashed)
                {
                    e.CellStyle.ForeColor = Color.FromArgb(20, 90, 50);
                    e.CellStyle.BackColor = Color.FromArgb(232, 246, 238);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(146, 43, 33);
                    e.CellStyle.BackColor = Color.FromArgb(253, 237, 236);
                }
                e.CellStyle.Font = new Font(_dgvUsers.Font, FontStyle.Bold);
            }
        }

        protected override void LockControls(Control parent, bool isReadOnly)
        {
            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool isEditing = !isReadOnly;

            txt_UserId.ReadOnly = true;
            _txtUsername.ReadOnly = !isEditing || !isAdmin;
            _txtFullName.ReadOnly = !isEditing || !isAdmin;
            _txtPassword.ReadOnly = !isEditing || !isAdmin;
            _txtConfirmPassword.ReadOnly = !isEditing || !isAdmin;
            _chkShowPassword.Enabled = isEditing;
            _chkIsActive.Enabled = isEditing && isAdmin;
            _chkIsSuperAdmin.Enabled = isEditing && isAdmin;

            _dgvUsers.Enabled = !isEditing;

            _btnNew.Enabled = !isEditing && isAdmin;
            _btnEdit.Enabled = !isEditing && isAdmin && _selectedUser != null;
            _btnSave.Enabled = isEditing && isAdmin;
            _btnCancel.Enabled = isEditing;
            _btnChangePassword.Enabled = !isEditing && _selectedUser != null && (isAdmin || _selectedUser.UserId == CurrentUserId);
            _btnRefresh.Enabled = !isEditing;
            _btnClose.Enabled = !isEditing;

            _lblPasswordHint.Text = CurrentMode == FormMode.New
                ? $"كلمة المرور إلزامية (لا تقل عن {UserRepository.MinPasswordLength} أحرف/أرقام) وتُخزَّن مشفرة."
                : "عند التعديل: اترك حقول كلمة المرور فارغة للإبقاء على الحالية.";
        }

        #endregion

        #region العمليات (New / Edit / Save / Cancel / Delete / ChangePassword)

        public override void OnNew()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("إضافة مستخدمين جدد متاحة لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ClearEditor();
            ChangeFormMode(FormMode.New);
            _txtUsername.Focus();
        }

        public override async void OnEdit()
        {
            if (ActiveUser == null || !ActiveUser.IsSuperAdmin)
            {
                MessageBox.Show("تعديل بيانات المستخدمين متاح لمدير النظام فقط.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_selectedUser == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!await TryAcquireEditLockAsync())
                return;

            _txtPassword.Clear();
            _txtConfirmPassword.Clear();
            ChangeFormMode(FormMode.Edit);
            _txtFullName.Focus();
        }

        public override async void OnCancel()
        {
            await ReleaseActiveLockAsync();

            if (_selectedUser != null)
            {
                DisplayUser(_selectedUser);
                ChangeFormMode(FormMode.RecordSelected);
            }
            else
            {
                await LoadUsersAsync(0);
            }
        }

        public override void OnDelete()
        {
            MessageBox.Show(
                "لحماية سجل التدقيق التاريخي للعمليات المحاسبية، لا يُسمح بحذف المستخدمين نهائياً.\nيمكنك تعديل المستخدم وإلغاء تفعيل خيار (الحساب نشط) بدلاً من ذلك.",
                "قيد رقابي",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        protected override bool ValidateFields(Control parent)
        {
            if (string.IsNullOrWhiteSpace(_txtUsername.Text))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtUsername.Focus();
                return false;
            }

            string pwd = _txtPassword.Text ?? string.Empty;
            string confirm = _txtConfirmPassword.Text ?? string.Empty;

            if (CurrentMode == FormMode.New && pwd.Length < UserRepository.MinPasswordLength)
            {
                MessageBox.Show($"كلمة المرور مطلوبة ويجب ألا تقل عن {UserRepository.MinPasswordLength} أحرف/أرقام.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtPassword.Focus();
                return false;
            }

            if (pwd.Length > 0)
            {
                if (pwd.Length < UserRepository.MinPasswordLength)
                {
                    MessageBox.Show($"كلمة المرور الجديدة يجب ألا تقل عن {UserRepository.MinPasswordLength} أحرف/أرقام.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtPassword.Focus();
                    return false;
                }

                if (!string.Equals(pwd, confirm, StringComparison.Ordinal))
                {
                    MessageBox.Show("كلمتا المرور غير متطابقتين.", "التحقق من البيانات", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _txtConfirmPassword.Focus();
                    return false;
                }
            }

            return true;
        }

        protected override async Task<bool> ExecuteSaveToDatabaseAsync(SqlTransaction transaction)
        {
            bool isNew = CurrentMode == FormMode.New;
            var model = new UserSaveModel
            {
                UserId = isNew ? 0 : (_selectedUser?.UserId ?? 0),
                Username = _txtUsername.Text.Trim(),
                FullName = _txtFullName.Text.Trim(),
                NewPassword = _txtPassword.Text ?? string.Empty,
                IsActive = _chkIsActive.Checked,
                IsSuperAdmin = _chkIsSuperAdmin.Checked,
                ActorUserId = GetEffectiveUserId(),
                RowVersion = isNew ? null : _selectedUser?.RowVersion
            };

            int savedId = await _userRepo.SaveUserAsync(model, isNew, transaction);
            txt_UserId.Text = savedId.ToString();

            _txtPassword.Clear();
            _txtConfirmPassword.Clear();
            return true;
        }

        protected override async void RefreshData()
        {
            int targetId = 0;
            int.TryParse(txt_UserId.Text, out targetId);
            await LoadUsersAsync(targetId);

            if (ActiveUser != null && _selectedUser != null && _selectedUser.UserId == ActiveUser.UserID)
            {
                ActiveUser.Username = _selectedUser.Username;
                ActiveUser.FullName = _selectedUser.FullName;
                ActiveUser.IsActive = _selectedUser.IsActive;
                ActiveUser.IsSuperAdmin = _selectedUser.IsSuperAdmin;
                if (ActiveUser.IsActive)
                {
                    UserSession.SetSession(ActiveUser);
                }
            }
        }

        private async Task OpenChangePasswordDialogAsync()
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("يرجى اختيار مستخدم من القائمة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool isAdmin = ActiveUser != null && ActiveUser.IsSuperAdmin;
            bool isSelf = ActiveUser != null && _selectedUser.UserId == ActiveUser.UserID;
            if (!isAdmin && !isSelf)
            {
                MessageBox.Show("لا تملك صلاحية تغيير كلمة مرور مستخدم آخر.", "صلاحية مقيّدة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // نطلب كلمة المرور الحالية فقط عندما يغيّر المستخدم العادي كلمته
            bool requireCurrent = !isAdmin;

            using (var dlg = new ChangePasswordDialog(_selectedUser.Username, requireCurrent))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK)
                    return;

                try
                {
                    ShowLoading();
                    await _userRepo.ChangePasswordAsync(
                        _selectedUser.UserId,
                        dlg.CurrentPassword,
                        dlg.NewPassword,
                        requireCurrent,
                        GetEffectiveUserId());

                    await LoadUsersAsync(_selectedUser.UserId);

                    MessageBox.Show(
                        $"تم تحديث كلمة المرور للمستخدم ({_selectedUser.Username}) وتشفيرها بنجاح بخوارزمية PBKDF2-HMAC-SHA256.",
                        "نجاح تغيير كلمة المرور",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    GlobalExceptionHandler.LogError(ex, "Frm_Users.ChangePassword");
                    MessageBox.Show($"تعذر تغيير كلمة المرور:\n{ex.Message}", "تنبيه أمني", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    HideLoading();
                }
            }
        }

        #endregion

        #region نافذة تغيير كلمة المرور

        private sealed class ChangePasswordDialog : Form
        {
            private readonly TextBox _txtCurrent;
            private readonly TextBox _txtNew;
            private readonly TextBox _txtConfirm;
            private readonly bool _requireCurrent;

            public string CurrentPassword => _txtCurrent?.Text ?? string.Empty;
            public string NewPassword => _txtNew?.Text ?? string.Empty;

            public ChangePasswordDialog(string username, bool requireCurrent)
            {
                _requireCurrent = requireCurrent;

                this.Text = $"تغيير كلمة المرور — {username}";
                this.RightToLeft = RightToLeft.Yes;
                this.RightToLeftLayout = true;
                this.FormBorderStyle = FormBorderStyle.FixedDialog;
                this.StartPosition = FormStartPosition.CenterParent;
                this.MaximizeBox = false;
                this.MinimizeBox = false;
                this.Size = new Size(440, requireCurrent ? 275 : 230);
                this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

                var layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 2,
                    Padding = new Padding(14)
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 135F));
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

                int row = 0;
                if (requireCurrent)
                {
                    _txtCurrent = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 128 };
                    AddRow(layout, row++, "كلمة المرور الحالية:", _txtCurrent);
                }

                _txtNew = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 128 };
                _txtConfirm = new TextBox { Dock = DockStyle.Fill, UseSystemPasswordChar = true, MaxLength = 128 };

                AddRow(layout, row++, "كلمة المرور الجديدة:", _txtNew);
                AddRow(layout, row++, "تأكيد الجديدة:", _txtConfirm);

                var chkShow = new CheckBox { Text = "إظهار كلمات المرور", AutoSize = true };
                chkShow.CheckedChanged += (s, e) =>
                {
                    bool show = chkShow.Checked;
                    if (_txtCurrent != null) _txtCurrent.UseSystemPasswordChar = !show;
                    _txtNew.UseSystemPasswordChar = !show;
                    _txtConfirm.UseSystemPasswordChar = !show;
                };
                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(chkShow, 1, row++);

                var buttons = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    AutoSize = true,
                    Padding = new Padding(0, 8, 0, 0)
                };

                var btnOk = CreateActionButton("حفظ التغيير", Color.FromArgb(39, 174, 96), 125);
                var btnCancel = CreateActionButton("إلغاء", Color.FromArgb(127, 140, 141), 95);

                btnOk.Click += (s, e) =>
                {
                    if (_requireCurrent && string.IsNullOrEmpty(CurrentPassword))
                    {
                        MessageBox.Show("يرجى إدخال كلمة المرور الحالية.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _txtCurrent.Focus();
                        return;
                    }
                    if (NewPassword.Length < UserRepository.MinPasswordLength)
                    {
                        MessageBox.Show($"كلمة المرور الجديدة يجب ألا تقل عن {UserRepository.MinPasswordLength} أحرف/أرقام.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _txtNew.Focus();
                        return;
                    }
                    if (!string.Equals(NewPassword, _txtConfirm.Text, StringComparison.Ordinal))
                    {
                        MessageBox.Show("كلمتا المرور غير متطابقتين.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        _txtConfirm.Focus();
                        return;
                    }
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                };
                btnCancel.Click += (s, e) =>
                {
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                };

                buttons.Controls.Add(btnOk);
                buttons.Controls.Add(btnCancel);

                layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                layout.Controls.Add(buttons, 0, row);
                layout.SetColumnSpan(buttons, 2);

                this.Controls.Add(layout);
                this.AcceptButton = btnOk;
                this.CancelButton = btnCancel;
            }
        }

        #endregion
    }
}
