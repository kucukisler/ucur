// GET: bildirim açık anahtarı. POST {gonderi}: gönderinin alıcı cihazlarına bir kez bildirim yollar; yalnızca gönderen çağırabilir.
import { createClient } from 'npm:@supabase/supabase-js@2';
import { bildirimIstegi, anahtarUret, uygunAdres } from './push.js';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
const H = { 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Headers': 'authorization, apikey, content-type, x-client-info', 'Content-Type': 'application/json' };
const c = (kod: number, o: unknown) => new Response(JSON.stringify(o), { status: kod, headers: H });
async function anahtar() {
  const al = async () => (await db.from('ayarlar').select('deger').eq('ad', 'bildirim').maybeSingle()).data?.deger;
  const v = await al(); if (v) return v;
  await db.from('ayarlar').upsert({ ad: 'bildirim', deger: await anahtarUret() }, { onConflict: 'ad', ignoreDuplicates: true });
  return await al();
}
Deno.serve(async (q) => {
  if (q.method === 'OPTIONS') return new Response(null, { headers: H });
  const k = await anahtar(); if (!k) return c(500, { hata: 'sunucu' });
  if (q.method === 'GET') return c(200, { anahtar: k.acik });
  if (q.method !== 'POST') return c(405, { hata: 'yontem' });
  const { data: { user } } = await db.auth.getUser((q.headers.get('authorization') ?? '').replace(/^Bearer /, ''));
  if (!user) return c(401, { hata: 'giris_gerekli' });
  const { gonderi } = await q.json().catch(() => ({}));
  if (!/^[0-9a-f-]{36}$/.test(String(gonderi))) return c(400, { hata: 'gecersiz' });
  const { data: g } = await db.from('gonderiler').update({ bildirildi: true }).eq('id', gonderi).eq('gonderen', user.id).eq('hazir', true).eq('bildirildi', false).select('gonderen,alici').maybeSingle();
  if (!g) return c(200, { giden: 0 });
  const { data: hs } = await db.from('hesaplar').select('id,ad').in('id', [g.gonderen, g.alici]);
  const ad = (i: string) => hs?.find((h) => h.id === i)?.ad ?? '';
  const { data: t } = await db.from('teslimler').select('cihazlar(id,bildirim)').eq('gonderi', gonderi).eq('alindi', false);
  const veri = JSON.stringify({ kimden: g.gonderen === g.alici ? '' : ad(g.gonderen), hesap: ad(g.alici) });
  let giden = 0;
  await Promise.all((t ?? []).map(async (x) => {
    const ci = x.cihazlar as unknown as { id: string; bildirim: { endpoint: string; keys: { p256dh: string; auth: string } } | null };
    if (!ci?.bildirim || !uygunAdres(ci.bildirim.endpoint)) return;
    try {
      const { url, ...ist } = await bildirimIstegi(ci.bildirim, veri, k);
      const y = await fetch(url, { ...ist, redirect: 'manual', signal: AbortSignal.timeout(8000) });
      if (y.ok) giden++; else if (y.status === 404 || y.status === 410) await db.from('cihazlar').update({ bildirim: null }).eq('id', ci.id);
    } catch { /* bu cihaza gitmedi */ }
  }));
  return c(200, { giden });
});
