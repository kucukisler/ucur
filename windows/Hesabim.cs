// Hesabım sayfası: solda hesaplar ve bu bilgisayarın ayarları, sağda arkadaşlar, gönderilenler ve cihazlar.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ucur {
public partial class Pencere {
  static readonly string[] Sekmeler = { "Arkadaşlar", "Gönderdiklerim", "Cihazlarım" };
  bool hesabim, hesapIs; int sekme, sayfa, hesapSayfa, istek; List<Dictionary<string, object>> liste; string not = "";
  static string M(Dictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) ? v as string ?? "" : ""; }
  static List<Dictionary<string, object>> L(Dictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) && v is IEnumerable && !(v is string) ? ((IEnumerable)v).OfType<Dictionary<string, object>>().ToList() : new List<Dictionary<string, object>>(); }
  static string GunYaz(string t) { DateTime g; if (!DateTime.TryParse(t, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out g)) return ""; var s = (int)(DateTime.UtcNow - g).TotalHours; return s < 1 ? "Az önce açıktı" : s < 24 ? s + " saat önce açıktı" : "Son: " + g.ToLocalTime().ToString("d MMMM", new System.Globalization.CultureInfo("tr-TR")); }
  static string Kalan(string t) { DateTime g; if (!DateTime.TryParse(t, null, System.Globalization.DateTimeStyles.AdjustToUniversal, out g)) return ""; var s = (g - DateTime.UtcNow).TotalHours; return s < 24 ? Math.Max(1, (int)s) + " saat kaldı" : (int)Math.Round(s / 24) + " gün kaldı"; }

  void HesabimAc() { hesabim = true; AcceptButton = null; not = ""; hesapSayfa = Math.Max(0, ayar.hesaplar.IndexOf(ben)) / 2; SekmeAc(sekme); }
  void SekmeAc(int s) { sekme = s; sayfa = 0; liste = null; not = ""; Yerlestir(); ListeYukle(); }
  async void ListeYukle() {
    var h = ben; int i = ++istek; List<Dictionary<string, object>> l = null; string u = null;
    try { l = sekme == 0 ? await api.KisilerTam(h) : sekme == 1 ? await api.Gidenler(h) : await api.Cihazlar(h); } catch (Exception e) { u = Mesaj(e); }
    if (i != istek || !hesabim || h != ben) return; if (u != null) not = u; liste = l ?? liste ?? new List<Dictionary<string, object>>(); Yerlestir();
  }
  // Bir işi yapar, sonucu listenin altına yazar, listeyi tazeler.
  async Task Yap(Func<Hesap, Task> f, string tamam) { if (hesapIs) return; hesapIs = true; var h = ben; not = ""; Yerlestir(); try { await f(h); not = tamam; } catch (Exception e) { not = Mesaj(e); } hesapIs = false; if (h != ben || !hesabim) return; Yerlestir(); ListeYukle(); }
  bool Sor(string s) { return MessageBox.Show(this, s, "Uçur", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes; }
  static void Asagi(Control d, ContextMenuStrip m) { m.Show(d, new Point(0, d.Height)); }

  // Kendime gönderirken hedef: bütün cihazlar, tek bir bilgisayar ya da tek bir telefon. Seçim hesapla birlikte hatırlanır.
  List<Dictionary<string, object>> cihazlarim = new List<Dictionary<string, object>>(); DateTime cihazAn;
  static string CihazIz(List<Dictionary<string, object>> l) { return string.Join("|", l.Select(c => M(c, "id") + M(c, "ad"))); }
  async Task CihazBak(Hesap h) { var b = await api.Ben(h); var l = L(b, "cihazlar").Where(c => M(c, "id") != h.cihaz).ToList(); List<Dictionary<string, object>> or = null; try { or = await api.Ortaklar(h); } catch (Hata) { } if (h != ben) return; var bu = L(b, "cihazlar").FirstOrDefault(c => M(c, "id") == h.cihaz); buOrtak = bu != null && bu.ContainsKey("ortak") && true.Equals(bu["ortak"]);
    bool ilkOkul = cihazAn == DateTime.MinValue; string okulEski = okul + okulKodu; okul = M(b, "okul"); okulKodu = M(b, "okul_kodu"); if (okulEski != okul + okulKodu && hesabim) Yerlestir();
    if (okul == "" && ilkOkul && Visible && !tanitim && !ayar.okulGec.Contains(h.ad)) { ayar.okulGec.Add(h.ad); ayar.Yaz(); BeginInvoke((Action)(() => OkulSor())); }
    if (bu != null && okul != "" && !tanitim && yazicilarim.Count > 0 && !ayar.hesaplar.Any(x => ayar.tanitildi.Contains(x.cihaz))) OrtakTanit(h, M(bu, "ad"));
    if (or != null) { foreach (var c in or) { string s; c["yazici"] = ayar.hedef.TryGetValue("yazici|" + M(c, "id"), out s) ? s : ""; } bool fark = CihazIz(or) != CihazIz(ortaklar); ortaklar = or; if (fark && !mesgul && !girise && !hesabim) Yerlestir(); }
    tercih = b.ContainsKey("yazdir") ? Tercih.Oku(b["yazdir"]) : null; foreach (var c in l) { var e = cihazlarim.FirstOrDefault(x => M(x, "id") == M(c, "id")); if (e != null) { e["yazici"] = M(c, "yazici"); e["yazicilar"] = c.ContainsKey("yazicilar") ? c["yazicilar"] : null; } } cihazAn = DateTime.UtcNow; if (CihazIz(l) == CihazIz(cihazlarim)) return; cihazlarim = l; if (!mesgul && !girise && !hesabim) Yerlestir(); }
  Dictionary<string, object> Hedef() { string id; return ben != null && ayar.hedef.TryGetValue(ben.ad, out id) ? cihazlarim.FirstOrDefault(c => M(c, "id") == id) : null; }
  // Yazdırma tek bilgisayara gider; seçilmediyse en son açık olana.
  string yap = ""; Tercih tercih;
  List<Dictionary<string, object>> Pcler() { return cihazlarim.Where(c => M(c, "tur") == "bilgisayar").ToList(); }
  // Yazdırırken bu bilgisayar da seçilebilir; o zaman dosya hiçbir yere gitmez, doğrudan buradaki yazıcıya basılır.
  List<YaziciBilgi> yazicilarim = new List<YaziciBilgi>();
  bool Burasi(Dictionary<string, object> c) { return c != null && ben != null && M(c, "id") == ben.cihaz; }
  Dictionary<string, object> BuPc() { return new Dictionary<string, object> { { "id", ben.cihaz }, { "tur", "bilgisayar" }, { "ad", "Bu bilgisayar" }, { "yazici", ayar.yazici ?? "" }, { "yazicilar", yazicilarim.Select(y => new Dictionary<string, object> { { "ad", y.ad }, { "renk", y.renk } }).ToArray() } }; }
  // Arkadaşın adı seçiliyken: yazdırma onun herkese açtığı bilgisayarda yapılır.
  List<Dictionary<string, object>> Onunkiler() { return ortaklar.Where(c => M(c, "kimin") == kime).ToList(); }
  Dictionary<string, object> OnunPc() { string id; ayar.hedef.TryGetValue("kisi|" + kime, out id); var l = Onunkiler(); return l.FirstOrDefault(c => M(c, "id") == id) ?? l.FirstOrDefault(); }
  string kayitOrtak; // yalnızca bir gönderimlik: dosya sonradan yanlışlıkla ortak bilgisayara inmesin
  Dictionary<string, object> Hedefim() { if (kime != ben.ad) return yap == "" ? null : OnunPc(); var h = Hedef(); if (yap == "") { var or = ortaklar.FirstOrDefault(c => M(c, "id") == kayitOrtak); if (or != null) return or; } if (yap == "" || (h != null && M(h, "tur") == "bilgisayar")) return h; string id; return ayar.hedef.TryGetValue(ben.ad, out id) && id == ben.cihaz ? BuPc() : ortaklar.FirstOrDefault(c => M(c, "id") == id) ?? Pcler().FirstOrDefault() ?? BuPc(); }
  // Sahibinin herkese açtığı bilgisayarlar: arkadaşlık ve onay gerekmez, yalnızca yazdırılır.
  List<Dictionary<string, object>> ortaklar = new List<Dictionary<string, object>>(); bool buOrtak;
  static bool Ortak(Dictionary<string, object> c) { return c != null && M(c, "kimin") != ""; }
  void YazdirSor() {
    var h = ben; var pc = Hedefim(); if (pc == null) return; var t = tercih == null ? new Tercih { renk = true, adet = 1 } : new Tercih { a3 = tercih.a3, renk = tercih.renk, arkali = tercih.arkali, adet = tercih.adet }; string yz = M(pc, "yazici"), u = ""; var yl = L(pc, "yazicilar"); var varsay = Burasi(pc) ? "Windows’un varsayılanı" : "O bilgisayarda seçili olan"; bool kendi = tercih == null, bitti = false;
    using (var f = new Form { Text = "Yazdırma ayarı", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(440), Gor.P(412)) }) {
      var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z); Action ciz = null; bool is_ = false;
      z.Ciz = g => { Gor.Yaz(g, M(pc, "ad") + " yazdıracak", Gor.Yazi(18, true), Gor.Mor, R(20, 14, 400, 28)); var ad = new[] { "Yazıcı", "Ayar", "Kâğıt", "Renk", "Yüz", "Adet" }; for (int i = 0; i < 6; i++) if (i < 2 || !kendi) Gor.Yaz(g, ad[i], Gor.Yazi(14), Gor.Mor, R(20, 54 + i * 46, 70, 38)); Gor.Yaz(g, u, Gor.Yazi(13), Gor.Uyari, R(20, 332, 400, 20)); };
      Action<int, string, string, bool, Action<bool>> cift = (i, a, b, ilk, sec) => { Koy(z, new Dugme(a, Tarz.Beyaz, (s, e) => { sec(true); ciz(); }) { Boy = 14, Secili = ilk }, 96, 54 + i * 46, 158, 38); Koy(z, new Dugme(b, Tarz.Beyaz, (s, e) => { sec(false); ciz(); }) { Boy = 14, Secili = !ilk }, 262, 54 + i * 46, 158, 38); };
      ciz = () => {
        var eski = z.Controls.Cast<Control>().ToList(); z.Controls.Clear(); foreach (var c in eski) c.Dispose();
        var yb = new Dugme((yz == "" ? varsay : yz) + "   ▾", Tarz.Beyaz, null) { Boy = 14 }; yb.Click += (s, e) => { var m = new ContextMenuStrip(); m.Items.Add(new ToolStripMenuItem(varsay, null, (x, w) => { yz = ""; ciz(); }) { Checked = yz == "" }); foreach (var k in yl) { var a = M(k, "ad"); m.Items.Add(new ToolStripMenuItem(a + (k.ContainsKey("renk") && true.Equals(k["renk"]) ? "  (renkli)" : "  (siyah beyaz)"), null, (x, w) => { yz = a; ciz(); }) { Checked = yz == a }); } Asagi(yb, m); }; Koy(z, yb, 96, 54, 324, 38);
        cift(1, "Yazıcının kendisi", "Ben seçeyim", kendi, v => kendi = v);
        if (!kendi) {
          cift(2, "A4", "A3", !t.a3, v => t.a3 = !v); cift(3, "Renkli", "Siyah beyaz", t.renk, v => t.renk = v); cift(4, "Tek yüz", "Arkalı önlü", !t.arkali, v => t.arkali = !v);
          Koy(z, new Dugme("−", Tarz.Beyaz, (s, e) => { t.adet = Math.Max(1, t.adet - 1); ciz(); }) { AccessibleName = "Azalt" }, 96, 284, 60, 38); Koy(z, new Dugme(t.adet.ToString(), Tarz.Duz, (s, e) => { }) { TabStop = false }, 160, 284, 60, 38); Koy(z, new Dugme("+", Tarz.Beyaz, (s, e) => { t.adet = Math.Min(20, t.adet + 1); ciz(); }) { AccessibleName = "Artır" }, 224, 284, 60, 38);
        }
        Dugme d = null; d = new Dugme("Kaydet", Tarz.Kirmizi, async (s, e) => { d.Enabled = false; is_ = true; u = ""; try { if (yz != M(pc, "yazici")) { if (Burasi(pc)) { ayar.yazici = yz == "" ? null : yz; ayar.Yaz(); } else if (Ortak(pc)) { ayar.hedef["yazici|" + M(pc, "id")] = yz; ayar.Yaz(); } else await api.CihazYazici(h, M(pc, "id"), yz); pc["yazici"] = yz; } var yeni = kendi ? null : t; await api.YazdirAyar(h, yeni); if (h == ben) tercih = yeni; bitti = true; } catch (Exception x) { u = Mesaj(x); } is_ = false; if (bitti) f.DialogResult = DialogResult.OK; else ciz(); }); Koy(z, d, 20, 354, 400, 44); f.AcceptButton = d; z.Invalidate();
      };
      ciz(); f.FormClosing += (s, e) => { if (is_) e.Cancel = true; }; f.ShowDialog(this);
    }
    durum = bitti && tercih != null ? tercih.Soyle() : ""; Yerlestir();
  }
  string HedefAd(Dictionary<string, object> c) { return c == null ? "bütün cihazlarım" : M(c, "ad"); }
  ContextMenuStrip HedefMenu() {
    var m = new ContextMenuStrip(); var simdi = Hedefim(); Action<string> sec = id => { bool or = ortaklar.Any(c => M(c, "id") == id); kayitOrtak = yap == "" && or ? id : null; if (yap == "" && or) { durum = ""; Yerlestir(); return; } if (id == null) ayar.hedef.Remove(ben.ad); else ayar.hedef[ben.ad] = id; ayar.Yaz(); durum = ""; Yerlestir(); };
    if (kime != ben.ad) { var k = kime; foreach (var c in Onunkiler()) { var id = M(c, "id"); m.Items.Add(new ToolStripMenuItem(M(c, "ad"), null, (s, e) => { ayar.hedef["kisi|" + k] = id; ayar.Yaz(); Yerlestir(); }) { Checked = simdi == c }); } return m; }
    if (yap == "") m.Items.Add(new ToolStripMenuItem("Bütün cihazlarım", null, (s, e) => sec(null)) { Checked = simdi == null });
    if (yap != "") m.Items.Add(new ToolStripMenuItem("Bu bilgisayar", null, (s, e) => sec(ben.cihaz)) { Checked = Burasi(simdi) });
    foreach (var tur in yap == "" ? new[] { "bilgisayar", "telefon" } : new[] { "bilgisayar" }) { var l = cihazlarim.Where(c => M(c, "tur") == tur).ToList(); if (l.Count == 0) continue; if (m.Items.Count > 0) m.Items.Add(new ToolStripSeparator()); m.Items.Add(new ToolStripMenuItem(tur == "telefon" ? "Telefonlarım" : yap == "" ? "Bilgisayarlarım" : "Öbür bilgisayarlarım") { Enabled = false }); foreach (var c in l) { var id = M(c, "id"); m.Items.Add(new ToolStripMenuItem(M(c, "ad"), null, (s, e) => sec(id)) { Checked = simdi == c }); } }
    if (ortaklar.Count > 0) { m.Items.Add(new ToolStripSeparator()); m.Items.Add(new ToolStripMenuItem("Okul bilgisayarları") { Enabled = false }); foreach (var c in ortaklar) { var id = M(c, "id"); m.Items.Add(new ToolStripMenuItem(M(c, "ad"), null, (s, e) => sec(id)) { Checked = simdi == c }); } }
    return m;
  }
  void HesapSayfasi() {
    AcceptButton = null; Koy(this, new Dugme("Geri", Tarz.Duz, (s, e) => { hesabim = false; durum = ""; cihazAn = DateTime.MinValue; Yerlestir(); Tazele(); }) { BackColor = Gor.Sari }, 764, 14, 72, 44);
    var hs = ayar.hesaplar; int hson = Math.Max(0, (hs.Count - 1) / 2); hesapSayfa = Math.Min(hesapSayfa, hson); var bu = hs.Skip(hesapSayfa * 2).Take(2).ToList();
    var sol = Kart(24, 70, 397, 418, g => { Gor.Yaz(g, "Hesabım", Gor.Yazi(18, true), Gor.Mor, R(20, 18, 200, 28)); Gor.Yaz(g, "Ayarlar", Gor.Yazi(14, true), Gor.Mor, R(20, 222, 200, 18)); });
    if (hson > 0) Koy(sol, new Dugme("Diğer hesaplar", Tarz.Duz, (s, e) => { hesapSayfa = hesapSayfa < hson ? hesapSayfa + 1 : 0; Yerlestir(); }) { Boy = 14 }, 257, 14, 120, 36);
    for (int i = 0; i < bu.Count; i++) { var h = bu[i]; Koy(sol, new Dugme("@" + h.ad, Tarz.Kisi, (s, e) => { if (h == ben) return; Sec(h); HesabimAc(); }) { Yuz = h.ad, Secili = h == ben, Enabled = !hesapIs }, 20, 56 + i * 58, 357, 50); }
    Koy(sol, new Dugme("Başka hesap ekle", Tarz.Kisi, (s, e) => { hesabim = false; girise = true; hesapAc = false; durum = ""; Yerlestir(); }) { Yuz = "+" }, 20, 56 + bu.Count * 58, 357, 50);
    var yz = new Dugme("Yazıcı: " + Kisa(ayar.yazici ?? "varsayılan", 13), Tarz.Beyaz, null) { Boy = 14 }; yz.Click += (s, e) => Asagi(yz, YaziciMenu()); Koy(sol, yz, 20, 279, 174, 33);
    var ok = new Dugme(okulKodu != "" ? "Okul kodu: " + KodYaz(okulKodu) : okul != "" ? Kisa(okul, 23) : "Okul kodu gir", Tarz.Beyaz, null) { Boy = 14, Enabled = !hesapIs }; ok.Click += (s, e) => { if (okulKodu != "") Asagi(ok, OkulMenu()); else if (okul == "") OkulSor(); else { not = "Okulun: " + okul; Yerlestir(); } }; Koy(sol, ok, 203, 279, 174, 33);
    Koy(sol, new Dugme("Herkes burada yazdırabilsin: " + (buOrtak ? "evet" : "hayır"), Tarz.Beyaz, async (s, e) => await OrtakDegis()) { Boy = 14, Secili = buOrtak, Enabled = !hesapIs }, 20, 315, 357, 33);
    Koy(sol, new Dugme("Şifre değiştir", Tarz.Beyaz, (s, e) => SifreSor(false)) { Boy = 14, Enabled = !hesapIs }, 20, 243, 174, 33); Koy(sol, new Dugme("Kurtarma kodu al", Tarz.Beyaz, (s, e) => SifreSor(true)) { Boy = 14, Enabled = !hesapIs }, 203, 243, 174, 33);
    Koy(sol, new Dugme(ayar.sessiz ? "Ses: kapalı" : "Ses: açık", Tarz.Beyaz, (s, e) => { ayar.sessiz = !ayar.sessiz; ayar.Yaz(); Sesler.Cal(!ayar.sessiz); Yerlestir(); }) { Boy = 14 }, 20, 351, 140, 33);
    Koy(sol, new Dugme("Windows’la açılsın: " + (Basliyor() ? "evet" : "hayır"), Tarz.Beyaz, (s, e) => { Baslangic(!Basliyor()); Yerlestir(); }) { Boy = 14 }, 168, 351, 209, 33);
    Koy(sol, new Dugme("@" + ben.ad + " hesabından çık", Tarz.Duz, async (s, e) => { if (Sor("@" + ben.ad + " bu bilgisayardan çıksın mı?\n\nBu bilgisayara artık dosyası inmez.")) await Cik(); }) { Boy = 14, Enabled = !hesapIs && !mesgul }, 20, 387, 357, 26);

    int n = liste == null ? 0 : liste.Count, son_ = Math.Max(0, (n - 1) / 4); sayfa = Math.Min(sayfa, son_); var l = liste == null ? new List<Dictionary<string, object>>() : liste.Skip(sayfa * 4).Take(4).ToList();
    var bos = liste == null ? "Yükleniyor…" : n > 0 ? "" : sekme == 0 ? "Henüz arkadaşın yok." : sekme == 1 ? "Bekleyen dosyan yok." : "";
    var ust = l.Select(d => sekme == 0 ? M(d, "ad") : sekme == 1 ? (M(d, "dosya") == "" ? "Başka cihazından gönderdin" : M(d, "dosya")) : M(d, "ad")).ToList();
    var alt = l.Select(d => sekme == 0 ? (M(d, "durum") == "engelli" ? "Engelli" : "") : sekme == 1 ? (d.ContainsKey("kendim") && true.Equals(d["kendim"]) ? "Kendine" : M(d, "pc") != "" ? M(d, "pc") : "@" + M(d, "kime")) + ", " + Kalan(M(d, "biter")) : (M(d, "id") == ben.cihaz ? "Bu bilgisayar" : GunYaz(M(d, "son"))) + (L(d, "yazicilar").Count > 0 ? ", " + L(d, "yazicilar").Count + " yazıcı" : "")).ToList();
    var sag = Kart(439, 70, 397, 418, g => {
      if (bos != "") Gor.Yaz(g, bos, Gor.Yazi(15), Gor.Sol, R(20, 76, 340, 24)); if (not != "") Gor.Yaz(g, not, Gor.Yazi(14), Gor.Mor, R(20, 326, 357, 24)); else if (sekme == 1) Gor.Yaz(g, "Yalnızca henüz alınmayanlar. Silinen dosya alınamaz.", Gor.Yazi(13), Gor.Sol, R(20, 326, 357, 24));
      for (int i = 0; i < l.Count; i++) {
        double y = 66 + i * 64; Gor.Kutu(g, R(20, y, 357, 56), 14, Gor.Sat); if (sekme == 1) Gor.Dosya(g, Gor.P(33), Gor.P(y + 10)); else Rozet(g, sekme == 0 ? ust[i] : null, M(l[i], "tur") == "telefon", Gor.P(32), Gor.P(y + 11));
        double w = sekme == 0 ? (alt[i] == "" ? 134 : 190) : sekme == 1 ? 220 : 200; if (alt[i] == "") Gor.Yaz(g, ust[i], Gor.Yazi(15, true), Gor.Mor, R(76, y + 16, w, 24)); else { Gor.Yaz(g, ust[i], Gor.Yazi(15, true), Gor.Mor, R(76, y + 8, w, 22)); Gor.Yaz(g, alt[i], Gor.Yazi(13), Gor.Sol, R(76, y + 29, w, 20)); }
      }
    });
    double[] gen = { 105, 133, 107 }; double x = 20; for (int i = 0; i < 3; i++) { int s_ = i; Koy(sag, new Dugme(Sekmeler[i], sekme == i ? Tarz.Kirmizi : Tarz.Beyaz, (s, e) => SekmeAc(s_)) { Boy = 14 }, x, 14, gen[i], 40); x += gen[i] + 6; }
    for (int i = 0; i < l.Count; i++) {
      var d = l[i]; double y = 66 + i * 64 + 8; Func<string, EventHandler, Dugme> B = (t, e) => new Dugme(t, Tarz.Beyaz, e) { Boy = 14, Zemin = Gor.Sat, Enabled = !hesapIs };
      if (sekme == 0) { var a = M(d, "ad"); if (M(d, "durum") != "engelli") Koy(sag, B("Gönder", (s, e) => { hesabim = false; Kime(a); }), 216, y, 76, 40); var b = B("Düzenle", null); b.Click += (s, e) => Asagi(b, KisiMenu(d)); Koy(sag, b, 298, y, 72, 40); }
      else if (sekme == 1) { var id = M(d, "id"); Koy(sag, B("Sil", async (s, e) => await Yap(h => api.GonderiSil(h, id), "Silindi, artık alınamaz.")), 312, y, 56, 40); }
      else { var b = B("Düzenle", null); b.Click += (s, e) => Asagi(b, CihazMenu(d)); Koy(sag, b, 292, y, 76, 40); }
    }
    if (sekme == 0) Koy(sag, new Dugme("Arkadaş ekle", Tarz.Beyaz, (s, e) => { var once = kime; if (YeniKisi("Ekle") && kime != ben.ad) { var a = kime; kime = once; var _ = Yap(h => api.Karar(h, a, "kabul"), "@" + a + " eklendi."); } }) { Enabled = !hesapIs }, 20, 358, 150, 42);
    if (sekme == 1 && n > 1) Koy(sag, new Dugme("Hepsini sil", Tarz.Beyaz, async (s, e) => { var ids = liste.Select(d => M(d, "id")).ToList(); if (Sor(ids.Count + " dosya silinsin mi?\n\nHenüz almayanlar artık alamaz.")) await Yap(async h => { foreach (var id in ids) await api.GonderiSil(h, id); }, "Hepsi silindi."); }) { Enabled = !hesapIs }, 20, 358, 150, 42);
    if (son_ > 0) { Koy(sag, new Dugme("Önceki", Tarz.Duz, (s, e) => { sayfa--; Yerlestir(); }) { Boy = 14, Enabled = sayfa > 0 }, 184, 358, 66, 42); Koy(sag, new Dugme((sayfa + 1) + " / " + (son_ + 1), Tarz.Duz, (s, e) => { }) { Boy = 14, Enabled = false, TabStop = false }, 252, 358, 52, 42); Koy(sag, new Dugme("Sonraki", Tarz.Duz, (s, e) => { sayfa++; Yerlestir(); }) { Boy = 14, Enabled = sayfa < son_ }, 306, 358, 70, 42); }
  }
  // Okul kodu bir kez girilir; aynı okuldakiler birbirinin açık yazıcılarından sormadan yazdırır. Kodu yalnızca yönetici görür ve değiştirir.
  string okul = "", okulKodu = "";
  static string Kisa(string s, int n) { return s.Length > n ? s.Substring(0, n - 1).TrimEnd() + "…" : s; }
  static string KodYaz(string k) { return k.Length > 4 ? k.Substring(0, 4) + "-" + k.Substring(4) : k; }
  void OkulSor() {
    if (tanitim || ben == null) return; tanitim = true; var h = ben; string u = "", ad = null; bool is_ = false;
    try {
      using (var f = new Form { Text = "Okul kodu", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(420), Gor.P(286)) }) {
        var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z);
        z.Ciz = g => { Gor.Yaz(g, "Okul kodun var mı?", Gor.Yazi(20, true), Gor.Mor, R(20, 16, 380, 30)); Gor.Yaz(g, "Bir kez gir, okuldaki bütün yazıcılardan yazdır.", Gor.Yazi(14), Gor.Mor, R(20, 50, 380, 22)); Gor.Yaz(g, "Kodu okulundaki Uçur sorumlusundan alırsın.", Gor.Yazi(14), Gor.Mor, R(20, 72, 380, 22)); Gor.Kutu(g, R(20, 106, 380, 46), 12, Color.White, Gor.Cer); Gor.Yaz(g, u, Gor.Yazi(14), Gor.Uyari, R(20, 158, 380, 22)); };
        var t = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), MaxLength = 12, CharacterCasing = CharacterCasing.Upper, AccessibleName = "Okul kodu" }; Koy(z, t, 34, 118, 352, 24); Dugme d = null;
        d = new Dugme("Gir", Tarz.Kirmizi, async (s, e) => { if (t.Text.Trim() == "") return; d.Enabled = false; is_ = true; u = ""; try { ad = await api.OkulGir(h, t.Text); if (string.IsNullOrEmpty(ad)) u = "Bu kodla bir okul bulunamadı."; } catch (Exception x) { u = Mesaj(x); } is_ = false; if (!string.IsNullOrEmpty(ad)) f.DialogResult = DialogResult.OK; else { d.Enabled = true; z.Invalidate(); } });
        Koy(z, d, 20, 186, 380, 46); f.AcceptButton = d; Koy(z, new Dugme("Şimdi değil", Tarz.Duz, (s, e) => f.Close()) { Boy = 14 }, 20, 240, 380, 34); f.FormClosing += (s, e) => { if (is_) e.Cancel = true; }; f.ShowDialog(this);
      }
    } finally { tanitim = false; }
    if (string.IsNullOrEmpty(ad) || h != ben) return; okul = ad; durum = not = "Okulun: " + ad; cihazAn = DateTime.MinValue; Yerlestir(); Tazele();
  }
  ContextMenuStrip OkulMenu() {
    var m = new ContextMenuStrip(); var k = KodYaz(okulKodu); m.Items.Add(new ToolStripMenuItem(okul) { Enabled = false }); m.Items.Add(new ToolStripMenuItem("Kod: " + k) { Enabled = false }); m.Items.Add(new ToolStripSeparator());
    m.Items.Add("Kopyala", null, (s, e) => { try { Clipboard.SetText(k); not = "Okul kodu kopyalandı."; } catch (Exception) { not = "Kopyalanamadı, elle yaz: " + k; } Yerlestir(); });
    m.Items.Add("Kodu değiştir", null, async (s, e) => { if (Sor("Okul kodu değişsin mi?\n\nEski kodla artık yeni kimse giremez. Girmiş olanlar yazdırmayı sürdürür.")) await Yap(async h => { var y = await api.OkulYenile(h); if (h == ben) okulKodu = y; }, "Okul kodu değişti."); });
    return m;
  }
  // Yazdırma her bilgisayarda açık gelir. Başındaki kişi bunu bir kez görür: bilgisayarın adını yazar ya da kapatır.
  bool tanitim;
  async void OrtakTanit(Hesap h, string ad) {
    tanitim = true;
    try {
      if (!buOrtak) { await api.CihazOrtak(h, true); if (h == ben) buOrtak = true; } ayar.tanitildi.Add(h.cihaz); ayar.Yaz();
      if (ad.StartsWith("Windows: ")) ad = ad.Substring(9); bool kapat = false; string yeni = ad;
      using (var f = new Form { Text = "Uçur", Icon = Icon, FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, TopMost = true, StartPosition = FormStartPosition.CenterScreen, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(440), Gor.P(318)) }) {
        var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z);
        z.Ciz = g => { Gor.Yaz(g, "Herkes bu yazıcıdan yazdırabilir", Gor.Yazi(20, true), Gor.Mor, R(20, 18, 400, 30)); var y = new[] { "Okulundaki herkes, sormadan bu bilgisayarın", "yazıcısından kâğıt çıkarabilir. Dosyalarını göremez,", "bilgisayara dosya bırakamaz." }; for (int i = 0; i < 3; i++) Gor.Yaz(g, y[i], Gor.Yazi(15), Gor.Mor, R(20, 56 + i * 22, 400, 22)); Gor.Yaz(g, "Bu bilgisayarın listede görünecek adı", Gor.Yazi(14), Gor.Mor, R(20, 134, 400, 20)); Gor.Kutu(g, R(20, 158, 400, 46), 12, Color.White, Gor.Cer); };
        var t = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), MaxLength = 40, Text = ad, AccessibleName = "Bilgisayarın adı" }; Koy(z, t, 34, 170, 372, 24); t.SelectAll();
        var d = new Dugme("Tamam", Tarz.Kirmizi, (s, e) => f.Close()); Koy(z, d, 20, 220, 400, 46); f.AcceptButton = d; Koy(z, new Dugme("Bu bilgisayarda yazdırılmasın", Tarz.Duz, (s, e) => { kapat = true; f.Close(); }) { Boy = 14 }, 20, 274, 400, 34);
        f.ShowDialog(); if (t.Text.Trim() != "") yeni = t.Text.Trim();
      }
      if (kapat) { await api.CihazOrtak(h, false); if (h == ben) buOrtak = false; } else await api.CihazAd(h, h.cihaz, yeni); if (hesabim && h == ben) { Yerlestir(); ListeYukle(); }
    } catch (Exception e) { System.Diagnostics.Trace.WriteLine(e); } finally { tanitim = false; }
  }
  async Task OrtakDegis() {
    var h = ben; bool ac = !buOrtak; string ad = null;
    if (ac) {
      if (!Sor("Okulundaki Uçur kullanan herkes, sana sormadan bu bilgisayarın yazıcısından kâğıt bastırabilecek.\n\nYalnızca yazdırırlar: dosyalarını görmezler, bilgisayara dosya bırakamazlar. Okuldaki ortak bilgisayarlar için uygundur.\n\nAçılsın mı?")) return;
      ad = AdSor("Yazdıranların göreceği ad", Environment.MachineName); if (ad == null) return;
    }
    await Yap(async x => { if (ad != null) await api.CihazAd(x, x.cihaz, ad); await api.CihazOrtak(x, ac); if (x == ben) buOrtak = ac; }, ac ? "Açıldı, listede “" + ad + "” diye görünür." : "Kapandı, artık yalnızca sen yazdırırsın.");
  }
  // Arkadaşta baş harf, cihazda telefon ya da bilgisayar resmi.
  static void Rozet(Graphics g, string ad, bool tel, float x, float y) {
    float d = Gor.P(34), o = Gor.O, m = x + d / 2, n = y + d / 2; using (var b = new SolidBrush(ad == null ? Gor.Koyu : Gor.Yuz(ad))) g.FillEllipse(b, x, y, d, d);
    if (ad != null) { Gor.Yaz(g, ad.Substring(0, 1).ToUpperInvariant(), Gor.Yazi(15, true), Gor.Mor, new RectangleF(x, y, d, d + o), StringAlignment.Center); return; }
    using (var k = new Pen(Color.White, 2 * o)) { if (tel) { using (var p = Gor.Yuvarlak(new RectangleF(m - 5 * o, n - 9 * o, 10 * o, 18 * o), 2.5f * o)) g.DrawPath(k, p); g.DrawLine(k, m - o, n + 6 * o, m + o, n + 6 * o); } else { using (var p = Gor.Yuvarlak(new RectangleF(m - 9 * o, n - 8 * o, 18 * o, 12 * o), 2 * o)) g.DrawPath(k, p); g.DrawLine(k, m, n + 4 * o, m, n + 8 * o); g.DrawLine(k, m - 5 * o, n + 8 * o, m + 5 * o, n + 8 * o); } }
  }
  ContextMenuStrip YaziciMenu() {
    var m = new ContextMenuStrip(); Action<string> sec = a => { ayar.yazici = a; ayar.Yaz(); Yerlestir(); };
    m.Items.Add(new ToolStripMenuItem("Windows’un varsayılanı", null, (s, e) => sec(null)) { Checked = ayar.yazici == null }); foreach (var a in Yazici.Liste()) { var b = a; m.Items.Add(new ToolStripMenuItem(b, null, (s, e) => sec(b)) { Checked = ayar.yazici == b }); } return m;
  }
  ContextMenuStrip KisiMenu(Dictionary<string, object> d) {
    var m = new ContextMenuStrip(); var a = M(d, "ad"); Action birak = () => { if (kime == a) kime = ben.ad; };
    if (M(d, "durum") == "engelli") m.Items.Add("Engeli kaldır", null, async (s, e) => await Yap(h => api.Karar(h, a, "sil"), "Engel kalktı."));
    else { m.Items.Add("Listemden çıkar", null, async (s, e) => { birak(); await Yap(h => api.Karar(h, a, "sil"), "@" + a + " listenden çıktı."); }); m.Items.Add("Engelle", null, async (s, e) => { if (!Sor("@" + a + " engellensin mi?\n\nSana dosya gönderemez.")) return; birak(); await Yap(h => api.Karar(h, a, "engelli"), "@" + a + " engellendi."); }); }
    return m;
  }
  ContextMenuStrip CihazMenu(Dictionary<string, object> d) {
    var m = new ContextMenuStrip(); var id = M(d, "id"); var yl = L(d, "yazicilar");
    m.Items.Add("Adını değiştir", null, async (s, e) => { var a = AdSor("Yeni adı", M(d, "ad")); if (a != null && a != M(d, "ad")) await Yap(h => api.CihazAd(h, id, a), "Adı değişti."); });
    if (yl.Count > 0) { var y = new ToolStripMenuItem("Telefondan yazdırınca"); var simdi = M(d, "yazici"); y.DropDownItems.Add(new ToolStripMenuItem("O bilgisayarda seçili olan yazıcı", null, async (s, e) => await Yap(h => api.CihazYazici(h, id, ""), "Yazıcı seçildi.")) { Checked = simdi == "" }); foreach (var k in yl) { var a = M(k, "ad"); y.DropDownItems.Add(new ToolStripMenuItem(a, null, async (s, e) => await Yap(h => api.CihazYazici(h, id, a), "Yazıcı seçildi.")) { Checked = simdi == a }); } m.Items.Add(y); }
    if (id != ben.cihaz) m.Items.Add("Hesabımdan çıkar", null, async (s, e) => { if (Sor(M(d, "ad") + " hesabından çıkarılsın mı?\n\nOraya artık dosya gitmez.")) await Yap(h => api.CihazCikar(h, id), "Cihaz çıkarıldı."); });
    return m;
  }
  // Kurtarma kodu almak ya da şifre değiştirmek için önce şimdiki şifre sorulur.
  void SifreSor(bool kod) {
    var h = ben; string u = "", yeniKod = null; int k = kod ? 0 : 82;
    using (var f = new Form { Text = kod ? "Kurtarma kodu al" : "Şifre değiştir", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(380), Gor.P(222 + k)) }) {
      var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill }; f.Controls.Add(z);
      z.Ciz = g => { Gor.Yaz(g, "@" + h.ad + ", şimdiki şifren", Gor.Yazi(14), Gor.Mor, R(18, 14, 344, 22)); Gor.Kutu(g, R(18, 40, 344, 46), 12, Color.White, Gor.Cer); if (!kod) { Gor.Yaz(g, "Yeni şifren, en az 8 karakter", Gor.Yazi(14), Gor.Mor, R(18, 96, 344, 22)); Gor.Kutu(g, R(18, 122, 344, 46), 12, Color.White, Gor.Cer); } Gor.Yaz(g, u != "" ? u : kod ? "Yeni kod gelince eskisi geçersiz olur." : "Öteki cihazlarında yeniden girmen gerekir.", Gor.Yazi(13), u != "" ? Gor.Uyari : Gor.Sol, R(18, 98 + k, 344, 24)); };
      Func<string, double, TextBox> T = (a, y) => { var t = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), UseSystemPasswordChar = true, AccessibleName = a }; Koy(z, t, 32, y, 250, 24); Koy(z, new Dugme("Göster", Tarz.Duz, (s, e) => { t.UseSystemPasswordChar = !t.UseSystemPasswordChar; ((Control)s).Text = t.UseSystemPasswordChar ? "Göster" : "Gizle"; }) { Boy = 13, TabStop = false }, 288, y - 8, 68, 38); return t; };
      var bir = T("Şimdiki şifren", 52); var iki = kod ? null : T("Yeni şifren", 134); Dugme d = null;
      d = new Dugme(kod ? "Kodu al" : "Değiştir", Tarz.Kirmizi, async (s, e) => {
        if (bir.Text == "" || (!kod && iki.Text == "")) return; if (!kod && iki.Text.Length < 8) { u = H["sifre_kisa"]; z.Invalidate(); return; }
        d.Enabled = false; u = ""; try { if (kod) yeniKod = await api.YeniKod(h.ad, bir.Text); else await api.SifreDegis(h, bir.Text, iki.Text); f.DialogResult = DialogResult.OK; } catch (Exception x) { u = x is Hata && ((Hata)x).Kod == "yanlis_sifre" ? "Şimdiki şifren yanlış." : Mesaj(x); d.Enabled = true; z.Invalidate(); }
      }); Koy(z, d, 18, 140 + k, 344, 46); f.AcceptButton = d; f.FormClosing += (s, e) => { if (!d.Enabled && f.DialogResult != DialogResult.OK) e.Cancel = true; };
      if (f.ShowDialog(this) != DialogResult.OK) return;
    }
    if (kod) KodGoster(h.ad, yeniKod, "Yeni kurtarma kodun"); else { not = "Şifren değişti."; Yerlestir(); }
  }
  string AdSor(string baslik, string eski) {
    using (var f = new Form { Text = "Cihazın adı", FormBorderStyle = FormBorderStyle.FixedDialog, MaximizeBox = false, MinimizeBox = false, ShowInTaskbar = false, StartPosition = FormStartPosition.CenterParent, BackColor = Color.White, AutoScaleMode = AutoScaleMode.None, ClientSize = new Size(Gor.P(340), Gor.P(164)) }) {
      var z = new Yuzey { BackColor = Color.White, Dock = DockStyle.Fill, Ciz = g => { Gor.Yaz(g, baslik, Gor.Yazi(14), Gor.Mor, R(18, 14, 300, 22)); Gor.Kutu(g, R(18, 40, 304, 46), 12, Color.White, Gor.Cer); } }; f.Controls.Add(z);
      var t = new TextBox { BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 16 * Gor.O, GraphicsUnit.Pixel), MaxLength = 40, Text = eski, AccessibleName = "Cihazın adı" }; Koy(z, t, 32, 52, 276, 24); var d = new Dugme("Kaydet", Tarz.Kirmizi, (s, e) => { if (t.Text.Trim() != "") f.DialogResult = DialogResult.OK; }); Koy(z, d, 18, 102, 304, 44); f.AcceptButton = d; t.SelectAll();
      return f.ShowDialog(this) == DialogResult.OK ? t.Text.Trim() : null;
    }
  }
  async Task Cik() { var h = ben; try { await api.CihazSil(h); } catch (Hata x) { if (x.Kod != "giris_gerekli") { not = Mesaj(x); Yerlestir(); return; } } ayar.hesaplar.Remove(h); hesabim = false; ben = null; if (ayar.hesaplar.Count > 0) Sec(ayar.hesaplar[0]); else { ayar.secili = null; ayar.Yaz(); Yerlestir(); } }
  // Yeni sürüm indiyse her sayfanın üstünde görünür.
  void SurumDugmesi() {
    if (hazir) Koy(this, new Dugme("Yeni sürüme geç", Tarz.Kirmizi, async (s, e) => { var b = (Dugme)s; b.Enabled = false; b.Text = "Geçiliyor…"; for (int i = 0; i < 80; i++) { if (YenidenAc(true)) return; await Task.Delay(250); } Yerlestir(); }) { Boy = 14, Zemin = Gor.Sari }, 439, 16, 150, 40);
    else if (yeniSurum) Koy(this, new Dugme("Yeni sürümü indir", Tarz.Kirmizi, (s, e) => Ac("https://github.com/kucukisler/ucur/raw/main/Ucur.exe")) { Boy = 14, Zemin = Gor.Sari }, 439, 16, 150, 40);
  }
}
}
