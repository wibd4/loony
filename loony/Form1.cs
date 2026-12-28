using loony.windows;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace loony
{
    public partial class MainWindow : Form
    {
        // config Windows
        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HT_CAPTION = 0x2;

        // tray & autoload
        private NotifyIcon trayIcon;
        private ContextMenuStrip trayMenu;
        private AutoStartConfig autoStart = new AutoStartConfig();


        public MainWindow()
        {
            InitializeComponent();

            btnClose.Click += (s, e) => Application.Exit();
            btnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;

            // moving
            topPanel.MouseDown += DragWindow;
            titleLabel.MouseDown += DragWindow;
            // outline
            this.Paint += DrawNeonBorder;


            SetTray();
            autoStart.Start();
            AutoLoadCheckBox.Checked = autoStart.getStart();
        }

        private void SetTray()
        {
            trayMenu = new ContextMenuStrip();
            trayMenu.Items.Add("Open Loony", null, (s, e) => ShowFromTray());
            trayMenu.Items.Add("Exit", null, (s, e) =>
            {
                trayIcon.Visible = false;
                Application.Exit();
            });


            trayIcon = new NotifyIcon
            {
                Text = "Loony",
                Icon = new Icon("resources/icons/loony-sleep.ico") ?? SystemIcons.Application,
                ContextMenuStrip = trayMenu,
                Visible = true
            };
        }

        private void ShowFromTray()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void DragWindow(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void DrawNeonBorder(object? sender, PaintEventArgs e)
        {
            // purple outline 2px
            using Pen neonPen = new Pen(Color.FromArgb(157, 0, 255), 2);
            e.Graphics.DrawRectangle(neonPen, 0, 0, this.Width - 1, this.Height - 1);
        }

        private void AutoLoadCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            autoStart.SetAutoStart(AutoLoadCheckBox.Checked);
            //AutoLoadCheckBox.Checked = !AutoLoadCheckBox.Checked;
        }
    }
}
