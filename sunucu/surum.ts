// Windows programının sürüm bilgisi. GET: yayındaki sürüm {surum, sha256, url, imza}.
// POST {jeton, surum, sha256, url}: yeni sürümü imzalayıp yayına alır. Jeton tek kullanımlıktır, yalnızca veritabanı sahibi SQL ile koyabilir.
// İmza anahtarı burada üretilir, hiçbir yanıtta dışarı verilmez.
import { createClient } from 'npm:@supabase/supabase-js@2';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
const K = crypto.subtle, T = { name: 'RSASSA-PKCS1-v1_5', hash: 'SHA-256' };
const y = (o: unknown, s = 200) => new Response(JSON.stringify(o), { status: s, headers: { 'content-type': 'application/json', 'cache-control': 'no-store' } });
const al = async (ad: string) => (await db.from('ayarlar').select('deger').eq('ad', ad).maybeSingle()).data?.deger;
Deno.serve(async (q) => {
  try {
    if (q.method === 'GET') return y((await al('surum')) ?? { surum: 0 });
    if (q.method !== 'POST') return y({ hata: 'yontem' }, 405);
    const { jeton, surum, sha256, url } = await q.json();
    if (typeof jeton !== 'string' || jeton.length < 32 || !Number.isInteger(surum) || !/^[0-9a-f]{64}$/.test(sha256) || !/^https:\/\/github\.com\/kucukisler\/ucur\/raw\/[0-9a-f]{40}\/Ucur\.exe$/.test(url)) return y({ hata: 'gecersiz' }, 400);
    const { data: j } = await db.from('ayarlar').delete().eq('ad', 'surum_jeton').eq('deger', JSON.stringify(jeton)).select('ad').maybeSingle();
    if (!j) return y({ hata: 'yetki' }, 403);
    if (!(await al('surum_imza'))) {
      const c = await K.generateKey({ ...T, modulusLength: 2048, publicExponent: new Uint8Array([1, 0, 1]) }, true, ['sign', 'verify']) as CryptoKeyPair;
      await db.from('ayarlar').upsert({ ad: 'surum_imza', deger: await K.exportKey('jwk', c.privateKey) }, { onConflict: 'ad', ignoreDuplicates: true });
    }
    const a = await al('surum_imza'), ozel = await K.importKey('jwk', a, T, false, ['sign']);
    const im = new Uint8Array(await K.sign(T, ozel, new TextEncoder().encode(`ucur|${surum}|${sha256}`)));
    const deger = { surum, sha256, url, imza: btoa(String.fromCharCode(...im)) };
    const { error } = await db.from('ayarlar').upsert({ ad: 'surum', deger }, { onConflict: 'ad' });
    return error ? y({ hata: 'yazilamadi' }, 500) : y({ ...deger, acik: a.n });
  } catch { return y({ hata: 'sunucu' }, 500); }
});
