using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace FusionCoopInstaller
{
    /// <summary>One piece to install, as listed in the release's manifest.json.</summary>
    public sealed class Component
    {
        public string id, name, version, url, sha256, type, dest, take;
        public long size;
    }

    public sealed class Manifest
    {
        public string title, release, installerVersion, repo;
        public List<Component> components = new List<Component>();
    }

    /// <summary>What a previous run installed: per component, the checksum it came from and the files it wrote.</summary>
    public sealed class InstalledState
    {
        public string release;
        public Dictionary<string, InstalledComponent> components = new Dictionary<string, InstalledComponent>();
    }

    public sealed class InstalledComponent
    {
        public string sha256, version;
        public List<string> files = new List<string>();
    }

    /// <summary>
    /// Installs or updates the game folder from the manifest: downloads what changed (checking every SHA-256),
    /// unpacks it, removes files the previous version of a component had that the new one doesn't, and remembers
    /// what it wrote. It never touches files it didn't install (saves, settings, logs stay).
    /// </summary>
    public sealed class Engine
    {
        public const string StateFile = "fusioncoop-installer.json";
        public const string GameExe = "PlantsVsZombiesRH.exe";
        static readonly JavaScriptSerializer Json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        static readonly HttpClient Http = MakeClient();

        public event Action<string> Log;
        /// <summary>(what, bytes done, bytes total or 0 when unknown)</summary>
        public event Action<string, long, long> Progress;

        static HttpClient MakeClient()
        {
            // GitHub only speaks TLS 1.2+; .NET Framework doesn't always offer it by default
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12 | (SecurityProtocolType)12288 /* TLS 1.3 */;
            var c = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };
            c.DefaultRequestHeaders.UserAgent.ParseAdd("PvZ-Fusion-Coop-Installer/1.0");
            return c;
        }

        public static async Task<Manifest> LoadManifest(string where, CancellationToken ct)
        {
            string text = File.Exists(where) ? File.ReadAllText(where) : await Http.GetStringAsync(RequireHttps(where)).ConfigureAwait(false);
            var m = Json.Deserialize<Manifest>(text);
            if (m?.components == null || m.components.Count == 0) throw new InvalidDataException("The release list is empty.");
            foreach (var c in m.components)
            {
                if (string.IsNullOrEmpty(c.id) || string.IsNullOrEmpty(c.url) || c.sha256 == null || c.sha256.Length != 64)
                    throw new InvalidDataException($"The release list has a broken entry ({c.id}).");
                if (!File.Exists(c.url)) RequireHttps(c.url);
            }
            return m;
        }

        public static InstalledState ReadState(string root)
        {
            string p = Path.Combine(root, StateFile);
            try { return File.Exists(p) ? Json.Deserialize<InstalledState>(File.ReadAllText(p)) ?? new InstalledState() : new InstalledState(); }
            catch (Exception) { return new InstalledState(); }
        }

        static void WriteState(string root, InstalledState s) => File.WriteAllText(Path.Combine(root, StateFile), Json.Serialize(s));

        /// <summary>Components that are new, changed, or have files missing on disk.</summary>
        public static List<Component> Pending(Manifest m, InstalledState s, string root) =>
            m.components.Where(c =>
                !s.components.TryGetValue(c.id, out var have)
                || !string.Equals(have.sha256, c.sha256, StringComparison.OrdinalIgnoreCase)
                || have.files.Any(f => !File.Exists(Path.Combine(root, f)))).ToList();

        public async Task Run(Manifest m, string root, CancellationToken ct)
        {
            Directory.CreateDirectory(root);
            if (GameRunning(root)) throw new InvalidOperationException("The game is running from this folder. Close it, then press the button again.");
            var state = ReadState(root);
            var pending = Pending(m, state, root);
            long need = pending.Sum(c => Math.Max(c.size, 0)) * 3; // download + unpacked + slack
            var drive = new DriveInfo(Path.GetPathRoot(Path.GetFullPath(root)));
            if (drive.AvailableFreeSpace < need) throw new IOException($"Not enough free space on {drive.Name}: about {need / (1 << 20)} MB needed.");

            foreach (var gone in state.components.Keys.Where(id => m.components.All(c => c.id != id)).ToList())
            {
                Say($"Removing {gone} (no longer part of the release)...");
                Delete(root, state.components[gone].files);
                state.components.Remove(gone);
                WriteState(root, state);
            }

            if (pending.Count == 0) Say("Everything is up to date.");
            foreach (var c in m.components) // manifest order: the game first, then the loader, then mods
            {
                if (!pending.Contains(c)) continue;
                ct.ThrowIfCancellationRequested();
                Say($"{c.name} {c.version}: downloading...");
                string file = await Download(c, ct).ConfigureAwait(false);
                Say($"{c.name}: installing...");
                var files = c.type == "zip" ? Unzip(file, root, c) : CopyFile(file, root, c);
                if (state.components.TryGetValue(c.id, out var old))
                    Delete(root, old.files.Except(files, StringComparer.OrdinalIgnoreCase)); // files the new version doesn't have
                state.components[c.id] = new InstalledComponent { sha256 = c.sha256.ToLowerInvariant(), version = c.version, files = files };
                WriteState(root, state); // after every piece: an interrupted run continues where it stopped
                Say($"{c.name} {c.version}: done.");
            }
            state.release = m.release;
            WriteState(root, state);
        }

        async Task<string> Download(Component c, CancellationToken ct)
        {
            string dir = Path.Combine(Path.GetTempPath(), "PvZFusionCoopInstaller");
            Directory.CreateDirectory(dir);
            string done = Path.Combine(dir, c.sha256.ToLowerInvariant());
            if (File.Exists(done) && Sha256(done) == c.sha256.ToLowerInvariant()) { Say($"{c.name}: using the copy downloaded before."); return done; }

            if (File.Exists(c.url)) { File.Copy(c.url, done + ".part", true); }
            else
            {
                using (var resp = await Http.GetAsync(c.url, HttpCompletionOption.ResponseHeadersRead, ct).ConfigureAwait(false))
                {
                    resp.EnsureSuccessStatusCode();
                    long total = resp.Content.Headers.ContentLength ?? c.size;
                    using (var src = await resp.Content.ReadAsStreamAsync().ConfigureAwait(false))
                    using (var dst = File.Create(done + ".part"))
                    {
                        var buf = new byte[1 << 16];
                        long got = 0, lastReport = 0;
                        int n;
                        while ((n = await src.ReadAsync(buf, 0, buf.Length, ct).ConfigureAwait(false)) > 0)
                        {
                            await dst.WriteAsync(buf, 0, n, ct).ConfigureAwait(false);
                            got += n;
                            if (got - lastReport > (1 << 20) || got == total) { lastReport = got; Progress?.Invoke(c.name, got, total); }
                        }
                    }
                }
            }
            string hash = Sha256(done + ".part");
            if (hash != c.sha256.ToLowerInvariant())
            {
                File.Delete(done + ".part");
                throw new InvalidDataException($"{c.name}: the download doesn't match its checksum (got {hash}). Nothing was installed from it; try again.");
            }
            if (File.Exists(done)) File.Delete(done);
            File.Move(done + ".part", done);
            return done;
        }

        /// <summary>Unpacks the zip into root/dest. With "take", only entries under that folder (kept as they are).</summary>
        static List<string> Unzip(string zip, string root, Component c)
        {
            var written = new List<string>();
            string rootFull = Path.GetFullPath(root).TrimEnd('\\') + "\\";
            string destDir = Path.GetFullPath(Path.Combine(root, c.dest ?? ""));
            using (var archive = ZipFile.OpenRead(zip))
            {
                foreach (var e in archive.Entries)
                {
                    string name = e.FullName.Replace('\\', '/');
                    if (name.EndsWith("/")) continue; // folder
                    if (!string.IsNullOrEmpty(c.take) && !name.StartsWith(c.take, StringComparison.OrdinalIgnoreCase)) continue;
                    string target = Path.GetFullPath(Path.Combine(destDir, name));
                    if (!target.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException($"{c.name}: the archive tries to write outside the game folder ({name}).");
                    Directory.CreateDirectory(Path.GetDirectoryName(target));
                    e.ExtractToFile(target, true);
                    written.Add(target.Substring(rootFull.Length));
                }
            }
            return written;
        }

        static List<string> CopyFile(string file, string root, Component c)
        {
            string rootFull = Path.GetFullPath(root).TrimEnd('\\') + "\\";
            string target = Path.GetFullPath(Path.Combine(root, c.dest));
            if (!target.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException($"{c.name}: bad destination {c.dest}.");
            Directory.CreateDirectory(Path.GetDirectoryName(target));
            File.Copy(file, target, true);
            return new List<string> { target.Substring(rootFull.Length) };
        }

        /// <summary>Deletes files this installer wrote before (paths relative to the folder, never outside it).</summary>
        static void Delete(string root, IEnumerable<string> files)
        {
            string rootFull = Path.GetFullPath(root).TrimEnd('\\') + "\\";
            foreach (var f in files)
            {
                string p = Path.GetFullPath(Path.Combine(root, f));
                if (p.StartsWith(rootFull, StringComparison.OrdinalIgnoreCase) && File.Exists(p)) File.Delete(p);
            }
        }

        public static bool GameRunning(string root)
        {
            string exe = Path.GetFullPath(Path.Combine(root, GameExe));
            foreach (var p in Process.GetProcessesByName("PlantsVsZombiesRH"))
            {
                try { if (string.Equals(p.MainModule?.FileName, exe, StringComparison.OrdinalIgnoreCase)) return true; }
                catch (Exception) { return true; } // can't tell: be safe
            }
            return false;
        }

        static string Sha256(string path)
        {
            using (var s = File.OpenRead(path))
            using (var h = SHA256.Create())
                return BitConverter.ToString(h.ComputeHash(s)).Replace("-", "").ToLowerInvariant();
        }

        static string RequireHttps(string url)
        {
            if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException($"Only https downloads are allowed ({url}).");
            return url;
        }

        void Say(string m) => Log?.Invoke(m);
    }
}
