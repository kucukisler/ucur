// Süresi geçen ya da herkesin aldığı dosyaları siler, son gününe girenler için bir kez haber verir.
// Girdi almaz; kim çağırırsa çağırsın yalnızca bitmiş olanları temizler.
import { createClient } from 'npm:@supabase/supabase-js@2';
import { yolla } from './yolla.js';
const db = createClient(Deno.env.get('SUPABASE_URL')!, Deno.env.get('SUPABASE_SERVICE_ROLE_KEY')!, { auth: { persistSession: false } });
Deno.serve(async () => {
  const { data, error } = await db.rpc('bitenler');
  if (error) return new Response('hata', { status: 500 });
  const idler = (data ?? []) as string[];
  if (idler.length) {
    const { error: e } = await db.storage.from('dosyalar').remove(idler);
    if (e) return new Response('hata', { status: 500 });
    await db.from('gonderiler').delete().in('id', idler);
  }
  const { data: son } = await db.rpc('bitecekler');
  for (const id of ((son ?? []) as string[]).slice(0, 200)) await yolla(db, id, true);
  await db.from('denemeler').delete().lt('an', new Date(Date.now() - 86400e3).toISOString());
  return new Response('tamam');
});
