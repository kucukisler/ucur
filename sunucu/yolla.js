// Bir gönderinin alınmamış alıcı cihazlarına bildirim yollar. Dosya adı kilitli olduğu için bildirimde yazmaz.
import { bildirimIstegi, anahtarUret, uygunAdres } from './push.js';
export async function bildirimAnahtari(db) {
  const al = async () => (await db.from('ayarlar').select('deger').eq('ad', 'bildirim').maybeSingle()).data?.deger;
  const v = await al(); if (v) return v;
  await db.from('ayarlar').upsert({ ad: 'bildirim', deger: await anahtarUret() }, { onConflict: 'ad', ignoreDuplicates: true });
  return await al();
}
export async function yolla(db, gonderi, son = false) {
  const { data: g } = await db.from('gonderiler').select('gonderen,alici').eq('id', gonderi).maybeSingle(); if (!g) return 0;
  const { data: hs } = await db.from('hesaplar').select('id,ad').in('id', [g.gonderen, g.alici]), ad = (i) => hs?.find((h) => h.id === i)?.ad ?? '';
  const { data: t } = await db.from('teslimler').select('cihazlar(id,bildirim)').eq('gonderi', gonderi).eq('alindi', false);
  const k = await bildirimAnahtari(db), veri = JSON.stringify({ kimden: g.gonderen === g.alici ? '' : ad(g.gonderen), hesap: ad(g.alici), son });
  let giden = 0;
  await Promise.all((t ?? []).map(async ({ cihazlar: ci }) => {
    if (!ci?.bildirim || !uygunAdres(ci.bildirim.endpoint)) return;
    try {
      const { url, ...ist } = await bildirimIstegi(ci.bildirim, veri, k);
      const y = await fetch(url, { ...ist, redirect: 'manual', signal: AbortSignal.timeout(8000) });
      if (y.ok) giden++; else if (y.status === 404 || y.status === 410) await db.from('cihazlar').update({ bildirim: null }).eq('id', ci.id);
    } catch { /* bu cihaza gitmedi */ }
  }));
  return giden;
}
