using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Desk Buddies")]
[assembly: AssemblyVersion("2.2.0.0")]

static class Native
{
    [StructLayout(LayoutKind.Sequential)] public struct PT { public int X, Y; public PT(int x, int y) { X = x; Y = y; } }
    [StructLayout(LayoutKind.Sequential, Pack = 1)] public struct BLEND { public byte Op, Flags, Alpha, Format; }
    [DllImport("user32.dll", SetLastError = true)] public static extern bool UpdateLayeredWindow(IntPtr h, IntPtr dst, ref PT pos, ref PT size, IntPtr src, ref PT srcPos, int key, ref BLEND b, int flags);
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] public static extern int ReleaseDC(IntPtr h, IntPtr dc);
    [DllImport("user32.dll")] public static extern bool SetProcessDPIAware();
    [DllImport("gdi32.dll")] public static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] public static extern IntPtr SelectObject(IntPtr dc, IntPtr o);
    [DllImport("gdi32.dll")] public static extern bool DeleteObject(IntPtr o);
    [StructLayout(LayoutKind.Sequential)] public struct BMI { public int Size, W, H; public short Planes, Bits; public int Comp, Img, X, Y, Used, Imp; public int Colors; }
    [StructLayout(LayoutKind.Sequential)] struct RECT { public int L, T, R, B; }
    [DllImport("gdi32.dll")] public static extern IntPtr CreateDIBSection(IntPtr dc, ref BMI b, uint use, out IntPtr bits, IntPtr sec, uint off);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RECT r);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, System.Text.StringBuilder s, int n);
    // true while a video, game or presentation fills the main screen (a maximised window keeps its caption, so it doesn't count)
    public static bool FullScreen(IntPtr mine)
    {
        try
        {
            IntPtr h = GetForegroundWindow(); RECT r; if (h == IntPtr.Zero || h == mine || !GetWindowRect(h, out r)) return false;
            Rectangle s = Screen.PrimaryScreen.Bounds; if (r.L > s.Left || r.T > s.Top || r.R < s.Right || r.B < s.Bottom || (GetWindowLong(h, -16) & 0xC00000) == 0xC00000) return false;
            System.Text.StringBuilder c = new System.Text.StringBuilder(64); GetClassName(h, c, 64); string n = c.ToString(); return n != "Progman" && n != "WorkerW" && n != "Shell_TrayWnd" && n != "XamlExplorerHostIslandWindow" && n != "Windows.UI.Core.CoreWindow";
        }
        catch (Exception) { return false; }
    }
    [DllImport("dwmapi.dll")] static extern int DwmSetWindowAttribute(IntPtr h, int a, ref int v, int size);
    public static void RoundCorners(IntPtr h) { try { int v = 2; DwmSetWindowAttribute(h, 33, ref v, 4); } catch (Exception) { } } // Windows 11; ignored elsewhere
}

static class Theme
{
    static int looked; public static bool Dark; public static Color Accent = Color.FromArgb(226, 132, 20);
    public static Color Surface { get { return Dark ? Color.FromArgb(244, 30, 31, 38) : Color.FromArgb(248, 255, 255, 255); } }
    public static Color Text { get { return Dark ? Color.FromArgb(244, 244, 248) : Color.FromArgb(28, 28, 36); } }
    public static Color Sub { get { return Dark ? Color.FromArgb(160, 162, 176) : Color.FromArgb(108, 110, 124); } }
    public static Color Line { get { return Dark ? Color.FromArgb(38, 255, 255, 255) : Color.FromArgb(26, 0, 0, 0); } }
    public static Color Tint(int a) { return Color.FromArgb(a, Accent); }
    public static void Look()
    {
        if (looked != 0 && unchecked(Environment.TickCount - looked) < 10000) return; looked = Environment.TickCount | 1;
        try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")) { object v = k == null ? null : k.GetValue("AppsUseLightTheme"); Dark = v is int && (int)v == 0; } } catch (Exception) { }
    }
    public static GraphicsPath Round(RectangleF r, float d)
    { GraphicsPath p = new GraphicsPath(); p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p; }
}

class MenuLook : ToolStripRenderer
{
    static Color Solid { get { return Color.FromArgb(255, Theme.Surface); } }
    protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e) { e.Graphics.Clear(Solid); }
    protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { using (Pen p = new Pen(Theme.Line)) e.Graphics.DrawRectangle(p, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1); }
    protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }
    protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e) { }
    protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e) { using (Pen p = new Pen(Theme.Line)) e.Graphics.DrawLine(p, 12, e.Item.Height / 2, e.Item.Width - 12, e.Item.Height / 2); }
    protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e) { e.ArrowColor = Theme.Sub; base.OnRenderArrow(e); }
    protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e) { e.TextColor = e.Item.Enabled ? Theme.Text : Theme.Sub; e.TextRectangle = new Rectangle(e.TextRectangle.X, 0, e.TextRectangle.Width + 8, e.Item.Height); e.TextFormat = TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine; base.OnRenderItemText(e); }
    protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
    {
        Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; Rectangle r = new Rectangle(5, 1, Math.Min(e.Item.Width, e.ToolStrip.Width) - 12, e.Item.Height - 2);
        if (e.Item.Selected && e.Item.Enabled) using (GraphicsPath p = Theme.Round(r, 12)) using (Brush b = new SolidBrush(Theme.Tint(Theme.Dark ? 70 : 34))) g.FillPath(b, p);
        ToolStripMenuItem m = e.Item as ToolStripMenuItem;
        if (m != null && m.Checked) using (Pen p = new Pen(Theme.Accent, 2.2f)) { p.StartCap = p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round; float x = r.Right - 24, y = r.Y + r.Height / 2f; g.DrawLines(p, new[] { new PointF(x, y), new PointF(x + 4, y + 4), new PointF(x + 12, y - 5) }); }
    }
}

class Dialogs
{
    static Button Style(Button b, bool main)
    {
        b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.UseVisualStyleBackColor = false; b.Cursor = Cursors.Hand; b.Font = new Font("Segoe UI Semibold", 9.75f);
        b.BackColor = main ? Theme.Accent : Color.FromArgb(238, 238, 242); b.ForeColor = main ? Color.White : Color.FromArgb(40, 40, 50);
        b.FlatAppearance.MouseOverBackColor = main ? ControlPaint.Light(Theme.Accent, .25f) : Color.FromArgb(226, 226, 232); return b;
    }
    static Form Box(string title, int h)
    {
        Form f = new Form();
        f.Text = title; f.FormBorderStyle = FormBorderStyle.FixedDialog; f.MaximizeBox = f.MinimizeBox = false;
        f.StartPosition = FormStartPosition.CenterScreen; f.TopMost = true; f.ShowInTaskbar = false;
        f.Font = new Font("Segoe UI", 10f); f.AutoScaleMode = AutoScaleMode.None;
        f.ClientSize = new Size(380, h); f.BackColor = Color.White; f.ForeColor = Color.FromArgb(28, 28, 36); f.HandleCreated += delegate { Native.RoundCorners(f.Handle); };
        return f;
    }
    static Label Lab(Form f, string t, int y) { Label l = new Label(); l.Text = t; l.SetBounds(16, y, 350, 22); f.Controls.Add(l); return l; }

    static void Fill(ListBox l, List<Ev> evs)
    {
        evs.Sort(delegate(Ev a, Ev b) { return a.Date.CompareTo(b.Date); }); l.Items.Clear();
        foreach (Ev e in evs) { int d = (e.Date - DateTime.Today).Days; l.Items.Add(e.Name + "   \u00b7   " + e.Date.ToString("d MMM yyyy") + "  (" + (d == 0 ? "today" : d == 1 ? "1 day" : d + " days") + ")"); }
    }
    public static void Countdowns(List<Ev> evs)
    {
        using (Form f = Box("Countdowns", 372))
        {
            Lab(f, "Your events", 12);
            ListBox l = new ListBox(); l.SetBounds(16, 36, 348, 96); l.IntegralHeight = false; l.BorderStyle = BorderStyle.None; l.BackColor = Color.FromArgb(246, 246, 249); l.DrawMode = DrawMode.OwnerDrawFixed; l.ItemHeight = 32;
            l.DrawItem += delegate(object o, DrawItemEventArgs e) { bool s = (e.State & DrawItemState.Selected) != 0; using (Brush b = new SolidBrush(s ? Theme.Accent : l.BackColor)) e.Graphics.FillRectangle(b, e.Bounds); if (e.Index >= 0) { Rectangle q = e.Bounds; q.Inflate(-10, 0); TextRenderer.DrawText(e.Graphics, l.Items[e.Index].ToString(), l.Font, q, s ? Color.White : l.ForeColor, TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.EndEllipsis); } }; f.Controls.Add(l); Fill(l, evs);
            Button del = new Button(); del.Text = "Remove selected"; del.SetBounds(224, 138, 140, 30); f.Controls.Add(del);
            del.Click += delegate { if (l.SelectedIndex >= 0) { evs.RemoveAt(l.SelectedIndex); Fill(l, evs); } };
            Lab(f, "New event", 172);
            TextBox t = new TextBox(); t.SetBounds(16, 196, 348, 28); t.MaxLength = 40; f.Controls.Add(t);
            DateTimePicker d = new DateTimePicker(); d.SetBounds(16, 230, 348, 28); d.MinDate = DateTime.Today; d.Value = DateTime.Today.AddDays(7); f.Controls.Add(d);
            CheckBox c = new CheckBox(); c.Text = "This is a results or decision day"; c.SetBounds(16, 262, 350, 26); f.Controls.Add(c);
            Button add = new Button(), done = new Button(); add.Text = "Add event"; add.SetBounds(16, 296, 348, 30); done.Text = "Done"; done.SetBounds(264, 332, 100, 30); done.DialogResult = DialogResult.OK;
            Style(del, false); Style(add, true); Style(done, false);
            Action put = delegate
            {
                string n = t.Text.Replace("|", "/").Replace(";;", ";").Trim(); if (n.Length == 0) return;
                evs.Add(new Ev { Name = n, Date = d.Value.Date, Decision = c.Checked }); t.Text = ""; c.Checked = false; Fill(l, evs);
            };
            add.Click += delegate { put(); f.ActiveControl = t; }; f.Controls.Add(add); f.Controls.Add(done); f.AcceptButton = add; f.ActiveControl = t;
            f.FormClosing += delegate { put(); };
            float k; using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) k = Math.Max(1f, g.DpiX / 96f);
            if (k > 1.01f) { Size z = f.ClientSize; foreach (Control x in f.Controls) x.SetBounds((int)(x.Left * k), (int)(x.Top * k), (int)(x.Width * k), (int)(x.Height * k)); l.ItemHeight = (int)(32 * k); f.ClientSize = new Size((int)(z.Width * k), (int)(z.Height * k)); }
            f.ShowDialog();
        }
    }
}

class Ev { public string Name; public DateTime Date; public bool Decision, Done; }
class Btn { public RectangleF R; public string Text; public Image Icon; public Action Click; public bool Hold; public string Kind = "row"; public float S; }
class Bit { public float X, Y, VX, VY; public Color C; }

class Buddy : Form
{
    const float W = 420, H = 400;
    static readonly RectangleF B = new RectangleF(220, 204, 192, 192);
    static readonly string[] Foods = { "modak", "banana", "laddu" };

    readonly Dictionary<string, Image> img = new Dictionary<string, Image>();
    readonly Dictionary<string, string> save = new Dictionary<string, string>();
    readonly Random rnd = new Random();
    readonly Stopwatch clock = Stopwatch.StartNew();
    readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
    readonly List<Btn> buttons = new List<Btn>();
    readonly List<Bit> confetti = new List<Bit>();
    readonly bool test;
    NotifyIcon tray;
    ContextMenuStrip menu;
    float dpi = 1, sysDpi = 1, calmZoom = .62f, zoom = .62f; bool tucked, news; double lookAt = 20; int fullSeen;
    float Zoom { get { return test ? (play ? 1 : .62f) : zoom; } }
    float MidX { get { return 412 - 96 * Zoom; } }
    float Drop { get { return 192 * (1 - Zoom); } }
    RectangleF Body { get { float s = 192 * Zoom; return new RectangleF(412 - s, 396 - s, s, s); } }
    // everything is sized from the screen: he takes about an eighth of its height when calm, and the play view stays under half
    void Fit_(Rectangle wa)
    {
        float pick = Get("size", "1") == "0" ? .85f : Get("size", "1") == "2" ? 1.22f : 1f, h = wa.Height;
        float u = Math.Max(sysDpi * .85f, Math.Min(sysDpi * 1.25f, h / 1100f)); u = Math.Min(u * pick, Math.Min(h * .5f / 400, wa.Width * .4f / 420));
        dpi = Math.Max(.6f, u); calmZoom = Math.Max(.45f, Math.Min(.85f, .12f * pick * h / (192 * dpi)));
        foreach (Image i in sharp.Values) i.Dispose(); sharp.Clear();
    }
    readonly Dictionary<string, Image> sharp = new Dictionary<string, Image>();
    // pixel art scaled once to its exact size and kept, so it stays even and costs nothing to redraw
    Image Sharp(string n, int px)
    {
        string k = n + px; Image o; if (sharp.TryGetValue(k, out o)) return o;
        if (sharp.Count > 40) { foreach (Image i in sharp.Values) i.Dispose(); sharp.Clear(); }
        Image s = img[n]; int big = s.Width * Math.Max(1, (int)Math.Ceiling(px * 1.5 / s.Width));
        using (Bitmap b = new Bitmap(big, big, PixelFormat.Format32bppPArgb))
        {
            using (Graphics g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half; g.DrawImage(s, new Rectangle(0, 0, big, big)); }
            Bitmap f = new Bitmap(px, px, PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(f)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.DrawImage(b, new Rectangle(0, 0, px, px)); }
            return sharp[k] = f;
        }
    }
    public DateTime? Fake;

    bool play, quiet; string panel = "main";
    string say; double sayUntil; string pose; double poseUntil;
    double blinkAt = 3, blinkEnd; string slotSeen = "";
    int wins, losses;
    DateTime? focusEnd;
    Image fly; double flyStart, flyDur; PointF flyA, flyB; float flyArc; Action flyDone;
    bool easing; double focusLen = 1;
    double lastFrame, shakeUntil; string drawnKey = "";

    double btnAt = -9, sayAt = -9, outAt = -9, bounceAt = -9, enterAt = -9; string saying; Btn hot, down;
    static float Back(double t) { if (t <= 0) return 0; if (t >= 1) return 1; double c = 1.9, u = t - 1; return (float)(1 + (c + 1) * u * u * u + c * u * u); }
    double Since(double at) { return test ? 9 : Now - at; }
    void Bounce() { bounceAt = Now; }
    void Hush() { if (say != null) { saying = say; outAt = Now; } say = null; }
    double Now { get { return clock.Elapsed.TotalSeconds; } }
    DateTime Clock { get { return Fake ?? DateTime.Now; } }
    static string SavePath { get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskBuddies", "save.txt"); } }

    public Buddy(bool testing) : this(testing, "") { }
    public Buddy(bool testing, string how)
    {
        test = testing;
        FormBorderStyle = FormBorderStyle.None; ShowInTaskbar = false; TopMost = true; Text = "Desk Buddies"; StartPosition = FormStartPosition.Manual;
        Assembly a = Assembly.GetExecutingAssembly();
        foreach (string n in a.GetManifestResourceNames())
            if (n.EndsWith(".png")) using (Stream s = a.GetManifestResourceStream(n)) using (Image raw = Image.FromStream(s)) img[n.Substring(0, n.Length - 4)] = new Bitmap(raw);
        Load_();
        quiet = Get("quiet", "0") == "1"; LoadEvents();
        if (test) return;
        using (Graphics g = Graphics.FromHwnd(IntPtr.Zero)) sysDpi = Math.Max(1f, g.DpiX / 96f);
        Fit_(Screen.PrimaryScreen.WorkingArea); zoom = calmZoom;
        BuildMenu();
        tray = new NotifyIcon(); tray.Text = "Desk Buddies"; try { tray.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { tray.Icon = SystemIcons.Application; }
        tray.ContextMenuStrip = menu; tray.Visible = true;
        tray.MouseClick += delegate(object o, MouseEventArgs e) { if (e.Button == MouseButtons.Left) { tucked = false; Visible = !Visible; if (Visible) Draw(true); } };
        timer.Interval = 200; timer.Tick += delegate { Tick(); }; timer.Start();
        if (Get("boot", "1") == "1") SetBoot(true); // starts with Windows unless switched off in the menu
        if (how == "--updated") Say(Deal("updated", Lines.Updated), 9, true); else if (how == "--installed" && Get("met", "0") == "1") Say("I live here now! " + (Installer.OnDesktop ? "I put my shortcut on your desktop. " : "") + "I'll fetch new versions of me all by myself!", 11, true);
        if (how == "" && Get("met", "0") == "1" && Slot != 5) Say(Deal("hello", Lines.Hello), 8, false);
        if (how != "" || say != null) slotSeen = SlotKey();
        if (Get("met", "0") == "0") { Set("met", "1"); Say("Hello! Double-click me to play. Right-click me for everything else.", 14, true); slotSeen = SlotKey(); }
    }

    protected override CreateParams CreateParams
    { get { CreateParams p = base.CreateParams; if (!test) p.ExStyle |= 0x80000 | 0x80 | 0x8; return p; } } // layered, tool window, topmost
    protected override void OnShown(EventArgs e) { base.OnShown(e); Draw(true); }
    bool quitting, asked; double checkAt = 15;
    protected override void OnFormClosing(FormClosingEventArgs e) { if (!quitting && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; base.OnFormClosing(e); }
    protected override void OnFormClosed(FormClosedEventArgs e) { if (tray != null) { tray.Visible = false; tray.Dispose(); } base.OnFormClosed(e); }

    // ---------- saved things ----------
    string Get(string k, string d) { string v; return save.TryGetValue(k, out v) ? v : d; }
    int GetInt(string k) { int v; return int.TryParse(Get(k, "0"), out v) ? v : 0; }
    void Load_()
    {
        try { if (!test && File.Exists(SavePath)) foreach (string l in File.ReadAllLines(SavePath)) { int i = l.IndexOf('='); if (i > 0) save[l.Substring(0, i)] = l.Substring(i + 1); } }
        catch (Exception) { }
    }
    public void Set(string k, string v)
    {
        save[k] = v; if (test) return;
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SavePath)); List<string> o = new List<string>();
            foreach (KeyValuePair<string, string> p in save) o.Add(p.Key + "=" + p.Value); File.WriteAllLines(SavePath, o.ToArray());
        }
        catch (Exception) { }
    }
    string Day(DateTime d) { return d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture); }
    readonly List<Ev> evs = new List<Ev>(); int flag; double flagAt = -9;
    void LoadEvents()
    {
        string old = Get("cdate", ""), all = Get("events", "");
        if (all == "" && old != "") all = old + "|" + Get("cdecision", "0") + "|" + Get("cdone", "0") + "|" + Get("cname", "the big day"); // from version 1
        evs.Clear();
        foreach (string s in all.Split(new[] { ";;" }, StringSplitOptions.RemoveEmptyEntries))
        {
            string[] p = s.Split('|'); DateTime d;
            if (p.Length == 4 && DateTime.TryParseExact(p[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) evs.Add(new Ev { Date = d, Decision = p[1] == "1", Done = p[2] == "1", Name = p[3] });
        }
    }
    void SaveEvents()
    {
        List<string> o = new List<string>(); foreach (Ev e in evs) o.Add(Day(e.Date) + "|" + (e.Decision ? "1" : "0") + "|" + (e.Done ? "1" : "0") + "|" + e.Name);
        save.Remove("cdate"); Set("events", string.Join(";;", o.ToArray()));
    }
    List<Ev> Coming { get { List<Ev> l = evs.FindAll(delegate(Ev e) { return !e.Done && e.Date >= Clock.Date; }); l.Sort(delegate(Ev a, Ev b) { return a.Date.CompareTo(b.Date); }); return l; } }
    int Days(Ev e) { return (e.Date - Clock.Date).Days; }
    Ev Flag { get { List<Ev> l = Coming; return l.Count == 0 ? null : l[flag % l.Count]; } }
    Ev Verdict { get { return Coming.Find(delegate(Ev e) { return e.Decision && Days(e) == 0; }); } }
    bool Nervous { get { return Verdict != null; } }
    RectangleF FlagBox { get { return new RectangleF(Body.X - 206, 292, 200, 62); } }
    bool OnFlag(PointF p) { return !play && FlagBox.Contains(p) && Flag != null; }
    string EventLine(Ev e)
    {
        int d = Days(e); string left = d == 1 ? "1 day" : d + " days";
        string s = d == 0 ? (e.Decision ? Deal("verdict", Lines.EventVerdict) : Deal("today", Lines.EventToday)) : d == 1 ? Deal("next", Lines.EventNext) : Deal("far", Lines.EventFar);
        return s.Replace("{n}", e.Name).Replace("{d}", left);
    }

    // ---------- behaviour ----------
    int Slot { get { int h = Clock.Hour; return h >= 1 && h < 5 ? 5 : h >= 23 || h < 1 ? 4 : h < 8 ? 0 : h < 16 ? 1 : h < 18 ? 2 : 3; } }
    string SlotKey() { return Slot.ToString(); }
    // deals lines like cards, and remembers the pack between days, so nothing repeats until every line has been heard
    readonly Dictionary<string, int> lastDealt = new Dictionary<string, int>();
    string Deal(string key, string[] a)
    {
        List<int> bag = new List<int>(); int v, was; if (!lastDealt.TryGetValue(key, out was)) was = -1;
        foreach (string s in Get("bag_" + key, "").Split(',')) if (int.TryParse(s, out v) && v >= 0 && v < a.Length) bag.Add(v);
        if (bag.Count == 0) { for (int i = 0; i < a.Length; i++) bag.Insert(rnd.Next(bag.Count + 1), i); if (bag[0] == was && bag.Count > 1) { bag.RemoveAt(0); bag.Add(was); } }
        int k = bag[0]; bag.RemoveAt(0); lastDealt[key] = k; Set("bag_" + key, string.Join(",", bag.ConvertAll<string>(delegate(int i) { return i.ToString(); }).ToArray())); return a[k];
    }
    void Say(string t, double secs, bool force) { if (quiet && !force && !play) return; say = t; sayAt = Now; sayUntil = Now + secs; }
    void Say(string t) { Say(t, Math.Max(3.5, t.Length * 0.085), false); }
    void Pose(string p, double s) { pose = p; poseUntil = Now + s; if (p == "happy") Bounce(); }

    string TimeLine()
    {
        if (Nervous) return EventLine(Verdict);
        List<Ev> co = Coming; if (co.Count > 0 && (Days(co[0]) < 2 || rnd.Next(3) == 0)) return EventLine(co[0]);
        DateTime c = Clock; bool often = rnd.Next(3) > 0;
        if (often && c.Month == 9 && c.Day == 4 && c.Year == 2027) return Deal("birthday", Lines.Birthday); // Vinayagar Chaturthi 2027
        if (often && c.Month == 1 && c.Day == 15) return Deal("pongal", Lines.Pongal);
        if (often && c.Month == 1 && c.Day == 1) return Deal("newyear", Lines.NewYear);
        if (often && c.Month == 4 && c.Day == 14) return Deal("puthandu", Lines.Puthandu);
        int mood = Slot < 5 ? rnd.Next(10) : 9; if (mood < 5) return Deal("love", Lines.Love); if (mood < 7 && Slot < 4) return Deal("story", Lines.Story);
        return Deal("slot" + Slot, Lines.Slot[Slot]);
    }

    void Tick()
    {
        if (Now > lookAt)
        {
            lookAt = Now + 1.5; if (say == null) news = false;
            fullSeen = !play && !news && Native.FullScreen(Handle) ? fullSeen + 1 : 0; bool full = fullSeen >= 2;
            if (full && Visible) { tucked = true; Visible = false; } else if (!full && tucked) { tucked = false; Visible = true; drawnKey = ""; }
        }
        double n = Now; float dt = (float)Math.Min(0.1, n - lastFrame); lastFrame = n;
        if (say != null && n > sayUntil) Hush();
        CocoTick(n, dt);
        if (n > checkAt) { checkAt = n + 6 * 3600; if (Get("update", "1") == "1") Installer.Look(); }
        if (Installer.Ready && !play && focusEnd == null && say == null && !menu.Visible && Application.OpenForms.Count < 2 && Installer.Swap()) { quitting = true; Close(); return; } // only ever while he's sitting quietly
        if (asked && !Installer.Busy && !Installer.Ready) { asked = false; if (Installer.Offline) Say("I tried to look, but I can't find the internet! Is it hiding?", 6, true); else Say("I checked! I'm already the newest me. (" + Installer.Mine + ")", 5, true); }
        if (ballTo > 0 && n > ballTo) TossBack();
        if (pose != null && n > poseUntil) pose = null;
        if (n > blinkAt) { blinkEnd = n + 0.22; blinkAt = n + 4 + rnd.NextDouble() * 6; }
        if (focusEnd != null && DateTime.Now >= focusEnd) EndFocus();
        if (focusEnd == null && !play && SlotKey() != slotSeen) { slotSeen = SlotKey(); if (say == null) Say(TimeLine(), 9, false); }
        if (fly != null && n > flyStart + flyDur) { Action d = flyDone; fly = null; flyDone = null; if (d != null) d(); }
        for (int i = confetti.Count - 1; i >= 0; i--) { Bit c = confetti[i]; c.VY += 120 * dt; c.X += c.VX * dt; c.Y += c.VY * dt; if (c.Y > H) confetti.RemoveAt(i); }
        MouseTick(n, dt);
        float want = play ? 1 : calmZoom; bool growing = Math.Abs(want - zoom) > .004f; zoom = growing ? zoom + (want - zoom) * Math.Min(1, dt * 13) : want;
        bool moving = fly != null || mouse || n < caughtAt + .85 || confetti.Count > 0 || cocoBusy;
        bool shifting = growing || n < shakeUntil || n < btnAt + .7 || n < sayAt + .4 || n < outAt + .25 || n < bounceAt + .7 || n < enterAt + .5 || n < flagAt + .5 || easing, lively = moving || shifting;
        easing = false; foreach (Btn b in buttons) { float to = b == hot || b == down ? 1f : 0f; b.S += (to - b.S) * Math.Min(1, dt * 18); if (Math.Abs(to - b.S) > .004f) easing = true; else b.S = to; }
        // at rest, sleep until something is due
        double due = Math.Min(n + 1.0, blinkAt); if (n < blinkEnd) due = Math.Min(due, blinkEnd); if (say != null) due = Math.Min(due, sayUntil); if (pose != null) due = Math.Min(due, poseUntil); if (play && !mouse) due = Math.Min(due, mouseNext); if (ballTo > 0) due = Math.Min(due, ballTo); if (cocoSayAt > 0) due = Math.Min(due, cocoSayAt); if (coco == 1) due = Math.Min(due, n + .5);
        timer.Interval = lively && Visible ? (shifting ? 16 : 30) : Math.Max(20, Math.Min(1000, (int)((due - n) * 1000) + 5));
        onlyMoving = moving && !shifting && !wasShifting; wasShifting = shifting; if (Visible) Draw(lively); onlyMoving = false;
    }

    public void SetPlay(bool on)
    {
        play = on; panel = "main"; EndMouse(); CocoReset(); ballTo = 0;
        if (on) { focusEnd = null; Say(Deal("play", Lines.PlayStart));; Pose("happy", 1.6); }
        else { Hush(); pose = null; Bounce(); fly = null; confetti.Clear(); slotSeen = SlotKey(); }
        Layout_();
    }
    public void StartFocus(int mins)
    {
        SetPlay(false); focusEnd = DateTime.Now.AddMinutes(mins); focusLen = mins;
        Say(Deal("fstart", Lines.FocusStart), 4, true);
        Draw(true);
    }
    void EndFocus()
    {
        focusEnd = null; int j = GetInt("honey") + 1;
        string y = Day(Clock.AddDays(-1)), t = Day(Clock), last = Get("lastfocus", "");
        int streak = last == t ? Math.Max(1, GetInt("streak")) : last == y ? GetInt("streak") + 1 : 1;
        Set("streak", streak.ToString()); Set("lastfocus", t); Set("honey", j.ToString());
        news = true; lookAt = 0; Pose("happy", 12); slotSeen = SlotKey();
        string s = Deal("fend", Lines.FocusEnd);
        if (j % 10 == 0) { s = j + " whole focus times! That's a mountain of modaks! I'm SO proud of you!"; Burst(); }
        else if (streak > 1) s += " That's " + streak + " days in a row.";
        Say(s, 14, true);
    }
    void Burst()
    {
        Color[] cs = { Color.FromArgb(232, 74, 110), Color.FromArgb(250, 196, 60), Color.FromArgb(60, 150, 200), Color.FromArgb(90, 180, 110) };
        for (int i = 0; i < 90; i++) confetti.Add(new Bit { X = MidX + rnd.Next(-20, 20), Y = 230 + Drop, VX = rnd.Next(-190, 100), VY = rnd.Next(-230, -60), C = cs[i % 4] });
    }
    void Throw(string icon, float bx, float by, float arc, double dur, Action done)
    { fly = img["p_" + icon]; flyA = new PointF(80, 380); flyB = new PointF(bx, by); flyArc = arc; flyStart = Now; flyDur = dur; flyDone = done; }

    // ---------- Mooshika ----------
    bool mouse, sneak, carry; float mx; int mdir, got, lost; double mouseNext, pauseTo, caughtAt = -9; float caughtX; const float MY = 330;
    RectangleF MouseBox { get { return new RectangleF(mx - 8, MY - 8, 80, 70); } }
    void EndMouse() { mouse = false; carry = false; caughtAt = -9; mouseNext = Now + 25 + rnd.NextDouble() * 45; }
    void ChaseTitle() { title = got + " caught \u00b7 best " + GetInt("mousebest"); }
    void StartChase() { EndMouse(); got = lost = 0; panel = "mouse"; Layout_(); mouseNext = Now + 1.6; Say(Deal("chase", Lines.ChaseStart)); }
    void MouseTick(double n, float dt)
    {
        if (!play) return; bool game = panel == "mouse";
        if (!mouse)
        {
            if (n < mouseNext || n < caughtAt + .8) return;
            if (!game && (panel != "main" || fly != null || ballTo > 0)) { mouseNext = n + 5; return; }
            mouse = true; sneak = !game; carry = false; pauseTo = 0; mx = sneak ? 420 : -64; mdir = sneak ? -1 : 1; return;
        }
        if (n < pauseTo) return;
        mx += mdir * dt * (sneak ? 125 : Math.Min(430, 150 + got * 22) * (carry ? 1.2f : 1f));
        if (sneak) { if (!carry && mx < 270) { carry = true; Say(Deal("sneak", Lines.SneakStart)); } if (mx < -64) { EndMouse(); Say(Deal("away", Lines.SneakAway)); } return; }
        if (mdir == 1 && mx > 10 && mx < 80 && rnd.NextDouble() < dt * 1.3) pauseTo = n + .2 + rnd.NextDouble() * .4; // a sneaky look around
        if (mdir == 1 && mx >= 104) { carry = true; mdir = -1; }
        if (mdir == -1 && mx < -64)
        {
            mouse = false; carry = false; lost++; mouseNext = n + .5 + rnd.NextDouble() * .7;
            if (lost < 3) { Say(lost == 1 ? "Nooo! Two modaks left!" : "One left! Protect it! PROTECT IT!"); return; }
            int best = GetInt("mousebest"); bool rec = got > best; if (rec) { Set("mousebest", got.ToString()); Burst(); Pose("happy", 4); }
            EndMouse(); Go("main"); Say(rec ? got + " catches! That's a new record! Mooshika is very impressed." : "He ate them all! You caught him " + got + (got == 1 ? " time." : " times.") + " Best is " + best + ".", 8, true);
        }
    }
    void Catch()
    {
        caughtX = mx; caughtAt = Now; mouse = false; carry = false; Pose("happy", 1.2);
        if (sneak) { EndMouse(); caughtAt = Now; Say(Deal("caught", Lines.SneakCaught)); return; }
        got++; mouseNext = Now + .9; ChaseTitle();
        if (got % 5 == 0) Say(got + "! He's getting faster! So are you!", 2, true); else if (got == 1) Say("You got him! Again!", 2, true);
    }
    void DrawMouse(Graphics g)
    {
        if (!play) { if (Slot == 5 && focusEnd == null) { GraphicsState z = g.Save(); g.TranslateTransform(412, 396); g.ScaleTransform(Zoom, Zoom); g.TranslateTransform(-412, -396); Pic(g, "m_sleep_r", 176, 334, 64); g.Restore(z); } return; }
        if (panel == "mouse") for (int i = 0; i < 3 - lost - (mouse && carry ? 1 : 0); i++) Pic(g, "p_modak", 166 + (i == 2 ? 14 : i * 28), i == 2 ? 340 : 360, 32);
        if (mouse)
        {
            bool look = Now < pauseTo; string f = !look && ((int)Math.Floor(mx / 14) & 1) == 0 ? "m_a" : "m_b";
            Pic(g, f + (mdir > 0 ? "_r" : "_l"), mx, MY - (look ? 0 : (float)Math.Abs(Math.Sin(mx / 14)) * 5), 64);
            if (carry) Pic(g, "p_modak", mdir > 0 ? mx + 46 : mx - 12, MY + 14, 30);
        }
        double s = Since(caughtAt); if (s < .8) { GraphicsState st = g.Save(); g.TranslateTransform(caughtX + 32, MY + 32 + (float)(-260 * s + 620 * s * s)); g.RotateTransform((float)(-s * 420)); Pic(g, "m_shock_l", -32, -32, 64); g.Restore(st); }
    }

    // ---------- games ----------
    void Go(string p) { if (panel == "mouse") EndMouse(); if (p != "coco") CocoReset(); panel = p; Layout_(); }
    public void Layout_()
    {
        buttons.Clear(); hot = down = null; if (!play) { lastPanel = ""; return; } btnAt = Now; if (panel != lastPanel) { cardAt = Now; lastPanel = panel; }
        List<Btn> l = new List<Btn>(); title = "Pillaiyar";
        if (panel == "main")
        {
            l.Add(new Btn { Text = "Feed", Icon = img["p_" + Foods[0]], Click = delegate { Go("feed"); } });
            l.Add(new Btn { Text = "Play catch", Icon = img["p_paper"], Click = Ball });
            l.Add(new Btn { Text = "Rock paper scissors", Icon = img["p_scissors"], Click = delegate { Go("rps"); Say("Ready? Choose."); } });
            l.Add(new Btn { Text = "Break a coconut", Icon = img["p_coconut"], Click = delegate { CocoReset(); coco = 1; Go("coco"); Activate(); Say(Deal("cask", Lines.CocoAsk), 7, true); } });
            l.Add(new Btn { Text = "Catch Mooshika", Icon = img["m_a_r"], Click = StartChase });
        }
        else if (panel == "feed")
        {
            title = "Snack time";
            for (int i = 0; i < 3; i++) { int k = i; string f = Foods[i]; l.Add(new Btn { Text = char.ToUpper(f[0]) + f.Substring(1), Icon = img["p_" + f], Click = delegate { Feed(k); } }); }
        }
        else if (panel == "rps")
        {
            title = "Pick one"; string[] n = { "Rock", "Paper", "Scissors" }, ic = { "p_rock", "p_sheet", "p_scissors" };
            for (int i = 0; i < 3; i++) { int k = i; l.Add(new Btn { Text = n[i], Icon = img[ic[i]], Click = delegate { Rps(k); } }); }
        }
        else if (panel == "coco")
        {
            title = coco == 1 ? "Break a coconut" : coco == 5 ? "Smashed!" : "Hold, then let go";
            if (coco == 5) { l.Add(new Btn { Text = "Break another", Icon = img["p_coconut"], Click = delegate { CocoReset(); coco = 1; Layout_(); Activate(); Say(Deal("cask", Lines.CocoAsk), 7, true); } }); }
        }
        else if (panel == "mouse") ChaseTitle();
        bool tight = l.Count > 4; float step = tight ? 30.5f : 37, h = panel == "mouse" ? 44 : (tight ? 38 : 42) + (panel == "coco" ? 148 : l.Count * step) + 6; card = new RectangleF(16, panel == "mouse" ? 204 : 390 - h, 194, h);
        float y = card.Y + (tight ? 38 : 41); foreach (Btn b in l) { b.R = new RectangleF(card.X + 6, y, card.Width - 12, step - 1); y += step; buttons.Add(b); }
        if (panel == "coco" && coco == 1)
        {
            buttons.Add(new Btn { Kind = "primary", Text = "Put it on the coconut", R = new RectangleF(card.X + 12, card.Y + 116, card.Width - 24, 36), Click = CocoWrite });
            buttons.Add(new Btn { Kind = "link", Text = "Just break one", R = new RectangleF(card.X + 12, card.Y + 158, card.Width - 24, 28), Click = delegate { typed = ""; CocoWrite(); } });
        }
        buttons.Add(new Btn { Kind = "close", R = new RectangleF(card.Right - 36, card.Y + 8, 28, 28), Click = delegate { SetPlay(false); } });
        if (panel != "main") buttons.Add(new Btn { Kind = "back", R = new RectangleF(card.X + 8, card.Y + 8, 28, 28), Click = delegate { if (panel == "coco") { CocoReset(); Hush(); } Go("main"); } });
    }
    RectangleF card; string title = "", lastPanel = ""; double cardAt = -9;
    void Feed(int k)
    {
        if (fly != null || ballTo > 0) return;
        Throw(Foods[k], 316, 318, 90, 0.7, delegate { Say(Deal("fed" + k, Lines.Fed[k])); Pose("happy", 2.6); });
    }
    // ---- catch: the ball lands in the curl of his trunk, he holds it up, then tosses it back
    static readonly PointF Trunk = new PointF(352, 312); double ballTo;
    void Ball()
    {
        if (fly != null || ballTo > 0) return;
        Throw("paper", Trunk.X, Trunk.Y, 120, 0.75, delegate { ballTo = Now + 1.7; Pose("happy", 2.2); Say(Deal("ball", Lines.Ball)); });
    }
    void TossBack() { ballTo = 0; fly = img["p_paper"]; flyA = Trunk; flyB = new PointF(70, 430); flyArc = 110; flyStart = Now; flyDur = .75; flyDone = null; Bounce(); }
    void Rps(int me)
    {
        string[] n = { "rock", "paper", "scissors" }; int it = rnd.Next(3), r = (me - it + 3) % 3; string s = "I chose " + n[it] + ". ";
        if (r == 0) s += Deal("rdraw", Lines.RpsDraw);
        else if (r == 1) { wins++; s += Deal("rlose", Lines.RpsYouWin); Bounce(); }
        else { losses++; s += Deal("rwin", Lines.RpsIWin); Pose("happy", 2.5); }
        Say(s + " (You " + wins + ", me " + losses + ")");
    }
    void Poke() { Pose("happy", 2.2); Say(rnd.Next(5) < 3 ? Deal("tickle", Lines.Tickle) : Deal("bless", Lines.Bless)); }

    // ---------- the coconut ----------
    // 0 nothing, 1 writing, 2 resting on the stone, 3 being lifted, 4 thrown, 5 broken
    class Shard { public string Img, Txt; public float X, Y, VX, VY, A, VA, S; public double Born; public bool Rest; }
    int coco; string typed = "", tag = ""; double liftAt, throwAt, weakAt = -9, flashAt = -9, cocoSayAt; float throwFrom, cocoY = Rest_; bool cocoBusy; readonly List<Shard> shards = new List<Shard>();
    const float CX = 113, Rest_ = 322, High = 266, Floor_ = 372;
    static readonly RectangleF CocoBox = new RectangleF(24, 238, 178, 150);
    void CocoReset() { coco = 0; typed = tag = ""; shards.Clear(); cocoSayAt = 0; weakAt = flashAt = -9; cocoY = Rest_; cocoBusy = false; }
    void CocoWrite()
    {
        string s = typed.Trim(), q = " " + s.ToLowerInvariant() + " ";
        foreach (string w in new[] { "suicid", "kill myself", "killing myself", "want to die", "wanna die", "end my life", "end it all", "hurt myself", "hurting myself", "cut myself", "cutting myself", "self harm", "self-harm", "don't want to live", "dont want to live" })
            if (q.Contains(w)) { CocoReset(); Go("main"); Say("This one is too heavy for a coconut, and too heavy to carry alone. Please tell someone you trust right now. You can also call Tele-MANAS on 14416, free, any time.", 90, true); return; }
        tag = s; coco = 2; cocoY = Rest_; Layout_(); Say(Deal("cready", Lines.CocoReady), 7, true);
    }
    void CocoLift() { if (coco != 2 || Now < weakAt + .5) return; coco = 3; liftAt = Now; Capture = true; timer.Interval = 16; }
    void CocoDrop()
    {
        if (coco != 3) return; Capture = false;
        if (Now - liftAt < .5) { coco = 2; weakAt = Now; throwFrom = cocoY; Say(Deal("cweak", Lines.CocoWeak), 4, true); return; }
        coco = 4; throwAt = Now; throwFrom = cocoY;
    }
    void CocoTick(double n, float dt)
    {
        cocoBusy = coco == 3 || coco == 4 || n < weakAt + .55 || n < flashAt + .4;
        if (coco == 3) cocoY = Rest_ + (High - Rest_) * Ease((n - liftAt) / .55);
        else if (coco == 4)
        {
            double s = n - throwAt; const double up = .26, down = .15;
            if (s < up) cocoY = throwFrom + (150 - throwFrom) * Ease(s / up); else if (s < up + down) { double k = (s - up) / down; cocoY = 150 + (float)((Rest_ + 4 - 150) * k * k); } else Smash();
        }
        else if (coco == 2 && n < weakAt + .5) { double k = (n - weakAt) / .5; cocoY = k < .35 ? throwFrom + (float)((Rest_ - throwFrom) * k * k / .1225) : Rest_ - (float)(16 * Math.Sin((k - .35) / .65 * Math.PI)); }
        else if (coco == 2) cocoY = Rest_;
        for (int i = shards.Count - 1; i >= 0; i--)
        {
            Shard s = shards[i]; if (s.Rest) continue; double age = n - s.Born; cocoBusy = true;
            if (s.Txt != null) { s.VY -= 40 * dt; s.VX *= 1 - dt; if (age > 1.7) { shards.RemoveAt(i); continue; } } // the letters drift up and fade
            else
            {
                s.VY += 900 * dt; float fl = Floor_ - (s.Img == null ? 0 : s.S * .3f);
                if (s.Y > fl && s.VY > 0) { if (s.Img == null) { shards.RemoveAt(i); continue; } s.Y = fl; s.VY *= -.38f; s.VX *= .55f; s.VA *= .4f; if (Math.Abs(s.VY) < 45) { s.Rest = true; s.Y = fl; s.A = s.S > 40 ? 0 : s.A; } }
            }
            s.X += s.VX * dt; s.Y += s.VY * dt; s.A += s.VA * dt;
        }
        if (cocoSayAt > 0 && n > cocoSayAt) { cocoSayAt = 0; Say(Deal("cafter", Lines.CocoAfter), 9, true); }
    }
    void Smash()
    {
        double n = Now; coco = 5; cocoY = Rest_; flashAt = n; shakeUntil = n + .35; cocoSayAt = n + 5.2;
        shards.Add(new Shard { Img = "c_half1", X = CX - 14, Y = Rest_ - 6, VX = -48, VY = -250, VA = -200, S = 64, Born = n }); shards.Add(new Shard { Img = "c_half2", X = CX + 14, Y = Rest_ - 6, VX = 42, VY = -280, VA = 230, S = 64, Born = n });
        for (int i = 0; i < 9; i++) shards.Add(new Shard { Img = "c_chip" + i % 3, X = CX, Y = Rest_ - 4, VX = rnd.Next(-150, 150), VY = rnd.Next(-460, -180), VA = rnd.Next(-500, 500), S = 20 + rnd.Next(10), A = rnd.Next(360), Born = n });
        for (int i = 0; i < 26; i++) shards.Add(new Shard { X = CX, Y = Rest_, VX = rnd.Next(-240, 240), VY = rnd.Next(-420, -90), S = 4 + rnd.Next(6), Born = n });
        for (int i = 0; i < tag.Length; i++) if (tag[i] != ' ') shards.Add(new Shard { Txt = tag[i].ToString(), X = CX + (i - tag.Length / 2f) * Math.Min(9, 150f / tag.Length), Y = Rest_ - 20, VX = (i - tag.Length / 2f) * 3 + rnd.Next(-16, 10), VY = rnd.Next(-95, -40), VA = rnd.Next(-90, 90), Born = n });
        string w = tag.Length > 30 ? tag.Substring(0, 28).TrimEnd() + "\u2026" : tag;
        Pose("happy", 4); Layout_(); Say(w == "" ? Deal("cplain", Lines.CocoPlain) : Deal("cnamed", Lines.CocoNamed).Replace("{w}", w), 5, true);
    }
    void DrawCoco(Graphics g)
    {
        if (coco < 2 || !play) return; double n = Now; float j = n < shakeUntil ? rnd.Next(-3, 4) : 0;
        if (Since(cardAt) < .2) return; // the card slides in first
        g.DrawImage(img["c_stone"], new RectangleF(CX - 80 + j, 346, 160, 48));
        if (coco < 5)
        {
            float lift = (Rest_ - cocoY) / (Rest_ - High), wob = coco == 3 && lift > .97f ? (float)Math.Sin(n * 42) * 2.5f : 0;
            using (Brush b = new SolidBrush(Color.FromArgb((int)Math.Max(12, 70 - 40 * Math.Max(0, lift))  , 0, 0, 0))) g.FillEllipse(b, CX - 28, 350, 56, 9);
            GraphicsState st = g.Save(); g.TranslateTransform(CX + wob, cocoY); if (coco == 4) g.RotateTransform((float)((n - throwAt) * 900)); else g.RotateTransform(-10 * Math.Max(0, Math.Min(1, lift)));
            Pic(g, "c_whole", -40, -42, 80);
            if (tag != "") using (Font f = Semi(12.5f)) { string s = Fit(g, tag, f, 118); float w = Math.Max(40, g.MeasureString(s, f).Width + 10); RectangleF r = new RectangleF(-w / 2, 2, w, 22); g.RotateTransform(-4); Fill(g, r, 6, Color.FromArgb(255, 250, 228)); using (Pen p = new Pen(Ink, 1.5f)) using (GraphicsPath q = Theme.Round(r, 6)) g.DrawPath(p, q); Text_(g, s, f, Ink, r, StringAlignment.Center); }
            g.Restore(st);
        }
        double fl = n - flashAt; if (fl < .32) { float k = Ease(fl / .32); int a = (int)(230 * (1 - fl / .32)); using (Pen p = new Pen(Color.FromArgb(a, 255, 244, 200), 10 * (1 - k) + 1)) g.DrawEllipse(p, CX - 20 - 78 * k, Rest_ - 12 - 56 * k, 40 + 156 * k, 40 + 112 * k); if (fl < .1) using (Brush b = new SolidBrush(Color.FromArgb(a, 255, 255, 240))) g.FillEllipse(b, CX - 44, Rest_ - 36, 88, 72); }
        foreach (Shard s in shards)
        {
            if (s.Txt != null) { int a = (int)(255 * Math.Max(0, Math.Min(1, 1.7 - (n - s.Born)))); GraphicsState st = g.Save(); g.TranslateTransform(s.X, s.Y); g.RotateTransform(s.A); using (Font f = Semi(16)) using (Brush b = new SolidBrush(Color.FromArgb(a, Theme.Accent))) g.DrawString(s.Txt, f, b, -7, -10); g.Restore(st); }
            else if (s.Img == null) using (Brush b = new SolidBrush(Color.FromArgb(220, 222, 240, 248))) g.FillEllipse(b, s.X - s.S / 2, s.Y - s.S / 2, s.S, s.S * 1.25f);
            else { GraphicsState st = g.Save(); g.TranslateTransform(s.X, s.Y); g.RotateTransform(s.A); Pic(g, s.Img, -s.S / 2, -s.S / 2, s.S); g.Restore(st); }
        }
    }
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        if (coco != 1 || !play) return; e.Handled = true; char c = e.KeyChar;
        if (c == 13) CocoWrite(); else if (c == 27) { CocoReset(); Hush(); Go("main"); }
        else if (c == 8) { if (typed.Length > 0) typed = typed.Substring(0, typed.Length - 1); }
        else if (c == 22) { try { typed += Clipboard.GetText().Replace("\r", "").Replace('\n', ' '); } catch (Exception) { } }
        else if (!char.IsControl(c)) typed += c;
        if (typed.Length > 48) typed = typed.Substring(0, 48);
        Draw(true);
    }

    // ---------- input ----------
    PointF L(MouseEventArgs e) { return new PointF(e.X / dpi, e.Y / dpi); }
    protected override void OnMouseDown(MouseEventArgs e)
    {
        PointF p = L(e);
        if (e.Button == MouseButtons.Right) { MenuState(); Size z = menu.GetPreferredSize(Size.Empty); Rectangle a = Screen.PrimaryScreen.WorkingArea; Point c = Cursor.Position; menu.Show(new Point(Math.Max(a.Left, Math.Min(c.X, a.Right - z.Width - 10)), Math.Max(a.Top, Math.Min(c.Y, a.Bottom - z.Height - 10)))); return; }
        if (e.Button != MouseButtons.Left) return;
        if (mouse && MouseBox.Contains(p)) { Catch(); timer.Interval = 16; Draw(true); return; }
        foreach (Btn b in buttons) if (b.R.Contains(p)) { down = b; b.S = 1; easing = true; timer.Interval = 16; if (b.Click != null) b.Click(); Draw(true); return; }
        if (coco == 2 && CocoBox.Contains(p)) { CocoLift(); Draw(true); return; }
        if (OnFlag(p)) { flag = (flag + 1) % Coming.Count; flagAt = Now; timer.Interval = 16; Say(EventLine(Flag), 6, true); Draw(true); return; }
        if (!Body.Contains(p)) return;
        Bounce(); timer.Interval = 16;
        if (e.Clicks == 2) { SetPlay(!play); Draw(true); return; }
        if (play) Poke();
        else if (focusEnd != null) Say(Deal("shh", Lines.FocusShh).Replace("{0}", Math.Max(1, (int)Math.Ceiling((focusEnd.Value - DateTime.Now).TotalMinutes)).ToString()), 3, true);
        else Say(TimeLine(), 6, true);
        Draw(true);
    }
    protected override void OnMouseMove(MouseEventArgs e)
    {
        PointF p = L(e); Btn h = null; foreach (Btn b in buttons) if (b.R.Contains(p)) h = b;
        if (h != hot) { hot = h; easing = true; timer.Interval = 16; }
        Cursor = h != null || (mouse && MouseBox.Contains(p)) || OnFlag(p) || Body.Contains(p) || (coco == 2 && CocoBox.Contains(p)) ? Cursors.Hand : Cursors.Default;
    }
    protected override void OnMouseLeave(EventArgs e) { if (hot != null) { hot = null; easing = true; } }
    protected override void OnMouseUp(MouseEventArgs e) { if (down != null) { down = null; easing = true; } if (e.Button == MouseButtons.Left && coco == 3) { CocoDrop(); Draw(true); } }

    ToolStripMenuItem mPlay, mStop, mShh, mGood, mBad, mBoot, mUpd;
    ToolStripMenuItem Item(ToolStripItemCollection c, string t, Action a) { ToolStripMenuItem i = new ToolStripMenuItem(t); i.Padding = new Padding(0, 5, 26, 5); if (a != null) i.Click += delegate { a(); Draw(true); }; c.Add(i); return i; }
    Image Mini(string n)
    { int z = (int)(24 * sysDpi); Bitmap b = new Bitmap(z, z); using (Graphics g = Graphics.FromImage(b)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.Half; g.DrawImage(img[n], new Rectangle(0, 0, z, z)); } return b; }
    void BuildMenu()
    {
        menu = new ContextMenuStrip(); menu.Renderer = new MenuLook(); menu.Font = new Font("Segoe UI", 9.75f); menu.Padding = new Padding(2, 6, 2, 6); menu.ImageScalingSize = new Size((int)(24 * sysDpi), (int)(24 * sysDpi));
        menu.Opened += delegate { Native.RoundCorners(menu.Handle); };
        mPlay = Item(menu.Items, "Play", delegate { SetPlay(!play); }); mPlay.Image = Mini("pillaiyar");
        ToolStripMenuItem f = Item(menu.Items, "Focus with me", null);
        foreach (int m in new[] { 15, 25, 45, 60 }) { int k = m; Item(f.DropDownItems, m + " minutes", delegate { StartFocus(k); }); }
        mStop = Item(menu.Items, "Stop the focus timer", delegate { focusEnd = null; slotSeen = SlotKey(); Say("Okay, stopped! We can go again whenever you like.", 4, true); });
        menu.Items.Add(new ToolStripSeparator());
        Item(menu.Items, "Countdowns...", delegate
        {
            evs.RemoveAll(delegate(Ev e) { return e.Date < DateTime.Today; }); int before = evs.Count;
            Dialogs.Countdowns(evs); SaveEvents(); flag = 0; flagAt = Now; if (Flag != null && play) SetPlay(false);
            if (evs.Count > before) Say("Yay! I'll count for you! One, two, seventeen...", 5, true);
        });
        mGood = Item(menu.Items, "It's good news!", delegate { Verdict.Done = true; SaveEvents(); Pose("happy", 20); Burst(); Say(Deal("good", Lines.GoodNews), 20, true); });
        mBad = Item(menu.Items, "Not this time", delegate { Verdict.Done = true; SaveEvents(); Say(Deal("bad", Lines.BadNews), 25, true); });
        menu.Items.Add(new ToolStripSeparator());
        ToolStripMenuItem sz = Item(menu.Items, "Size", null); ((ToolStripDropDownMenu)sz.DropDown).ShowImageMargin = false; sz.DropDown.Opened += delegate { Native.RoundCorners(sz.DropDown.Handle); };
        string[] sn = { "Small", "Auto (fits your screen)", "Large" }; for (int i = 0; i < 3; i++) { string k = i.ToString(); Item(sz.DropDownItems, sn[i], delegate { Set("size", k); Fit_(Screen.PrimaryScreen.WorkingArea); drawnKey = ""; }); }
        sz.DropDownOpening += delegate { for (int i = 0; i < 3; i++) ((ToolStripMenuItem)sz.DropDownItems[i]).Checked = Get("size", "1") == i.ToString(); };
        mShh = Item(menu.Items, "Shh (no speech bubbles)", delegate { quiet = !quiet; Set("quiet", quiet ? "1" : "0"); if (quiet) Hush(); });
        mBoot = Item(menu.Items, "Start when Windows starts", Boot);
        Item(menu.Items, "Hide (click the tray icon to bring me back)", delegate { tucked = false; Visible = false; });
        mUpd = Item(menu.Items, "Update by himself", delegate { bool on = Get("update", "1") != "1"; Set("update", on ? "1" : "0"); if (on) checkAt = 0; });
        Item(menu.Items, "Check for a new version", delegate { if (play) SetPlay(false); asked = true; Installer.Look(); });
        Item(menu.Items, "Quit", delegate { quitting = true; Close(); });
        ((ToolStripDropDownMenu)f.DropDown).ShowImageMargin = false; f.DropDown.Opened += delegate { Native.RoundCorners(f.DropDown.Handle); };
        menu.Opening += delegate { MenuState(); };
    }
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static bool Booting { get { try { using (RegistryKey k = Registry.CurrentUser.OpenSubKey(RunKey)) return k != null && k.GetValue("DeskBuddies") != null; } catch (Exception) { return false; } } }
    void Boot() { bool on = !Booting; Set("boot", on ? "1" : "0"); SetBoot(on); }
    void SetBoot(bool on)
    {
        try { using (RegistryKey k = Registry.CurrentUser.CreateSubKey(RunKey)) { if (on) k.SetValue("DeskBuddies", "\"" + Application.ExecutablePath + "\""); else k.DeleteValue("DeskBuddies", false); } }
        catch (Exception) { Say("Windows wouldn't let me start by myself.", 5, true); }
    }
    void MenuState()
    {
        Theme.Look();
        mPlay.Text = play ? "Stop playing" : "Play"; mStop.Visible = focusEnd != null; mShh.Checked = quiet; mBoot.Checked = Booting; mUpd.Checked = Get("update", "1") == "1";
        mGood.Visible = mBad.Visible = Nervous;
    }

    // ---------- drawing ----------
    string Sprite()
    {
        bool blink = Now < blinkEnd; if (pose != null) return "pillaiyar_" + pose;
        bool study = focusEnd != null || (!play && !Nervous && (Slot == 1 || Slot == 3));
        if (!play && focusEnd == null && Slot == 5) return "pillaiyar_blink";
        return study ? (blink ? "pillaiyar_study_blink" : "pillaiyar_study") : blink ? "pillaiyar_blink" : "pillaiyar";
    }
    static GraphicsPath Round(RectangleF r, float d)
    { GraphicsPath p = new GraphicsPath(); p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p; }
    static readonly Color Ink = Color.FromArgb(58, 38, 52), Paper = Color.FromArgb(255, 252, 244);
    static Font F(float px, FontStyle s) { return new Font("Segoe UI", px, s, GraphicsUnit.Pixel); }
    void Panel_(Graphics g, RectangleF r, float d, Color fill) { using (GraphicsPath p = Round(r, d)) using (Brush b = new SolidBrush(fill)) using (Pen n = new Pen(Ink, 2)) { g.FillPath(b, p); g.DrawPath(n, p); } }
    static Font Semi(float px) { return new Font("Segoe UI Semibold", px, FontStyle.Regular, GraphicsUnit.Pixel); }
    // a soft, borderless floating card
    void Card(Graphics g, RectangleF r, float d)
    {
        for (int i = 9; i > 0; i--) { RectangleF s = r; s.Inflate(i, i); s.Offset(0, 3); using (GraphicsPath p = Theme.Round(s, d + i * 2)) using (Brush b = new SolidBrush(Color.FromArgb(Theme.Dark ? 9 : 5, 10, 10, 30))) g.FillPath(b, p); }
        using (GraphicsPath p = Theme.Round(r, d)) using (Brush b = new SolidBrush(Theme.Surface)) using (Pen n = new Pen(Theme.Line, 1)) { g.FillPath(b, p); g.DrawPath(n, p); }
    }
    void Fill(Graphics g, RectangleF r, float d, Color c) { using (GraphicsPath p = Theme.Round(r, d)) using (Brush b = new SolidBrush(c)) g.FillPath(b, p); }
    // draws a group of things faded, by way of a second picture
    void Fade(Graphics g, float a, Action<Graphics> draw)
    {
        if (a >= .99f) { draw(g); return; } if (a <= .01f) return;
        int bw = (int)Math.Ceiling(W * dpi), bh = (int)Math.Ceiling(H * dpi); if (veil == null || veil.Width != bw || veil.Height != bh) { if (veil != null) veil.Dispose(); veil = new Bitmap(bw, bh, PixelFormat.Format32bppPArgb); }
        Bitmap m = veil;
        {
            using (Graphics q = Graphics.FromImage(m)) { q.Clear(Color.Transparent); Setup(q); q.Transform = g.Transform; draw(q); }
            GraphicsState s = g.Save(); g.ResetTransform(); ColorMatrix c = new ColorMatrix(); c.Matrix33 = a;
            using (ImageAttributes ia = new ImageAttributes()) { ia.SetColorMatrix(c); g.DrawImage(m, new Rectangle(0, 0, m.Width, m.Height), 0, 0, m.Width, m.Height, GraphicsUnit.Pixel, ia); }
            g.Restore(s);
        }
    }
    string Fit(Graphics g, string s, Font f, float w) { string n = s; int k = s.Length; while (k > 2 && g.MeasureString(n, f).Width > w) n = s.Substring(0, --k).TrimEnd() + "\u2026"; return n; }
    Bitmap veil; int[] still; IntPtr bits; bool onlyMoving, wasShifting;
    static float Ease(double t) { if (t <= 0) return 0; if (t >= 1) return 1; double u = 1 - t; return (float)(1 - u * u * u); }
    static void Setup(Graphics g) { g.InterpolationMode = InterpolationMode.NearestNeighbor; g.PixelOffsetMode = PixelOffsetMode.Half; g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit; }
    void Text_(Graphics g, string t, Font f, Color c, RectangleF r, StringAlignment a)
    { using (StringFormat s = new StringFormat()) using (Brush b = new SolidBrush(c)) { s.Alignment = a; s.LineAlignment = StringAlignment.Center; g.DrawString(t, f, b, r, s); } }
    void Pic(Graphics g, string n, float x, float y, float s) { g.DrawImage(img[n], new RectangleF(x, y, s, s)); }

    public void Render(Graphics g)
    {
        Setup(g); if (!test) Theme.Look();
        g.ScaleTransform(dpi, dpi);
        float sx = Now < shakeUntil ? rnd.Next(-3, 4) : 0, x = B.X + sx, y = B.Y; bool calm = !play;
        GraphicsState st = g.Save(); double bt = Since(bounceAt), en = Since(enterAt);
        float q = bt < .7 ? (float)(Math.Sin(bt * 20) * Math.Exp(-bt * 6) * .11) : 0, ent = en < .45 ? Math.Max(.02f, Back(en / .45)) : 1;
        g.TranslateTransform(412, 396); g.ScaleTransform(Zoom, Zoom); g.TranslateTransform(-412, -396);
        g.TranslateTransform(x + 96, y + 190); g.ScaleTransform(ent * (1 + q), ent * (1 - q)); g.TranslateTransform(-x - 96, -y - 190);
        for (int i = 0; i < 6; i++) using (Brush b = new SolidBrush(Color.FromArgb(14, 10, 10, 30))) g.FillEllipse(b, x + 24 + i * 5, y + 176 + i * 1.4f, 144 - i * 10, 19 - i * 2.8f);
        g.InterpolationMode = InterpolationMode.Bilinear; g.DrawImage(Sharp(Sprite(), Math.Max(16, (int)Math.Round(192 * (play ? 1 : test ? .62f : calmZoom) * dpi))), new RectangleF(x, y, 192, 192)); g.InterpolationMode = InterpolationMode.NearestNeighbor;
        if (calm && focusEnd == null && pose == null && (Slot == 0 || Slot == 4)) Pic(g, "p_diya", x - 40, y + 142, 48);
        g.Restore(st);
        // countdown pennant
        Ev ev = Flag;
        if (calm && ev != null)
        {
            float o = Ease(Since(flagAt) / .35); int d = Days(ev), many = Coming.Count; Ev e1 = ev;
            GraphicsState fs = g.Save(); g.TranslateTransform((1 - o) * 24, 0);
            Fade(g, o, delegate(Graphics k)
            {
                RectangleF c = new RectangleF(FlagBox.X, FlagBox.Y, 196, 58); Card(k, c, 24); RectangleF n = new RectangleF(c.X + 7, c.Y + 7, 44, 44);
                using (GraphicsPath p = Theme.Round(n, 18)) using (Brush b = new LinearGradientBrush(n, ControlPaint.Light(Theme.Accent, .35f), Theme.Accent, 60f)) k.FillPath(b, p);
                string num = d == 0 ? "!" : d.ToString(); using (Font f = Semi(num.Length > 2 ? 17 : 22)) Text_(k, num, f, Color.White, n, StringAlignment.Center);
                float w = c.Right - 8 - (n.Right + 7); RectangleF a = new RectangleF(n.Right + 7, c.Y + 10, w, 20), s = new RectangleF(n.Right + 7, c.Y + 29, w, 18);
                using (Font f = Semi(14)) Text_(k, Fit(k, e1.Name, f, w), f, Theme.Text, a, StringAlignment.Near);
                using (Font f = F(12, FontStyle.Regular)) Text_(k, d == 0 ? "is today!" : d == 1 ? "day left" : "days left", f, Theme.Sub, s, StringAlignment.Near);
                if (many > 1) for (int i = 0; i < Math.Min(many, 6); i++) using (Brush b = new SolidBrush(i == flag % many ? Theme.Accent : Theme.Tint(70))) k.FillEllipse(b, c.Right - 14 - (Math.Min(many, 6) - 1 - i) * 8, c.Bottom - 17, 5, 5);
            });
            g.Restore(fs);
        }
        // focus pill
        if (focusEnd != null && say == null)
        {
            double left = (focusEnd.Value - DateTime.Now).TotalMinutes; int m = Math.Max(1, (int)Math.Ceiling(left)); float done = (float)Math.Max(0, Math.Min(1, 1 - left / focusLen));
            RectangleF r = new RectangleF(Math.Min(306, MidX - 52), 164 + Drop, 104, 34); Card(g, r, 33); RectangleF ring = new RectangleF(r.X + 9, r.Y + 8, 18, 18);
            using (Pen a = new Pen(Theme.Tint(60), 3.5f)) using (Pen b = new Pen(Theme.Accent, 3.5f)) { b.StartCap = b.EndCap = LineCap.Round; g.DrawEllipse(a, ring); if (done > .005f) g.DrawArc(b, ring, -90, 360 * done); }
            using (Font f = Semi(14)) Text_(g, m + " min", f, Theme.Text, new RectangleF(r.X + 32, r.Y, r.Width - 38, r.Height), StringAlignment.Center);
        }
        if (play)
        {
            float o = Ease(Since(cardAt) / .26); GraphicsState cs = g.Save(); g.TranslateTransform((1 - o) * 18, 0);
            Fade(g, o, PlayCard); g.Restore(cs);
        }
        if (say != null) Bubble(g, say, Since(sayAt) < .32 ? Math.Min(1.03f, Math.Max(.02f, Back(Since(sayAt) / .32))) : 1); else if (saying != null && Since(outAt) < .16) Bubble(g, saying, (float)(1 - Since(outAt) / .16) + .02f);
    }
    // the only parts redrawn on every frame of a game
    void Movers(Graphics g)
    {
        Setup(g);
        DrawCoco(g);
        if (ballTo > 0) Pic(g, "p_paper", Trunk.X - 20, Trunk.Y - 20, 40);
        DrawMouse(g);
        if (fly != null) { float t = (float)Math.Min(1, (Now - flyStart) / flyDur); g.DrawImage(fly, new RectangleF(flyA.X + (flyB.X - flyA.X) * t - 24, flyA.Y + (flyB.Y - flyA.Y) * t - flyArc * 4 * t * (1 - t) - 24, 48, 48)); }
        foreach (Bit c in confetti) using (Brush b = new SolidBrush(c.C)) g.FillRectangle(b, (int)c.X, (int)c.Y, 6, 6);
    }
    void WriteBox(Graphics g)
    {
        RectangleF r = new RectangleF(card.X + 12, card.Y + 44, card.Width - 24, 62); Fill(g, r, 18, Theme.Dark ? Color.FromArgb(46, 48, 58) : Color.FromArgb(244, 244, 248));
        using (GraphicsPath p = Theme.Round(r, 18)) using (Pen n = new Pen(Theme.Accent, 1.6f)) g.DrawPath(n, p);
        bool caret = test || (int)(Now * 2) % 2 == 0; string s = typed == "" ? "What's in your way? Type it here" : typed + (caret ? "|" : " "); r.Inflate(-7, -4);
        using (Font f = F(13.5f, FontStyle.Regular)) using (StringFormat q = new StringFormat()) using (Brush b = new SolidBrush(typed == "" ? Theme.Sub : Theme.Text)) { q.LineAlignment = StringAlignment.Center; g.DrawString(s, f, b, r, q); }
    }
    void PlayCard(Graphics g)
    {
        Card(g, card, 34); bool back = panel != "main"; int row = 0;
        using (Font f = Semi(15)) Text_(g, title, f, Theme.Text, new RectangleF(card.X + (back ? 38 : 14), card.Y + 8, 130, 28), StringAlignment.Near);
        if (coco == 1) WriteBox(g);
        foreach (Btn b in buttons)
        {
            RectangleF r = b.R; float h = b.S;
            if (b.Kind == "primary" || b.Kind == "link")
            {
                if (b.Kind == "primary") Fill(g, r, 20, h > 0 ? ControlPaint.Light(Theme.Accent, .3f * h) : Theme.Accent); else if (h > 0) Fill(g, r, 16, Theme.Tint((int)(36 * h)));
                using (Font f = b.Kind == "primary" ? Semi(13.5f) : F(13, FontStyle.Regular)) Text_(g, b.Text, f, b.Kind == "primary" ? Color.White : Theme.Sub, r, StringAlignment.Center); continue;
            }
            if (b.Kind != "row")
            {
                if (h > 0) Fill(g, r, 27, Theme.Tint((int)(40 * h)));
                float cx = r.X + 14, cy = r.Y + 14; using (Pen p = new Pen(h > .5f ? Theme.Accent : Theme.Sub, 2)) { p.StartCap = p.EndCap = LineCap.Round; p.LineJoin = LineJoin.Round; if (b.Kind == "close") { g.DrawLine(p, cx - 4, cy - 4, cx + 4, cy + 4); g.DrawLine(p, cx + 4, cy - 4, cx - 4, cy + 4); } else g.DrawLines(p, new[] { new PointF(cx + 2, cy - 5), new PointF(cx - 3, cy), new PointF(cx + 2, cy + 5) }); }
                continue;
            }
            float o = Ease((Since(btnAt) - .04 - row++ * .04) / .28); if (o <= 0) continue;
            GraphicsState st = g.Save(); g.TranslateTransform((1 - o) * 22, 0);
            if (b == down) { float mx = r.X + r.Width / 2, my = r.Y + r.Height / 2; g.TranslateTransform(mx, my); g.ScaleTransform(.97f, .97f); g.TranslateTransform(-mx, -my); }
            bool on = false; if (on || h > 0) Fill(g, r, 22, on ? Theme.Accent : Theme.Tint((int)((Theme.Dark ? 60 : 30) * h)));
            float ts = Math.Min(30, r.Height - 3); Fill(g, new RectangleF(r.X + 20 - ts / 2, r.Y + (r.Height - ts) / 2, ts, ts), 14, on ? Color.FromArgb(60, 255, 255, 255) : Theme.Tint(Theme.Dark ? 60 : 34));
            if (b.Icon != null) { float z = 24 + 2 * h; g.DrawImage(b.Icon, new RectangleF(r.X + 20 - z / 2, r.Y + r.Height / 2 - z / 2, z, z)); }
            using (Font f = F(14, FontStyle.Regular)) Text_(g, b.Text, f, on ? Color.White : Theme.Text, new RectangleF(r.X + 40, r.Y, r.Width - 40, r.Height), StringAlignment.Near);
            g.Restore(st);
        }
    }
    void Bubble(Graphics g, string say, float scale)
    {
        GraphicsState st = g.Save(); float by = 186 + Drop, cx = MidX;
        g.TranslateTransform(cx, by + 13); g.ScaleTransform(scale, scale); g.TranslateTransform(-cx, -by - 13);
        using (Font f = F(14.5f, FontStyle.Regular))
        {
            SizeF z = g.MeasureString(say, f, 250); float w = Math.Max(60, z.Width + 30), h = z.Height + 20, bottom = by;
            RectangleF r = new RectangleF(Math.Min(408 - w, cx - w / 2), bottom - h, w, h); Card(g, r, 32);
            using (GraphicsPath p = new GraphicsPath()) using (Brush b = new SolidBrush(Theme.Surface)) { p.AddBezier(cx - 10, bottom - .5f, cx - 4, bottom, cx - 3, bottom + 9, cx, bottom + 9); p.AddBezier(cx, bottom + 9, cx + 3, bottom + 9, cx + 4, bottom, cx + 10, bottom - .5f); p.CloseFigure(); g.FillPath(b, p); }
            r.Inflate(-8, 0); Text_(g, say, f, Theme.Text, r, StringAlignment.Center);
        }
        g.Restore(st);
    }
    void Draw(bool force)
    {
        if (test || !IsHandleCreated) return;
        string key = Sprite() + "|" + say + "|" + Slot + "|" + play + "|" + panel + "|" + coco + typed + (coco == 1 && (int)(Now * 2) % 2 == 0) + ballTo + title + "|" + (Flag == null ? "" : Flag.Name + Days(Flag)) + "|" + (focusEnd == null ? "" : ((int)Math.Ceiling((focusEnd.Value - DateTime.Now).TotalMinutes)).ToString());
        if (force && timer.Interval > 16) timer.Interval = 16;
        Rectangle wa = Screen.PrimaryScreen.WorkingArea; if (wa != fitted) { if (!fitted.IsEmpty) { Fit_(wa); zoom = play ? 1 : calmZoom; } fitted = wa; } int w = (int)Math.Ceiling(W * dpi), h = (int)Math.Ceiling(H * dpi);
        key += wa.ToString(); bool same = key == drawnKey; if (!force && same) return; drawnKey = key;
        if (back == null || back.Width != w || back.Height != h) NewBack(w, h); if (back == null) return;
        if (onlyMoving && same && still != null) Marshal.Copy(still, 0, bits, still.Length);
        else
        {
            using (Graphics g = Graphics.FromImage(back)) { g.Clear(Color.Transparent); Render(g); g.Flush(FlushIntention.Sync); }
            if (still == null || still.Length != w * h) still = new int[w * h];
            Marshal.Copy(bits, still, 0, still.Length);
        }
        using (Graphics g = Graphics.FromImage(back)) { g.ScaleTransform(dpi, dpi); Movers(g); g.Flush(FlushIntention.Sync); }
        IntPtr screen = Native.GetDC(IntPtr.Zero);
        Native.PT pos = new Native.PT(wa.Right - w, wa.Bottom - h), size = new Native.PT(w, h), zero = new Native.PT(0, 0);
        Native.BLEND b = new Native.BLEND { Op = 0, Flags = 0, Alpha = 255, Format = 1 };
        Native.UpdateLayeredWindow(Handle, screen, ref pos, ref size, memDc, ref zero, 0, ref b, 2); Native.ReleaseDC(IntPtr.Zero, screen);
    }
    Rectangle fitted; Bitmap back; IntPtr memDc, dib, oldDib;
    void NewBack(int w, int h)
    {
        if (back != null) { back.Dispose(); back = null; Native.SelectObject(memDc, oldDib); Native.DeleteObject(dib); Native.DeleteDC(memDc); }
        IntPtr screen = Native.GetDC(IntPtr.Zero); still = null; memDc = Native.CreateCompatibleDC(screen); Native.ReleaseDC(IntPtr.Zero, screen);
        Native.BMI i = new Native.BMI { Size = 40, W = w, H = -h, Planes = 1, Bits = 32 };
        dib = Native.CreateDIBSection(memDc, ref i, 0, out bits, IntPtr.Zero, 0); if (dib == IntPtr.Zero) return;
        oldDib = Native.SelectObject(memDc, dib); back = new Bitmap(w, h, w * 4, PixelFormat.Format32bppPArgb, bits);
    }

    // ---------- self-test pictures ----------
    public static void Shots(string dir)
    {
        int n = 0;
        Action<string, Action<Buddy>> shot = delegate(string name, Action<Buddy> a)
        {
            using (Buddy b = new Buddy(true))
            {
                b.Fake = new DateTime(2026, 12, 29, 12, 0, 0); a(b); Theme.Look(); Theme.Dark = n % 2 == 1;
                using (Bitmap m = new Bitmap(420, 400)) { using (Graphics g = Graphics.FromImage(m)) { g.Clear(Color.FromArgb(150, 180, 210)); b.Render(g); b.Movers(g); } m.Save(Path.Combine(dir, (n++).ToString("00") + "_" + name + ".png")); }
            }
        };
        int[] hours = { 6, 12, 17, 20, 23, 2 };
        for (int h = 0; h < 6; h++) { int hh = h; shot("t", delegate(Buddy b) { b.Fake = new DateTime(2026, 12, 29, hours[hh], 0, 0); b.Say(Lines.Slot[hh][hh]); }); }
        shot("play", delegate(Buddy b) { b.SetPlay(true); });
        shot("held", delegate(Buddy b) { b.SetPlay(true); b.ballTo = 1e9; b.Say(Lines.Ball[0]); });
        shot("write", delegate(Buddy b) { b.SetPlay(true); b.coco = 1; b.Go("coco"); b.Say(Lines.CocoAsk[0]); });
        shot("typed", delegate(Buddy b) { b.SetPlay(true); b.coco = 1; b.Go("coco"); b.typed = "that one physics chapter on SHM"; b.say = null; });
        shot("ready", delegate(Buddy b) { b.SetPlay(true); b.coco = 1; b.Go("coco"); b.typed = "physics mock"; b.CocoWrite(); });
        shot("smashed", delegate(Buddy b) { b.SetPlay(true); b.coco = 1; b.Go("coco"); b.typed = "physics mock"; b.CocoWrite(); b.Smash(); b.shards.RemoveAll(delegate(Shard s) { return s.Img == null; }); foreach (Shard s in b.shards) { s.X += s.VX * .7f; s.Y = Floor_ - s.S * .3f; } });
        shot("focus", delegate(Buddy b) { b.StartFocus(25); b.focusLen = 60; b.say = null; });
        shot("event", delegate(Buddy b) { b.Set("events", "2027-01-25|0|0|AS Physics Paper 2 practical;;2027-04-10|0|0|Trip"); b.LoadEvents(); b.Say(b.EventLine(b.Flag)); });
    }
}

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        if (args.Length == 2 && args[0] == "--shots") { Buddy.Shots(args[1]); return; }
        AppDomain.CurrentDomain.UnhandledException += delegate(object o, UnhandledExceptionEventArgs e) { Oops(e.ExceptionObject as Exception); };
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += delegate(object o, ThreadExceptionEventArgs e) { Oops(e.Exception); };
            try { Native.SetProcessDPIAware(); } catch (Exception) { }
            try { Process.GetCurrentProcess().PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception) { }
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            string how = args.Length > 0 ? args[0] : "";
            if (how == "--uninstall") { Installer.Remove(); return; }
            if (!Installer.Installed) { Installer.Install(); return; }
            CloseOlder(); Application.Run(new Buddy(false, how));
        }
        catch (Exception e) { Oops(e); }
    }
    // opening the app always gives you one visible buddy: any copy already running (an old version too) makes way
    public static void CloseOlder()
    {
        Process me = Process.GetCurrentProcess();
        foreach (Process p in Process.GetProcesses())
            try { if (p.Id != me.Id && p.SessionId == me.SessionId && p.ProcessName.StartsWith("DeskBuddies", StringComparison.OrdinalIgnoreCase)) { p.Kill(); p.WaitForExit(3000); } } catch (Exception) { }
    }
    static bool told;
    static void Oops(Exception e)
    {
        if (told) return; told = true; string f = "";
        try { string d = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DeskBuddies"); Directory.CreateDirectory(d); f = Path.Combine(d, "error.txt"); File.WriteAllText(f, DateTime.Now + "\r\nDesk Buddies " + Installer.Mine + ", " + Environment.OSVersion + ", .NET " + Environment.Version + "\r\n" + e); } catch (Exception) { }
        MessageBox.Show("Desk Buddies hit a problem. Take a screenshot of this and send it to Claude.\n\n" + e, "Desk Buddies " + Installer.Mine);
        Environment.Exit(1);
    }
}
