// GET: bildirim açık anahtarı. POST {gonderi}: gönderinin alıcı cihazlarına bir kez bildirim yollar; yalnızca gönderen çağırabilir.
import { createClient } from 'npm:@supabase/supabase-js@2';
import { bildirimAnahtari, yolla } from './yolla.js';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
const H = { 'Access-Control-Allow-Origin': '*', 'Access-Control-Allow-Headers': 'authorization, apikey, content-type, x-client-info', 'Content-Type': 'application/json' };
const c = (kod: number, o: unknown) => new Response(JSON.stringify(o), { status: kod, headers: H });
Deno.serve(async (q) => {
  if (q.method === 'OPTIONS') return new Response(null, { headers: H });
  if (q.method === 'GET') { const k = await bildirimAnahtari(db); return k ? c(200, { anahtar: k.acik }) : c(500, { hata: 'sunucu' }); }
  if (q.method !== 'POST') return c(405, { hata: 'yontem' });
  const { data: { user } } = await db.auth.getUser((q.headers.get('authorization') ?? '').replace(/^Bearer /, ''));
  if (!user) return c(401, { hata: 'giris_gerekli' });
  const { gonderi } = await q.json().catch(() => ({}));
  if (!/^[0-9a-f-]{36}$/.test(String(gonderi))) return c(400, { hata: 'gecersiz' });
  const { data: g } = await db.from('gonderiler').update({ bildirildi: true }).eq('id', gonderi).eq('gonderen', user.id).eq('hazir', true).eq('bildirildi', false).select('id').maybeSingle();
  return c(200, { giden: g ? await yolla(db, gonderi) : 0 });
});
