using Microsoft.Extensions.DependencyInjection;
using TaskFlowManagement.Core.Interfaces.Services;
using TaskFlowManagement.WinForms.Common;

namespace TaskFlowManagement.WinForms.Forms
{
    public partial class frmMain : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private System.Windows.Forms.Timer? _clockTimer;

        public frmMain(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            InitializeComponent();
            ApplyRolePermissions();
            StartClock();
            UpdateUserInfo();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            OpenHome();
        }

        // ── Mở frmHome (đóng các child cũ trước) ─────────────────
        private void OpenHome()
        {
            foreach (Form child in this.MdiChildren) child.Close();
            var home = _serviceProvider.GetRequiredService<frmHome>();
            home.MdiParent   = this;
            home.WindowState = FormWindowState.Maximized;
            home.Show();
        }

        // ── Thông tin user trên statusbar ─────────────────────────
        private void UpdateUserInfo()
        {
            lblStatusUser.Text = $"  👤 {AppSession.FullName}";
            lblStatusRole.Text = $"  [{string.Join(", ", AppSession.Roles)}]";
            this.Text          = $"TaskFlow  —  {AppSession.FullName}";
        }

        // ── Ẩn/hiện menu theo Role ────────────────────────────────
        private void ApplyRolePermissions()
        {
            // Reset tất cả về visible trước
            menuUsers.Visible     = true;
            menuCustomers.Visible = true;
            menuReports.Visible   = true;
            menuTaskList.Visible  = true;
            menuKanban.Visible    = true;
            menuUserAccounts.Visible = true;

            // Ẩn theo quyền thực tế
            if (!AppSession.IsManager)
            {
                menuUsers.Visible     = false;
                menuCustomers.Visible = false;
                menuReports.Visible   = false;
                menuTaskList.Visible  = false;
                menuKanban.Visible    = false;
            }
            if (!AppSession.IsAdmin)
                menuUserAccounts.Visible = false;
        }

        // ── Đồng hồ realtime ──────────────────────────────────────
        // BUG FIX: Dispose timer cũ trước khi tạo mới, tránh memory leak khi logout/login lại
        private void StartClock()
        {
            StopClock(); // Dispose timer cũ nếu có
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) =>
                lblStatusTime.Text = DateTime.Now.ToString("HH:mm:ss   dd/MM/yyyy  ");
            _clockTimer.Start();
        }

        private void StopClock()
        {
            if (_clockTimer != null)
            {
                _clockTimer.Stop();
                _clockTimer.Dispose();
                _clockTimer = null;
            }
        }

        // ── Mở MDI child helper (tránh mở trùng) ─────────────────
        private void OpenMdiChild(Form child)
        {
            foreach (Form existing in this.MdiChildren)
            {
                if (existing.GetType() == child.GetType())
                {
                    existing.Activate();
                    child.Dispose();
                    return;
                }
            }
            child.MdiParent   = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
        }

        // ── Menu: Hệ thống ────────────────────────────────────────
        private void menuHome_Click(object sender, EventArgs e) => OpenHome();

        private void menuChangePassword_Click(object sender, EventArgs e)
        {
            var frm = _serviceProvider.GetRequiredService<frmChangePassword>();
            frm.ShowDialog(this);
        }

        private void menuLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn đăng xuất?", "Xác nhận đăng xuất",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            StopClock(); // BUG FIX: Dùng StopClock() thay vì inline dispose
            AppSession.Logout();
            this.Hide();

            var loginForm = _serviceProvider.GetRequiredService<frmLogin>();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                UpdateUserInfo();
                ApplyRolePermissions();
                StartClock();
                this.Show();
                OpenHome();
            }
            else
            {
                Application.Exit();
            }
        }

        private void menuExit_Click(object sender, EventArgs e) => Application.Exit();

        // ── Menu: Người dùng ──────────────────────────────────────
        private void menuUserAccounts_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmUsers>());

        private void menuEmployees_Click(object sender, EventArgs e)
            => ShowComingSoon("Quản lý nhân viên", "Giai đoạn 3");

        // ── Menu: Khách hàng ──────────────────────────────────────
        private void menuCustomerList_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmCustomers>());

        // ── Menu: Dự án ───────────────────────────────────────────
        private void menuProjectList_Click(object sender, EventArgs e)
            => ShowComingSoon("Danh sách dự án", "Giai đoạn 3");

        private void menuProjectNew_Click(object sender, EventArgs e)
            => ShowComingSoon("Tạo dự án mới", "Giai đoạn 3");

        // ── Menu: Công việc ───────────────────────────────────────
        private void menuTaskList_Click(object sender, EventArgs e)
            => ShowComingSoon("Danh sách công việc", "Giai đoạn 4");

        private void menuKanban_Click(object sender, EventArgs e)
            => ShowComingSoon("Kanban Board", "Giai đoạn 5");

        private void menuMyTasks_Click(object sender, EventArgs e)
            => ShowComingSoon("Công việc của tôi", "Giai đoạn 4");

        // ── Menu: Báo cáo ─────────────────────────────────────────
        private void menuDashboard_Click(object sender, EventArgs e)
            => ShowComingSoon("Dashboard tổng quan", "Giai đoạn 6");

        private void menuReportProgress_Click(object sender, EventArgs e)
            => ShowComingSoon("Báo cáo tiến độ", "Giai đoạn 6");

        private void menuReportBudget_Click(object sender, EventArgs e)
            => ShowComingSoon("Báo cáo ngân sách", "Giai đoạn 6");

        // ── Helper ───────────────────────────────────────────────
        private static void ShowComingSoon(string featureName, string phase)
            => MessageBox.Show(
                $"Tính năng  \"{featureName}\"  đang được phát triển.\n\n" +
                $"Dự kiến hoàn thành: {phase}.",
                "Đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // ── Cleanup ───────────────────────────────────────────────
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopClock();
            base.OnFormClosing(e);
        }
    }
}
