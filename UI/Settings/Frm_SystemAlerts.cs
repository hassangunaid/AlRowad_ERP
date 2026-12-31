using AlRowad_ERP.Core;
using AlRowad_ERP.Core.Helpers;
using AlRowad_ERP.Core.Security;
using AlRowad_ERP.Data;
using AlRowad_ERP.Models;
using AlRowad_ERP.UI.Base;
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlRowad_ERP.UI.Settings
{
    [ScreenPermission("إدارة النظام", "التنبيهات الرقابية والمحاسبية", SortOrder = 67)]
    public partial class Frm_SystemAlerts : BaseForm
    {
        private readonly SystemWorkspaceRepository _repo = new SystemWorkspaceRepository();

        public string SelectedScreenCode { get; private set; } = string.Empty;

        public Frm_SystemAlerts()
        {
            InitializeComponent();
            Load += async (s, e) => await LoadAlertsAsync();
            btnRefresh.Click += async (s, e) => await LoadAlertsAsync();
            btnOpenScreen.Click += (s, e) => OpenSelectedTarget();
            dgvAlerts.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelectedTarget(); };
            btnClose.Click += (s, e) => Close();
        }

        private async Task LoadAlertsAsync()
        {
            try
            {
                btnRefresh.Enabled = false;
                var alerts = await _repo.GetSystemAlertsAsync();
                dgvAlerts.Rows.Clear();

                if (alerts.Count == 0)
                {
                    int idx = dgvAlerts.Rows.Add();
                    var row = dgvAlerts.Rows[idx];
                    row.Cells[colSeverity.Index].Value = "سليم";
                    row.Cells[colCategory.Index].Value = "النظام";
                    row.Cells[colMessage.Index].Value = "لا توجد حسابات وسيطة معلقة أو تنبيهات رقابية حالياً.";
                    row.Cells[colDetails.Index].Value = "جميع الحسابات الوسيطة والتسويات بحالة متزنة.";
                    row.DefaultCellStyle.BackColor = Color.FromArgb(236, 253, 245);
                    row.DefaultCellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                    return;
                }

                foreach (var alert in alerts)
                {
                    int idx = dgvAlerts.Rows.Add();
                    var row = dgvAlerts.Rows[idx];
                    row.Cells[colSeverity.Index].Value = alert.Severity;
                    row.Cells[colCategory.Index].Value = alert.Category;
                    row.Cells[colMessage.Index].Value = alert.Message;
                    row.Cells[colDetails.Index].Value = alert.Details;
                    row.Cells[colTargetScreen.Index].Value = alert.TargetScreenName;
                    row.Tag = alert;

                    if (alert.Severity == "عاجل")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    }
                    else if (alert.Severity == "تنبيه")
                    {
                        row.DefaultCellStyle.BackColor = Color.FromArgb(254, 249, 195);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    }
                }
            }
            catch (Exception ex)
            {
                GlobalExceptionHandler.LogError(ex, "Frm_SystemAlerts.LoadAlertsAsync");
                MessageBox.Show($"تعذر تحميل التنبيهات:\n{ex.Message}", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private void OpenSelectedTarget()
        {
            if (dgvAlerts.CurrentRow?.Tag is SystemAlertDto alert && !string.IsNullOrWhiteSpace(alert.TargetScreenCode))
            {
                SelectedScreenCode = alert.TargetScreenCode;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
