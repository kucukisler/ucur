// Kendini güncelleme. Yeni sürüm yalnızca bizim imzamızı taşıyorsa ve dosya özeti tutuyorsa yerine konur.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Ucur {
public static class Guncelle {
  public const int Surum = 13;
  public static string Bilgi = "https://nbmkpvgjmxjdsjqdzsor.supabase.co/functions/v1/surum", Kaynak = "https://github.com/kucukisler/ucur/raw/", Acik = "t-bmhP7ljQKow8Mq-dU4L1g8ahtEh85vh2idZ-03Q5HeNO3V_EJe3yUyQ_NMTTbMOWgybtoiE61oNqCDK1DauVcWB2udAh3HvKQVeCrivoV_2hNJs1ArwZ9Nc0d74KGzPqQaIPKyujnORkvbpsrEKDpEgwP4ZdGCXB8aTBAi6nCm_429HfjH0eW7xmYV2JEsjktdlguyTPqkSPPR4zu51Yq5c2PyH9p6owhAloY9WLKjJ5O2P9FRlC7Gcd7bshnxyXodbL0JrjEQFCk2LWsdK-7vYJLN4nDjwb_rAAS_Bk-aBNeEKD-BwuFLNczYrMeP3H3F2ddHfwbKRcgO2LBXAQ", Exe = System.Windows.Forms.Application.ExecutablePath;
  static readonly HttpClient Web = new HttpClient { Timeout = TimeSpan.FromMinutes(5) };
  static byte[] Coz(string s) { s = s.Replace('-', '+').Replace('_', '/'); return Convert.FromBase64String(s.PadRight((s.Length + 3) / 4 * 4, '=')); }
  static bool Bizden(int s, string ozet, string imza) { using (var r = new RSACryptoServiceProvider()) { r.PersistKeyInCsp = false; r.ImportParameters(new RSAParameters { Modulus = Coz(Acik), Exponent = new byte[] { 1, 0, 1 } }); return r.VerifyData(Encoding.UTF8.GetBytes("ucur|" + s + "|" + ozet), "SHA256", Coz(imza)); } }
  static string Ozet(byte[] b) { using (var h = SHA256.Create()) return string.Concat(h.ComputeHash(b).Select(x => x.ToString("x2"))); }
  public enum Sonuc { Yok, Hazir, Inmedi, Yazilamadi }
  // Çalışan program silinemez ama adı değiştirilebilir: eskisi kenara alınır, yenisi aynı ada konur.
  public static async Task<Sonuc> Bak() {
    Dictionary<string, object> d; int s; string ozet, url;
    try {
      d = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(await Web.GetStringAsync(Bilgi).ConfigureAwait(false)); s = Convert.ToInt32(d["surum"]); if (s <= Surum) return Sonuc.Yok;
      ozet = (string)d["sha256"]; url = (string)d["url"]; if (!url.StartsWith(Kaynak, StringComparison.Ordinal) || !Bizden(s, ozet, (string)d["imza"])) return Sonuc.Yok;
    } catch (Exception) { return Sonuc.Yok; }
    byte[] b; try { b = await Web.GetByteArrayAsync(url).ConfigureAwait(false); } catch (Exception) { return Sonuc.Inmedi; }
    if (Ozet(b) != ozet) return Sonuc.Inmedi; // okul ağı dosya yerine uyarı sayfası da verebilir
    string yeni = Exe + ".yeni", eski = Exe + ".eski"; bool kenarda = false;
    try { File.WriteAllBytes(yeni, b); if (File.Exists(eski)) File.Delete(eski); File.Move(Exe, eski); kenarda = true; File.Move(yeni, Exe); return Sonuc.Hazir; } catch (Exception e) {
      System.Diagnostics.Trace.WriteLine(e); if (kenarda && !File.Exists(Exe)) try { File.Move(eski, Exe); } catch (Exception) { } try { File.Delete(yeni); } catch (Exception) { } return Sonuc.Yazilamadi;
    }
  }
  public static void Temizle() { foreach (var u in new[] { ".eski", ".yeni" }) try { if (File.Exists(Exe + u)) File.Delete(Exe + u); } catch (Exception) { /* sonraki açılışta */ } }
}
}
