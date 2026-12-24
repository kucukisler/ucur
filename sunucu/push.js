// Web Push: RFC 8291 (aes128gcm) şifreleme ve RFC 8292 (VAPID) imza.
const K = crypto.subtle, T = new TextEncoder();
const u64 = (a) => btoa(String.fromCharCode(...new Uint8Array(a))).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
const c64 = (s) => Uint8Array.from(atob(s.replace(/-/g, '+').replace(/_/g, '/')), (c) => c.charCodeAt(0));
const kat = (...p) => { const r = new Uint8Array(p.reduce((n, a) => n + a.length, 0)); let i = 0; for (const a of p) { r.set(a, i); i += a.length; } return r; };
const EC = { name: 'ECDH', namedCurve: 'P-256' }, ES = { name: 'ECDSA', namedCurve: 'P-256' };
const hkdf = async (ikm, salt, info, n) => new Uint8Array(await K.deriveBits({ name: 'HKDF', hash: 'SHA-256', salt, info }, await K.importKey('raw', ikm, 'HKDF', false, ['deriveBits']), n * 8));
export const uygunAdres = (u) => { try { const x = new URL(u); return x.protocol === 'https:' && !x.port && /^(fcm\.googleapis\.com|([a-z0-9-]+\.)+push\.apple\.com|([a-z0-9-]+\.)*push\.services\.mozilla\.com|([a-z0-9-]+\.)+notify\.windows\.com)$/.test(x.hostname); } catch { return false; } };
export async function anahtarUret() {
  const c = await K.generateKey(ES, true, ['sign', 'verify']);
  return { acik: u64(await K.exportKey('raw', c.publicKey)), gizli: await K.exportKey('jwk', c.privateKey) };
}
export async function bildirimIstegi(ab, metin, k) {
  const ua = c64(ab.keys.p256dh), c = await K.generateKey(EC, true, ['deriveBits']), as = new Uint8Array(await K.exportKey('raw', c.publicKey));
  const ortak = new Uint8Array(await K.deriveBits({ name: 'ECDH', public: await K.importKey('raw', ua, EC, false, []) }, c.privateKey, 256));
  const ikm = await hkdf(ortak, c64(ab.keys.auth), kat(T.encode('WebPush: info\0'), ua, as), 32), salt = crypto.getRandomValues(new Uint8Array(16));
  const cek = await hkdf(ikm, salt, T.encode('Content-Encoding: aes128gcm\0'), 16), iv = await hkdf(ikm, salt, T.encode('Content-Encoding: nonce\0'), 12);
  const s = new Uint8Array(await K.encrypt({ name: 'AES-GCM', iv }, await K.importKey('raw', cek, 'AES-GCM', false, ['encrypt']), kat(T.encode(metin), new Uint8Array([2]))));
  const body = kat(salt, new Uint8Array([0, 0, 16, 0, 65]), as, s);
  const { key_ops: _o, ext: _e, ...jwk } = k.gizli;
  const j = u64(T.encode('{"typ":"JWT","alg":"ES256"}')) + '.' + u64(T.encode(JSON.stringify({ aud: new URL(ab.endpoint).origin, exp: Math.floor(Date.now() / 1000) + 43200, sub: 'https://kucukisler.github.io/ucur/' })));
  const imza = await K.sign({ name: 'ECDSA', hash: 'SHA-256' }, await K.importKey('jwk', jwk, ES, false, ['sign']), T.encode(j));
  return { url: ab.endpoint, method: 'POST', body, headers: { 'Content-Encoding': 'aes128gcm', 'Content-Type': 'application/octet-stream', TTL: '604800', Urgency: 'high', Authorization: `vapid t=${j}.${u64(imza)}, k=${k.acik}` } };
}
