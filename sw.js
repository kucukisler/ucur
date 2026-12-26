// Arka plan işçisi: Paylaş menüsünden gelen dosya, bildirimler, çevrimdışı açılış.
importScripts('depo.js');
const SURUM = 'ucur-17', KABUK = ['./', 'uygulama.js', 'stil.css', 'cekirdek.js', 'depo.js', 'lexend-a.woff2', 'lexend-b.woff2', 'simge-192.png', 'ucus.mp3', 'manifest.webmanifest'];
self.addEventListener('install', (e) => e.waitUntil(caches.open(SURUM).then((c) => c.addAll(KABUK.map((u) => new Request(u, { cache: 'reload' })))).then(() => self.skipWaiting())));
self.addEventListener('activate', (e) => e.waitUntil(caches.keys().then((l) => Promise.all(l.filter((k) => k.startsWith('ucur-') && k !== SURUM).map((k) => caches.delete(k)))).then(() => self.clients.claim())));
self.addEventListener('fetch', (e) => {
  const u = new URL(e.request.url), kok = new URL(self.registration.scope);
  if (u.origin !== kok.origin || !u.pathname.startsWith(kok.pathname)) return;
  if (e.request.method === 'POST' && u.pathname === kok.pathname + 'paylas') {
    e.respondWith((async () => {
      try {
        const l = (await e.request.formData()).getAll('dosya').filter((d) => d instanceof File && d.size);
        await depo.yaz('gecici', 'paylasim', { an: Date.now(), dosyalar: l });
      } catch { return Response.redirect('./?paylasim=hata', 303); }
      return Response.redirect('./?paylasim=1', 303);
    })());
  } else if (e.request.method === 'GET') {
    // Önce ağ: yeni sürüm hemen gelsin. Ağ yoksa saklanan kabuk açılır.
    e.respondWith((u.pathname.endsWith('.exe') ? fetch(e.request) : fetch(e.request.url, { cache: 'no-cache' })).then((c) => {
      if (c.ok && !u.search && !u.pathname.endsWith('.exe')) { const k = c.clone(); e.waitUntil(caches.open(SURUM).then((x) => x.put(e.request, k))); }
      return c;
    }).catch(async () => (await caches.match(e.request, { ignoreSearch: true })) || (e.request.mode === 'navigate' ? caches.match('./') : Response.error())));
  }
});
self.addEventListener('push', (e) => {
  let v = {}; try { v = e.data.json(); } catch { /* boş bildirim */ }
  // Uçur ekranda açıksa haberin sesi yerine sayfanın kendi sesi çalar.
  e.waitUntil(self.clients.matchAll({ type: 'window' }).then((acik) => Promise.all([
    self.registration.showNotification(v.son ? 'Bekleyen dosyan yarın silinecek' : v.kimden ? `@${v.kimden} sana dosya gönderdi` : 'Dosyan geldi', { body: v.son ? 'Açıp 7 gün daha bekletebilirsin.' : v.hesap ? '@' + v.hesap : '', icon: 'simge-192.png', badge: 'rozet.png', tag: 'gelen-' + (v.hesap || ''), renotify: true, silent: !v.son && acik.some((c) => c.visibilityState === 'visible'), data: { hesap: v.hesap } }),
    ...acik.map((c) => c.postMessage({ is: 'geldi' })),
  ])));
});
self.addEventListener('notificationclick', (e) => {
  e.notification.close(); const hesap = e.notification.data?.hesap || '';
  e.waitUntil(self.clients.matchAll({ type: 'window' }).then((l) => {
    if (l[0]) { l[0].postMessage({ is: 'ac', hesap }); return l[0].focus(); }
    return self.clients.openWindow('./?gelen=' + encodeURIComponent(hesap));
  }));
});
