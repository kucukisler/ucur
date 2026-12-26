// Uçur çekirdeği: şifreleme ve sunucu. Ekrandan bağımsızdır; Windows programı aynı biçimi kullanır.
// Kilitli biçim: tür(1: 'd' dosya, 'b' bilgi) | iv(16) | AES-256-CBC | HMAC-SHA-256(32, öncekilerin tümü)
// 64 baytlık anahtar (32 AES + 32 HMAC) her alıcı cihaz için RSA-OAEP-SHA256 ile sarılır.
const K = crypto.subtle, yaz = new TextEncoder(), oku = new TextDecoder();
export const b64 = (a) => { a = new Uint8Array(a); let s = ''; for (let i = 0; i < a.length; i += 32768) s += String.fromCharCode(...a.subarray(i, i + 32768)); return btoa(s); };
export const coz64 = (s) => Uint8Array.from(atob(s), (c) => c.charCodeAt(0));
export const hata = (kod) => Object.assign(new Error(kod), { kod });

const RSA = { name: 'RSA-OAEP', hash: 'SHA-256' };
export async function ciftUret() {
  const c = await K.generateKey({ ...RSA, modulusLength: 2048, publicExponent: new Uint8Array([1, 0, 1]) }, false, ['encrypt', 'decrypt']);
  return { gizli: c.privateKey, acik: b64(await K.exportKey('spki', c.publicKey)) };
}
async function anahtarlar(h, is) {
  return [await K.importKey('raw', h.slice(0, 32), 'AES-CBC', false, is === 'kilit' ? ['encrypt'] : ['decrypt']),
    await K.importKey('raw', h.slice(32, 64), { name: 'HMAC', hash: 'SHA-256' }, false, is === 'kilit' ? ['sign'] : ['verify'])];
}
export async function kilitle(h, tur, veri) {
  const [a, m] = await anahtarlar(h, 'kilit'), iv = crypto.getRandomValues(new Uint8Array(16));
  const s = new Uint8Array(await K.encrypt({ name: 'AES-CBC', iv }, a, veri)), c = new Uint8Array(17 + s.length + 32);
  c[0] = tur.charCodeAt(0); c.set(iv, 1); c.set(s, 17);
  c.set(new Uint8Array(await K.sign('HMAC', m, c.subarray(0, 17 + s.length))), 17 + s.length);
  return c;
}
export async function ac(h, tur, veri) {
  const c = new Uint8Array(veri), n = c.length - 32;
  if (n < 33 || c[0] !== tur.charCodeAt(0)) throw hata('bozuk');
  const [a, m] = await anahtarlar(h, 'ac');
  if (!await K.verify('HMAC', m, c.subarray(n), c.subarray(0, n))) throw hata('bozuk');
  return new Uint8Array(await K.decrypt({ name: 'AES-CBC', iv: c.subarray(1, 17) }, a, c.subarray(17, n)));
}
export const sar = async (h, acik) => b64(await K.encrypt(RSA, await K.importKey('spki', coz64(acik), RSA, false, ['encrypt']), h));
const sarCoz = async (s, gizli) => { try { return new Uint8Array(await K.decrypt(RSA, gizli, coz64(s))); } catch { throw hata('bozuk'); } };

export const AZAMI = 50000000;
export const adDuzelt = (s) => s.trim().replace(/^@/, '').toLocaleLowerCase('tr').replace(/[ışğüöç]/g, (c) => 'isguoc'['ışğüöç'.indexOf(c)]);

// oturum: {ad, erisim, yenile, biter, cihaz, tur, gizli}. sakla(oturum) her değişiklikte çağrılır.
export function sunucu({ url, anahtar, al = (...a) => fetch(...a), xhr = globalThis.XMLHttpRequest, sakla = async () => {}, kilit = (ad, f) => f() }) {
  async function iste(yol, { tok, govde, yontem = 'POST', ham } = {}) {
    let c;
    try {
      c = await al(url + yol, { method: yontem, headers: { apikey: anahtar, ...(tok ? { Authorization: 'Bearer ' + tok } : {}), ...(govde !== undefined ? { 'Content-Type': 'application/json' } : {}) }, body: govde === undefined ? undefined : JSON.stringify(govde) });
    } catch { throw hata('baglanti'); }
    if (c.ok) return ham ? c.arrayBuffer() : c.json().catch(() => null);
    const j = await c.json().catch(() => ({})), kod = j.hata || j.error_code || j.message || j.error || '';
    throw Object.assign(hata(c.status === 401 ? 'giris_gerekli' : c.status === 429 ? 'cok_deneme' : kod || 'sunucu'), { durum: c.status });
  }
  const yerles = (o, j) => Object.assign(o, { erisim: j.access_token, yenile: j.refresh_token, biter: Date.now() + j.expires_in * 1000 });
  // Yenileme anahtarı tek kullanımlık: aynı anda iki kez istenmesin.
  const jeton = async (o) => o.biter > Date.now() + 60000 ? o.erisim : kilit('ucur-' + o.ad, async (guncel) => {
    if (guncel && guncel.yenile !== o.yenile) Object.assign(o, { erisim: guncel.erisim, yenile: guncel.yenile, biter: guncel.biter });
    if (o.biter > Date.now() + 60000) return o.erisim;
    try { yerles(o, await iste('/auth/v1/token?grant_type=refresh_token', { govde: { refresh_token: o.yenile } })); } catch (e) {
      throw e.durum === 400 ? hata('giris_gerekli') : e;
    }
    await sakla(o); return o.erisim;
  });
  const rpc = async (o, ad, govde = {}) => iste('/rest/v1/rpc/' + ad, { tok: await jeton(o), govde });
  const yukle = async (o, id, veri, ilerle) => {
    const h = { apikey: anahtar, Authorization: 'Bearer ' + await jeton(o), 'Content-Type': 'application/octet-stream' }, u = url + '/storage/v1/object/dosyalar/' + id;
    if (!xhr) { let c; try { c = await al(u, { method: 'POST', headers: h, body: veri }); } catch { throw hata('baglanti'); } if (!c.ok) throw hata('yuklenemedi'); ilerle(1); return; }
    await new Promise((ok, red) => {
      const x = new xhr(); x.open('POST', u); for (const k in h) x.setRequestHeader(k, h[k]);
      x.upload.onprogress = (e) => e.lengthComputable && ilerle(e.loaded / e.total);
      x.onload = () => x.status < 300 ? ok() : red(hata('yuklenemedi')); x.onerror = x.ontimeout = () => red(hata('baglanti')); x.send(veri);
    });
  };
  return {
    hesapAc: (ad, sifre) => iste('/functions/v1/kayit', { govde: { ad, sifre } }),
    kurtar: (ad, kod, sifre) => iste('/functions/v1/kayit', { govde: { is: 'kurtar', ad, kod, sifre } }),
    yeniKod: (ad, sifre) => iste('/functions/v1/kayit', { govde: { is: 'kod', ad, sifre } }),
    async gir(ad, sifre) {
      try { return yerles({ ad }, await iste('/auth/v1/token?grant_type=password', { govde: { email: ad + '@ucur.invalid', password: sifre } })); } catch (e) {
        throw e.kod === 'invalid_credentials' ? hata('yanlis_sifre') : e;
      }
    },
    // Eski şifre denetlenir, yenisi konur. Sunucu öteki cihazların oturumunu kapatır, bu cihaz açık kalır.
    async sifreDegis(o, eski, yeni) {
      await this.gir(o.ad, eski);
      try { await iste('/auth/v1/user', { tok: await jeton(o), yontem: 'PUT', govde: { password: yeni } }); } catch (e) { throw e.kod === 'weak_password' ? hata('sifre_zayif') : e.kod === 'same_password' ? hata('sifre_ayni') : e; }
    },
    async cihazEkle(o, tur, ad) {
      const c = await ciftUret(); o.cihaz = await rpc(o, 'cihaz_ekle', { p_tur: tur, p_ad: ad, p_anahtar: c.acik });
      o.gizli = c.gizli; o.tur = tur; await sakla(o); return o;
    },
    cihazSil: (o, id) => rpc(o, 'cihaz_sil', { p_cihaz: id }),
    bildirimYaz: (o, abonelik) => rpc(o, 'cihaz_bildirim', { p_cihaz: o.cihaz, p_abonelik: abonelik }),
    bildirimAnahtari: () => iste('/functions/v1/bildir', { yontem: 'GET' }).then((j) => j.anahtar),
    ben: (o) => rpc(o, 'ben'), kisiler: (o) => rpc(o, 'kisilerim'),
    kisiKarar: (o, ad, karar) => rpc(o, 'kisi_karar', { p_ad: ad, p_karar: karar }),
    uzat: (o, g) => rpc(o, 'gonderi_uzat', { p_gonderi: g.id, p_cihaz: o.cihaz }),
    yazdirAyar: (o, p) => rpc(o, 'yazdir_ayar', { p }),
    cihazAd: (o, id, ad) => rpc(o, 'cihaz_ad', { p_cihaz: id, p_ad: ad }), cihazYazici: (o, id, ad) => rpc(o, 'cihaz_yazici', { p_cihaz: id, p_yazici: ad }),
    // Gönderdiğim ve henüz alınmamış dosyalar. Adları yalnızca gönderen cihaz okuyabilir.
    async gidenler(o) {
      const l = await rpc(o, 'gidenler', { p_cihaz: o.cihaz });
      return Promise.all(l.map(async (g) => { try { return { ...g, ad: String(JSON.parse(oku.decode(await ac(await sarCoz(g.benim, o.gizli), 'b', coz64(g.bilgi)))).ad) }; } catch { return g; } }));
    },
    async gonderiSil(o, id) { await rpc(o, 'gonderi_sil', { p_gonderi: id }); await iste('/storage/v1/object/dosyalar/' + id, { tok: await jeton(o), yontem: 'DELETE' }).catch(() => {}); },
    kestirmeAc: (o) => rpc(o, 'kestirme_ac', { p_cihaz: o.cihaz }),
    davetAc: (o) => rpc(o, 'davet_ac'), davetBak: (kod) => iste('/rest/v1/rpc/davet_bak', { govde: { p_kod: kod } }), davetKabul: (o, kod) => rpc(o, 'davet_kabul', { p_kod: kod }),
    alici: (o, ad) => rpc(o, 'alici', { p_ad: ad, p_cihaz: o.cihaz }),
    ortaklar: (o) => rpc(o, 'ortaklar'), okuldakiler: (o) => rpc(o, 'okuldakiler'), okulGir: (o, kod) => rpc(o, 'okul_gir', { p_kod: kod }), okulYenile: (o) => rpc(o, 'okul_kod_yenile'),
    async gonder(o, kime, dosya, ilerle = () => {}, { yap, ayar, yazici, hedef, ortak } = {}) {
      if (dosya.size + 65 > AZAMI) throw hata('buyuk');
      if (!dosya.size) throw hata('bos');
      const a = ortak ? { cihazlar: [ortak] } : await this.alici(o, kime);
      if (hedef && !ortak) { a.cihazlar = a.cihazlar.filter((c) => c.id === hedef); if (!a.cihazlar.length) throw hata('hedef_yok'); }
      if (!a.cihazlar.length) throw hata(kime === o.ad ? 'baska_cihaz_yok' : 'cihaz_yok');
      const h = crypto.getRandomValues(new Uint8Array(64));
      let ad = dosya.name || 'dosya'; const uz = /\.[^.]{1,10}$/.exec(ad)?.[0] ?? '';
      if (ad.length > 180) ad = ad.slice(0, 180 - uz.length) + uz;
      const veri = await kilitle(h, 'd', await dosya.arrayBuffer());
      if (veri.length > AZAMI) throw hata('buyuk');
      const bilgi = b64(await kilitle(h, 'b', yaz.encode(JSON.stringify({ ad, tur: (dosya.type || '').slice(0, 120), boyut: dosya.size, yap, ayar: yap ? ayar || undefined : undefined, yazici: yap ? yazici || undefined : undefined }))));
      const anahtarlar = await Promise.all(a.cihazlar.map(async (c) => ({ cihaz: c.id, anahtar: await sar(h, c.anahtar) })));
      const id = ortak ? await rpc(o, 'ortak_basla', { p_hedef: ortak.id, p_cihaz: o.cihaz, p_bilgi: bilgi, p_boyut: veri.length, p_anahtar: anahtarlar[0].anahtar }) : await rpc(o, 'gonderi_basla', { p_ad: kime, p_cihaz: o.cihaz, p_bilgi: bilgi, p_boyut: veri.length, p_anahtarlar: anahtarlar });
      await yukle(o, id, veri, ilerle);
      await rpc(o, 'gonderi_hazir', { p_gonderi: id });
      try { if (!o.acik) { o.acik = await rpc(o, 'cihaz_anahtar', { p_cihaz: o.cihaz }); await sakla(o); } await rpc(o, 'gonderi_benim', { p_gonderi: id, p_benim: await sar(h, o.acik) }); } catch { /* yalnızca kendi listemde adı görünmez */ }
      jeton(o).then((tok) => iste('/functions/v1/bildir', { tok, govde: { gonderi: id } })).catch(() => {}); // bildirim gitmese de dosya gitti
      return id;
    },
    async gelenler(o) {
      const l = await rpc(o, 'gelenler', { p_cihaz: o.cihaz });
      return Promise.all(l.map(async (g) => {
        try { const h = await sarCoz(g.anahtar, o.gizli); const { ad, tur, boyut, yap } = JSON.parse(oku.decode(await ac(h, 'b', coz64(g.bilgi)))); return { ...g, h, ad: String(ad), tur: String(tur || ''), boyut, yap }; } catch { return { ...g, ad: 'Açılamayan dosya', tur: '', bozuk: true }; }
      }));
    },
    async indir(o, g) {
      const v = await iste('/storage/v1/object/authenticated/dosyalar/' + g.id, { tok: await jeton(o), yontem: 'GET', ham: true });
      return new File([await ac(g.h, 'd', v)], g.ad, { type: g.tur || 'application/octet-stream' });
    },
    async alindi(o, g) {
      if (await rpc(o, 'teslim_al', { p_gonderi: g.id, p_cihaz: o.cihaz })) await iste('/storage/v1/object/dosyalar/' + g.id, { tok: await jeton(o), yontem: 'DELETE' }).catch(() => {}); // silinmezse saatlik bakım siler
    },
  };
}
