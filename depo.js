// Cihazdaki küçük kayıt: hesaplar (gizli anahtar dışarı çıkarılamaz halde) ve Paylaş'tan gelip gönderilmeyi bekleyen dosya.
self.depo = (() => {
  let s, bellek = null; const M = { hesaplar: new Map(), gecici: new Map() };
  const ac = () => s ??= new Promise((ok) => {
    try {
      const r = indexedDB.open('ucur', 1);
      r.onupgradeneeded = () => { r.result.createObjectStore('hesaplar'); r.result.createObjectStore('gecici'); };
      r.onsuccess = () => ok(r.result); r.onerror = () => { bellek = M; ok(null); };
    } catch { bellek = M; ok(null); }
  });
  const is = async (t, yontem, ...a) => {
    const d = await ac();
    if (bellek) { const m = bellek[t]; return yontem === 'get' ? m.get(a[0]) : yontem === 'getAll' ? [...m.values()] : yontem === 'put' ? void m.set(a[1], a[0]) : void m.delete(a[0]); }
    return new Promise((ok, red) => { const x = d.transaction(t, yontem.startsWith('get') ? 'readonly' : 'readwrite'), r = x.objectStore(t)[yontem](...a); x.oncomplete = () => ok(r.result); x.onerror = x.onabort = () => red(x.error); });
  };
  return { oku: (t, k) => is(t, 'get', k), hepsi: (t) => is(t, 'getAll'), yaz: (t, k, v) => is(t, 'put', v, k), sil: (t, k) => is(t, 'delete', k) };
})();
