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
public static class Yazici {
  static readonly string[] Resim = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".tif", ".tiff" };
  // Kâğıtsız "yazıcılar" dosya adı sormak için pencere açar; onlara kendiliğinden gönderilmez.
  public static bool Sanal(string ad) { return new[] { "Print to PDF", "XPS", "OneNote", "Fax", "Faks" }.Any(x => ad.IndexOf(x, StringComparison.OrdinalIgnoreCase) >= 0); }
  public static string Secili(string istenen) { var l = Liste(); if (istenen != null && l.Contains(istenen)) return istenen; var v = new PrinterSettings(); return v.IsValid ? v.PrinterName : null; }
  public static List<string> Liste() { try { return PrinterSettings.InstalledPrinters.Cast<string>().ToList(); } catch (Exception) { return new List<string>(); } }
  // Sayfayı basılabilir alana sığdırır; küçük sayfayı büyütmez. Birim: inçin yüzde biri.
  public static RectangleF Yerlesim(SizeF alan, SizeF sayfa, bool buyut) { float o = Math.Min(alan.Width / sayfa.Width, alan.Height / sayfa.Height); if (!buyut) o = Math.Min(1, o); float w = sayfa.Width * o, h = sayfa.Height * o; return new RectangleF((alan.Width - w) / 2, (alan.Height - h) / 2, w, h); }
  public static bool Dogrudan(string yol) { var u = Path.GetExtension(yol).ToLowerInvariant(); return u == ".pdf" || Resim.Contains(u); }
  static void Bas(string yazici, string ad, int n, Func<int, SizeF> boy, Func<int, int, Bitmap> ciz, bool buyut) {
    using (var d = new PrintDocument()) {
      d.PrinterSettings.PrinterName = yazici; if (!d.PrinterSettings.IsValid) throw new Hata("yazici_yok");
      d.DocumentName = ad; d.PrintController = new StandardPrintController(); int i = 0;
      d.QueryPageSettings += (s, e) => { var b = boy(i); e.PageSettings.Landscape = b.Width > b.Height; };
      d.PrintPage += (s, e) => {
        var a = e.PageSettings.PrintableArea; var alan = e.PageSettings.Landscape ? new SizeF(a.Height, a.Width) : new SizeF(a.Width, a.Height); if (alan.Width < 100 || alan.Height < 100) alan = new SizeF(e.PageBounds.Width, e.PageBounds.Height); /* bazı sürücüler alanı bildirmez */ int dpi = Math.Max(150, Math.Min(300, (int)e.Graphics.DpiX));
        using (var r = ciz(i, dpi)) { e.Graphics.PageUnit = GraphicsUnit.Display; e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic; e.Graphics.DrawImage(r, Yerlesim(alan, boy(i), buyut)); }
        e.HasMorePages = ++i < n;
      };
      d.Print();
    }
  }
  public static void Yazdir(string yol, string istenen) {
    var y = Secili(istenen); if (y == null) throw new Hata("yazici_yok"); if (Sanal(y)) throw new Hata("yazici_sanal");
    var uz = Path.GetExtension(yol).ToLowerInvariant(); var ad = Path.GetFileName(yol);
    if (uz == ".pdf") { using (var b = new Pdf.Belge(File.ReadAllBytes(yol))) Bas(y, ad, b.Sayfa, i => { var s = b.Boy(i); return new SizeF(s.Width / 72 * 100, s.Height / 72 * 100); }, b.Ciz, false); return; }
    if (Resim.Contains(uz)) {
      using (var m = new MemoryStream(File.ReadAllBytes(yol))) using (var r = new Bitmap(m)) {
        if (r.PropertyIdList.Contains(0x112)) { var o = r.GetPropertyItem(0x112).Value[0]; if (o == 3) r.RotateFlip(RotateFlipType.Rotate180FlipNone); else if (o == 6) r.RotateFlip(RotateFlipType.Rotate90FlipNone); else if (o == 8) r.RotateFlip(RotateFlipType.Rotate270FlipNone); }
        Bas(y, ad, 1, i => new SizeF(r.Width, r.Height), (i, d) => new Bitmap(r), true);
      }
      return;
    }
    // Yalnızca belge türleri kabuğa verilir; betik ya da program asla.
    if (!new[] { ".doc", ".docx", ".rtf", ".odt", ".xls", ".xlsx", ".ods", ".ppt", ".pptx", ".odp", ".txt" }.Contains(uz)) throw new Hata("tur_yazdirilmaz");
    var p = new ProcessStartInfo(yol); var f = p.Verbs.Select(v => v.ToLowerInvariant()).ToList(); bool varsayilan = y == new PrinterSettings().PrinterName;
    if (!varsayilan && f.Contains("printto")) { p.Verb = "printto"; p.Arguments = "\"" + y + "\""; } else if (varsayilan && f.Contains("print")) p.Verb = "print"; else throw new Hata("program_yok");
    p.UseShellExecute = true; p.CreateNoWindow = true; p.WindowStyle = ProcessWindowStyle.Hidden; try { Process.Start(p); } catch (System.ComponentModel.Win32Exception) { throw new Hata("program_yok"); }
  }
}
}
