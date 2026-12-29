using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Cryptography;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[ComImport, Guid("00021401-0000-0000-C000-000000000046")] class ShellLink { }
[ComImport, InterfaceType(ComInterfaceType.InterfaceIsIUnknown), Guid("000214F9-0000-0000-C000-000000000046")]
interface IShellLinkW
{
    void GetPath(IntPtr f, int n, IntPtr d, uint flags); void GetIDList(out IntPtr p); void SetIDList(IntPtr p);
    void GetDescription(IntPtr s, int n); void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string s);
    void GetWorkingDirectory(IntPtr s, int n); void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string s);
    void GetArguments(IntPtr s, int n); void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string s);
    void GetHotkey(out short k); void SetHotkey(short k); void GetShowCmd(out int c); void SetShowCmd(int c);
    void GetIconLocation(IntPtr s, int n, out int i); void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string s, int i);
    void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string s, uint r); void Resolve(IntPtr h, uint f); void SetPath([MarshalAs(UnmanagedType.LPWStr)] string s);
}

// Installs the app for this Windows user (no admin needed), keeps it up to date, and removes it again.
static class Installer
{
#if TEST
    const string Home = "http://127.0.0.1:8123/";
#else
    const string Home = "https://raw.githubusercontent.com/athithyaisthebest/DeskBuddy/main/";
#endif
    const string App = "Desk Buddies", UninstallKey = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\DeskBuddies", RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public static readonly string Dir = Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs"), "DeskBuddies");
    public static readonly string Exe = Path.Combine(Dir, "DeskBuddies.exe");
    public static Version Mine { get { Version v = Assembly.GetExecutingAssembly().GetName().Version; return new Version(v.Major, v.Minor, v.Build); } }
    public static bool Installed { get { return string.Equals(Path.GetFullPath(Application.ExecutablePath), Path.GetFullPath(Exe), StringComparison.OrdinalIgnoreCase); } }

    // ---- install: opened from anywhere else (Downloads, say), put the newest version in its proper place and start it
    public static void Install()
    {
        Directory.CreateDirectory(Dir);
        byte[] body = File.ReadAllBytes(Application.ExecutablePath); Version v = Mine;
        using (Form f = Wait())
        {
            Exception bad = null;
            Thread t = new Thread(delegate()
            {
                try
                {
                    Version online; byte[] newer = Newest(v, out online); if (newer != null) { body = newer; v = online; }
                    Program.CloseOlder(); Put(body); Shortcuts(); Register(v);
                }
                catch (Exception e) { bad = e; }
                f.BeginInvoke((MethodInvoker)delegate { f.Close(); });
            });
            t.SetApartmentState(ApartmentState.STA); f.Shown += delegate { t.Start(); }; f.ShowDialog(); if (bad != null) throw bad;
        }
        Start("--installed");
    }
    static Form Wait()
    {
        Form f = new Form(); f.Text = App; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.ControlBox = false; f.StartPosition = FormStartPosition.CenterScreen; f.BackColor = System.Drawing.Color.White;
        float k; using (System.Drawing.Graphics g = System.Drawing.Graphics.FromHwnd(IntPtr.Zero)) k = Math.Max(1f, g.DpiX / 96f);
        f.ClientSize = new System.Drawing.Size((int)(340 * k), (int)(96 * k)); f.Font = new System.Drawing.Font("Segoe UI", 10.5f);
        Label l = new Label(); l.Text = "Pillaiyar is moving in..."; l.TextAlign = System.Drawing.ContentAlignment.MiddleCenter; l.Dock = DockStyle.Fill; f.Controls.Add(l);
        ProgressBar p = new ProgressBar(); p.Style = ProgressBarStyle.Marquee; p.Dock = DockStyle.Bottom; p.Height = (int)(8 * k); f.Controls.Add(p); return f;
    }
    static void Put(byte[] body)
    {
        string fresh = Exe + ".new", old = Exe + ".old"; File.WriteAllBytes(fresh, body);
        for (int i = 0; ; i++)
            try
            {
                if (File.Exists(old)) File.Delete(old);
                if (File.Exists(Exe)) File.Move(Exe, old); // Windows lets a running program be renamed, not overwritten
                try { File.Move(fresh, Exe); } catch (Exception) { if (!File.Exists(Exe) && File.Exists(old)) File.Move(old, Exe); throw; }
                return;
            }
            catch (IOException) { if (i > 10) throw; Thread.Sleep(300); }
            catch (UnauthorizedAccessException) { if (i > 10) throw; Thread.Sleep(300); }
    }
    static void Start(string arg) { ProcessStartInfo s = new ProcessStartInfo(Exe, arg); s.UseShellExecute = false; s.WorkingDirectory = Dir; Process.Start(s); }
    public static bool OnDesktop { get { return File.Exists(Links[1]); } }
    static string[] Links { get { return new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs), App + ".lnk"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), App + ".lnk") }; } }
    static void Shortcuts()
    {
        foreach (string f in Links)
            try
            {
                IShellLinkW l = (IShellLinkW)new ShellLink(); l.SetPath(Exe); l.SetWorkingDirectory(Dir); l.SetDescription("Pillaiyar for your desktop"); l.SetIconLocation(Exe, 0);
                Directory.CreateDirectory(Path.GetDirectoryName(f)); ((IPersistFile)l).Save(f, true);
            }
            catch (Exception) { } // he still runs without a shortcut
    }
    static void Register(Version v)
    {
        using (RegistryKey k = Registry.CurrentUser.CreateSubKey(UninstallKey))
        {
            k.SetValue("DisplayName", App); k.SetValue("DisplayVersion", v.ToString()); k.SetValue("DisplayIcon", Exe); k.SetValue("InstallLocation", Dir);
            k.SetValue("UninstallString", "\"" + Exe + "\" --uninstall"); k.SetValue("NoModify", 1); k.SetValue("NoRepair", 1);
        }
    }

    // ---- update: version.txt holds the newest version number, then the SHA-256 of DeskBuddies-Setup.exe
    public static volatile bool Offline;
    static byte[] Newest(Version have, out Version online)
    {
        online = null; Offline = false;
        try
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; // TLS 1.2
            string[] l = System.Text.Encoding.ASCII.GetString(Fetch("version.txt")).Split(new[] { '\r', '\n', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            Version v = new Version(l[0]); if (v <= have) return null;
            byte[] b = Fetch("DeskBuddies-Setup.exe"); string sum; using (SHA256 s = SHA256.Create()) sum = BitConverter.ToString(s.ComputeHash(b)).Replace("-", "");
            if (!string.Equals(sum, l[1], StringComparison.OrdinalIgnoreCase)) return null; // damaged or half-published: try again later
            online = v; return b;
        }
        catch (Exception) { Offline = true; return null; } // offline: carry on with what we have
    }
    static byte[] Fetch(string file)
    {
        HttpWebRequest r = (HttpWebRequest)WebRequest.Create(Home + file); r.Timeout = r.ReadWriteTimeout = 15000; r.UserAgent = "DeskBuddies"; r.CachePolicy = new System.Net.Cache.RequestCachePolicy(System.Net.Cache.RequestCacheLevel.NoCacheNoStore);
        using (WebResponse w = r.GetResponse()) using (Stream s = w.GetResponseStream()) using (MemoryStream m = new MemoryStream()) { byte[] b = new byte[16384]; int n; while ((n = s.Read(b, 0, b.Length)) > 0) { m.Write(b, 0, n); if (m.Length > 20000000) throw new IOException("too big"); } return m.ToArray(); }
    }
    static volatile byte[] ready; static Version readyV; static volatile bool busy;
    public static bool Ready { get { return ready != null; } }
    public static bool Busy { get { return busy; } }
    public static void Look()
    {
        if (busy || ready != null || !Installed) return; busy = true;
        Thread t = new Thread(delegate() { try { Version v; byte[] b = Newest(Mine, out v); if (b != null) { readyV = v; ready = b; } } finally { busy = false; } });
        t.IsBackground = true; t.Priority = ThreadPriority.Lowest; t.Start();
    }
    // swaps in the downloaded version and starts it; the new copy closes this one
    public static bool Swap()
    {
        byte[] b = ready; ready = null; if (b == null) return false;
        try { Put(b); Register(readyV); Start("--updated"); return true; } catch (Exception) { return false; }
    }

    public static void Remove()
    {
        if (MessageBox.Show("Remove Desk Buddies from this computer?", App, MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        bool notes = MessageBox.Show("Also delete your countdowns, streak and scores?\n\nChoose No to keep them in case you install him again.", App, MessageBoxButtons.YesNo, MessageBoxIcon.None, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        Program.CloseOlder();
        try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey, true)) if (k != null) k.DeleteValue("DeskBuddies", false); } catch (Exception) { }
        try { Registry.CurrentUser.DeleteSubKeyTree(UninstallKey); } catch (Exception) { }
        foreach (string f in Links) try { File.Delete(f); } catch (Exception) { }
        if (notes) try { Directory.Delete(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskBuddies"), true); } catch (Exception) { }
        MessageBox.Show("He's gone home. Bye bye!", App);
        // a program can't delete itself while it runs, so its own three files go a moment after it closes
        ProcessStartInfo s = new ProcessStartInfo("cmd.exe", "/c ping -n 3 127.0.0.1 >nul & del /q \"" + Exe + "\" \"" + Exe + ".old\" \"" + Exe + ".new\" & rmdir \"" + Dir + "\""); s.UseShellExecute = false; s.CreateNoWindow = true; s.WorkingDirectory = Path.GetTempPath(); Process.Start(s);
    }
}
