// iPhone kestirmesi. POST form {anahtar}: seçilecek kişiler, satır satır. POST form {anahtar, kime, dosya}: gönderir.
// Kestirme dosyayı kilitleyemediği için dosya burada, bellekte kilitlenir; açık hali hiçbir yere yazılmaz.
// Yanıtlar düz yazıdır, kestirme olduğu gibi ekrana basar.
import { createClient } from 'npm:@supabase/supabase-js@2';
import { kilitle, sar, b64 } from './cekirdek.js';
import { yolla } from './yolla.js';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
const y = (s: string) => new Response(s, { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
const HATA: Record<string, string> = { anahtar_gecersiz: 'Kestirme anahtarı geçersiz. Uçur’da Hesaplar > Cihazlarım > iPhone kestirmesi bölümünden yenisini al.', kisi_yok: 'Bu adda biri yok.', gonderilemedi: 'Bu kişiye dosya gönderemiyorsun.', onay_bekliyor: 'Bu kişi seni henüz kabul etmedi.', cok_hizli: 'Saatte en çok 60 dosya gidebilir.', alan_dolu_kisi: 'Alınmayı bekleyen dosyaların çok yer tutuyor.', alan_dolu: 'Uçur şu an dolu, sonra yeniden dene.', cihaz_yok: 'Bu kişi henüz hiçbir cihazda oturum açmamış.' };
const UZ: Record<string, string> = { 'application/pdf': '.pdf', 'image/jpeg': '.jpg', 'image/png': '.png', 'image/heic': '.heic', 'video/quicktime': '.mov', 'video/mp4': '.mp4', 'text/plain': '.txt' };
const KENDIM = 'Kendime', YAZDIR = 'Kendime, yazdır', IKISI = 'Kendime, kaydet ve yazdır';
async function cagir(ad: string, p: Record<string, unknown>) { const { data, error } = await db.rpc(ad, p); if (error) throw new Error(error.message); return data; }
Deno.serve(async (q) => {
  if (q.method !== 'POST') return y('Uçur kestirme adresi.');
  if (Number(q.headers.get('content-length') ?? 0) > 20500000) return y('Kestirmeyle en çok 20 MB gider. Daha büyüğünü Uçur’un içinden gönder.');
  try {
    const f = [...(await q.formData()).entries()].map(([k, v]) => [k.trim().toLocaleLowerCase('tr'), v] as [string, FormDataEntryValue]);
    const yazi = (k: string) => String(f.find(([a, v]) => a === k && typeof v === 'string')?.[1] ?? '').trim(), an = yazi('anahtar'), kime = yazi('kime');
    const p_oz = [...new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(an)))].map((b) => b.toString(16).padStart(2, '0')).join('');
    const { ben, kisiler } = await cagir('kestirme_kim', { p_oz });
    const t = ben.yazdir, ek = t ? ` (${t.kagit}, ${t.renk ? 'renkli' : 'siyah beyaz'}, ${t.yuz === 2 ? 'arkalı önlü' : 'tek yüz'}, ${t.adet} adet)` : '';
    if (!kime) {
      const pc = ben.cihazlar.some((c: { tur: string }) => c.tur === 'bilgisayar');
      return y([KENDIM, ...(pc ? [YAZDIR + ek, IKISI + ek] : []), ...kisiler.filter((k: { durum: string }) => k.durum === 'kabul').slice(0, 40).map((k: { ad: string }) => k.ad)].join('\n'));
    }
    // Alanın adı farklı yazılmış olsa da gelen dosya bulunur.
    const d = f.map(([, v]) => v).find((v): v is File => v instanceof File && v.size > 0);
    if (!d) {
      const g = f.find(([a]) => a === 'dosya');
      // Dosya türünde alan varsa istek multipart gelir; dosya yoksa kestirme oynat düğmesiyle çalıştırılmıştır.
      if (!g && (q.headers.get('content-type') ?? '').startsWith('multipart/')) return y('Kestirme hazır ✓ Şimdi bir dosyada Paylaş > Uçur ile dene.');
      return y(!g ? 'Dosya alanı gelmedi. İkinci URL kutusunda dosya adlı alan yok.' : g[1] instanceof File || !g[1] ? 'Kestirme hazır ✓ Şimdi bir dosyada Paylaş > Uçur ile dene.' : 'Dosya yerine yazı geldi. İkinci URL kutusunda dosya alanını sil, türü Dosya olan yeni bir alan ekle.');
    }
    if (d.size > 20000000) return y('Kestirmeyle en çok 20 MB gider. Daha büyüğünü Uçur’un içinden gönder.');
    const yap = kime.startsWith(YAZDIR) ? 'yazdir' : kime.startsWith(IKISI) ? 'ikisi' : undefined, kendim = kime === KENDIM || !!yap, p_ad = kendim ? ben.ad : kime.replace(/^@/, '');
    const a = await cagir('kestirme_alici', { p_oz, p_ad });
    if (!a.cihazlar.length) return y(kendim ? 'Hesabında başka cihaz yok. Önce bilgisayarında Uçur’a gir.' : HATA.cihaz_yok);
    let ad = d.name || 'dosya'; const tur = (d.type || '').split(';')[0]; if (!/\.[^.]{1,10}$/.test(ad)) ad += UZ[tur] ?? ''; if (ad.length > 180) ad = ad.slice(0, 90) + '…' + ad.slice(-80);
    const h = crypto.getRandomValues(new Uint8Array(64)), veri = await kilitle(h, 'd', await d.arrayBuffer());
    const p_bilgi = b64(await kilitle(h, 'b', new TextEncoder().encode(JSON.stringify({ ad, tur, boyut: d.size, yap, ayar: yap ? ben.yazdir ?? undefined : undefined }))));
    const p_anahtarlar = await Promise.all(a.cihazlar.map(async (c: { id: string; anahtar: string }) => ({ cihaz: c.id, anahtar: await sar(h, c.anahtar) })));
    const id = await cagir('kestirme_basla', { p_oz, p_ad, p_bilgi, p_boyut: veri.length, p_anahtarlar });
    const { error } = await db.storage.from('dosyalar').upload(id, veri, { contentType: 'application/octet-stream' });
    if (error) return y('Dosya yüklenemedi, yeniden dene.');
    await cagir('kestirme_hazir', { p_oz, p_gonderi: id });
    const { data: g } = await db.from('gonderiler').update({ bildirildi: true }).eq('id', id).eq('bildirildi', false).select('id').maybeSingle(); if (g) await yolla(db, id);
    return y(kendim ? (yap ? 'Uçtu, bilgisayarında yazdırılacak.' : 'Uçtu, diğer cihazlarına iniyor.') : `Uçtu: @${p_ad}`);
  } catch (e) { return y(HATA[(e as Error).message] ?? 'Gönderilemedi, yeniden dene.'); }
});
