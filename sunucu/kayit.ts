// {ad, sifre}: hesap açar. {is:'kurtar', ad, kod, sifre}: kodla yeni şifre koyar. {is:'kod', ad, sifre}: yeni kurtarma kodu verir.
// Kurtarma kodunun kendisi saklanmaz, yalnızca özeti durur. Her kullanımda yeni kod verilir.
import { createClient } from 'npm:@supabase/supabase-js@2';
const U = Deno.env.get('SUPABASE_URL')!, GIZ = Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, AY = { auth: { persistSession: false, autoRefreshToken: false } };
const db = createClient(U, GIZ, AY);
const H = { 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Headers': 'authorization, apikey, content-type, x-client-info', 'Content-Type': 'application/json' };
const c = (kod: number, o: unknown) => new Response(JSON.stringify(o), { status: kod, headers: H });
const ozet = async (s: string) => [...new Uint8Array(await crypto.subtle.digest('SHA-256', new TextEncoder().encode(s)))].map((b) => b.toString(16).padStart(2, '0')).join('');
const HARF = 'ABCDEFGHJKMNPQRSTUVWXYZ23456789'; // karışan 0/O, 1/I/L yok
const kodUret = () => { let s = ''; while (s.length < 16) for (const b of crypto.getRandomValues(new Uint8Array(16))) if (b < 248 && s.length < 16) s += HARF[b % 31]; return s; };
const ozle = (hesap: string, kod: string) => ozet(`ucur-kod|${hesap}|${kod}`);
async function yeniKod(hesap: string) {
  const kod = kodUret(), { error } = await db.from('kurtarma').upsert({ hesap, oz: await ozle(hesap, kod), an: new Date().toISOString() });
  return error ? null : kod.match(/.{4}/g)!.join('-');
}
Deno.serve(async (q) => {
  if (q.method === 'OPTIONS') return new Response(null, { headers: H });
  if (q.method !== 'POST') return c(405, { hata: 'yontem' });
  let ad = '', sifre = '', is = '', kod = '';
  try { const j = await q.json(); ad = String(j.ad ?? '').trim().toLowerCase(); sifre = String(j.sifre ?? ''); is = String(j.is ?? ''); kod = String(j.kod ?? '').toUpperCase().replace(/[^A-Z0-9]/g, ''); } catch { return c(400, { hata: 'gecersiz' }); }
  if (ad.length < 3 || ad.length > 20 || !/^[a-z0-9]+([._][a-z0-9]+)*$/.test(ad)) return c(400, { hata: 'ad_gecersiz' });
  if (sifre.length < 8 || new TextEncoder().encode(sifre).length > 72) return c(400, { hata: is === 'kod' ? 'yanlis_sifre' : 'sifre_kisa' });
  const ip = (q.headers.get('x-forwarded-for') ?? '').split(',')[0].trim();
  const iz = (await ozet('ucur|' + ip + '|' + GIZ)).slice(0, 24), once = new Date(Date.now() - 3600e3).toISOString();
  const { count: biri } = await db.from('denemeler').select('*', { count: 'exact', head: true }).eq('iz', iz).gt('an', once);
  const { count: hepsi } = await db.from('denemeler').select('*', { count: 'exact', head: true }).gt('an', once);
  if ((biri ?? 0) >= 60 || (hepsi ?? 0) >= 300) return c(429, { hata: 'cok_deneme' });
  await db.from('denemeler').insert({ iz });
  const { data: h } = await db.from('hesaplar').select('id').eq('ad', ad).maybeSingle();
  if (is === 'kod') {
    const { error } = await createClient(U, GIZ, AY).auth.signInWithPassword({ email: ad + '@ucur.invalid', password: sifre });
    if (!h || error) return c(400, { hata: 'yanlis_sifre' });
    const k = await yeniKod(h.id); return k ? c(200, { kod: k }) : c(500, { hata: 'sunucu' });
  }
  if (is === 'kurtar') {
    if (!h || kod.length !== 16) return c(400, { hata: 'kod_yanlis' });
    const oz = await ozle(h.id, kod), { data: k } = await db.from('kurtarma').select('oz').eq('hesap', h.id).eq('oz', oz).maybeSingle();
    if (!k) return c(400, { hata: 'kod_yanlis' });
    const { error } = await db.auth.admin.updateUserById(h.id, { password: sifre });
    if (error) return c(400, { hata: error.code === 'weak_password' ? 'sifre_zayif' : 'sunucu' });
    return c(200, { ad, kod: await yeniKod(h.id) });
  }
  if (is) return c(400, { hata: 'gecersiz' });
  if (h) return c(409, { hata: 'ad_alinmis' });
  const { data, error } = await db.auth.admin.createUser({ email: ad + '@ucur.invalid', password: sifre, email_confirm: true });
  if (error || !data.user) return c(error?.code === 'email_exists' ? 409 : 400, { hata: error?.code === 'email_exists' ? 'ad_alinmis' : error?.code === 'weak_password' ? 'sifre_zayif' : 'acilamadi' });
  const { error: e2 } = await db.from('hesaplar').insert({ id: data.user.id, ad });
  if (e2) { await db.auth.admin.deleteUser(data.user.id); return c(409, { hata: 'ad_alinmis' }); }
  return c(200, { ad, kod: await yeniKod(data.user.id) });
});
