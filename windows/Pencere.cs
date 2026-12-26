// Uçur penceresi, tepsi simgesi ve arka planda indirme.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;

[assembly: AssemblyTitle("Uçur")]
[assembly: AssemblyProduct("Uçur")]
[assembly: AssemblyVersion("1.15.0.0")]
[assembly: System.Runtime.Versioning.TargetFramework(".NETFramework,Version=v4.6.1")]

namespace Ucur {
public static class Gor {
  public static readonly Color Sari = C(0xffcf3d), Mor = C(0x2a1a33), Kir = C(0xd63a22), Sat = C(0xf3ecf6), Cer = C(0xcdbdd6), Ince = C(0xe4d9ea), Sol = C(0x5f5368), Koyu = C(0x5b3a6e), Acik = C(0xfff1ee), Uyari = C(0xa32812);
  static readonly Color[] Yuzler = { Sari, C(0xf7b7c9), C(0xb9e0c0), C(0xdcc8ee) };
  public static float O = 1; static readonly Dictionary<string, Font> F = new Dictionary<string, Font>();
  static Color C(int r) { return Color.FromArgb(255, Color.FromArgb(r)); }
  public static int P(double x) { return (int)Math.Round(x * O); }
  public static Color Yuz(string ad) { return Yuzler[ad.Sum(c => (int)c) % 4]; }
  public static byte[] Kaynak(string ad) { using (var s = Assembly.GetExecutingAssembly().GetManifestResourceStream(ad)) using (var m = new MemoryStream()) { s.CopyTo(m); return m.ToArray(); } }
  public static void Kur() {
    using (var g = Graphics.FromHwnd(IntPtr.Zero)) O = Math.Max(1, g.DpiX / 96f);
  }
  public static Font Yazi(double px, bool kalin = false) {
    var k = px + "|" + kalin; Font f; if (F.TryGetValue(k, out f)) return f;
    return F[k] = new Font(kalin ? "Segoe UI Semibold" : "Segoe UI", (float)(px * O), FontStyle.Regular, GraphicsUnit.Pixel);
  }
  public static GraphicsPath Yuvarlak(RectangleF r, float c) { var p = new GraphicsPath(); c *= 2; p.AddArc(r.X, r.Y, c, c, 180, 90); p.AddArc(r.Right - c, r.Y, c, c, 270, 90); p.AddArc(r.Right - c, r.Bottom - c, c, c, 0, 90); p.AddArc(r.X, r.Bottom - c, c, c, 90, 90); p.CloseFigure(); return p; }
  public static void Kutu(Graphics g, RectangleF r, double c, Color ic, Color? cer = null, bool kesik = false) {
    if (cer != null) r.Inflate(-O, -O); using (var p = Yuvarlak(r, (float)(c * O))) { using (var b = new SolidBrush(ic)) g.FillPath(b, p); if (cer != null) using (var k = new Pen(cer.Value, 2 * O)) { if (kesik) k.DashPattern = new[] { 3f, 2.4f }; g.DrawPath(k, p); } }
  }
  public static void Ince_(Graphics g) { g.SmoothingMode = SmoothingMode.AntiAlias; g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit; }
  public static void Yaz(Graphics g, string s, Font f, Color r, RectangleF k, StringAlignment yatay = StringAlignment.Near) {
    using (var b = new SolidBrush(r)) using (var sf = new StringFormat(StringFormat.GenericTypographic) { Alignment = yatay, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter }) { sf.FormatFlags = StringFormatFlags.NoWrap; g.DrawString(s, f, b, k, sf); }
  }
  public static void Dosya(Graphics g, float x, float y) {
    var st = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(30f / 46 * O, 30f / 46 * O);
    using (var k = new Pen(Mor, 4) { LineJoin = LineJoin.Round }) using (var z = new Pen(Kir, 4) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { var p = new[] { new PointF(4, 2), new PointF(30, 2), new PointF(42, 14), new PointF(42, 54), new PointF(4, 54) }; g.FillPolygon(Brushes.White, p); g.DrawPolygon(k, p); g.DrawLine(z, 12, 26, 32, 26); g.DrawLine(z, 12, 35, 32, 35); g.DrawLine(z, 12, 44, 24, 44); }
    g.Restore(st);
  }
  public static void Logo(Graphics g, float x, float y, float boy) {
    var st = g.Save(); g.TranslateTransform(x, y); g.ScaleTransform(boy / 34, boy / 34);
    using (var p = Yuvarlak(new RectangleF(0, 0, 34, 34), 10)) using (var b = new SolidBrush(Kir)) g.FillPath(b, p);
    using (var k = new Pen(Color.White, 3.4f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round }) { g.DrawLine(k, 11, 23, 23, 11); g.DrawLines(k, new[] { new PointF(13, 11), new PointF(23, 11), new PointF(23, 21) }); }
    g.Restore(st);
  }
  [DllImport("user32.dll")] static extern bool DestroyIcon(IntPtr h);
  public static Icon Simge(int n) { using (var b = new Bitmap(n, n)) { using (var g = Graphics.FromImage(b)) { Ince_(g); Logo(g, 0, 0, n); } var h = b.GetHicon(); try { using (var i = Icon.FromHandle(h)) return (Icon)i.Clone(); } finally { try { DestroyIcon(h); } catch (Exception) { } } } }
}

public enum Tarz { Kirmizi, Beyaz, Kisi, Duz }
public class Dugme : Button {
  public Tarz T; public bool Secili; public string Yuz; public double Boy = 15; public Color? Zemin; bool ust;
  public Dugme(string s, Tarz t, EventHandler e) { Text = s; T = t; FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); Cursor = Cursors.Hand; AccessibleName = s; Click += e; }
  protected override void OnMouseEnter(EventArgs e) { ust = true; Invalidate(); base.OnMouseEnter(e); }
  protected override void OnMouseLeave(EventArgs e) { ust = false; Invalidate(); base.OnMouseLeave(e); }
  protected override void OnPaint(PaintEventArgs e) {
    var g = e.Graphics; g.Clear(Zemin ?? (Parent == null ? Color.White : Parent.BackColor)); Gor.Ince_(g); var r = new RectangleF(0, 0, Width, Height); Color y = Enabled ? Gor.Mor : Color.FromArgb(130, Gor.Mor);
    if (T == Tarz.Kirmizi) { Gor.Kutu(g, r, 12, !Enabled ? Color.FromArgb(234, 148, 136) : ust ? Color.FromArgb(188, 46, 24) : Gor.Kir); y = Color.White; }
    else if (T == Tarz.Beyaz) Gor.Kutu(g, r, 12, Secili ? Gor.Acik : ust ? Gor.Sat : Color.White, Secili ? Gor.Kir : Gor.Cer);
    else if (T == Tarz.Kisi) {
      Gor.Kutu(g, r, 14, Secili ? Gor.Acik : ust ? Gor.Sat : Color.White, Secili ? Gor.Kir : Gor.Ince); float d = Gor.P(34), dy = (Height - d) / 2f, dx = Gor.P(12);
      if (Yuz == "+") { using (var k = new Pen(Color.FromArgb(138, 122, 148), 2 * Gor.O) { DashPattern = new[] { 2.4f, 2f } }) g.DrawEllipse(k, dx + 1, dy + 1, d - 2, d - 2); using (var k = new Pen(Gor.Mor, 2.2f * Gor.O) { StartCap = LineCap.Round, EndCap = LineCap.Round }) { float m = dx + d / 2, n = dy + d / 2, u = Gor.P(6); g.DrawLine(k, m - u, n, m + u, n); g.DrawLine(k, m, n - u, m, n + u); } }
      else { using (var b = new SolidBrush(Yuz == "" || Yuz == "pc" ? Gor.Koyu : Gor.Yuz(Yuz))) g.FillEllipse(b, dx, dy, d, d); if (Yuz == "pc") using (var k = new Pen(Color.White, 2 * Gor.O)) { float m = dx + d / 2, n = dy + d / 2, o = Gor.O; using (var p = Gor.Yuvarlak(new RectangleF(m - 9 * o, n - 8 * o, 18 * o, 12 * o), 2 * o)) g.DrawPath(k, p); g.DrawLine(k, m, n + 4 * o, m, n + 8 * o); g.DrawLine(k, m - 5 * o, n + 8 * o, m + 5 * o, n + 8 * o); } else if (Yuz == "") using (var k = new Pen(Color.White, 2 * Gor.O) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round }) { float m = dx + d / 2, n = dy + d / 2, o = Gor.O; using (var p = Gor.Yuvarlak(new RectangleF(m - 5 * o, n - 9 * o, 10 * o, 18 * o), 2.5f * o)) g.DrawPath(k, p); g.DrawLine(k, m - o, n + 6 * o, m + o, n + 6 * o); } else Gor.Yaz(g, Yuz.Substring(0, 1).ToUpperInvariant(), Gor.Yazi(15, true), Gor.Mor, new RectangleF(dx, dy, d, d + Gor.O), StringAlignment.Center); }
      Gor.Yaz(g, Text, Gor.Yazi(Boy), y, new RectangleF(dx + d + Gor.P(10), 0, Width - dx - d - Gor.P(18), Height)); if (Focused && ShowFocusCues) Odak(g); return;
    }
    Gor.Yaz(g, Text, Gor.Yazi(Boy, T == Tarz.Kirmizi), y, r, StringAlignment.Center); if (T == Tarz.Duz && ust) using (var k = new Pen(y, Gor.O)) { var w = g.MeasureString(Text, Gor.Yazi(Boy), 9999, StringFormat.GenericTypographic).Width; g.DrawLine(k, (Width - w) / 2, Height * .74f, (Width + w) / 2, Height * .74f); }
    if (Focused && ShowFocusCues) Odak(g);
  }
  void Odak(Graphics g) { using (var p = Gor.Yuvarlak(new RectangleF(3 * Gor.O, 3 * Gor.O, Width - 6 * Gor.O, Height - 6 * Gor.O), 9 * Gor.O)) using (var k = new Pen(Gor.Mor, Gor.O) { DashStyle = DashStyle.Dot }) g.DrawPath(k, p); }
}
public class Yuzey : Panel { public Action<Graphics> Ciz; public Yuzey() { SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true); } protected override void OnPaint(PaintEventArgs e) { e.Graphics.Clear(BackColor); Gor.Ince_(e.Graphics); if (Ciz != null) Ciz(e.Graphics); } }

public class Ayar {
  public static string Klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Ucur"), Uc = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Uçur");
  public List<Hesap> hesaplar = new List<Hesap>(); public string secili, yazici; public bool sessiz; public List<string> tanitildi = new List<string>(), okulGec = new List<string>(); public Dictionary<string, string> hedef = new Dictionary<string, string>(); static readonly object K = new object();
  static string Yol { get { return Path.Combine(Klasor, "hesaplar.dat"); } }
  public static Ayar Oku() {
    var a = new Ayar();
    try {
      var d = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(Yol), null, DataProtectionScope.CurrentUser)));
      a.hesaplar = ((object[])d["hesaplar"]).Cast<Dictionary<string, object>>().Select(Hesap.Oku).ToList(); a.secili = (string)d["secili"]; a.yazici = (string)d["yazici"]; if (d.ContainsKey("okulGec")) a.okulGec = ((IEnumerable<object>)d["okulGec"]).Select(x => (string)x).ToList(); if (d.ContainsKey("tanitildi")) a.tanitildi = ((IEnumerable<object>)d["tanitildi"]).Select(x => (string)x).ToList(); a.hedef = d.ContainsKey("hedef") ? ((Dictionary<string, object>)d["hedef"]).ToDictionary(x => x.Key, x => x.Value as string) : a.hedef; a.sessiz = d.ContainsKey("sessiz") && d["sessiz"] is bool && (bool)d["sessiz"];
    } catch (Exception) { /* ilk açılış ya da başka kullanıcının kaydı */ }
    return a;
  }
  public void Yaz() { lock (K) { Directory.CreateDirectory(Klasor); var b = ProtectedData.Protect(Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(new Dictionary<string, object> { { "hesaplar", hesaplar.ToArray().Select(h => h.Yaz()).ToArray() }, { "secili", secili }, { "yazici", yazici }, { "sessiz", sessiz }, { "hedef", hedef }, { "tanitildi", tanitildi.ToArray() }, { "okulGec", okulGec.ToArray() } })), null, DataProtectionScope.CurrentUser); var g = Yol + ".yeni"; File.WriteAllBytes(g, b); if (File.Exists(Yol)) File.Replace(g, Yol, null); else File.Move(g, Yol); } }
}

public static class Dosyalar {
  static readonly string[] Yasak = { "CON", "PRN", "AUX", "NUL", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9", "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9" };
  // Gönderenin verdiği ad klasör dışına çıkamaz, Windows'un özel adlarına ve yön değiştiren görünmez harflere izin yok.
  public static string Temiz(string ad) {
    var kotu = "\\/:*?\"<>|".ToCharArray(); var s = new string(ad.Where(c => !char.IsControl(c) && !(c >= '\u202a' && c <= '\u202e') && !(c >= '\u2066' && c <= '\u2069') && c != '\u200e' && c != '\u200f').Select(c => kotu.Contains(c) ? '_' : c).ToArray()).Trim().TrimEnd('.', ' ');
    if (s.Length == 0) s = "dosya"; if (Yasak.Contains(s.Split('.')[0].Trim().ToUpperInvariant())) s = "_" + s;
    if (s.Length > 150) { var u = Path.GetExtension(s); if (u.Length > 12) u = ""; s = s.Substring(0, 150 - u.Length).TrimEnd() + u; } return s;
  }
  public static string BosYol(string klasor, string ad) { Directory.CreateDirectory(klasor); var y = Path.Combine(klasor, ad); for (int i = 2; File.Exists(y) || Directory.Exists(y); i++) y = Path.Combine(klasor, Path.GetFileNameWithoutExtension(ad) + " (" + i + ")" + Path.GetExtension(ad)); return y; }
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFileW(string a, uint e, uint p, IntPtr g, uint o, uint b, IntPtr s);
  // Başkasından gelen dosya "internetten indi" diye işaretlenir; Windows açarken uyarır.
  public static void Isaretle(string yol) { try { using (var h = CreateFileW(yol + ":Zone.Identifier", 0x40000000, 0, IntPtr.Zero, 2, 0x80, IntPtr.Zero)) if (!h.IsInvalid) using (var f = new FileStream(h, FileAccess.Write)) { var b = Encoding.ASCII.GetBytes("[ZoneTransfer]\r\nZoneId=3\r\n"); f.Write(b, 0, b.Length); } } catch (Exception) { } }
}

public static class Sesler {
  static System.Media.SoundPlayer c; static DateTime son;
  // Peş peşe inen dosyalarda ses üst üste binmez.
  public static void Cal(bool acik) { if (!acik || (DateTime.UtcNow - son).TotalSeconds < 2) return; son = DateTime.UtcNow; try { if (c == null) { c = new System.Media.SoundPlayer(new MemoryStream(Gor.Kaynak("ucus.wav"))); c.Load(); } c.Play(); } catch (Exception e) { Trace.WriteLine(e); } }
  [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] class Veri { public int boy = Marshal.SizeOf(typeof(Veri)); public IntPtr pencere; public int kimlik, bayrak = 0x10, ileti; public IntPtr simge; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string ipucu; public int durum, maske; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string metin; public int sure = 5000; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string baslik; public int tur = 0x10; }
  [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern bool Shell_NotifyIconW(int is_, Veri v);
  static string Kes(string s, int n) { return s.Length > n ? s.Substring(0, n) : s; }
  // NotifyIcon sessiz haber veremiyor; aynı simge üzerinden Windows'a doğrudan söylenir. Olmazsa olağan haber gösterilir.
  public static bool SessizBalon(NotifyIcon t, string b, string m) {
    try { const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance; var p = (NativeWindow)typeof(NotifyIcon).GetField("window", F).GetValue(t); if (p.Handle == IntPtr.Zero) return false; return Shell_NotifyIconW(1, new Veri { pencere = p.Handle, kimlik = (int)typeof(NotifyIcon).GetField("id", F).GetValue(t), metin = Kes(m, 255), baslik = Kes(b, 63) }); } catch (Exception e) { Trace.WriteLine(e); return false; }
  }
}
public class Satir { public Tercih Ayar; public string Yazici, Ad, Alt, Yol; public Gelen Bekleyen; }

public partial class Pencere : Form {
  static readonly Dictionary<string, string> H = new Dictionary<string, string> { { "ad_alinmis", "Bu ad alınmış, başka bir ad dene." }, { "ad_gecersiz", "Ad 3-20 harf, rakam ya da nokta olsun." }, { "sifre_kisa", "Şifre en az 8 karakter olsun." }, { "sifre_zayif", "Bu şifre çok kolay, başkasını dene." }, { "baglanti", "İnternete bağlanılamadı." }, { "yanlis_sifre", "Kullanıcı adı ya da şifre yanlış." }, { "cok_deneme", "Çok fazla deneme oldu, biraz bekle." }, { "cihaz_siniri", "Bu hesapta 10 cihaz var. Telefondan birini çıkar." }, { "giris_gerekli", "Oturumun kapanmış, yeniden gir." }, { "kisi_yok", "Bu adda biri yok." }, { "cihaz_yok", "Bu kişi henüz hiçbir cihazda oturum açmamış." }, { "baska_cihaz_yok", "Önce telefonunda da Uçur’a gir." }, { "buyuk", "Dosya 50 MB’tan büyük." }, { "bos", "Dosya boş." }, { "gonderilemedi", "Bu kişiye dosya gönderemiyorsun." }, { "onay_bekliyor", "Bu kişi seni henüz kabul etmedi." }, { "cok_hizli", "Saatte en çok 60 dosya gidebilir." }, { "alan_dolu", "Uçur şu an dolu, sonra dene." }, { "alan_dolu_kisi", "Alınmayı bekleyen dosyaların çok yer tutuyor." },
    { "ortak_kapali", "Bu bilgisayar artık herkese açık değil." }, { "ortak_buyuk", "Ortak yazıcıya en çok 20 MB gider." }, { "ortak_tur", "Dosya PDF’e çevrilemedi. PDF olarak kaydedip gönder." }, { "cok_sayfa", "Ortak yazıcıda bir seferde en çok 200 sayfa basılır." }, { "sifre_ayni", "Yeni şifre eskisiyle aynı." }, { "hedef_yok", "Seçtiğin cihaz artık hesabında değil. Başka birini seç." }, { "yazici_degismis", "Telefonda seçtiğin yazıcı bu bilgisayarda yok." }, { "yazici_yok", "Yazıcı bulunamadı." }, { "yazici_sanal", "Seçili yazıcı kâğıda basmıyor." }, { "tur_yazdirilmaz", "Bu tür dosya yazdırılamıyor." }, { "program_yok", "Bu dosyayı yazdıracak program yok." }, { "ofis_takildi", "Office yanıt vermedi. Dosyayı açıp bak." }, { "yazdirilamadi", "Yazdırılamadı." }, { "bozuk", "Dosya açılamadı." } };
  static string Mesaj(Exception e) { var k = e as Hata; string s; return k != null && H.TryGetValue(k.Kod, out s) ? s : e is UnauthorizedAccessException ? "Dosyaya erişilemedi." : "Bir sorun çıktı, yeniden dene."; }
  public static Func<Sunucu> SunucuUret = () => new Sunucu();
  readonly Sunucu api = SunucuUret(); readonly Ayar ayar = Ayar.Oku(); readonly NotifyIcon tepsi = new NotifyIcon(); readonly System.Windows.Forms.Timer zaman = new System.Windows.Forms.Timer { Interval = 20000 };
  readonly Dictionary<string, List<Satir>> son = new Dictionary<string, List<Satir>>(); readonly Dictionary<string, List<Gelen>> bekleyen = new Dictionary<string, List<Gelen>>(); readonly HashSet<string> biten = new HashSet<string>(); readonly Dictionary<string, int> hatali = new Dictionary<string, int>();
  Hesap ben; List<string> kisiler = new List<string>(), dosya = new List<string>(); string kime, durum = ""; bool mesgul, tazeleniyor, cik, girise; readonly bool arka; string balonYol;

  public Pencere(bool arkada) {
    arka = arkada; Text = "Uçur"; Icon = Gor.Simge(32); BackColor = Gor.Sari; ForeColor = Gor.Mor; FormBorderStyle = FormBorderStyle.FixedSingle; MaximizeBox = false; AutoScaleMode = AutoScaleMode.None; ClientSize = new Size(Gor.P(860), Gor.P(512)); StartPosition = FormStartPosition.CenterScreen; DoubleBuffered = true; AllowDrop = true;
    DragEnter += (s, e) => { if (ben != null && !mesgul && e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect = DragDropEffects.Copy; }; DragDrop += (s, e) => Koy((string[])e.Data.GetData(DataFormats.FileDrop));
    api.Sakla = h => { if (ayar.hesaplar.Contains(h)) ayar.Yaz(); };
    tepsi.Icon = Gor.Simge(16); tepsi.Text = "Uçur"; tepsi.Visible = true; tepsi.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) Goster(); }; tepsi.BalloonTipClicked += (s, e) => { if (balonYol != null && File.Exists(balonYol)) KlasordeGoster(balonYol); else Goster(); };
    tepsi.ContextMenuStrip = new ContextMenuStrip(); tepsi.ContextMenuStrip.Items.Add("Uçur’u aç", null, (s, e) => Goster()); tepsi.ContextMenuStrip.Items.Add("Klasörü aç", null, (s, e) => KlasorAc()); tepsi.ContextMenuStrip.Items.Add("Kapat (dosya inmez)", null, (s, e) => { cik = true; Close(); });
    ben = ayar.hesaplar.FirstOrDefault(h => h.ad == ayar.secili) ?? ayar.hesaplar.FirstOrDefault(); if (ben != null) kime = ben.ad;
    zaman.Tick += (s, e) => { if (!YenidenAc()) Tazele(); }; Yerlestir(); var elde = Handle; zaman.Start(); Tazele(); SurumBak(); YazicilariBildir();
    ThreadPool.QueueUserWorkItem(_ => Temizle());
  }
  // Yalnızca yazdırılan dosyanın geçici kopyası, basıldıktan sonra durmaz.
  static void Temizle() { try { var d = Path.Combine(Ayar.Klasor, "yazdir"); if (Directory.Exists(d)) foreach (var f in Directory.GetFiles(d)) if (File.GetLastWriteTimeUtc(f) < DateTime.UtcNow.AddHours(-1)) File.Delete(f); } catch (Exception) { } }
  protected override void SetVisibleCore(bool v) { if (arka && !girise && !gosterildi) { base.SetVisibleCore(false); return; } base.SetVisibleCore(v); }
  bool gosterildi; public void Goster() { gosterildi = true; Show(); if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal; Activate(); }
  protected override void OnFormClosing(FormClosingEventArgs e) { if (!cik && e.CloseReason == CloseReason.UserClosing && ben != null) { e.Cancel = true; Hide(); Balon("Uçur arkada çalışıyor", "Dosyalar inmeye devam eder. Simgesi saatin yanında.", null); return; } tepsi.Visible = false; base.OnFormClosing(e); }
  // Dosya haberlerinde Windows'un sesi yerine Uçur'un sesi çalar; ses kapalıysa haber sessiz görünür.
  void Balon(string b, string m, string yol, bool dosya = false) { balonYol = yol; if (dosya) { Sesler.Cal(!ayar.sessiz); if (Sesler.SessizBalon(tepsi, b, m)) return; } tepsi.ShowBalloonTip(5000, b, m, ToolTipIcon.None); }
  static void Ac(string yol) { try { Process.Start(new ProcessStartInfo(yol) { UseShellExecute = true }); } catch (Exception) { MessageBox.Show("Bu dosyayı açacak program bulunamadı.", "Uçur"); } }
  static void KlasorAc() { Directory.CreateDirectory(Ayar.Uc); Ac(Ayar.Uc); }
  static void KlasordeGoster(string yol) { Process.Start("explorer.exe", "/select,\"" + yol + "\""); }

  // Yerleşim: onaylanan bilgisayar tasarımı, 860 x 512.
  Control Koy(Control ana, Control c, double x, double y, double w, double h) { c.Bounds = new Rectangle(Gor.P(x), Gor.P(y), Gor.P(w), Gor.P(h)); ana.Controls.Add(c); return c; }
  Yuzey Kart(double x, double y, double w, double h, Action<Graphics> ciz) { var k = new Yuzey { BackColor = Color.White }; Koy(this, k, x, y, w, h); using (var p = Gor.Yuvarlak(new RectangleF(0, 0, k.Width, k.Height), 24 * Gor.O)) k.Region = new Region(p); k.Ciz = g => { using (var b = new SolidBrush(Gor.Sari)) { g.FillRectangle(b, 0, 0, k.Width, k.Height); } Gor.Kutu(g, new RectangleF(0, 0, k.Width, k.Height), 24, Color.White); ciz(g); }; return k; }
  static RectangleF R(double x, double y, double w, double h) { return new RectangleF(Gor.P(x), Gor.P(y), Gor.P(w), Gor.P(h)); }
  protected override void OnPaint(PaintEventArgs e) { Gor.Ince_(e.Graphics); Gor.Logo(e.Graphics, Gor.P(24), Gor.P(20), Gor.P(32)); Gor.Yaz(e.Graphics, "Uçur", Gor.Yazi(20, true), Gor.Mor, R(66, 18, 200, 36)); }
  void Yerlestir() {
    if (InvokeRequired) { BeginInvoke((Action)Yerlestir); return; }
    SuspendLayout(); var eski = Controls.Cast<Control>().ToList(); Controls.Clear(); foreach (var c in eski) c.Dispose();
    if (ben == null || girise) Giris(); else { SurumDugmesi(); if (hesabim) HesapSayfasi(); else Ana(); } ResumeLayout(); Invalidate(true);
  }
  void Giris() {
    TextBox ad = null, sifre = null; Dugme gir = null; string uyari = durum, etiket = hesapAc ? "Hesap aç" : "Giriş yap";
    var k = Kart(255, 76, 350, 372, g => { Gor.Yaz(g, etiket, Gor.Yazi(22, true), Gor.Mor, R(18, 18, 300, 30)); Gor.Yaz(g, "Kullanıcı adı", Gor.Yazi(14), Gor.Mor, R(18, 60, 300, 20)); Gor.Yaz(g, "Şifre", Gor.Yazi(14), Gor.Mor, R(18, 142, 300, 20)); Gor.Kutu(g, R(18, 84, 314, 46), 12, Color.White, Gor.Cer); Gor.Kutu(g, R(18, 166, 314, 46), 12, Color.White, Gor.Cer); Gor.Yaz(g, uyari, Gor.Yazi(14), Gor.Uyari, R(18, 220, 314, 22)); });
    ad = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), ForeColor = Gor.Mor, AccessibleName = "Kullanıcı adı", MaxLength = 24, Text = girise && ben != null && durum == H["giris_gerekli"] ? ben.ad : "" }; Koy(k, ad, 32, 96, 286, 24);
    sifre = new TextBox { BorderStyle = BorderStyle.None, Font = ad.Font, ForeColor = Gor.Mor, UseSystemPasswordChar = true, AccessibleName = "Şifre" }; Koy(k, sifre, 32, 178, 216, 24);
    Koy(k, new Dugme("Göster", Tarz.Duz, (s, e) => { sifre.UseSystemPasswordChar = !sifre.UseSystemPasswordChar; ((Control)s).Text = sifre.UseSystemPasswordChar ? "Göster" : "Gizle"; }) { Boy = 13, TabStop = false }, 256, 170, 68, 38);
    if (hesapAc && uyari == "") uyari = "Şifre en az 8 karakter olsun, bir yere yaz.";
    gir = new Dugme(etiket, Tarz.Kirmizi, async (s, e) => {
      if (ad.Text.Trim() == "" || sifre.Text == "") return; gir.Enabled = false; gir.Text = hesapAc ? "Açılıyor…" : "Giriliyor…"; string a = Sunucu.AdDuzelt(ad.Text), p = sifre.Text;
      try {
        if (hesapAc) {
          if (a.Length < 3 || a.Length > 20 || !System.Text.RegularExpressions.Regex.IsMatch(a, "^[a-z0-9]+([._][a-z0-9]+)*$")) throw new Hata("ad_gecersiz"); if (p.Length < 8) throw new Hata("sifre_kisa");
          var kod = await api.HesapAc(a, p); hesapAc = false; KodGoster(a, kod); // hesap açıldı: giriş olmasa da kod kaybolmaz
        }
        var h = await api.Gir(a, p, "Windows: " + (Environment.MachineName.Length > 28 ? Environment.MachineName.Substring(0, 28) : Environment.MachineName), ayar.hesaplar.FirstOrDefault(x => x.ad == a)); bool ilk = ayar.hesaplar.Count == 0;
        ayar.hesaplar.RemoveAll(x => x.ad == a); ayar.hesaplar.Add(h); Sec(h); if (ilk) { Baslangic(true); Directory.CreateDirectory(Ayar.Uc); }
      } catch (Exception x) { uyari = Mesaj(x); gir.Enabled = true; if (!hesapAc) etiket = "Giriş yap"; gir.Text = etiket; k.Invalidate(); }
    }); Koy(k, gir, 18, 250, 314, 46); AcceptButton = gir;
    if (ayar.hesaplar.Count > 0) Koy(k, new Dugme("Geri", Tarz.Duz, (s, e) => { hesapAc = false; Sec(ayar.hesaplar.FirstOrDefault(x => x == ben) ?? ayar.hesaplar[0]); }) { Boy = 14 }, 272, 16, 60, 34);
    Koy(k, new Dugme(hesapAc ? "Hesabım var, giriş yap" : "Hesabım yok, hesap aç", Tarz.Duz, (s, e) => { hesapAc = !hesapAc; durum = ""; Yerlestir(); }) { Boy = 14 }, 18, 310, 314, 40); ActiveControl = ad;
  }
  bool hesapAc;
  void KodGoster(string ad, string kod, string baslik = null) {
    using (var f = new Form { Text = "Kurtarma kodu", FormBorderStyle = FormBorderStyle.FixedDialog, ControlBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(400), Gor.P(270)) }) {
      var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z);
      z.Ciz = g => { Gor.Yaz(g, baslik ?? "@" + ad + " hesabı açıldı", Gor.Yazi(20, true), Gor.Mor, R(20, 18, 360, 28)); Gor.Yaz(g, "Şifre unutulursa bu kodla yenisi konur.", Gor.Yazi(14), Gor.Mor, R(20, 54, 360, 22)); Gor.Yaz(g, "Bir yere yaz, bir daha gösterilmez.", Gor.Yazi(14, true), Gor.Mor, R(20, 76, 360, 22)); Gor.Kutu(g, R(20, 112, 360, 62), 14, Gor.Sat); };
      Koy(z, new TextBox { Text = kod, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = Gor.Sat, ForeColor = Gor.Mor, TextAlign = HorizontalAlignment.Center, Font = Gor.Yazi(21, true), AccessibleName = "Kurtarma kodu", TabStop = false }, 28, 129, 344, 30);
      Koy(z, new Dugme("Kopyala", Tarz.Beyaz, (s, e) => { try { Clipboard.SetText("Uçur, @" + ad + " kurtarma kodu: " + kod); ((Control)s).Text = "Kopyalandı"; } catch (Exception) { } }), 20, 200, 174, 46); Koy(z, new Dugme("Yazdım", Tarz.Kirmizi, (s, e) => f.Close()), 206, 200, 174, 46);
      f.ShowDialog(this);
    }
  }
  void Sec(Hesap h) { ben = h; kime = h.ad; girise = false; cihazlarim = new List<Dictionary<string, object>>(); cihazAn = DateTime.MinValue; yap = ""; kayitOrtak = null; tercih = null; okul = okulKodu = ""; durum = ""; kisiler = new List<string>(); ayar.secili = h.ad; ayar.Yaz(); Yerlestir(); Tazele(); }
  static string Boyut(IEnumerable<string> l) { double n = l.Sum(f => { try { return new FileInfo(f).Length; } catch (Exception) { return 0L; } }); return n < 1e6 ? Math.Max(1, Math.Round(n / 1e3)) + " KB" : Math.Round(n / 1e6, 1).ToString(new System.Globalization.CultureInfo("tr-TR")) + " MB"; }
  void Ana() {
    AcceptButton = null; Koy(this, new Dugme("@" + ben.ad, Tarz.Duz, (s, e) => HesabimAc()) { BackColor = Gor.Sari }, 636, 14, 208, 44);
    var sol = Kart(24, 70, 397, 418, g => {
      Gor.Yaz(g, "Gönder", Gor.Yazi(18, true), Gor.Mor, R(20, 18, 200, 28)); Gor.Kutu(g, R(20, 54, 357, 72), 14, Color.White, Color.FromArgb(138, 122, 148), true);
      if (dosya.Count == 0) Gor.Yaz(g, "Dosyayı buraya bırak", Gor.Yazi(15), Gor.Mor, R(58, 69, 170, 42)); else { Gor.Dosya(g, Gor.P(38), Gor.P(72)); Gor.Yaz(g, dosya.Count > 1 ? dosya.Count + " dosya" : Path.GetFileNameWithoutExtension(dosya[0]), Gor.Yazi(15, true), Gor.Mor, R(80, 69, 160, 22)); Gor.Yaz(g, Boyut(dosya), Gor.Yazi(13), Gor.Sol, R(80, 91, 160, 20)); }
      if (kime != ben.ad && yap != "" && OnunPc() == null) { Gor.Yaz(g, okul == "" ? "Okuldakilerin yazıcısı için adına tıkla," : "@" + kime + " bilgisayarında Uçur eski ya da", Gor.Yazi(13), Gor.Uyari, R(20, 272, 357, 18)); Gor.Yaz(g, okul == "" ? "“Okul kodu gir”e bas." : "yazdırma kapatılmış. Uçur’u güncellesin.", Gor.Yazi(13), Gor.Uyari, R(20, 290, 357, 18)); }
      if (durum != "") Gor.Yaz(g, durum, Gor.Yazi(13), Gor.Mor, R(120, 20, 257, 24), StringAlignment.Far);
    });
    Koy(sol, new Dugme(dosya.Count > 0 ? "Değiştir" : "Dosya seç", Tarz.Beyaz, (s, e) => { using (var d = new OpenFileDialog { Multiselect = true, Title = "Uçurulacak dosyayı seç" }) if (d.ShowDialog(this) == DialogResult.OK) Koy(d.FileNames); }) { Enabled = !mesgul }, 258, 69, 105, 42);
    var l = kisiler.ToList(); if (kime != ben.ad) { if (!l.Contains(kime) || l.IndexOf(kime) > 3) { l.Remove(kime); l.Insert(0, kime); } } l = l.Take(4).ToList();
    var ks = new List<Dugme> { new Dugme("Kendime", Tarz.Kisi, (s, e) => Kime(ben.ad)) { Yuz = Hedef() != null && yap == "" && M(Hedef(), "tur") == "telefon" ? "" : "pc", Secili = kime == ben.ad } }; foreach (var a in l) { var b = a; ks.Add(new Dugme(b, Tarz.Kisi, (s, e) => Kime(b)) { Yuz = b, Secili = kime == b }); } ks.Add(new Dugme("Yeni kişi", Tarz.Kisi, (s, e) => YeniKisi()) { Yuz = "+" });
    for (int i = 0; i < ks.Count; i++) { ks[i].Enabled = !mesgul; Koy(sol, ks[i], 20 + i % 2 * 184, 135 + i / 2 * 45, 173, 40); }
    bool kapali = kime != ben.ad && yap != "" && OnunPc() == null;
    {
      if (kime == ben.ad || (yap != "" && !kapali)) { var hd = new Dugme("Nereye: " + HedefAd(Hedefim()) + "   ▾", Tarz.Beyaz, null) { Boy = 14, Enabled = !mesgul }; hd.Click += (s, e) => Asagi(hd, HedefMenu()); Koy(sol, hd, 20, 273, yap == "" ? 357 : 222, 34); }
      if (yap != "" && !kapali) Koy(sol, new Dugme("Yazdırma ayarı", Tarz.Beyaz, (s, e) => YazdirSor()) { Boy = 14, Enabled = !mesgul }, 248, 273, 129, 34);
      { var y = new[] { "", "yazdir", "ikisi" }; for (int i = 0; i < 3; i++) { var b = y[i]; Koy(sol, new Dugme(new[] { "Kaydet", "Yazdır", "İkisi de" }[i], Tarz.Beyaz, (s, e) => { yap = b; durum = ""; Yerlestir(); }) { Boy = 14, Enabled = !mesgul, Secili = yap == b }, 20 + i * 121, 313, 115, 34); } }
    }
    Koy(sol, new Dugme(mesgul ? (yaziyor ? "Yazdırılıyor…" : "Uçuyor…") : kime == ben.ad && yap != "" && Burasi(Hedefim()) ? "Buradan yazdır" : "Uçur", Tarz.Kirmizi, async (s, e) => await Ucur_()) { Enabled = !mesgul && dosya.Count > 0 && !kapali }, 20, 354, 357, 44);
    var sr = Satirlar(); var sag = Kart(439, 70, 397, 418, g => {
      Gor.Yaz(g, "Yeni gelenler", Gor.Yazi(18, true), Gor.Mor, R(20, 18, 300, 28)); if (sr.Count == 0) Gor.Yaz(g, "Henüz dosya yok.", Gor.Yazi(15), Gor.Sol, R(20, 58, 300, 24));
      for (int i = 0; i < sr.Count; i++) { double y = 58 + i * 74, w = sr[i].Bekleyen != null ? 122 : 170; Gor.Kutu(g, R(20, y, 357, 64), 14, Gor.Sat); Gor.Dosya(g, Gor.P(32), Gor.P(y + 14)); Gor.Yaz(g, Path.GetFileNameWithoutExtension(sr[i].Ad), Gor.Yazi(15, true), Gor.Mor, R(74, y + 12, w, 22)); Gor.Yaz(g, sr[i].Alt, Gor.Yazi(13), Gor.Sol, R(74, y + 33, w, 20)); }
      Gor.Yaz(g, "Masaüstündeki Uçur klasöründe.", Gor.Yazi(14), Gor.Mor, R(20, 354, 228, 44));
    });
    for (int i = 0; i < sr.Count; i++) {
      var r = sr[i]; double y = 58 + i * 74 + 10; if (r.Bekleyen != null) { Koy(sag, new Dugme("Kabul et", Tarz.Kirmizi, async (s, e) => await Karar(r.Bekleyen, "kabul")) { Boy = 14, Zemin = Gor.Sat }, 202, y, 84, 44); Koy(sag, new Dugme("Reddet", Tarz.Beyaz, async (s, e) => await Karar(r.Bekleyen, "red")) { Boy = 14, Zemin = Gor.Sat }, 292, y, 76, 44); }
      else { Koy(sag, new Dugme("Yazdır", Tarz.Beyaz, async (s, e) => { ((Control)s).Enabled = false; await Bas(r.Yol, true, r.Ayar, r.Yazici); ((Control)s).Enabled = true; }) { Boy = 14, Zemin = Gor.Sat }, 250, y, 66, 44); Koy(sag, new Dugme("Aç", Tarz.Beyaz, (s, e) => { if (File.Exists(r.Yol)) Ac(r.Yol); else { durum = "Dosya klasörden kaldırılmış."; Yerlestir(); } }) { Boy = 14, Zemin = Gor.Sat }, 321, y, 48, 44); }
    }
    Koy(sag, new Dugme("Klasörü aç", Tarz.Beyaz, (s, e) => KlasorAc()), 262, 354, 115, 44);
  }
  List<Satir> Satirlar() {
    List<Gelen> b; List<Satir> s; var l = new List<Satir>(); if (bekleyen.TryGetValue(ben.ad, out b)) l.AddRange(b.Select(g => new Satir { Ad = g.ad, Alt = "@" + g.kimden + ", ilk kez", Bekleyen = g }));
    if (son.TryGetValue(ben.ad, out s)) l.AddRange(s); return l.Take(3).ToList();
  }
  const string Kayit = @"Software\Microsoft\Windows\CurrentVersion\Run";
  static bool Basliyor() { try { using (var k = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(Kayit)) return k != null && k.GetValue("Ucur") != null; } catch (Exception) { return false; } }
  static void Baslangic(bool ac) { try { using (var k = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(Kayit)) if (ac) k.SetValue("Ucur", "\"" + Application.ExecutablePath + "\" --arka"); else k.DeleteValue("Ucur", false); } catch (Exception) { } }
  // Program başka klasöre taşındıysa açılış kaydı yeni yerini göstersin.
  public static void BaslangicTazele() { if (Basliyor()) Baslangic(true); }

  void Kime(string a) { if (a != kime) yap = ""; kime = a; durum = ""; Yerlestir(); if (a != ben.ad && Onunkiler().Count == 0) { cihazAn = cihazAn == DateTime.MinValue ? cihazAn : DateTime.UtcNow.AddMinutes(-5); Tazele(); } }
  void Koy(string[] l) { hesabim = false; var u = l.Where(File.Exists).ToList(); dosya = u.Where(f => new FileInfo(f).Length <= 49999900).Take(20).ToList(); durum = dosya.Count < u.Count ? "50 MB’tan büyük dosya alınmadı." : u.Count == 0 ? "Klasör gönderilemez." : ""; Yerlestir(); }
  bool YeniKisi(string dugme = "Seç") {
    using (var f = new Form { Text = "Yeni kişi", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(340), Gor.P(400)) }) {
      string u = ""; var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z); z.Ciz = g => { Gor.Yaz(g, "Kullanıcı adı", Gor.Yazi(14), Gor.Mor, R(18, 14, 300, 22)); Gor.Kutu(g, R(18, 40, 304, 46), 12, Color.White, Gor.Cer); Gor.Yaz(g, u, Gor.Yazi(14), Gor.Uyari, R(18, 316, 304, 24)); };
      var t = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), MaxLength = 24, AccessibleName = "Kullanıcı adı" }; Koy(z, t, 32, 52, 276, 24); Dugme d = null;
      d = new Dugme(dugme, Tarz.Kirmizi, async (s, e) => { var a = Sunucu.AdDuzelt(t.Text); if (a == "") return; d.Enabled = false; try { var c = await api.Alici(ben, a); if (c.Count == 0 && a != ben.ad) throw new Hata("cihaz_yok"); kime = a; f.DialogResult = DialogResult.OK; } catch (Exception x) { u = Mesaj(x); d.Enabled = true; z.Invalidate(); } }); Koy(z, d, 18, 344, 304, 44); f.AcceptButton = d;
      // Aynı okul kodunu girenler: harf yazdıkça süzülür, başı tutan önce gelir. Dokununca seçilir.
      var hep = new List<string>(); var satir = new List<Dugme>();
      Action suz = () => {
        foreach (var x in satir) { z.Controls.Remove(x); x.Dispose(); } satir.Clear(); var a = Sunucu.AdDuzelt(t.Text); int y = 96;
        foreach (var ad in hep.Where(x => x.Contains(a)).OrderBy(x => x.StartsWith(a, StringComparison.Ordinal) ? 0 : 1).ThenBy(x => x, StringComparer.Ordinal).Take(4)) { var k = ad; var b = new Dugme(k, Tarz.Kisi, (s, e) => f.BeginInvoke(new Action(() => { t.Text = k; d.PerformClick(); }))) { Yuz = k }; satir.Add(b); Koy(z, b, 18, y, 304, 46); y += 54; }
      };
      t.TextChanged += (s, e) => { u = ""; suz(); z.Invalidate(); };
      f.Shown += async (s, e) => { try { hep = await api.Okuldakiler(ben); if (!f.IsDisposed) suz(); } catch { } };
      if (f.ShowDialog(this) == DialogResult.OK) { durum = ""; Yerlestir(); return true; } return false;
    }
  }
  bool yaziyor;
  // Ortak yazıcıya Office dosyası PDF'e çevrilip gider: oradaki bilgisayar başkasının Office dosyasını açmaz.
  async Task OrtakUcur(Hesap h, string f, Dictionary<string, object> pc) {
    var hedef = new KeyValuePair<string, string>(M(pc, "id"), M(pc, "anahtar")); if (Yazici.Dogrudan(f)) { await api.Gonder(h, h.ad, f, null, "yazdir", tercih, M(pc, "yazici"), hedef); return; }
    var pdf = await Task.Run(() => Ofis.PdfYap(f)); if (pdf == null) throw new Hata("ortak_tur"); var yol = Path.Combine(Path.GetDirectoryName(pdf), Path.GetFileNameWithoutExtension(f) + "-" + Guid.NewGuid().ToString("N").Substring(0, 6) + ".pdf");
    try { File.Move(pdf, yol); await api.Gonder(h, h.ad, yol, null, "yazdir", tercih, M(pc, "yazici"), hedef); } finally { try { File.Delete(yol); } catch (IOException) { } try { File.Delete(pdf); } catch (IOException) { } }
  }
  async Task Ucur_() {
    var h = ben; var k = kime; var l = dosya.ToList(); string y = yap != "" ? yap : null, hid = null; var hd = Hedefim(); int n = 0;
    if (y != null && hd == null) { durum = H["hedef_yok"]; Yerlestir(); return; } if (y != null && l.Any(f => !Yazici.Olur(f))) { durum = "Bu tür dosya yazdırılamaz."; Yerlestir(); return; }
    if (y != null && Burasi(hd)) {
      mesgul = yaziyor = true; durum = ""; Yerlestir(); string not_ = "Yazıcıya gitti.";
      foreach (var f in l) {
        if (y == "ikisi") try { Directory.CreateDirectory(Ayar.Uc); File.Copy(f, Dosyalar.BosYol(Ayar.Uc, Path.GetFileName(f))); } catch (Exception e) { Trace.WriteLine(e); not_ = "Klasöre kaydedilemedi."; break; }
        if (!await Bas(f, false, tercih, null)) { not_ = sonYazdirma; break; } if (sonYazdirma != "") not_ = sonYazdirma; dosya.Remove(f);
      }
      durum = not_; if (dosya.Count == 0) yap = ""; mesgul = yaziyor = false; Yerlestir(); Tazele(); return;
    }
    // Cihaz listesi daha gelmediyse de kayıtlı seçim geçerlidir.
    if (hd != null) hid = M(hd, "id"); else if (k == h.ad && cihazAn == DateTime.MinValue) ayar.hedef.TryGetValue(h.ad, out hid); mesgul = true; durum = ""; Yerlestir();
    try { foreach (var f in l) { if (Ortak(hd)) { if (y != "yazdir") await api.Gonder(h, M(hd, "kimin"), f, M(hd, "id")); if (y != null) await OrtakUcur(h, f, hd); } else await api.Gonder(h, k, f, hid, y, y == null ? null : tercih, y == null ? null : M(hd, "yazici")); n++; dosya.Remove(f); } durum = Ortak(hd) && y != "yazdir" && !true.Equals(hd["dost"]) ? "Uçtu, orada Kabul et’e basılmalı." : hid != null ? (hd == null ? "Uçtu, seçtiğin cihaza iniyor." : y != null ? "Uçtu, " + M(hd, "ad") + " yazdıracak." : "Uçtu: " + M(hd, "ad")) : k == h.ad ? "Uçtu, cihazlarına iniyor." : "Uçtu: @" + k; kime = h.ad; yap = ""; kayitOrtak = null; } catch (Exception e) { durum = Mesaj(e); if (e is Hata && ((Hata)e).Kod == "giris_gerekli") girise = true; }
    mesgul = false; Yerlestir(); Tazele();
  }
  async Task Karar(Gelen g, string k) { var h = ben; try { await api.Karar(h, g.kimden, k); bekleyen[h.ad].RemoveAll(x => x.kimden == g.kimden); durum = ""; } catch (Exception e) { durum = Mesaj(e); } Yerlestir(); Tazele(); }
  async Task<bool> Bas(string yol, bool soyle, Tercih t, string telefondan) { basiyor = true; try { var y = ayar.yazici; sonYazdirma = await Task.Run(() => Yazici.Yazdir(yol, y, t, telefondan)); if (soyle) { durum = sonYazdirma == "" ? "Yazıcıya gitti." : sonYazdirma; Yerlestir(); } return true; } catch (Exception e) { var m = e is Hata ? Mesaj(e) : H["yazdirilamadi"]; if (soyle) { durum = m; Yerlestir(); } else sonYazdirma = m; return false; } finally { basiyor = false; } }
  string sonYazdirma = ""; bool basiyor;
  bool yeniSurum, hazir;
  // Yeni sürüm kendiliğinden iner. Pencere gizliyken ve iş yokken geçilir; açık pencere kapatılmaz.
  async void SurumBak() {
    while (!cik) {
      if (!hazir) { var s = await Guncelle.Bak(); if (cik) return; if (s == Guncelle.Sonuc.Hazir) { hazir = true; yeniSurum = false; if (!mesgul && !girise) Yerlestir(); } else if (s != Guncelle.Sonuc.Yok && !yeniSurum) { yeniSurum = true; if (!mesgul && !girise) Yerlestir(); Balon("Uçur’un yeni sürümü var", s == Guncelle.Sonuc.Inmedi ? "Bu ağdan inmedi. Başka bir ağda kendiliğinden iner." : "Buraya yazılamadı. Uçur’u açıp Yeni sürümü indir’e bas.", null); } }
      await Task.Delay(TimeSpan.FromHours(3));
    }
  }
  bool YenidenAc(bool iste = false) {
    if (!hazir || tanitim || mesgul || tazeleniyor || basiyor || girise || (Visible && !iste) || ben == null) return false;
    try { Process.Start(new ProcessStartInfo(Guncelle.Exe, "--guncel" + (iste ? "" : " --arka")) { UseShellExecute = false }); } catch (Exception e) { Trace.WriteLine(e); return false; }
    cik = true; Close(); return true;
  }
  // Yazıcılar değiştikçe sunucuya bildirilir, telefon oradan seçtirir.
  readonly Dictionary<string, string> bildirilen = new Dictionary<string, string>();
  async void YazicilariBildir() {
    var l = new List<YaziciBilgi>(); string iz = "";
    for (int tur = 0; !cik; tur++) {
      if (tur % 30 == 0) { yazicilarim = l = await Task.Run(() => Yazici.Bilgi()); iz = string.Join("|", l.Select(y => y.ad + y.renk + y.arkali + y.a3)); }
      foreach (var h in ayar.hesaplar.ToList()) { string e; if (bildirilen.TryGetValue(h.cihaz, out e) && e == iz) continue; try { await api.Yazicilar(h, l); bildirilen[h.cihaz] = iz; } catch (Exception x) { Trace.WriteLine(x); } }
      await Task.Delay(TimeSpan.FromMinutes(1));
    }
  }

  async void Tazele() {
    if (tazeleniyor) return; tazeleniyor = true;
    try {
      foreach (var h in ayar.hesaplar.ToList()) {
        try {
          if (h == ben) { var k = await api.Kisiler(h); if (!k.SequenceEqual(kisiler) && h == ben) { kisiler = k; if (!mesgul && !girise) Yerlestir(); } }
          if (h == ben && (DateTime.UtcNow - cihazAn).TotalSeconds > 55) await CihazBak(h);
          var l = await api.Gelenler(h); List<Gelen> eski; bekleyen.TryGetValue(h.ad, out eski); var bk = l.Where(g => !g.onay && !g.bozuk).ToList();
          if (!bk.Select(g => g.id).SequenceEqual((eski ?? new List<Gelen>()).Select(g => g.id))) { var yeni = bk.FirstOrDefault(g => eski == null || eski.All(x => x.id != g.id)); bekleyen[h.ad] = bk; if (yeni != null) Balon("@" + yeni.kimden + " sana dosya gönderdi", "İlk kez gönderiyor. Kabul etmek için tıkla.", null, true); if (h == ben && !mesgul && !girise) Yerlestir(); }
          foreach (var g in l.Where(x => x.onay && !x.bozuk && !biten.Contains(x.id)).Reverse()) { int d; hatali.TryGetValue(g.id, out d); if (d >= 5) continue; try { await Al(h, g); } catch (Hata e) { if (e.Kod == "baglanti" || e.Kod == "giris_gerekli") throw; hatali[g.id] = d + 1; } }
          if (h == ben && durum == H["baglanti"]) { durum = ""; if (!mesgul && !girise) Yerlestir(); }
        } catch (Hata e) {
          if (h != ben || mesgul || girise) continue;
          if (e.Kod == "giris_gerekli" || e.Kod == "cihaz_yok") { durum = H["giris_gerekli"]; girise = true; Yerlestir(); Balon("Uçur", "Oturumun kapanmış. Dosya inmesi için yeniden gir.", null); } else if (durum != Mesaj(e)) { durum = Mesaj(e); Yerlestir(); }
        }
      }
    } catch (Exception e) { Trace.WriteLine(e); } finally { tazeleniyor = false; }
  }
  // Önce diske yazılır, sonra "aldım" denir: yarıda kalırsa dosya sunucuda durur. Yazdırma yalnızca kişinin kendi gönderdiğinde yapılır.
  // Ortak yazıcı işi: yalnızca basılır, dosya bu bilgisayarda kalmaz, adı da ekranda görünmez. Basılamazsa sonra yeniden denenir.
  async Task OrtakBas(Hesap h, Gelen g) {
    if (g.yap != "yazdir" || !(Yazici.Dogrudan(g.ad) || (g.dost && Yazici.Olur(g.ad)))) { biten.Add(g.id); await api.Alindi(h, g); return; }
    var veri = await api.Indir(h, g); string yol; try { yol = Dosyalar.BosYol(Path.Combine(Ayar.Klasor, "yazdir"), Dosyalar.Temiz(g.ad)); File.WriteAllBytes(yol, veri); Dosyalar.Isaretle(yol); } catch (IOException) { throw new Hata("disk"); } catch (UnauthorizedAccessException) { throw new Hata("disk"); }
    bool sayfa = false, oldu = false; basiyor = true;
    try { var y = ayar.yazici; await Task.Run(() => Yazici.Yazdir(yol, y, g.ayar, string.IsNullOrEmpty(g.yazici) ? null : g.yazici, 200)); oldu = true; } catch (Exception e) { Trace.WriteLine(e); sayfa = e is Hata && ((Hata)e).Kod == "cok_sayfa"; } finally { basiyor = false; try { File.Delete(yol); } catch (IOException) { } }
    int d; hatali.TryGetValue(g.id, out d); if (!oldu && !sayfa && d < 4) throw new Hata("yazdirilamadi");
    biten.Add(g.id); await api.Alindi(h, g); Balon(oldu ? "@" + g.kimden + " yazdırdı" : "@" + g.kimden + " yazdıramadı", oldu ? "Kâğıt yazıcıda." : sayfa ? H["cok_sayfa"] : "Yazıcıyı denetle.", null, true);
  }
  async Task Al(Hesap h, Gelen g) {
    if (g.ortak) { await OrtakBas(h, g); return; }
    var veri = await api.Indir(h, g); bool yaz = g.kendim && (g.yap == "yazdir" || g.yap == "ikisi"), tut = !(yaz && g.yap == "yazdir"); var ad = Dosyalar.Temiz(g.ad); string yol;
    try { yol = Dosyalar.BosYol(tut ? Ayar.Uc : Path.Combine(Ayar.Klasor, "yazdir"), ad); File.WriteAllBytes(yol, veri); if (!g.kendim) Dosyalar.Isaretle(yol); } catch (IOException) { throw new Hata("disk"); } catch (UnauthorizedAccessException) { throw new Hata("disk"); }
    biten.Add(g.id); await api.Alindi(h, g); var kim = g.kendim ? (g.cihaz == null ? "Kendinden" : g.cihaz) : "@" + g.kimden; string ek = "";
    if (yaz) { if (await Bas(yol, false, g.ayar, g.yazici)) { ek = ", yazdırıldı"; if (!tut) { if (Yazici.Dogrudan(yol)) try { File.Delete(yol); } catch (IOException) { } Temizle(); } } else { ek = ", yazdırılamadı"; if (!tut) { var y = Dosyalar.BosYol(Ayar.Uc, ad); File.Move(yol, y); yol = y; tut = true; } } }
    if (tut) { List<Satir> s; if (!son.TryGetValue(h.ad, out s)) son[h.ad] = s = new List<Satir>(); s.Insert(0, new Satir { Ad = Path.GetFileName(yol), Alt = kim + ", " + DateTime.Now.ToString("HH.mm") + ek, Yol = yol, Ayar = g.kendim ? g.ayar : null, Yazici = g.kendim ? g.yazici : null }); if (s.Count > 3) s.RemoveAt(3); }
    Balon(ek == ", yazdırıldı" ? "Yazıcıya gitti" : ek != "" ? "Yazdırılamadı, klasöre kaydedildi" : "Dosya indi", Path.GetFileName(yol) + (ek != "" && sonYazdirma != "" ? "\n" + sonYazdirma : ""), tut ? yol : null, true); if (h == ben && !mesgul && !girise) Yerlestir();
  }
}

static class Program {
  [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
  [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)] static extern IntPtr LoadLibraryW(string y);
  static void PdfKur() { try { var y = Path.Combine(Ayar.Klasor, "pdfium-1", "pdfium.dll"); using (var z = new GZipStream(new MemoryStream(Gor.Kaynak("pdfium.gz")), CompressionMode.Decompress)) using (var m = new MemoryStream()) { z.CopyTo(m); if (!File.Exists(y) || new FileInfo(y).Length != m.Length) { Directory.CreateDirectory(Path.GetDirectoryName(y)); File.WriteAllBytes(y, m.ToArray()); } } LoadLibraryW(y); } catch (Exception e) { Trace.WriteLine(e); } }
  // Açılışta bir şey ters giderse sessizce kapanmaz: nedeni ekrana ve hata.txt dosyasına yazar.
  [STAThread] static void Main(string[] a) {
    AppDomain.CurrentDomain.UnhandledException += (s, e) => Soyle(e.ExceptionObject);
    try { Baslat(a); } catch (Exception e) { Soyle(e); }
  }
  static bool soylendi;
  static void Soyle(object e) {
    if (soylendi) return; soylendi = true; string net = "?"; try { using (var k = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full")) net = k.GetValue("Version") + " / " + k.GetValue("Release"); } catch (Exception) { }
    var m = "Uçur 1.15\nWindows: " + Environment.OSVersion.Version + (Environment.Is64BitOperatingSystem ? " 64 bit" : " 32 bit") + "\n.NET: " + net + "\n\n" + e; if (m.Length > 1500) m = m.Substring(0, 1500);
    try { Directory.CreateDirectory(Ayar.Klasor); File.WriteAllText(Path.Combine(Ayar.Klasor, "hata.txt"), m); } catch (Exception) { }
    MessageBox.Show("Uçur açılamadı. Bu pencerenin görüntüsünü alıp gönder.\n\n" + m, "Uçur", MessageBoxButtons.OK, MessageBoxIcon.Error);
  }
  [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
  static void Baslat(string[] a) {
    // Eski .NET sürümlerinde güvenli bağlantı kendiliğinden açılmıyor.
    if ((int)System.Net.ServicePointManager.SecurityProtocol != 0) System.Net.ServicePointManager.SecurityProtocol |= System.Net.SecurityProtocolType.Tls12;
    if (a.Contains("--guncel")) { for (int i = 0; i < 60; i++) { bool y; using (new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\UcurAc", out y)) if (y) break; Thread.Sleep(250); } }
    bool ilk, bos; using (var ac = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\UcurAc", out ilk)) using (var tamam = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\UcurAcildi", out bos)) {
      if (!ilk) { ac.Set(); if (!tamam.WaitOne(5000)) MessageBox.Show("Uçur zaten açık ama yanıt vermiyor.\n\nCtrl + Shift + Esc ile Görev Yöneticisi’ni aç, Uçur’u bul, Görevi sonlandır de. Sonra yeniden çift tıkla.", "Uçur"); return; }
      try { SetProcessDPIAware(); } catch (Exception) { } Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false); Gor.Kur(); PdfKur(); Pencere.BaslangicTazele(); Guncelle.Temizle();
      var p = new Pencere(a.Contains("--arka")); var b = ThreadPool.RegisterWaitForSingleObject(ac, (s, t) => { try { p.BeginInvoke((Action)(() => { p.Goster(); tamam.Set(); })); } catch (InvalidOperationException) { } }, null, -1, false);
      Application.Run(p); b.Unregister(null);
    }
  }
}
}
