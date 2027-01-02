using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace VampixInstaller {
    static class NativeMethods {
        [DllImport("user32.dll")] public static extern bool ReleaseCapture();
        [DllImport("user32.dll")] public static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wp, int lp);
        [DllImport("shell32.dll")] public static extern void SHChangeNotify(int wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);
        [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    }

    class ScarletButton : Control {
        public bool Primary = true;
        private bool _hover = false;
        private bool _down = false;

        public ScarletButton() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold);
            ForeColor = Color.White;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            Color bg;
            if (!Enabled) {
                bg = Color.FromArgb(55, 57, 66);
            } else if (Primary) {
                bg = _down ? Color.FromArgb(180, 26, 46) : (_hover ? Color.FromArgb(232, 50, 74) : Color.FromArgb(215, 38, 61));
            } else {
                bg = _down ? Color.FromArgb(32, 34, 42) : (_hover ? Color.FromArgb(46, 49, 58) : Color.FromArgb(36, 38, 46));
            }
            using (GraphicsPath path = RoundedRect(r, 6))
            using (SolidBrush br = new SolidBrush(bg)) {
                e.Graphics.FillPath(br, path);
                if (!Primary) {
                    using (Pen pen = new Pen(Color.FromArgb(62, 65, 76), 1f))
                        e.Graphics.DrawPath(pen, path);
                }
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, r, Enabled ? ForeColor : Color.FromArgb(140, 142, 152),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        public static GraphicsPath RoundedRect(Rectangle bounds, int radius) {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    class DarkCheckBox : Control {
        public bool Checked { get { return _checked; } set { _checked = value; Invalidate(); } }
        private bool _checked = true;
        private bool _hover = false;

        public DarkCheckBox() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9.5f);
            ForeColor = Color.FromArgb(224, 226, 232);
            Height = 24;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnClick(EventArgs e) { _checked = !_checked; Invalidate(); base.OnClick(e); }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle box = new Rectangle(1, (Height - 16) / 2, 16, 16);
            using (GraphicsPath p = ScarletButton.RoundedRect(box, 3)) {
                if (_checked) {
                    using (SolidBrush br = new SolidBrush(Color.FromArgb(215, 38, 61))) e.Graphics.FillPath(br, p);
                    using (Pen ck = new Pen(Color.White, 2f)) {
                        ck.StartCap = LineCap.Round; ck.EndCap = LineCap.Round;
                        e.Graphics.DrawLine(ck, box.X + 4, box.Y + 8, box.X + 7, box.Y + 11);
                        e.Graphics.DrawLine(ck, box.X + 7, box.Y + 11, box.X + 12, box.Y + 5);
                    }
                } else {
                    using (SolidBrush br = new SolidBrush(Color.FromArgb(28, 30, 36))) e.Graphics.FillPath(br, p);
                    using (Pen bd = new Pen(_hover ? Color.FromArgb(215, 38, 61) : Color.FromArgb(74, 78, 92), 1.2f))
                        e.Graphics.DrawPath(bd, p);
                }
            }
            Rectangle tr = new Rectangle(24, 0, Width - 24, Height);
            TextRenderer.DrawText(e.Graphics, Text, Font, tr, ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }
    }

    class ScarletProgressBar : Control {
        public float Progress { get { return _progress; } set { _progress = Math.Max(0f, Math.Min(1f, value)); Invalidate(); } }
        private float _progress = 0f;

        public ScarletProgressBar() {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            Height = 8;
        }

        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle track = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath tp = ScarletButton.RoundedRect(track, 4))
            using (SolidBrush tb = new SolidBrush(Color.FromArgb(35, 37, 45)))
                e.Graphics.FillPath(tb, tp);

            int fw = (int)(Width * _progress);
            if (fw >= 6) {
                Rectangle fill = new Rectangle(0, 0, fw - 1, Height - 1);
                using (GraphicsPath fp = ScarletButton.RoundedRect(fill, 4))
                using (LinearGradientBrush fb = new LinearGradientBrush(fill, Color.FromArgb(215, 38, 61), Color.FromArgb(245, 72, 92), 0f))
                    e.Graphics.FillPath(fb, fp);
            }
        }
    }

    class InstallerForm : Form {
        private Image _mascot;
        private Image _logo;
        private TextBox _pathBox;
        private DarkCheckBox _chkDesktop;
        private DarkCheckBox _chkStartMenu;
        private DarkCheckBox _chkAssoc;
        private ScarletProgressBar _progress;
        private Label _statusLbl;
        private ScarletButton _mainBtn;
        private ScarletButton _browseBtn;
        private bool _installed = false;
        private string _installedExe = "";

        public InstallerForm() {
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(780, 470);
            BackColor = Color.FromArgb(20, 21, 24);
            DoubleBuffered = true;
            Text = "Vampix Setup";

            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream("mascot.jpg"))
                if (s != null) _mascot = Image.FromStream(s);
            using (Stream s = asm.GetManifestResourceStream("vampix-logo.png"))
                if (s != null) _logo = Image.FromStream(s);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            BuildUi();
        }

        private void BuildUi() {
            // Window close / minimize buttons
            Label btnClose = new Label {
                Text = "X", Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 182, 192), BackColor = Color.Transparent,
                Size = new Size(34, 28), Location = new Point(ClientSize.Width - 38, 6),
                TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            btnClose.MouseEnter += (s, e) => { btnClose.BackColor = Color.FromArgb(215, 38, 61); btnClose.ForeColor = Color.White; };
            btnClose.MouseLeave += (s, e) => { btnClose.BackColor = Color.Transparent; btnClose.ForeColor = Color.FromArgb(180, 182, 192); };
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);

            Label btnMin = new Label {
                Text = "-", Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 182, 192), BackColor = Color.Transparent,
                Size = new Size(34, 28), Location = new Point(ClientSize.Width - 74, 6),
                TextAlign = ContentAlignment.MiddleCenter, Cursor = Cursors.Hand
            };
            btnMin.MouseEnter += (s, e) => { btnMin.BackColor = Color.FromArgb(44, 46, 56); btnMin.ForeColor = Color.White; };
            btnMin.MouseLeave += (s, e) => { btnMin.BackColor = Color.Transparent; btnMin.ForeColor = Color.FromArgb(180, 182, 192); };
            btnMin.Click += (s, e) => WindowState = FormWindowState.Minimized;
            Controls.Add(btnMin);

            // Install path section
            Label lblDir = new Label {
                Text = "INSTALL LOCATION", Font = new Font("Segoe UI Semibold", 8.2f, FontStyle.Bold),
                ForeColor = Color.FromArgb(148, 152, 166), BackColor = Color.Transparent,
                Location = new Point(36, 146), AutoSize = true
            };
            Controls.Add(lblDir);

            Panel pathWrap = new Panel {
                BackColor = Color.FromArgb(27, 29, 35),
                Location = new Point(36, 168), Size = new Size(326, 32), Padding = new Padding(8, 6, 8, 4)
            };
            _pathBox = new TextBox {
                BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(27, 29, 35),
                ForeColor = Color.FromArgb(236, 238, 244), Font = new Font("Segoe UI", 9.5f),
                Dock = DockStyle.Fill,
                Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Vampix")
            };
            pathWrap.Controls.Add(_pathBox);
            Controls.Add(pathWrap);

            _browseBtn = new ScarletButton {
                Text = "Browse...", Primary = false, Font = new Font("Segoe UI", 9f),
                Location = new Point(370, 168), Size = new Size(80, 32)
            };
            _browseBtn.Click += (s, e) => {
                using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
                    fbd.Description = "Choose Vampix installation folder";
                    fbd.SelectedPath = _pathBox.Text;
                    if (fbd.ShowDialog() == DialogResult.OK) {
                        string p = fbd.SelectedPath;
                        if (!p.EndsWith("Vampix", StringComparison.OrdinalIgnoreCase)) p = Path.Combine(p, "Vampix");
                        _pathBox.Text = p;
                    }
                }
            };
            Controls.Add(_browseBtn);

            // Checkboxes
            _chkDesktop = new DarkCheckBox { Text = "Create Desktop shortcut", Checked = true, Location = new Point(36, 218), Width = 340 };
            _chkStartMenu = new DarkCheckBox { Text = "Create Start Menu shortcut", Checked = true, Location = new Point(36, 248), Width = 340 };
            _chkAssoc = new DarkCheckBox { Text = "Associate .vmpx project files with Vampix", Checked = true, Location = new Point(36, 278), Width = 340 };
            Controls.Add(_chkDesktop);
            Controls.Add(_chkStartMenu);
            Controls.Add(_chkAssoc);

            // Progress + Status
            _progress = new ScarletProgressBar { Location = new Point(36, 336), Width = 414, Progress = 0f };
            Controls.Add(_progress);

            _statusLbl = new Label {
                Text = "Ready to install Vampix 0.8.0 (x64)  |  GNU GPL v3",
                Font = new Font("Segoe UI", 8.8f), ForeColor = Color.FromArgb(160, 164, 178),
                BackColor = Color.Transparent, Location = new Point(36, 352), Size = new Size(420, 22)
            };
            Controls.Add(_statusLbl);

            // Primary CTA Button
            _mainBtn = new ScarletButton {
                Text = "Install Vampix", Primary = true,
                Location = new Point(36, 392), Size = new Size(210, 42)
            };
            _mainBtn.Click += async (s, e) => {
                if (_installed) {
                    if (File.Exists(_installedExe)) {
                        Process.Start(new ProcessStartInfo(_installedExe) { WorkingDirectory = Path.GetDirectoryName(_installedExe) });
                    }
                    Close();
                    return;
                }
                await RunInstallAsync();
            };
            Controls.Add(_mainBtn);
        }

        protected override void OnMouseDown(MouseEventArgs e) {
            if (e.Button == MouseButtons.Left) {
                NativeMethods.ReleaseCapture();
                NativeMethods.SendMessage(Handle, 0xA1, 0x2, 0);
            }
            base.OnMouseDown(e);
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Base charcoal background
            using (SolidBrush bg = new SolidBrush(Color.FromArgb(20, 21, 24)))
                g.FillRectangle(bg, ClientRectangle);

            // Mascot artwork on the right side
            if (_mascot != null) {
                float scale = (float)ClientSize.Height / (float)_mascot.Height;
                int dw = (int)(_mascot.Width * scale);
                int dh = ClientSize.Height;
                int dx = ClientSize.Width - dw + 40;
                g.DrawImage(_mascot, new Rectangle(dx, 0, dw, dh));

                // Smooth charcoal fade over left side so controls remain crisp and legible
                Rectangle fadeRect = new Rectangle(0, 0, 520, ClientSize.Height);
                using (LinearGradientBrush fade = new LinearGradientBrush(fadeRect, Color.FromArgb(255, 20, 21, 24), Color.FromArgb(0, 20, 21, 24), 0f)) {
                    ColorBlend cb = new ColorBlend();
                    cb.Colors = new[] { Color.FromArgb(255, 20, 21, 24), Color.FromArgb(245, 20, 21, 24), Color.FromArgb(140, 20, 21, 24), Color.FromArgb(0, 20, 21, 24) };
                    cb.Positions = new[] { 0.0f, 0.72f, 0.88f, 1.0f };
                    fade.InterpolationColors = cb;
                    g.FillRectangle(fade, fadeRect);
                }
            }

            // Subtle scarlet top accent bar (3px)
            using (LinearGradientBrush topBar = new LinearGradientBrush(new Rectangle(0, 0, ClientSize.Width, 3), Color.FromArgb(215, 38, 61), Color.FromArgb(90, 20, 32), 0f))
                g.FillRectangle(topBar, 0, 0, ClientSize.Width, 3);

            // Logo + Brand Header
            if (_logo != null) g.DrawImage(_logo, new Rectangle(36, 36, 44, 44));
            using (Font titleFont = new Font("Segoe UI", 21f, FontStyle.Bold))
            using (SolidBrush whiteBr = new SolidBrush(Color.White))
                g.DrawString("VAMPIX", titleFont, whiteBr, 92, 34);

            // Scarlet version pill
            Rectangle pill = new Rectangle(228, 44, 54, 20);
            using (GraphicsPath pp = ScarletButton.RoundedRect(pill, 4))
            using (SolidBrush pbr = new SolidBrush(Color.FromArgb(215, 38, 61)))
                g.FillPath(pbr, pp);
            using (Font pf = new Font("Segoe UI Semibold", 8.2f, FontStyle.Bold))
                TextRenderer.DrawText(g, "v0.8.0", pf, pill, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            using (Font subFont = new Font("Segoe UI", 9.8f))
            using (SolidBrush mutBr = new SolidBrush(Color.FromArgb(165, 168, 182)))
                g.DrawString("Native Photo Editor & Digital Art Studio", subFont, mutBr, 94, 70);

            // Subtle 1px outer frame border
            using (Pen border = new Pen(Color.FromArgb(46, 48, 58), 1f))
                g.DrawRectangle(border, 0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
        }

        private async Task RunInstallAsync() {
            string targetDir = _pathBox.Text.Trim();
            if (string.IsNullOrEmpty(targetDir)) return;

            _mainBtn.Enabled = false;
            _browseBtn.Enabled = false;
            _pathBox.Enabled = false;
            _chkDesktop.Enabled = false;
            _chkStartMenu.Enabled = false;
            _chkAssoc.Enabled = false;

            try {
                await Task.Run(() => {
                    SetStatus("Creating installation directory...", 0.12f);
                    Directory.CreateDirectory(targetDir);

                    SetStatus("Extracting Vampix files...", 0.25f);
                    Assembly asm = Assembly.GetExecutingAssembly();
                    using (Stream zs = asm.GetManifestResourceStream("payload.zip")) {
                        if (zs == null) throw new InvalidOperationException("Embedded payload.zip missing");
                        using (ZipArchive zip = new ZipArchive(zs, ZipArchiveMode.Read)) {
                            int total = Math.Max(1, zip.Entries.Count);
                            int done = 0;
                            foreach (ZipArchiveEntry entry in zip.Entries) {
                                if (string.IsNullOrEmpty(entry.Name)) continue;
                                string dest = Path.Combine(targetDir, entry.FullName.Replace('/', Path.DirectorySeparatorChar));
                                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                                entry.ExtractToFile(dest, true);
                                done++;
                                SetStatus("Extracting " + entry.Name + "...", 0.25f + 0.45f * ((float)done / total));
                            }
                        }
                    }

                    // Copy self as uninstaller
                    string uninstExe = Path.Combine(targetDir, "Vampix-Uninstall.exe");
                    File.Copy(Application.ExecutablePath, uninstExe, true);

                    string exePath = Path.Combine(targetDir, "vampix.exe");
                    string icoPath = Path.Combine(targetDir, "assets", "vampix.ico");
                    _installedExe = exePath;

                    SetStatus("Creating shortcuts...", 0.80f);
                    if (_chkDesktop.Checked) {
                        string desk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Vampix.lnk");
                        CreateShortcut(desk, exePath, targetDir, icoPath, "Vampix Photo Editor");
                    }
                    if (_chkStartMenu.Checked) {
                        string smDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Vampix");
                        Directory.CreateDirectory(smDir);
                        CreateShortcut(Path.Combine(smDir, "Vampix.lnk"), exePath, targetDir, icoPath, "Vampix Photo Editor");
                        CreateShortcut(Path.Combine(smDir, "Uninstall Vampix.lnk"), uninstExe, targetDir, icoPath, "Uninstall Vampix", "/uninstall");
                    }

                    SetStatus("Registering application and file types...", 0.92f);
                    RegisterUninstall(targetDir, uninstExe, icoPath);
                    if (_chkAssoc.Checked) RegisterVmpxAssociation(exePath, icoPath);
                    NativeMethods.SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero);

                    SetStatus("Vampix installed successfully!", 1.0f);
                });

                _installed = true;
                _mainBtn.Text = "Launch Vampix";
                _mainBtn.Enabled = true;
            } catch (Exception ex) {
                SetStatus("Install failed: " + ex.Message, 0f);
                _mainBtn.Enabled = true;
                _browseBtn.Enabled = true;
                _pathBox.Enabled = true;
            }
        }

        private void SetStatus(string msg, float pct) {
            if (InvokeRequired) { Invoke(new Action(() => SetStatus(msg, pct))); return; }
            _statusLbl.Text = msg;
            _progress.Progress = pct;
        }

        private static void CreateShortcut(string lnkPath, string targetExe, string workDir, string iconPath, string desc, string args = "") {
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) return;
            dynamic shell = Activator.CreateInstance(shellType);
            dynamic sc = shell.CreateShortcut(lnkPath);
            sc.TargetPath = targetExe;
            sc.WorkingDirectory = workDir;
            sc.Description = desc;
            if (!string.IsNullOrEmpty(args)) sc.Arguments = args;
            if (File.Exists(iconPath)) sc.IconLocation = iconPath + ",0";
            sc.Save();
        }

        private static void RegisterUninstall(string installDir, string uninstExe, string icoPath) {
            using (RegistryKey key = Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Vampix")) {
                key.SetValue("DisplayName", "Vampix");
                key.SetValue("DisplayVersion", "0.8.0");
                key.SetValue("Publisher", "Vampix Project");
                key.SetValue("InstallLocation", installDir);
                key.SetValue("DisplayIcon", icoPath);
                key.SetValue("UninstallString", "\"" + uninstExe + "\" /uninstall");
                key.SetValue("NoModify", 1, RegistryValueKind.DWord);
                key.SetValue("NoRepair", 1, RegistryValueKind.DWord);
            }
        }

        private static void RegisterVmpxAssociation(string exePath, string icoPath) {
            using (RegistryKey ext = Registry.CurrentUser.CreateSubKey(@"Software\Classes\.vmpx"))
                ext.SetValue("", "Vampix.Project");
            using (RegistryKey prog = Registry.CurrentUser.CreateSubKey(@"Software\Classes\Vampix.Project")) {
                prog.SetValue("", "Vampix Project File");
                using (RegistryKey di = prog.CreateSubKey("DefaultIcon")) di.SetValue("", "\"" + icoPath + "\",0");
                using (RegistryKey cmd = prog.CreateSubKey(@"shell\open\command")) cmd.SetValue("", "\"" + exePath + "\" \"%1\"");
            }
        }

        public static void RunUninstall() {
            DialogResult res = MessageBox.Show("Remove Vampix and its shortcuts from this computer?", "Uninstall Vampix", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res != DialogResult.Yes) return;

            string installDir = "";
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Vampix")) {
                if (key != null) installDir = (string)key.GetValue("InstallLocation", "");
            }
            try {
                string desk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Vampix.lnk");
                if (File.Exists(desk)) File.Delete(desk);
                string smDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), "Vampix");
                if (Directory.Exists(smDir)) Directory.Delete(smDir, true);
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Microsoft\Windows\CurrentVersion\Uninstall\Vampix", false);
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\.vmpx", false);
                Registry.CurrentUser.DeleteSubKeyTree(@"Software\Classes\Vampix.Project", false);
                NativeMethods.SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero);
            } catch { }

            if (!string.IsNullOrEmpty(installDir) && Directory.Exists(installDir)) {
                // Schedule self-cleanup after exit
                Process.Start(new ProcessStartInfo("cmd.exe", "/C ping 127.0.0.1 -n 2 > nul & rmdir /S /Q \"" + installDir + "\"") {
                    WindowStyle = ProcessWindowStyle.Hidden, CreateNoWindow = true
                });
            }
            MessageBox.Show("Vampix has been uninstalled.", "Uninstall Vampix", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        [STAThread]
        static void Main(string[] args) {
            NativeMethods.SetProcessDPIAware();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            if (args.Length > 0 && args[0].Equals("/uninstall", StringComparison.OrdinalIgnoreCase)) {
                RunUninstall();
                return;
            }
            Application.Run(new InstallerForm());
        }
    }
}
