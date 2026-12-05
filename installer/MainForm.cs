using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FusionCoopInstaller
{
    /// <summary>Install folder, one Install/Update button, Play. Everything else is in the log box.</summary>
    public sealed class MainForm : Form
    {
        public const string Repo = "spider12223/pvz-fusion-coop";
        public static string ManifestUrl = $"https://github.com/{Repo}/releases/latest/download/manifest.json";
        static readonly string SettingsDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PvZFusionCoopInstaller");

        readonly TextBox _folder = new TextBox();
        readonly Button _browse = new Button { Text = "Browse..." };
        readonly CheckBox _shortcut = new CheckBox { Text = "Desktop shortcut", Checked = true, AutoSize = true };
        readonly Button _install = new Button { Text = "Install" };
        readonly Button _play = new Button { Text = "Play", Enabled = false };
        readonly ProgressBar _bar = new ProgressBar { Minimum = 0, Maximum = 1000 };
        readonly Label _status = new Label { AutoSize = false, Text = "Checking for the latest release..." };
        readonly TextBox _log = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.White };
        readonly LinkLabel _repo = new LinkLabel { Text = "github.com/" + Repo, AutoSize = true };
        Manifest _manifest;
        bool _busy;

        public MainForm()
        {
            Text = "PvZ Fusion Co-op Installer";
            Font = new Font("Segoe UI", 10f);
            ClientSize = new Size(640, 480);
            MinimumSize = new Size(560, 420);
            StartPosition = FormStartPosition.CenterScreen;

            var title = new Label { Text = "PvZ Fusion Co-op", Font = new Font("Segoe UI", 18f, FontStyle.Bold), AutoSize = true, Location = new Point(16, 12) };
            var sub = new Label { Text = "Installs or updates PvZ Fusion 4.2 (English) with the co-op mod and PvZ Fusion+.", AutoSize = true, Location = new Point(18, 52) };
            var folderLabel = new Label { Text = "Install folder", AutoSize = true, Location = new Point(18, 88) };
            _folder.SetBounds(18, 110, 490, 28);
            _browse.SetBounds(516, 108, 106, 30);
            _shortcut.Location = new Point(18, 146);
            _install.SetBounds(18, 178, 300, 48);
            _install.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            _play.SetBounds(330, 178, 292, 48);
            _play.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            _bar.SetBounds(18, 238, 604, 20);
            _status.SetBounds(18, 262, 604, 22);
            _log.SetBounds(18, 288, 604, 160);
            _repo.Location = new Point(18, 452);
            _log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            _repo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            _folder.Anchor = _bar.Anchor = _status.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            _browse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.AddRange(new Control[] { title, sub, folderLabel, _folder, _browse, _shortcut, _install, _play, _bar, _status, _log, _repo });

            _folder.Text = LastFolder();
            _folder.TextChanged += (s, e) => RefreshButtons();
            _browse.Click += (s, e) => Browse();
            _install.Click += async (s, e) => await InstallClicked();
            _play.Click += (s, e) => Play();
            _repo.LinkClicked += (s, e) => Process.Start("https://github.com/" + Repo);
            Shown += async (s, e) => await LoadManifest();
        }

        static string LastFolder()
        {
            try
            {
                string f = Path.Combine(SettingsDir, "folder.txt");
                if (File.Exists(f)) return File.ReadAllText(f).Trim();
            }
            catch (Exception) { }
            return @"C:\Games\PvZ Fusion Coop";
        }

        static void SaveFolder(string folder)
        {
            try { Directory.CreateDirectory(SettingsDir); File.WriteAllText(Path.Combine(SettingsDir, "folder.txt"), folder); }
            catch (Exception) { }
        }

        string Root => _folder.Text.Trim();

        async Task LoadManifest()
        {
            try
            {
                _manifest = await Engine.LoadManifest(ManifestUrl, CancellationToken.None);
                Log($"Latest release: {_manifest.release}");
                foreach (var c in _manifest.components) Log($"  {c.name} {c.version}");
                if (IsNewer(_manifest.installerVersion, typeof(MainForm).Assembly.GetName().Version.ToString()))
                    Log($"A newer installer ({_manifest.installerVersion}) is on the release page; this one still works.");
                _status.Text = "Ready.";
            }
            catch (Exception e)
            {
                _status.Text = "Could not get the release list.";
                Log("Could not reach GitHub: " + Message(e) + " Check your internet connection and open the installer again.");
            }
            RefreshButtons();
        }

        void RefreshButtons()
        {
            bool installed = Directory.Exists(Root) && File.Exists(Path.Combine(Root, Engine.StateFile)) && File.Exists(Path.Combine(Root, Engine.GameExe));
            bool upToDate = installed && _manifest != null && Engine.Pending(_manifest, Engine.ReadState(Root), Root).Count == 0;
            _install.Text = !installed ? "Install" : upToDate ? "Up to date (check again)" : "Update";
            _install.Enabled = !_busy && _manifest != null && Root.Length > 0;
            _play.Enabled = !_busy && installed;
            _browse.Enabled = _folder.Enabled = !_busy;
        }

        void Browse()
        {
            using (var d = new FolderBrowserDialog { Description = "Choose where to install the game (an empty folder, or the one you installed to before)." })
            {
                if (Directory.Exists(Root)) d.SelectedPath = Root;
                if (d.ShowDialog(this) == DialogResult.OK) _folder.Text = d.SelectedPath;
            }
        }

        async Task InstallClicked()
        {
            string root = Root;
            if (root.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), StringComparison.OrdinalIgnoreCase)
                || root.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(this, "Please pick a folder outside Program Files (for example C:\\Games\\PvZ Fusion Coop).", Text);
                return;
            }
            if (Directory.Exists(root) && Directory.EnumerateFileSystemEntries(root).Any() && !File.Exists(Path.Combine(root, Engine.StateFile))
                && MessageBox.Show(this, "That folder isn't empty and wasn't made by this installer. Install into it anyway?", Text, MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            _busy = true;
            RefreshButtons();
            SaveFolder(root);
            var engine = new Engine();
            engine.Log += m => BeginInvoke((Action)(() => { Log(m); _status.Text = m; }));
            engine.Progress += (what, done, total) => BeginInvoke((Action)(() =>
            {
                _bar.Value = total > 0 ? (int)Math.Min(1000, done * 1000 / total) : 0;
                _status.Text = total > 0 ? $"{what}: {done >> 20} of {total >> 20} MB" : $"{what}: {done >> 20} MB";
            }));
            try
            {
                _manifest = await Engine.LoadManifest(ManifestUrl, CancellationToken.None); // newest list at the moment of the click
                await Task.Run(() => engine.Run(_manifest, root, CancellationToken.None));
                if (_shortcut.Checked) MakeShortcut(root);
                _bar.Value = 1000;
                _status.Text = "Done. Press Play.";
                Log("Done. The first start takes a few minutes while MelonLoader prepares the game: leave it open.");
            }
            catch (Exception e)
            {
                _status.Text = "Stopped.";
                Log("Stopped: " + Message(e));
                MessageBox.Show(this, Message(e), Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _busy = false;
                RefreshButtons();
            }
        }

        void Play()
        {
            try
            {
                Process.Start(new ProcessStartInfo(Path.Combine(Root, Engine.GameExe), "--melonloader.hideconsole") { WorkingDirectory = Root, UseShellExecute = true });
                Close();
            }
            catch (Exception e) { MessageBox.Show(this, "Could not start the game: " + Message(e), Text); }
        }

        /// <summary>Desktop shortcut that starts the game with MelonLoader's console hidden (clicking into it can freeze the game).</summary>
        void MakeShortcut(string root)
        {
            try
            {
                string link = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "PvZ Fusion Co-op.lnk");
                dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                dynamic sc = shell.CreateShortcut(link);
                sc.TargetPath = Path.Combine(root, Engine.GameExe);
                sc.Arguments = "--melonloader.hideconsole";
                sc.WorkingDirectory = root;
                sc.IconLocation = Path.Combine(root, Engine.GameExe) + ",0";
                sc.Save();
                Log("Desktop shortcut: PvZ Fusion Co-op.");
            }
            catch (Exception e) { Log("Could not make the desktop shortcut: " + Message(e)); }
        }

        void Log(string m) => _log.AppendText(m + Environment.NewLine);

        static string Message(Exception e) => (e is AggregateException a ? a.Flatten().InnerException : e)?.Message ?? e.Message;

        static bool IsNewer(string a, string b) =>
            Version.TryParse(a ?? "", out var va) && Version.TryParse(b ?? "", out var vb) && va > vb;
    }

    static class Program
    {
        static int Headless(string root)
        {
            Directory.CreateDirectory(root);
            using (var log = new StreamWriter(Path.Combine(root, "installer.log"), true) { AutoFlush = true })
            {
                var engine = new Engine();
                engine.Log += m => log.WriteLine($"[{DateTime.Now:HH:mm:ss}] {m}");
                try
                {
                    var m = Engine.LoadManifest(MainForm.ManifestUrl, CancellationToken.None).GetAwaiter().GetResult();
                    log.WriteLine($"[{DateTime.Now:HH:mm:ss}] release {m.release}");
                    engine.Run(m, root, CancellationToken.None).GetAwaiter().GetResult();
                    log.WriteLine($"[{DateTime.Now:HH:mm:ss}] finished");
                    return 0;
                }
                catch (Exception e) { log.WriteLine($"[{DateTime.Now:HH:mm:ss}] failed: {e}"); return 1; }
            }
        }

        [STAThread]
        static void Main(string[] args)
        {
            // --manifest <file or https url>: for testing a release before publishing it
            int i = Array.IndexOf(args, "--manifest");
            if (i >= 0 && i + 1 < args.Length) MainForm.ManifestUrl = args[i + 1];
            // --install <folder>: no window, for scripts and tests; writes installer.log in that folder
            int j = Array.IndexOf(args, "--install");
            if (j >= 0 && j + 1 < args.Length) { Environment.Exit(Headless(args[j + 1])); return; }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
