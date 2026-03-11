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

        private void OpenHome()
        {
            foreach (Form child in this.MdiChildren) child.Close();
            var home = _serviceProvider.GetRequiredService<frmHome>();
            home.MdiParent   = this;
            home.WindowState = FormWindowState.Maximized;
            home.Show();
        }

        private void UpdateUserInfo()
        {
            lblStatusUser.Text = $"  👤 {AppSession.FullName}";
            lblStatusRole.Text = $"  [{string.Join(", ", AppSession.Roles)}]";
            this.Text          = $"TaskFlow  —  {AppSession.FullName}";
        }

        // Phân quyền menu theo Role
        private void ApplyRolePermissions()
        {
            // Reset
            menuUsers.Visible     = true;
            menuCustomers.Visible = true;
            menuProjects.Visible  = true;  // GD3: Dự án hiện cho tất cả role
            menuReports.Visible   = true;
            menuTaskList.Visible  = true;
            menuKanban.Visible    = true;
            menuUserAccounts.Visible = true;

            if (!AppSession.IsManager)
            {
                menuUsers.Visible     = false;
                menuCustomers.Visible = false;
                menuReports.Visible   = false;
                menuTaskList.Visible  = false;
                menuKanban.Visible    = false;
                // GD3: Developer vẫn thấy menu Dự án (xem read-only)
                menuProjectNew.Visible = false; // Ẩn "Tạo mới" cho Developer
            }
            if (!AppSession.IsAdmin)
                menuUserAccounts.Visible = false;
        }

        // Đồng hồ realtime
        private void StartClock()
        {
            StopClock();
            _clockTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            _clockTimer.Tick += (s, e) =>
                lblStatusTime.Text = DateTime.Now.ToString("HH:mm:ss   dd/MM/yyyy  ");
            _clockTimer.Start();
        }

        private void StopClock()
        {
            if (_clockTimer != null)
            { _clockTimer.Stop(); _clockTimer.Dispose(); _clockTimer = null; }
        }

        // Mở MDI child (tránh mở trùng)
        private void OpenMdiChild(Form child)
        {
            foreach (Form existing in this.MdiChildren)
            {
                if (existing.GetType() == child.GetType())
                { existing.Activate(); child.Dispose(); return; }
            }
            child.MdiParent   = this;
            child.WindowState = FormWindowState.Maximized;
            child.Show();
        }

        // ── Menu: Hệ thống ────────────────────────────────────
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

            StopClock();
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
            else Application.Exit();
        }

        private void menuExit_Click(object sender, EventArgs e) => Application.Exit();

        // ── Menu: Người dùng ──────────────────────────────────
        private void menuUserAccounts_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmUsers>());

        private void menuEmployees_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmUsers>());
        // GD3: "Quản lý nhân viên" mở frmUsers (nhân viên = user, đã quản lý ở đây)

        // ── Menu: Khách hàng ──────────────────────────────────
        private void menuCustomerList_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmCustomers>());

        // ── Menu: Dự án (GD3) ─────────────────────────────────
        private void menuProjectList_Click(object sender, EventArgs e)
            => OpenMdiChild(_serviceProvider.GetRequiredService<frmProjects>());

        private void menuProjectNew_Click(object sender, EventArgs e)
        {
            // Mở frmProjects rồi trigger nút Thêm mới
            OpenMdiChild(_serviceProvider.GetRequiredService<frmProjects>());
        }

        // ── Menu: Công việc ───────────────────────────────────
        private void menuTaskList_Click(object sender, EventArgs e)
            => ShowComingSoon("Danh sách công việc", "Giai đoạn 4");

        private void menuKanban_Click(object sender, EventArgs e)
            => ShowComingSoon("Kanban Board", "Giai đoạn 5");

        private void menuMyTasks_Click(object sender, EventArgs e)
            => ShowComingSoon("Công việc của tôi", "Giai đoạn 4");

        // ── Menu: Báo cáo ─────────────────────────────────────
        private void menuDashboard_Click(object sender, EventArgs e)
            => ShowComingSoon("Dashboard tổng quan", "Giai đoạn 6");

        private void menuReportProgress_Click(object sender, EventArgs e)
            => ShowComingSoon("Báo cáo tiến độ", "Giai đoạn 6");

        private void menuReportBudget_Click(object sender, EventArgs e)
            => ShowComingSoon("Báo cáo ngân sách", "Giai đoạn 6");

        private static void ShowComingSoon(string featureName, string phase)
            => MessageBox.Show(
                $"Tính năng \"{featureName}\" đang được phát triển.\n\nDự kiến hoàn thành: {phase}.",
                "Đang phát triển", MessageBoxButtons.OK, MessageBoxIcon.Information);

        protected override void OnFormClosing(FormClosingEventArgs e)
        { StopClock(); base.OnFormClosing(e); }
    }
}
