// Sormadan yazdırma. PDF pdfium ile, resim doğrudan; Word, Excel gibi dosyalar bilgisayardaki kendi programıyla basılır.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;

namespace Ucur {
public static class Pdf {
  const string K = "pdfium"; public static readonly object Kilit = new object(); static bool acik;
  [DllImport(K)] static extern void FPDF_InitLibrary();
  [DllImport(K)] static extern IntPtr FPDF_LoadMemDocument(IntPtr v, int n, string sifre);
  [DllImport(K)] static extern void FPDF_CloseDocument(IntPtr d);
  [DllImport(K)] static extern int FPDF_GetPageCount(IntPtr d);
  [DllImport(K)] static extern IntPtr FPDF_LoadPage(IntPtr d, int i);
  [DllImport(K)] static extern void FPDF_ClosePage(IntPtr p);
  [DllImport(K)] static extern float FPDF_GetPageWidthF(IntPtr p);
  [DllImport(K)] static extern float FPDF_GetPageHeightF(IntPtr p);
  [DllImport(K)] static extern IntPtr FPDFBitmap_CreateEx(int w, int h, int bicim, IntPtr ilk, int satir);
  [DllImport(K)] static extern int FPDFBitmap_FillRect(IntPtr b, int x, int y, int w, int h, uint renk);
  [DllImport(K)] static extern void FPDFBitmap_Destroy(IntPtr b);
  [DllImport(K)] static extern void FPDF_RenderPageBitmap(IntPtr b, IntPtr p, int x, int y, int w, int h, int don, int bayrak);
  public class Belge : IDisposable {
    GCHandle t; IntPtr d; public readonly int Sayfa;
    public Belge(byte[] v) { lock (Kilit) { if (!acik) { FPDF_InitLibrary(); acik = true; } t = GCHandle.Alloc(v, GCHandleType.Pinned); d = FPDF_LoadMemDocument(t.AddrOfPinnedObject(), v.Length, null); if (d == IntPtr.Zero) { t.Free(); throw new Hata("yazdirilamadi"); } Sayfa = FPDF_GetPageCount(d); } }
    public SizeF Boy(int i) { lock (Kilit) { var p = FPDF_LoadPage(d, i); if (p == IntPtr.Zero) return new SizeF(595, 842); var s = new SizeF(FPDF_GetPageWidthF(p), FPDF_GetPageHeightF(p)); FPDF_ClosePage(p); return s; } }
    public Bitmap Ciz(int i, int dpi) {
      var s = Boy(i); double o = dpi / 72.0, sinir = Math.Sqrt(40e6 / Math.Max(1, s.Width * o * s.Height * o)); if (sinir < 1) o *= sinir;
      int w = Math.Max(1, (int)Math.Round(s.Width * o)), h = Math.Max(1, (int)Math.Round(s.Height * o)); var b = new Bitmap(w, h, PixelFormat.Format32bppRgb);
      var k = b.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppRgb);
      try { lock (Kilit) { var p = FPDF_LoadPage(d, i); var r = FPDFBitmap_CreateEx(w, h, 3, k.Scan0, k.Stride); FPDFBitmap_FillRect(r, 0, 0, w, h, 0xFFFFFFFF); if (p != IntPtr.Zero) { FPDF_RenderPageBitmap(r, p, 0, 0, w, h, 0, 0x01 | 0x800); FPDF_ClosePage(p); } FPDFBitmap_Destroy(r); } } finally { b.UnlockBits(k); }
      return b;
    }
    public void Dispose() { lock (Kilit) { if (d != IntPtr.Zero) { FPDF_CloseDocument(d); d = IntPtr.Zero; t.Free(); } } }
  }
}
public class YaziciBilgi { public string ad; public bool renk, arkali, a3; }
public static class Yazici {
  static readonly string[] Resim = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" };
  // Kâğıtsız "yazıcılar" dosya adı sormak için pencere açar; onlara kendiliğinden gönderilmez.
  public static bool Sanal(string ad) { return new[] { "Print to PDF", "XPS", "OneNote", "Fax", "Faks" }.Any(x => ad.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0); }
  public static string Secili(string istenen) { var l = Liste(); if (istenen != null && l.Contains(istenen)) return istenen; var v = new PrinterSettings(); return v.IsValid ? v.PrinterName : null; }
  public static List<string> Liste() { try { return PrinterSettings.InstalledPrinters.Cast<string>().ToList(); } catch (Exception) { return new List<string>(); } }
  // Telefonda seçilebilsin diye kâğıda basan yazıcılar ve yapabildikleri. Ağ yazıcısı geç yanıt verebilir, arka planda çağrılır.
  public static List<YaziciBilgi> Bilgi() {
    var l = new List<YaziciBilgi>();
    foreach (var a in Liste().Where(x => !Sanal(x) && x.Length <= 200).Take(20)) { var y = new YaziciBilgi { ad = a }; try { var p = new PrinterSettings { PrinterName = a }; y.renk = p.SupportsColor; y.arkali = p.CanDuplex; y.a3 = p.PaperSizes.Cast<PaperSize>().Any(k => k.Kind == PaperKind.A3 || (Math.Abs(k.Width - 1169) <= 6 && Math.Abs(k.Height - 1654) <= 6)); } catch (Exception) { /* yanıt vermeyen yazıcı yine listede dursun */ } l.Add(y); }
    return l;
  }
  // Sayfayı basılabilir alana sığdırır; küçük sayfayı büyütmez. Birim: inçin yüzde biri.
  public static RectangleF Yerlesim(SizeF alan, SizeF sayfa, bool buyut) { float o = Math.Min(alan.Width / sayfa.Width, alan.Height / sayfa.Height); if (!buyut) o = Math.Min(1, o); float w = sayfa.Width * o, h = sayfa.Height * o; return new RectangleF((alan.Width - w) / 2, (alan.Height - h) / 2, w, h); }
  public static bool Olur(string yol) { return Dogrudan(yol) || Ofis.Olur(Path.GetExtension(yol).ToLowerInvariant()); }
  public static bool Dogrudan(string yol) { var u = Path.GetExtension(yol).ToLowerInvariant(); return u == ".pdf" || Resim.Contains(u); }
  // Tercihi yazıcıya uygular; yazıcının yapamadıklarını yazıyla döndürür.
  static string Uygula(PrintDocument d, Tercih t, bool yatay) {
    if (t == null) return ""; var p = d.PrinterSettings; var yok = new List<string>(); var tur = t.a3 ? PaperKind.A3 : PaperKind.A4;
    var boylar = p.PaperSizes.Cast<PaperSize>().ToList(); int en = t.a3 ? 1169 : 827, uzun = t.a3 ? 1654 : 1169;
    // Türü bildirmeyen sürücülerde kâğıt ölçüsünden bulunur.
    var k = boylar.FirstOrDefault(x => x.Kind == tur) ?? boylar.FirstOrDefault(x => Math.Abs(x.Width - en) <= 6 && Math.Abs(x.Height - uzun) <= 6); if (k != null) d.DefaultPageSettings.PaperSize = k; else yok.Add(t.a3 ? "A3" : "A4");
    if (t.renk && !p.SupportsColor) yok.Add("renkli"); else d.DefaultPageSettings.Color = t.renk;
    if (!t.arkali) p.Duplex = Duplex.Simplex; else if (p.CanDuplex) p.Duplex = yatay ? Duplex.Horizontal : Duplex.Vertical; else yok.Add("arkalı önlü");
    if (t.adet > 1) { if (p.MaximumCopies >= t.adet) { p.Copies = (short)t.adet; p.Collate = true; } }
    return yok.Count == 0 ? "" : "Yazıcı şunu yapamadı: " + string.Join(", ", yok) + ".";
  }
  static readonly ColorMatrix Gri = new ColorMatrix(new[] { new[] { .299f, .299f, .299f, 0, 0 }, new[] { .587f, .587f, .587f, 0, 0 }, new[] { .114f, .114f, .114f, 0, 0 }, new[] { 0f, 0, 0, 1, 0 }, new[] { 0f, 0, 0, 0, 1 } });
  static string Bas(string yazici, string ad, int n, Func<int, SizeF> boy, Func<int, int, Bitmap> ciz, bool buyut, Tercih t) {
    using (var d = new PrintDocument()) {
      d.PrinterSettings.PrinterName = yazici; if (!d.PrinterSettings.IsValid) throw new Hata("yazici_yok");
      d.DocumentName = ad; d.PrintController = new StandardPrintController(); int i = 0; var b0 = boy(0); var not = Uygula(d, t, b0.Width > b0.Height); buyut |= t != null && t.a3;
      d.QueryPageSettings += (s, e) => { var b = boy(i); e.PageSettings.Landscape = b.Width > b.Height; };
      d.PrintPage += (s, e) => {
        var a = e.PageSettings.PrintableArea; var alan = e.PageSettings.Landscape ? new SizeF(a.Height, a.Width) : new SizeF(a.Width, a.Height); if (alan.Width < 100 || alan.Height < 100) alan = new SizeF(e.PageBounds.Width, e.PageBounds.Height); /* bazı sürücüler alanı bildirmez */ int dpi = Math.Max(150, Math.Min(300, (int)e.Graphics.DpiX));
        using (var r = ciz(i, dpi)) { e.Graphics.PageUnit = GraphicsUnit.Display; e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; var h = Yerlesim(alan, boy(i), buyut);
          // Bazı sürücüler renk ayarını dinlemez; siyah beyazda sayfa zaten gri çizilir.
          if (t != null && !t.renk) using (var q = new ImageAttributes()) { q.SetColorMatrix(Gri); e.Graphics.DrawImage(r, new[] { h.Location, new PointF(h.Right, h.Top), new PointF(h.Left, h.Bottom) }, new RectangleF(0, 0, r.Width, r.Height), GraphicsUnit.Pixel, q); } else e.Graphics.DrawImage(r, h);
        }
        e.HasMorePages = ++i < n;
      };
      int kez = t != null && d.PrinterSettings.Copies < t.adet ? t.adet : 1; for (int k = 0; k < kez; k++) { i = 0; d.Print(); } return not; // adet bilmeyen yazıcıya art arda gönderilir
    }
  }
  static string PdfBas(string y, string ad, string yol, Tercih t, int sinir) { using (var b = new Pdf.Belge(File.ReadAllBytes(yol))) if (sinir > 0 && (long)b.Sayfa * (t == null ? 1 : t.adet) > sinir) throw new Hata("cok_sayfa"); else return Bas(y, ad, b.Sayfa, i => { var s = b.Boy(i); return new SizeF(s.Width / 72 * 100, s.Height / 72 * 100); }, b.Ciz, false, t); }
  public static string Yazdir(string yol, string istenen, Tercih t = null, string telefondan = null, int sinir = 0) {
    // Telefonda seçilen yazıcı yoksa başka yazıcıya basılmaz: kâğıt yanlış odadan çıkmasın.
    if (telefondan != null && !Liste().Contains(telefondan)) throw new Hata("yazici_degismis");
    var y = telefondan ?? Secili(istenen); if (y == null) throw new Hata("yazici_yok"); if (Sanal(y)) throw new Hata("yazici_sanal");
    var uz = Path.GetExtension(yol).ToLowerInvariant(); var ad = Path.GetFileName(yol);
    if (uz == ".pdf") return PdfBas(y, ad, yol, t, sinir);
    if (Resim.Contains(uz)) {
      using (var m = new MemoryStream(File.ReadAllBytes(yol))) using (var r = new Bitmap(m)) {
        if (r.PropertyIdList.Contains(0x112)) { var o = r.GetPropertyItem(0x112).Value[0]; if (o == 3) r.RotateFlip(RotateFlipType.Rotate180FlipNone); else if (o == 6) r.RotateFlip(RotateFlipType.Rotate90FlipNone); else if (o == 8) r.RotateFlip(RotateFlipType.Rotate270FlipNone); }
        return Bas(y, ad, 1, i => new SizeF(r.Width, r.Height), (i, d) => new Bitmap(r), true, t);
      }
    }
    // Word, Excel ve PowerPoint önce PDF'e çevrilir, böylece tercihler onlarda da geçer. Çevrilemezse dosyanın kendi programı basar.
    if (!Ofis.Olur(uz)) throw new Hata("tur_yazdirilmaz");
    var pdf = Ofis.PdfYap(yol); if (pdf != null) { try { return PdfBas(y, ad, pdf, t, sinir); } finally { try { File.Delete(pdf); } catch (IOException) { } } }
    if (sinir > 0) throw new Hata("program_yok"); // başkasının dosyası bilinmeyen bir programa açtırılmaz
    var p = new ProcessStartInfo(yol); var f = p.Verbs.Select(v => v.ToLowerInvariant()).ToList(); bool varsayilan = y == new PrinterSettings().PrinterName;
    if (!varsayilan && f.Contains("printto")) { p.Verb = "printto"; p.Arguments = "\"" + y + "\""; } else if (varsayilan && f.Contains("print")) p.Verb = "print"; else throw new Hata("program_yok");
    p.UseShellExecute = true; p.CreateNoWindow = true; p.WindowStyle = ProcessWindowStyle.Hidden; try { Process.Start(p); } catch (System.ComponentModel.Win32Exception) { throw new Hata("program_yok"); }
    return t == null ? "" : "Tercih uygulanamadı, dosyanın kendi programının ayarıyla basıldı.";
  }
}
// Office (yoksa LibreOffice) ile PDF'e çevirme. Makrolar kapalı, dosya salt okunur açılır; şifreli dosya pencere açmadan hata verir.
public static class Ofis {
  static readonly string[] Kelime = { ".doc", ".docx", ".rtf", ".odt", ".txt" }, Tablo = { ".xls", ".xlsx", ".ods", ".csv" }, Sunu = { ".ppt", ".pptx", ".odp" };
  public static bool Olur(string uz) { return Kelime.Contains(uz) || Tablo.Contains(uz) || Sunu.Contains(uz); }
  public static string PdfYap(string yol) {
    var klasor = Path.Combine(Path.GetTempPath(), "ucur-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(klasor); var ic = Path.Combine(klasor, "belge.pdf"); var son = klasor + ".pdf";
    try {
      bool bitti = false; Exception h = null; var is_ = new System.Threading.Thread(() => { try { Office(yol, ic, Path.GetExtension(yol).ToLowerInvariant()); } catch (Exception e) { h = e; } bitti = true; }) { IsBackground = true }; is_.SetApartmentState(System.Threading.ApartmentState.STA); is_.Start(); is_.Join(120000);
      if (!bitti) throw new Hata("ofis_takildi"); if (h != null) Trace.WriteLine(h);
      if (!Dolu(ic)) Libre(yol, klasor, ic);
      if (!Dolu(ic)) return null; File.Move(ic, son); return son;
    } finally { try { Directory.Delete(klasor, true); } catch (Exception) { } }
  }
  static bool Dolu(string f) { return File.Exists(f) && new FileInfo(f).Length > 0; }
  static void Office(string yol, string pdf, string uz) {
    var ad = Kelime.Contains(uz) ? "Word.Application" : Tablo.Contains(uz) ? "Excel.Application" : "PowerPoint.Application"; Type tur = null; try { tur = Type.GetTypeFromProgID(ad); } catch (Exception) { } if (tur == null) return;
    dynamic u = Activator.CreateInstance(tur); object yok = Type.Missing; bool kapat = true;
    try {
      try { u.AutomationSecurity = 3; } catch (Exception) { }
      if (ad[0] == 'W') { u.Visible = false; u.DisplayAlerts = 0; dynamic b = u.Documents.Open(yol, false, true, false, "ucur"); try { b.ExportAsFixedFormat(pdf, 17); } finally { b.Close(0); } }
      else if (ad[0] == 'E') { u.Visible = false; u.DisplayAlerts = false; dynamic b = u.Workbooks.Open(yol, 0, true, yok, "ucur"); try { b.ExportAsFixedFormat(0, pdf); } finally { b.Close(false); } }
      else { kapat = u.Presentations.Count == 0; /* PowerPoint tek kopya çalışır: açık sunu varsa kapatılmaz */ dynamic b = u.Presentations.Open(yol, -1, 0, 0); try { b.SaveAs(pdf, 32); } finally { b.Close(); } }
    } finally { try { if (kapat) { if (ad[0] == 'W') u.Quit(0); else u.Quit(); } } catch (Exception) { } try { Marshal.FinalReleaseComObject(u); } catch (Exception) { } }
  }
  static void Libre(string yol, string klasor, string pdf) {
    var p = new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86 }.Select(k => Path.Combine(Environment.GetFolderPath(k), "LibreOffice", "program", "soffice.exe")).Concat(new[] { "/usr/bin/soffice" }).FirstOrDefault(File.Exists); if (p == null) return;
    var kopya = Path.Combine(klasor, "belge" + Path.GetExtension(yol)); File.Copy(yol, kopya);
    using (var c = Process.Start(new ProcessStartInfo(p, "-env:UserInstallation=" + new Uri(Path.Combine(klasor, "profil")).AbsoluteUri + " --headless --norestore --convert-to pdf --outdir \"" + klasor + "\" \"" + kopya + "\"") { UseShellExecute = false, CreateNoWindow = true })) if (!c.WaitForExit(120000)) { try { c.Kill(); } catch (Exception) { } }
  }
}
}
