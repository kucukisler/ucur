// Şifreleme ve sunucu. Biçim cekirdek.js ile aynı: tür(1) | iv(16) | AES-256-CBC | HMAC-SHA-256(32).
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Ucur {
public class Hata : Exception { public string Kod; public int Durum; public Hata(string k, int d = 0) : base(k) { Kod = k; Durum = d; } }

public interface IRsa { byte[] Ac(byte[] v); byte[] Sar(byte[] v); }
public class CngRsa : IRsa {
  readonly RSACng r = new RSACng(2048);
  public CngRsa(RSAParameters p) { r.ImportParameters(p); }
  public byte[] Ac(byte[] v) { return r.Decrypt(v, RSAEncryptionPadding.OaepSHA256); }
  public byte[] Sar(byte[] v) { return r.Encrypt(v, RSAEncryptionPadding.OaepSHA256); }
  public static RSAParameters Uret() { using (var y = new RSACng(2048)) return y.ExportParameters(true); }
}

public static class Kripto {
  public static Func<RSAParameters, IRsa> Rsa = p => new CngRsa(p);
  public static Func<RSAParameters> RsaUret = CngRsa.Uret;
  static readonly byte[] Bas = { 0x30, 0x82, 1, 0x22, 0x30, 0x0d, 6, 9, 0x2a, 0x86, 0x48, 0x86, 0xf7, 0x0d, 1, 1, 1, 5, 0, 3, 0x82, 1, 0x0f, 0, 0x30, 0x82, 1, 0x0a, 2, 0x82, 1, 1, 0 };
  static readonly byte[] Son = { 2, 3, 1, 0, 1 };
  // 2048 bit RSA açık anahtarının SPKI kalıbı sabittir; yalnızca modül değişir.
  public static string Spki(RSAParameters p) { return Convert.ToBase64String(Bas.Concat(p.Modulus).Concat(Son).ToArray()); }
  public static RSAParameters SpkiOku(string s) {
    var b = Convert.FromBase64String(s);
    if (b.Length != Bas.Length + 256 + Son.Length || !b.Take(Bas.Length).SequenceEqual(Bas) || !b.Skip(Bas.Length + 256).SequenceEqual(Son)) throw new Hata("bozuk");
    return new RSAParameters { Modulus = b.Skip(Bas.Length).Take(256).ToArray(), Exponent = new byte[] { 1, 0, 1 } };
  }
  public static byte[] Rastgele(int n) { var b = new byte[n]; using (var r = RandomNumberGenerator.Create()) r.GetBytes(b); return b; }
  static Aes AesKur(byte[] h, byte[] iv) { var a = Aes.Create(); a.KeySize = 256; a.Mode = CipherMode.CBC; a.Padding = PaddingMode.PKCS7; a.Key = h.Take(32).ToArray(); a.IV = iv; return a; }
  public static byte[] Kilitle(byte[] h, char tur, byte[] v) {
    var iv = Rastgele(16); byte[] s; using (var a = AesKur(h, iv)) using (var t = a.CreateEncryptor()) s = t.TransformFinalBlock(v, 0, v.Length);
    var c = new byte[17 + s.Length + 32]; c[0] = (byte)tur; Buffer.BlockCopy(iv, 0, c, 1, 16); Buffer.BlockCopy(s, 0, c, 17, s.Length);
    using (var m = new HMACSHA256(h.Skip(32).Take(32).ToArray())) Buffer.BlockCopy(m.ComputeHash(c, 0, 17 + s.Length), 0, c, 17 + s.Length, 32);
    return c;
  }
  public static byte[] Ac(byte[] h, char tur, byte[] c) {
    int n = c.Length - 32; if (h.Length != 64 || n < 33 || c[0] != (byte)tur || (n - 17) % 16 != 0) throw new Hata("bozuk");
    using (var m = new HMACSHA256(h.Skip(32).Take(32).ToArray())) { var o = m.ComputeHash(c, 0, n); int f = 0; for (int i = 0; i < 32; i++) f |= o[i] ^ c[n + i]; if (f != 0) throw new Hata("bozuk"); }
    using (var a = AesKur(h, c.Skip(1).Take(16).ToArray())) using (var t = a.CreateDecryptor()) return t.TransformFinalBlock(c, 17, n - 17);
  }
}

public class Hesap {
  public string ad, erisim, yenile, cihaz; public long biter; public Dictionary<string, string> rsa;
  public Dictionary<string, object> Yaz() { return new Dictionary<string, object> { { "ad", ad }, { "erisim", erisim }, { "yenile", yenile }, { "cihaz", cihaz }, { "biter", biter.ToString() }, { "rsa", rsa } }; }
  public static Hesap Oku(Dictionary<string, object> d) { return new Hesap { ad = (string)d["ad"], erisim = (string)d["erisim"], yenile = (string)d["yenile"], cihaz = (string)d["cihaz"], biter = long.Parse((string)d["biter"]), rsa = ((Dictionary<string, object>)d["rsa"]).ToDictionary(x => x.Key, x => (string)x.Value) }; }
  public readonly SemaphoreSlim kilit = new SemaphoreSlim(1);
  IRsa acici;
  public void RsaKoy(RSAParameters p) { Func<byte[], string> b = Convert.ToBase64String; rsa = new Dictionary<string, string> { { "n", b(p.Modulus) }, { "d", b(p.D) }, { "p", b(p.P) }, { "q", b(p.Q) }, { "dp", b(p.DP) }, { "dq", b(p.DQ) }, { "iq", b(p.InverseQ) } }; acici = null; }
  public IRsa Rsa() { if (acici != null) return acici; Func<string, byte[]> c = k => Convert.FromBase64String(rsa[k]); return acici = Kripto.Rsa(new RSAParameters { Modulus = c("n"), Exponent = new byte[] { 1, 0, 1 }, D = c("d"), P = c("p"), Q = c("q"), DP = c("dp"), DQ = c("dq"), InverseQ = c("iq") }); }
}
// Telefonda seçilen yazdırma tercihi. Beklenmeyen değer gelirse hiç yokmuş gibi davranılır.
public class Tercih {
  public bool a3, renk, arkali; public int adet;
  public Dictionary<string, object> Yaz() { return new Dictionary<string, object> { { "kagit", a3 ? "A3" : "A4" }, { "renk", renk }, { "yuz", arkali ? 2 : 1 }, { "adet", adet } }; }
  public string Soyle() { return (a3 ? "A3" : "A4") + ", " + (renk ? "renkli" : "siyah beyaz") + ", " + (arkali ? "arkalı önlü" : "tek yüz") + ", " + adet + " adet"; }
  public static Tercih Oku(object o) {
    var d = o as Dictionary<string, object>; if (d == null) return null;
    try { var k = (string)d["kagit"]; int y = Convert.ToInt32(d["yuz"]), n = Convert.ToInt32(d["adet"]); if ((k != "A4" && k != "A3") || (y != 1 && y != 2) || n < 1 || n > 20) return null; return new Tercih { a3 = k == "A3", renk = (bool)d["renk"], arkali = y == 2, adet = n }; } catch (Exception) { return null; }
  }
}
public class Gelen { public Tercih ayar; public string yazici; public string id, kimden, cihaz, ad, tur, yap; public bool kendim, onay, bozuk, ortak, dost; public long boyut; public byte[] h; }

public class Sunucu {
  public string Url = "https://nbmkpvgjmxjdsjqdzsor.supabase.co", Anahtar = "sb_publishable_7NMO8bo2kOYcebWtkx26gA_CJ31d5XS";
  public Action<Hesap> Sakla = h => { };
  readonly HttpClient http; readonly JavaScriptSerializer js = new JavaScriptSerializer { MaxJsonLength = 20000000 };
  public Sunucu(HttpMessageHandler m = null) { http = m == null ? new HttpClient() : new HttpClient(m); http.Timeout = TimeSpan.FromMinutes(10); }
  static long Simdi() { return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds; }
  async Task<byte[]> Iste(HttpMethod yontem, string yol, string tok, HttpContent govde) {
    using (var q = new HttpRequestMessage(yontem, Url + yol)) {
      q.Headers.Add("apikey", Anahtar); if (tok != null) q.Headers.TryAddWithoutValidation("Authorization", "Bearer " + tok); q.Content = govde;
      HttpResponseMessage c; byte[] b;
      try { c = await http.SendAsync(q).ConfigureAwait(false); b = await c.Content.ReadAsByteArrayAsync().ConfigureAwait(false); } catch (HttpRequestException) { throw new Hata("baglanti"); } catch (TaskCanceledException) { throw new Hata("baglanti"); } catch (IOException) { throw new Hata("baglanti"); }
      using (c) {
        if (c.IsSuccessStatusCode) return b;
        string k = null; try { var j = js.DeserializeObject(Encoding.UTF8.GetString(b)) as Dictionary<string, object>; if (j != null) foreach (var a in new[] { "hata", "error_code", "message", "error" }) if (k == null && j.ContainsKey(a)) k = j[a] as string; } catch (ArgumentException) { } catch (InvalidOperationException) { }
        int d = (int)c.StatusCode; throw new Hata(d == 401 ? "giris_gerekli" : d == 429 ? "cok_deneme" : k ?? "sunucu", d);
      }
    }
  }
  async Task<object> Json(string yol, string tok, object govde) {
    var b = await Iste(HttpMethod.Post, yol, tok, new StringContent(js.Serialize(govde), Encoding.UTF8, "application/json")).ConfigureAwait(false);
    var s = Encoding.UTF8.GetString(b); return s.Length == 0 ? null : ((Dictionary<string, object>)js.DeserializeObject("{\"v\":" + s + "}"))["v"]; // tek değerler de (true, "kimlik") sorunsuz okunsun
  }
  static void Yerles(Hesap h, object o) { var j = (Dictionary<string, object>)o; h.erisim = (string)j["access_token"]; h.yenile = (string)j["refresh_token"]; h.biter = Simdi() + Convert.ToInt64(j["expires_in"]); }
  async Task<string> Jeton(Hesap h) {
    if (h.biter > Simdi() + 60) return h.erisim;
    await h.kilit.WaitAsync().ConfigureAwait(false);
    try {
      if (h.biter > Simdi() + 60) return h.erisim;
      try { Yerles(h, await Json("/auth/v1/token?grant_type=refresh_token", null, new { refresh_token = h.yenile }).ConfigureAwait(false)); } catch (Hata e) { if (e.Durum == 400) throw new Hata("giris_gerekli"); throw; }
      Sakla(h); return h.erisim;
    } finally { h.kilit.Release(); }
  }
  async Task<object> Rpc(Hesap h, string ad, object g) { return await Json("/rest/v1/rpc/" + ad, await Jeton(h).ConfigureAwait(false), g).ConfigureAwait(false); }
  static string S(IDictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) ? v as string : null; }
  static bool B(IDictionary<string, object> d, string k) { object v; return d.TryGetValue(k, out v) && v is bool && (bool)v; }

  public static string AdDuzelt(string s) { s = s.Trim().TrimStart('@').ToLower(new System.Globalization.CultureInfo("tr-TR")); foreach (var c in new[] { "ıi", "şs", "ğg", "üu", "öo", "çc" }) s = s.Replace(c[0], c[1]); return s; }
  // Hesap açar, kurtarma kodunu döndürür.
  public async Task<string> HesapAc(string ad, string sifre) { var j = (Dictionary<string, object>)await Json("/functions/v1/kayit", null, new { ad, sifre }).ConfigureAwait(false); return S(j, "kod") ?? ""; }
  async Task Dogrula(Hesap h, string sifre) { try { Yerles(h, await Json("/auth/v1/token?grant_type=password", null, new { email = h.ad + "@ucur.invalid", password = sifre }).ConfigureAwait(false)); } catch (Hata e) { if (e.Kod == "invalid_credentials") throw new Hata("yanlis_sifre"); throw; } }
  public async Task<string> YeniKod(string ad, string sifre) { return S((Dictionary<string, object>)await Json("/functions/v1/kayit", null, new Dictionary<string, string> { { "is", "kod" }, { "ad", ad }, { "sifre", sifre } }).ConfigureAwait(false), "kod") ?? ""; }
  // Eski şifre denetlenir, yenisi konur. Sunucu öteki cihazların oturumunu kapatır, bu bilgisayar açık kalır.
  public async Task SifreDegis(Hesap h, string eski, string yeni) {
    await Dogrula(new Hesap { ad = h.ad }, eski).ConfigureAwait(false);
    try { await Iste(HttpMethod.Put, "/auth/v1/user", await Jeton(h).ConfigureAwait(false), new StringContent(js.Serialize(new { password = yeni }), Encoding.UTF8, "application/json")).ConfigureAwait(false); } catch (Hata e) { if (e.Kod == "weak_password") throw new Hata("sifre_zayif"); if (e.Kod == "same_password") throw new Hata("sifre_ayni"); throw; }
  }
  public async Task<Hesap> Gir(string ad, string sifre, string cihazAdi, Hesap eski = null) {
    var h = new Hesap { ad = ad }; await Dogrula(h, sifre).ConfigureAwait(false);
    // Bu bilgisayar hesapta zaten duruyorsa aynı cihaz olarak sürer: bekleyen dosyaları, adı ve yazıcısı kalır.
    if (eski != null && eski.ad == ad && eski.rsa != null && (await Cihazlar(h).ConfigureAwait(false)).Any(c => S(c, "id") == eski.cihaz)) { h.rsa = eski.rsa; h.cihaz = eski.cihaz; return h; }
    var p = await Task.Run(() => Kripto.RsaUret()).ConfigureAwait(false); h.RsaKoy(p);
    h.cihaz = (string)await Rpc(h, "cihaz_ekle", new { p_tur = "bilgisayar", p_ad = cihazAdi, p_anahtar = Kripto.Spki(p) }).ConfigureAwait(false); return h;
  }
  public Task Yazicilar(Hesap h, List<YaziciBilgi> l) { return Rpc(h, "cihaz_yazicilar", new { p_cihaz = h.cihaz, p_yazicilar = l.Select(y => new { y.ad, y.renk, y.arkali, y.a3 }).ToArray() }); }
  static List<Dictionary<string, object>> Dizi(object o) { return ((IEnumerable)o).Cast<Dictionary<string, object>>().ToList(); }
  public async Task<List<Dictionary<string, object>>> KisilerTam(Hesap h) { return Dizi(await Rpc(h, "kisilerim", new { }).ConfigureAwait(false)); }
  public async Task<List<Dictionary<string, object>>> Cihazlar(Hesap h) { return Dizi(((Dictionary<string, object>)await Rpc(h, "ben", new { }).ConfigureAwait(false))["cihazlar"]); }
  // Gönderdiğim ve henüz alınmamış dosyalar. Adını yalnızca gönderen cihaz açabilir.
  public async Task<List<Dictionary<string, object>>> Gidenler(Hesap h) {
    var l = Dizi(await Rpc(h, "gidenler", new { p_cihaz = h.cihaz }).ConfigureAwait(false));
    await Task.Run(() => { foreach (var d in l) try { var b = (Dictionary<string, object>)js2().DeserializeObject(Encoding.UTF8.GetString(Kripto.Ac(h.Rsa().Ac(Convert.FromBase64String(S(d, "benim"))), 'b', Convert.FromBase64String(S(d, "bilgi"))))); d["dosya"] = S(b, "ad"); } catch (Exception) { /* başka cihazdan gönderilmiş */ } }).ConfigureAwait(false); return l;
  }
  public async Task GonderiSil(Hesap h, string id) { await Rpc(h, "gonderi_sil", new { p_gonderi = id }).ConfigureAwait(false); try { await Iste(HttpMethod.Delete, "/storage/v1/object/dosyalar/" + id, await Jeton(h).ConfigureAwait(false), null).ConfigureAwait(false); } catch (Hata) { /* saatlik bakım siler */ } }
  public Task CihazAd(Hesap h, string id, string ad) { return Rpc(h, "cihaz_ad", new { p_cihaz = id, p_ad = ad }); }
  public Task CihazYazici(Hesap h, string id, string yazici) { return Rpc(h, "cihaz_yazici", new { p_cihaz = id, p_yazici = yazici }); }
  public async Task<List<string>> Okuldakiler(Hesap h) { return ((IEnumerable)await Rpc(h, "okuldakiler", new { }).ConfigureAwait(false)).Cast<string>().ToList(); }
  public async Task<List<Dictionary<string, object>>> Ortaklar(Hesap h) { return Dizi(await Rpc(h, "ortaklar", new { }).ConfigureAwait(false)); }
  public Task CihazOrtak(Hesap h, bool acik) { return Rpc(h, "cihaz_ortak", new { p_cihaz = h.cihaz, p_acik = acik }); }
  public async Task<string> OkulGir(Hesap h, string kod) { return await Rpc(h, "okul_gir", new { p_kod = kod }).ConfigureAwait(false) as string; }
  public async Task<string> OkulYenile(Hesap h) { return (string)await Rpc(h, "okul_kod_yenile", new { }).ConfigureAwait(false); }
  public Task CihazCikar(Hesap h, string id) { return Rpc(h, "cihaz_sil", new { p_cihaz = id }); }
  public Task CihazSil(Hesap h) { return Rpc(h, "cihaz_sil", new { p_cihaz = h.cihaz }); }
  public Task Karar(Hesap h, string ad, string karar) { return Rpc(h, "kisi_karar", new { p_ad = ad, p_karar = karar }); }
  public async Task<List<string>> Kisiler(Hesap h) { return ((IEnumerable)await Rpc(h, "kisilerim", new { }).ConfigureAwait(false)).Cast<Dictionary<string, object>>().Where(k => S(k, "durum") == "kabul").Select(k => S(k, "ad")).ToList(); }
  public async Task<List<KeyValuePair<string, string>>> Alici(Hesap h, string ad) {
    var a = (Dictionary<string, object>)await Rpc(h, "alici", new { p_ad = ad, p_cihaz = h.cihaz }).ConfigureAwait(false);
    return ((IEnumerable)a["cihazlar"]).Cast<Dictionary<string, object>>().Select(c => new KeyValuePair<string, string>(S(c, "id"), S(c, "anahtar"))).ToList();
  }
  public async Task<List<Gelen>> Gelenler(Hesap h) {
    var l = ((IEnumerable)await Rpc(h, "gelenler", new { p_cihaz = h.cihaz }).ConfigureAwait(false)).Cast<Dictionary<string, object>>().ToList();
    return await Task.Run(() => l.Select(d => {
      var g = new Gelen { id = S(d, "id"), kimden = S(d, "kimden"), cihaz = S(d, "cihaz"), kendim = B(d, "kendim"), onay = B(d, "onay"), ortak = B(d, "ortak"), dost = B(d, "dost"), ad = "Açılamayan dosya", tur = "" };
      try {
        g.h = h.Rsa().Ac(Convert.FromBase64String(S(d, "anahtar")));
        var b = (Dictionary<string, object>)js2().DeserializeObject(Encoding.UTF8.GetString(Kripto.Ac(g.h, 'b', Convert.FromBase64String(S(d, "bilgi"))))); g.ad = S(b, "ad") ?? "dosya"; g.tur = S(b, "tur") ?? ""; g.yap = S(b, "yap"); g.yazici = S(b, "yazici"); g.ayar = b.ContainsKey("ayar") ? Tercih.Oku(b["ayar"]) : null; g.boyut = b.ContainsKey("boyut") ? Convert.ToInt64(b["boyut"]) : 0;
      } catch (Exception) { g.bozuk = true; }
      return g;
    }).ToList()).ConfigureAwait(false);
  }
  static JavaScriptSerializer js2() { return new JavaScriptSerializer(); }
  public async Task<byte[]> Indir(Hesap h, Gelen g) {
    var b = await Iste(HttpMethod.Get, "/storage/v1/object/authenticated/dosyalar/" + g.id, await Jeton(h).ConfigureAwait(false), null).ConfigureAwait(false);
    return await Task.Run(() => Kripto.Ac(g.h, 'd', b)).ConfigureAwait(false);
  }
  public async Task Alindi(Hesap h, Gelen g) {
    var son = await Rpc(h, "teslim_al", new { p_gonderi = g.id, p_cihaz = h.cihaz }).ConfigureAwait(false);
    if (son is bool && (bool)son) try { await Iste(HttpMethod.Delete, "/storage/v1/object/dosyalar/" + g.id, await Jeton(h).ConfigureAwait(false), null).ConfigureAwait(false); } catch (Hata) { /* saatlik bakım siler */ }
  }
  static Dictionary<string, object> Bilgi(string ad, string tur, long boyut, string yap, Tercih t, string yazici) { var d = new Dictionary<string, object> { { "ad", ad }, { "tur", tur }, { "boyut", boyut } }; if (yap != null) { d["yap"] = yap; if (t != null) d["ayar"] = t.Yaz(); if (!string.IsNullOrEmpty(yazici)) d["yazici"] = yazici; } return d; }
  public Task YazdirAyar(Hesap h, Tercih t) { return Rpc(h, "yazdir_ayar", new { p = t == null ? null : t.Yaz() }); }
  public async Task<Dictionary<string, object>> Ben(Hesap h) { return (Dictionary<string, object>)await Rpc(h, "ben", new { }).ConfigureAwait(false); }
  public async Task Gonder(Hesap h, string kime, string yol, string hedef = null, string yap = null, Tercih ayar_ = null, string yazici = null, KeyValuePair<string, string>? ortak = null) {
    var f = new FileInfo(yol); if (f.Length + 65 > 50000000) throw new Hata("buyuk"); if (f.Length == 0) throw new Hata("bos");
    var a = ortak != null ? new List<KeyValuePair<string, string>> { ortak.Value } : await Alici(h, kime).ConfigureAwait(false); if (ortak == null && hedef != null) { a = a.Where(c => c.Key == hedef).ToList(); if (a.Count == 0) throw new Hata("hedef_yok"); } if (a.Count == 0) throw new Hata(kime == h.ad ? "baska_cihaz_yok" : "cihaz_yok");
    byte[] k = Kripto.Rastgele(64), veri = null; string bilgi = null; object[] an = null;
    await Task.Run(() => {
      var ad = f.Name.Length > 180 ? f.Name.Substring(0, 170) + f.Extension : f.Name;
      veri = Kripto.Kilitle(k, 'd', File.ReadAllBytes(yol)); bilgi = Convert.ToBase64String(Kripto.Kilitle(k, 'b', Encoding.UTF8.GetBytes(js2().Serialize(Bilgi(ad, Tur(f.Extension), f.Length, yap, ayar_, yazici)))));
      an = a.Select(c => (object)new { cihaz = c.Key, anahtar = Convert.ToBase64String(Kripto.Rsa(Kripto.SpkiOku(c.Value)).Sar(k)) }).ToArray();
    }).ConfigureAwait(false);
    if (veri.Length > 50000000) throw new Hata("buyuk");
    var id = (string)await (ortak != null ? Rpc(h, "ortak_basla", new { p_hedef = ortak.Value.Key, p_cihaz = h.cihaz, p_bilgi = bilgi, p_boyut = veri.Length, p_anahtar = ((dynamic)an[0]).anahtar }) : Rpc(h, "gonderi_basla", new { p_ad = kime, p_cihaz = h.cihaz, p_bilgi = bilgi, p_boyut = veri.Length, p_anahtarlar = an })).ConfigureAwait(false);
    var ic = new ByteArrayContent(veri); ic.Headers.TryAddWithoutValidation("Content-Type", "application/octet-stream");
    await Iste(HttpMethod.Post, "/storage/v1/object/dosyalar/" + id, await Jeton(h).ConfigureAwait(false), ic).ConfigureAwait(false);
    await Rpc(h, "gonderi_hazir", new { p_gonderi = id }).ConfigureAwait(false);
    try { var benim = await Task.Run(() => Convert.ToBase64String(Kripto.Rsa(new System.Security.Cryptography.RSAParameters { Modulus = Convert.FromBase64String(h.rsa["n"]), Exponent = new byte[] { 1, 0, 1 } }).Sar(k))).ConfigureAwait(false); await Rpc(h, "gonderi_benim", new { p_gonderi = id, p_benim = benim }).ConfigureAwait(false); } catch (Exception) { /* yalnızca kendi listemde adı görünmez */ }
    try { await Json("/functions/v1/bildir", await Jeton(h).ConfigureAwait(false), new { gonderi = id }).ConfigureAwait(false); } catch (Hata) { /* bildirim gitmese de dosya gitti */ }
  }
  static readonly Dictionary<string, string> Turler = new Dictionary<string, string> { { ".pdf", "application/pdf" }, { ".jpg", "image/jpeg" }, { ".jpeg", "image/jpeg" }, { ".png", "image/png" }, { ".webp", "image/webp" }, { ".gif", "image/gif" }, { ".txt", "text/plain" }, { ".mp3", "audio/mpeg" }, { ".mp4", "video/mp4" }, { ".zip", "application/zip" },
    { ".doc", "application/msword" }, { ".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document" }, { ".xls", "application/vnd.ms-excel" }, { ".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" }, { ".ppt", "application/vnd.ms-powerpoint" }, { ".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation" } };
  static string Tur(string uz) { string t; return Turler.TryGetValue(uz.ToLowerInvariant(), out t) ? t : ""; }
}
}
