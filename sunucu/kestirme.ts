// iPhone kestirmesi. POST form {anahtar}: seçilecek kişiler, satır satır. POST form {anahtar, kime, dosya}: gönderir.
// Kestirme dosyayı kilitleyemediği için dosya burada, bellekte kilitlenir; açık hali hiçbir yere yazılmaz.
// Yanıtlar düz yazıdır, kestirme olduğu gibi ekrana basar.
import { createClient } from 'npm:@supabase/supabase-js@2';
import { kilitle, sar, b64 } from './cekirdek.js';
import { yolla } from './yolla.js';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
const y = (s: string) => new Response(s, { headers: { 'Content-Type': 'text/plain; charset=utf-8' } });
const HATA: Record<string, string> = { anahtar_gecersiz: 'Kestirme anahtarı geçersiz. Uçur’da Hesaplar > Cihazlarım > iPhone kestirmesi bölümünden yenisini al.', kisi_yok: 'Bu adda biri yok.', gonderilemedi: 'Bu kişiye dosya gönderemiyorsun.', onay_bekliyor: 'Bu kişi seni henüz kabul etmedi.', ortak_kapali: 'Bu bilgisayar artık herkese açık değil.', yuklenemedi: 'Dosya yüklenemedi, yeniden dene.', ortak_buyuk: 'Ortak yazıcıya en çok 20 MB gider.', cok_hizli: 'Saatte en çok 60 dosya gidebilir.', alan_dolu_kisi: 'Alınmayı bekleyen dosyaların çok yer tutuyor.', alan_dolu: 'Uçur şu an dolu, sonra yeniden dene.', cihaz_yok: 'Bu kişi henüz hiçbir cihazda oturum açmamış.' };
const UZ: Record<string, string> = { 'application/pdf': '.pdf', 'image/jpeg': '.jpg', 'image/png': '.png', 'image/heic': '.heic', 'video/quicktime': '.mov', 'video/mp4': '.mp4', 'text/plain': '.txt' };
const KENDIM = 'Kendime';
type Ortak = { id: string; tur: string; ad: string; kimin: string; anahtar: string; dost: boolean; yazicilar?: { ad: string }[] };
async function cagir(ad: string, p: Record<string, unknown>) { const { data, error } = await db.rpc(ad, p); if (error) throw new Error(error.message); return data; }
Deno.serve(async (q) => {
  if (q.method !== 'POST') return y('Uçur kestirme adresi.');
  if (Number(q.headers.get('content-length') ?? 0) > 20500000) return y('Kestirmeyle en çok 20 MB gider. Daha büyüğünü Uçur’un içinden gönder.');
  try {
    const f = [...(await q.formData()).entries()].map(([k, v]) => [k.trim().toLocaleLowerCase('tr'), v] as [string, FormDataEntryValue]);
    const yazi = (k: string) => String(f.find(([a, v]) => a === k && typeof v === 'string')?.[1] ?? '').trim(), an = yazi('anahtar'), kime = yazi('kime');
    const p_oz = [...new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(an)))].map((b) => b.toString(16).padStart(2, '0')).join('');
    const { ben, kisiler, ortaklar, cihaz, anahtar: benim } = await cagir('kestirme_kim', { p_oz });
    const t = ben.yazdir, ek = t ? ` (${t.kagit}, ${t.renk ? 'renkli' : 'siyah beyaz'}, ${t.yuz === 2 ? 'arkalı önlü' : 'tek yüz'}, ${t.adet} adet)` : '';
    type Pc = { id: string; tur: string; ad: string; yazici?: string; yazicilar?: { ad: string }[] };
    type Secim = { yazi: string; ad?: string; yap?: string; pc?: Pc; ort?: Ortak; yazici?: string };
    const pcler = (ben.cihazlar as Pc[]).filter((c) => c.tur === 'bilgisayar' && c.id !== cihaz).slice(0, 5), okul = (ortaklar as Ortak[]).slice(0, 12);
    // Her bilgisayar için: kaydet, yazıcı başına yazdır, ikisi de. Tek yazıcı varsa adı yazılmaz.
    const satirlar = (bas: string, p: Pc, ort?: Ortak): Secim[] => {
      const yz = (p.yazicilar ?? []).slice(0, 5), cok = yz.length > 1;
      return [{ yazi: `${bas}: kaydet`, pc: p, ort }, ...(cok ? yz.map((z) => ({ yazi: `${bas}: yazdır, ${z.ad}${ek}`, yap: 'yazdir', pc: p, ort, yazici: z.ad })) : [{ yazi: `${bas}: yazdır${ek}`, yap: 'yazdir', pc: p, ort, yazici: ort ? undefined : p.yazici }]), { yazi: `${bas}: kaydet ve yazdır${ek}`, yap: 'ikisi', pc: p, ort, yazici: ort ? undefined : p.yazici }];
    };
    const secenek: Secim[] = [{ yazi: KENDIM }, ...pcler.flatMap((p) => satirlar(p.ad, p)), ...okul.flatMap((p) => satirlar(p.ad, p, p)), ...kisiler.filter((k: { durum: string }) => k.durum === 'kabul').slice(0, 40).map((k: { ad: string }) => ({ yazi: k.ad, ad: k.ad }))];
    if (!kime) return y(secenek.map((s) => s.yazi).join('\n'));
    // Alanın adı farklı yazılmış olsa da gelen dosya bulunur.
    const d = f.map(([, v]) => v).find((v): v is File => v instanceof File && v.size > 0);
    if (!d) {
      const g = f.find(([a]) => a === 'dosya');
      // Dosya türünde alan varsa istek multipart gelir; dosya yoksa kestirme oynat düğmesiyle çalıştırılmıştır.
      if (!g && (q.headers.get('content-type') ?? '').startsWith('multipart/')) return y('Kestirme hazır ✓ Şimdi bir dosyada Paylaş > Uçur ile dene.');
      return y(!g ? 'Dosya alanı gelmedi. İkinci URL kutusunda dosya adlı alan yok.' : g[1] instanceof File || !g[1] ? 'Kestirme hazır ✓ Şimdi bir dosyada Paylaş > Uçur ile dene.' : 'Dosya yerine yazı geldi. İkinci URL kutusunda dosya alanını sil, türü Dosya olan yeni bir alan ekle.');
    }
    if (d.size > 20000000) return y('Kestirmeyle en çok 20 MB gider. Daha büyüğünü Uçur’un içinden gönder.');
    const sade = (m: string) => m.replace(/ \([^()]*\)$/, ''), sec = secenek.find((s) => s.yazi === kime) ?? secenek.find((s) => sade(s.yazi) === sade(kime));
    if (!sec) return y('Seçtiğin yer artık listede yok. Yeniden dene.');
    const { yap, pc, ort } = sec, p_ad = ort ? ort.kimin : sec.ad ?? ben.ad;
    // Okul bilgisayarına "kaydet" olağan gönderimdir, o bilgisayarda ilk seferde kabul edilir. Yazdırma ayrı yoldan, onaysız gider.
    const basilacak = ort && yap, a = basilacak && yap === 'yazdir' ? { cihazlar: [] } : await cagir('kestirme_alici', { p_oz, p_ad });
    if (pc) a.cihazlar = a.cihazlar.filter((c: { id: string }) => c.id === pc.id);
    if (!a.cihazlar.length && !(basilacak && yap === 'yazdir')) return y(pc ? 'Bu bilgisayar artık yok.' : sec.ad ? HATA.cihaz_yok : 'Hesabında başka cihaz yok. Önce bilgisayarında Uçur’a gir.');
    let ad = d.name || 'dosya'; const tur = (d.type || '').split(';')[0]; if (!/\.[^.]{1,10}$/.test(ad)) ad += UZ[tur] ?? ''; if (ad.length > 180) ad = ad.slice(0, 90) + '…' + ad.slice(-80);
    if (basilacak && !(ort.dost ? /\.(pdf|jpe?g|png|gif|bmp|tiff?|docx?|rtf|odt|txt|xlsx?|ods|csv|pptx?|odp)$/i : /\.(pdf|jpe?g|png|gif|bmp|tiff?)$/i).test(ad)) return y('Ortak yazıcıya PDF ve resim gider. Word dosyasını PDF olarak kaydedip gönder.');
    const ham = await d.arrayBuffer();
    const gonder = async (yapNe: string | undefined, ortak: boolean) => {
      const h = crypto.getRandomValues(new Uint8Array(64)), veri = await kilitle(h, 'd', ham);
      const p_bilgi = b64(await kilitle(h, 'b', new TextEncoder().encode(JSON.stringify({ ad, tur, boyut: d.size, yap: yapNe, ayar: yapNe ? ben.yazdir ?? undefined : undefined, yazici: yapNe ? sec.yazici ?? undefined : undefined }))));
      let id: string;
      if (ortak) id = await cagir('kestirme_ortak_basla', { p_oz, p_hedef: ort!.id, p_bilgi, p_boyut: veri.length, p_anahtar: await sar(h, ort!.anahtar) });
      else id = await cagir('kestirme_basla', { p_oz, p_ad, p_bilgi, p_boyut: veri.length, p_anahtarlar: await Promise.all(a.cihazlar.map(async (c: { id: string; anahtar: string }) => ({ cihaz: c.id, anahtar: await sar(h, c.anahtar) }))) });
      const { error } = await db.storage.from('dosyalar').upload(id, veri, { contentType: 'application/octet-stream' });
      if (error) throw new Error('yuklenemedi');
      await cagir('kestirme_hazir', { p_oz, p_gonderi: id });
      const { data: g } = await db.from('gonderiler').update({ bildirildi: true, benim: await sar(h, benim) }).eq('id', id).eq('bildirildi', false).select('id').maybeSingle(); if (g) await yolla(db, id);
    };
    if (!basilacak) await gonder(yap, false); else { if (yap === 'ikisi') await gonder(undefined, false); await gonder('yazdir', true); }
    if (ort && yap !== 'yazdir' && !ort.dost) return y(`Uçtu: ${ort.ad}. İlk seferde o bilgisayarda Kabul et’e basılmalı.`);
    return y(pc ? (yap ? `Uçtu, ${pc.ad} yazdıracak.` : `Uçtu: ${pc.ad}`) : sec.ad ? `Uçtu: @${p_ad}` : 'Uçtu, diğer cihazlarına iniyor.');
  } catch (e) { return y(HATA[(e as Error).message] ?? 'Gönderilemedi, yeniden dene.'); }
});
