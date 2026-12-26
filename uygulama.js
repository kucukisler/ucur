import { sunucu, adDuzelt, hata } from './cekirdek.js';
const depo = self.depo, $ = (i) => document.getElementById(i), kok = $('kok'), sec = $('sec');
const UA = navigator.userAgent, IOS = /iPhone|iPad|iPod/.test(UA) || (/Mac/.test(UA) && navigator.maxTouchPoints > 1), ANDROID = /Android/.test(UA), WIN = /Windows NT/.test(UA), MOBIL = IOS || ANDROID;
const kurulu = matchMedia('(display-mode: standalone)').matches || navigator.standalone === true;
const api = sunucu({
  url: 'https://nbmkpvgjmxjdsjqdzsor.supabase.co', anahtar: 'sb_publishable_7NMO8bo2kOYcebWtkx26gA_CJ31d5XS',
  sakla: async (o) => { if (o.gizli && !o.cikti) await depo.yaz('hesaplar', o.ad, o); },
  kilit: (ad, f) => navigator.locks ? navigator.locks.request(ad, async () => f(await depo.oku('hesaplar', ad.slice(5)))) : f(),
  ...(self.UCUR_AYAR || {}),
});
// iOS 27 Kestirmeler'deki "betimle" kutusuna yapıştırılan kurulum komutu. Anahtar bilerek içinde değil.
const KOMUT = `Bu kestirmedeki bütün işlemleri sil ve tam olarak şu sırayla kur. Kestirmenin adı Uçur olsun, Paylaşma Sayfasında gösterilsin; dosya, görüntü, ortam ve PDF kabul etsin.

1. Metin işlemi: içinde yalnızca BURAYA_ANAHTAR yazsın.
2. URL İçeriğini Al: adres https://nbmkpvgjmxjdsjqdzsor.supabase.co/functions/v1/kestirme , yöntem POST, istek gövdesi Form. Tek alan: Metin türünde, adı anahtar, değeri 1. adımdaki Metin.
3. Metni Ayır: 2. adımın sonucu olan URL'nin İçeriği'ni Yeni Satırlar'a göre ayırsın.
4. Listeden Seç: 3. adımda ayrılan metinden seçtirsin, soru "Kime uçsun?" olsun.
5. URL İçeriğini Al: aynı adres, yöntem POST, istek gövdesi Form. Üç alan: Metin türünde anahtar = 1. adımdaki Metin; Metin türünde kime = 4. adımda Seçilen Öğe; DOSYA türünde dosya = Kestirme Girişi. dosya alanının türü kesinlikle Dosya olsun, Metin olmasın.
6. Bildirim Göster: 5. adımın sonucu olan URL'nin İçeriği'ni göstersin.

Alan adları küçük harfle tam olarak anahtar, kime, dosya olsun. Başka işlem ekleme.`;
const hafiza = { oku: (k) => { try { return localStorage.getItem('ucur-' + k); } catch { return null; } }, yaz: (k, v) => { try { localStorage.setItem('ucur-' + k, v); } catch { /* gizli sekme */ } } };

const HATA = {
  davet_bitti: 'Bu davetin süresi dolmuş. Arkadaşından yeni bağlantı iste.', davet_kendin: 'Bu senin davet bağlantın. Arkadaşına gönder.',
  okul_yanlis: 'Bu kodla bir okul bulunamadı. Yazımı denetle.', ortak_kapali: 'Bu bilgisayar artık herkese açık değil. Başka birini seç.', ortak_buyuk: 'Ortak yazıcıya en çok 20 MB gider.', ortak_tur: 'Ortak yazıcıya PDF ve resim gider. Word dosyasını PDF olarak kaydedip gönder.',
  hedef_yok: 'Seçtiğin bilgisayar artık hesabında değil. Başka birini seç.', gonderi_yok: 'Bu dosya zaten silinmiş.',
  baglanti: 'İnternete bağlanılamadı. Bağlantını denetleyip yeniden dene.', cok_deneme: 'Çok fazla deneme oldu. Biraz sonra yeniden dene.',
  kod_yanlis: 'Kullanıcı adı ya da kurtarma kodu yanlış.', yanlis_sifre: 'Kullanıcı adı ya da şifre yanlış.', ad_alinmis: 'Bu ad alınmış, başka bir ad dene.', ad_gecersiz: 'Ad 3-20 karakter olsun; harf, rakam, nokta ve alt çizgi kullan.',
  sifre_ayni: 'Yeni şifre eskisiyle aynı.', sifre_eski: 'Şimdiki şifren yanlış.', sifre_kisa: 'Şifre en az 8 karakter olsun.', sifre_zayif: 'Bu şifre çok kolay, başka bir şifre dene.', kisi_yok: 'Bu adda biri yok. Yazımı denetle.',
  baska_cihaz_yok: 'Hesabında başka cihaz yok. Önce bilgisayarında da Uçur’a gir.', cihaz_yok: 'Bu kişi henüz hiçbir cihazda oturum açmamış.', cihaz_siniri: 'Bu hesapta 10 cihaz var. Birini çıkar, sonra devam et.',
  gonderilemedi: 'Bu kişiye dosya gönderemiyorsun.', onay_bekliyor: 'Bu kişi seni henüz kabul etmedi. Etmeden daha fazla dosya gitmez.', cok_hizli: 'Saatte en çok 60 dosya gidebilir. Biraz bekle.',
  alan_dolu_kisi: 'Alınmayı bekleyen dosyaların çok yer tutuyor. Alınınca yer açılır.', alan_dolu: 'Uçur şu an dolu. Biraz sonra yeniden dene.', buyuk: 'Dosya 50 MB’tan büyük, gönderilemez.', bos: 'Bu dosya boş.',
  bozuk: 'Dosya açılamadı. Gönderenden yeniden iste.', yuklenemedi: 'Dosya yüklenemedi, yeniden dene.', giris_gerekli: 'Oturumun kapanmış, yeniden gir.',
};
const mesaj = (e) => { if (!e?.kod) console.error(e); return HATA[e?.kod] || 'Bir sorun çıktı, yeniden dene.'; };
const kodYaz = (k) => k ? k.slice(0, 4) + '-' + k.slice(4) : '';
const e_ = (s) => String(s ?? '').replace(/[&<>"']/g, (c) => `&#${c.charCodeAt(0)};`);
const boy = (n) => n < 1e6 ? Math.max(1, Math.round(n / 1e3)) + ' KB' : (n / 1e6).toLocaleString('tr', { maximumFractionDigits: 1 }) + ' MB';
const kalan = (g) => { const s = (new Date(g.biter) - Date.now()) / 36e5; return s < 24 ? 'bugün silinir' : s < 48 ? 'yarın silinir' : Math.floor(s / 24) + ' gün sonra silinir'; };
const tercihYaz = (t) => t ? `${t.kagit}, ${t.renk ? 'renkli' : 'siyah beyaz'}, ${t.yuz === 2 ? 'arkalı önlü' : 'tek yüz'}, ${t.adet} adet` : 'Yazıcının kendi ayarıyla';
// Yazdırma tek bilgisayara gider: kendi bilgisayarım ya da herkese açılmış ortak yazıcı. Kendi bilgisayarım yoksa ve
// birden çok ortak yazıcı varsa seçtirilir, kâğıt yanlış odadan çıkmasın. Yalnızca kaydetmede seçim yoksa bütün cihazlara iner.
const hedefler = () => S.kime !== S.ben.ad ? S.ortak.filter((c) => c.kimin === S.kime) : [...S.pcler, ...S.ortak];
const hedefPc = () => { const l = hedefler(); if (S.kime !== S.ben.ad) return S.yap ? l.find((c) => c.id === S.hedef) || l[0] : null; if (!S.yap) return l.find((c) => c.id === S.hedefK) || null; return l.find((c) => c.id === S.hedef) || S.pcler[0] || (l.length === 1 ? l[0] : null); };
const hedefYaz = () => { const p = hedefPc(); if (S.kime !== S.ben.ad && !p) return S.yap ? !S.okul ? 'Yazdırmak için okul kodunu gir' : `@${S.kime} bilgisayarında Uçur eski ya da yazdırma kapatılmış` : `@${S.kime} alacak`; return !p ? S.yap ? 'Hangi bilgisayar yazdırsın?' : 'Bütün cihazlarıma' : S.yap ? `${p.ad}, ${p.yazici ? p.yazici + ', ' : ''}${tercihYaz(S.yazdir)}` : p.ad; };
const yazdirilir = (g) => /\.(pdf|jpe?g|png|webp|gif)$/i.test(g.ad);
const TUR = { pdf: 'PDF', doc: 'Word', docx: 'Word', xls: 'Excel', xlsx: 'Excel', ppt: 'PowerPoint', pptx: 'PowerPoint', jpg: 'Resim', jpeg: 'Resim', png: 'Resim', heic: 'Resim', webp: 'Resim', mp4: 'Video', mov: 'Video', mp3: 'Ses', m4a: 'Ses', opus: 'Ses', zip: 'ZIP', txt: 'Metin' };
const parca = (ad) => { const m = /^(.+)\.([^.]{1,10})$/.exec(ad); return m ? { a: m[1], t: TUR[m[2].toLowerCase()] || m[2].toUpperCase() } : { a: ad, t: 'Dosya' }; };

const LOGO = '<svg width="32" height="32" viewBox="0 0 34 34" aria-hidden="true"><rect width="34" height="34" rx="10" fill="#d63a22"/><path d="M11 23L23 11M13 11h10v10" fill="none" stroke="#fff" stroke-width="3.4" stroke-linecap="round" stroke-linejoin="round"/></svg>';
const DOSYA = '<svg width="30" height="36" viewBox="0 0 46 56" aria-hidden="true"><path d="M4 2h26l12 12v40H4z" fill="#fff" stroke="#2a1a33" stroke-width="4" stroke-linejoin="round"/><path d="M12 26h20M12 35h20M12 44h12" stroke="#d63a22" stroke-width="4" stroke-linecap="round"/></svg>';
const cizgi = (d) => `<svg width="22" height="20" viewBox="0 0 44 40" fill="none" stroke="#fff" stroke-width="4" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">${d}</svg>`;
const PC = cizgi('<rect x="4" y="4" width="36" height="24" rx="4"/><path d="M22 28v8M13 36h18"/>'), TEL = cizgi('<rect x="12" y="2" width="20" height="36" rx="5"/><path d="M20 31h4"/>');
const ARTI = '<span class="yuz arti"><svg width="16" height="16" viewBox="0 0 30 30" stroke="#2a1a33" stroke-width="4" stroke-linecap="round" aria-hidden="true"><path d="M15 4v22M4 15h22"/></svg></span>';
const RENK = ['#ffcf3d', '#f7b7c9', '#b9e0c0', '#dcc8ee'];
const yuz = (ad) => `<span class="yuz" style="background:${RENK[[...ad].reduce((n, c) => n + c.charCodeAt(0), 0) % 4]}">${e_(ad[0].toUpperCase())}</span>`;
const simge = (s) => `<span class="yuz" style="background:#5b3a6e">${s}</span>`;

const S = { ekran: 'yukleniyor', hesaplar: [], ben: null, dosyalar: [], kime: null, kisiler: [], gelen: {}, sayfa: 0, mod: 'gir', form: { ad: '', sifre: '' }, uyari: '', mesgul: '', yeni: null, tur: MOBIL ? 'telefon' : 'bilgisayar', cihazlar: null, kurIstem: null, bildirim: false, yap: '', pcler: [], ortak: [], ortakYaz: {}, okul: '', okulKodu: '', okulDon: 'gonder', okuldakiler: [], hedefK: '', hedef: '', giden: null, kisiAd: '', arkDon: 'hesaplar', cihazId: '', yazdir: null, taslak: null, don: 'gonder', davet: null, detay: null, kesAnahtar: '' };
const gelenler = (o = S.ben) => S.gelen[o?.ad] || [];
const git = (ekran, x = {}) => { Object.assign(S, { uyari: '', mesgul: '', sayfa: 0 }, x, { ekran }); ciz(); };

const ust = (hesap = true) => { const baska = S.hesaplar.some((h) => h !== S.ben && gelenler(h).length);
  return `<header class="ust">${S.ben && !S.yeni && S.ekran !== 'kod' ? `<button class="marka" data-is="anasayfa" aria-label="Uçur, ana ekran">${LOGO}Uçur</button>` : `<div class="marka">${LOGO}Uçur</div>`}${hesap && S.ben ? `<button class="ben" data-is="hesaplar" aria-label="Hesaplar, @${e_(S.ben.ad)}${baska ? ', başka hesabında yeni dosya var' : ''}">${baska ? '<span class="nokta"></span>' : ''}@${e_(S.ben.ad)}</button>` : ''}</header>`; };
const sek = () => { const n = gelenler().length; return `<nav class="sek" aria-label="Bölümler"><button data-is="git" data-d="gonder" ${S.ekran === 'gonder' ? 'aria-current="page"' : ''}>Gönder</button><button data-is="git" data-d="gelen" ${S.ekran === 'gelen' ? 'aria-current="page"' : ''}>Gelenler${n ? `<span class="sayi">${n}</span>` : ''}</button></nav>`; };
const kart = (bas, ic, sag = '') => `<main><div class="kart"><div class="bas"><h1>${bas}</h1>${sag}</div>${ic}</div></main>`;
const geri = (d) => `<button class="link" data-is="git" data-d="${d}">Geri</button>`;
const uyari = () => `<p class="uyari" role="alert" ${S.uyari ? '' : 'hidden'}>${e_(S.uyari)}</p>`;
// Uzun liste kaydırılmaz, sayfa sayfa gösterilir.
function sayfala(l, n) {
  const son = Math.max(0, Math.ceil(l.length / n) - 1); S.sayfa = Math.min(S.sayfa, son);
  return [l.slice(S.sayfa * n, S.sayfa * n + n), son ? `<div class="sayfa"><button class="d m" data-is="sayfa" data-d="-1" ${S.sayfa ? '' : 'disabled'}>Önceki</button><span>${S.sayfa + 1} / ${son + 1}</span><button class="d m" data-is="sayfa" data-d="1" ${S.sayfa < son ? '' : 'disabled'}>Sonraki</button></div>` : ''];
}
const paylasilir = (g) => { try { return !!navigator.canShare?.({ files: [new File(['x'], g.ad, { type: g.tur })] }); } catch { return false; } };

const EKRAN = {
  yukleniyor: () => ust(false) + '<main></main>',
  davet: () => { const d = S.davet, ad = e_(d.ad);
    return ust(false) + kart(`@${ad} seni Uçur’a çağırıyor`, S.ben ? `<p>Eklersen birbirinize sormadan dosya gönderebilirsiniz.</p>${uyari()}<button class="d k t" data-is="davetEkle" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || `@${e_(S.ben.ad)} olarak ekle`}</button><button class="link" data-is="davetGec">Şimdi değil</button>`
      : `<p>Uçur, dosyayı <b>kullanıcı adıyla</b> gönderir. Ücretsizdir, mağazadan bir şey indirmezsin.</p>
<div class="sat"><div><div class="a">1. Kendine bir ad seç</div><div class="b">Telefon numarası ya da e-posta istemez</div></div></div><div class="sat"><div><div class="a">2. @${ad} listende hazır olur</div><div class="b">PDF, resim, Word gönderip alırsın</div></div></div><div class="sat"><div><div class="a">3. Bilgisayarına da atabilirsin</div><div class="b">Kablo ya da e-posta gerekmez</div></div></div>
<div class="iki"><button class="d k" data-is="davetBasla" data-d="ac">Hesap aç</button><button class="d" data-is="davetBasla" data-d="gir">Hesabım var</button></div>`); },
  iosKur: () => ust(false) + kart('Önce ana ekrana ekle', `<p>iPhone’da bildirim gelmesi için Uçur ana ekranda durmalı.</p><div class="sat"><div><div class="a">1. Safari’de Paylaş’a bas</div><div class="b">Kare içinde yukarı ok</div></div></div><div class="sat"><div><div class="a">2. Ana Ekrana Ekle’yi seç</div><div class="b">Uçur’u oradan aç${S.ben ? ', aynı ad ve şifreyle gir' : ''}</div></div></div><button class="link" data-is="kurGec">Şimdilik tarayıcıda devam et</button>`),
  giris: () => { const ac = S.mod === 'ac', kur = S.mod === 'kurtar', etiket = ac ? 'Hesap aç' : kur ? 'Şifreyi değiştir' : 'Giriş yap';
    return ust(false) + kart(kur ? 'Yeni şifre koy' : etiket, `<form id="giris" class="kart" style="padding:0;border-radius:0">
<label>Kullanıcı adı<span class="gir"><input id="ad" name="username" autocomplete="username" autocapitalize="none" autocorrect="off" spellcheck="false" maxlength="24" required value="${e_(S.form.ad)}"></span></label>
${kur ? `<label>Kurtarma kodu<span class="gir"><input id="kod" autocapitalize="characters" autocorrect="off" autocomplete="off" spellcheck="false" maxlength="24" placeholder="XXXX-XXXX-XXXX-XXXX" required value="${e_(S.form.kod)}"></span></label>` : ''}
<label>${kur ? 'Yeni şifre' : 'Şifre'}<span class="gir"><input id="sifre" name="password" type="password" autocomplete="${ac || kur ? 'new-password' : 'current-password'}" required value="${e_(S.form.sifre)}"><button type="button" data-is="goster">Göster</button></span></label>
${ac ? '<p class="kucuk">Dosyalar sana bu adla gelir. Şifren en az 8 karakter olsun.</p>' : ''}${uyari()}
<button class="d k t" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || etiket}</button></form>
<div class="iki"><button class="link" data-is="mod" data-d="${ac || kur ? 'gir' : 'ac'}">${ac || kur ? 'Giriş yap' : 'Hesap aç'}</button><button class="link" data-is="mod" data-d="${kur ? 'ac' : 'kurtar'}">${kur ? 'Hesap aç' : 'Şifremi unuttum'}</button></div>`, S.hesaplar.length ? geri('hesaplar') : ''); },
  kod: () => ust(false) + kart('Kurtarma kodun', `<p>Şifreni unutursan bununla yeni şifre koyarsın. <b>Bir yere yaz, bir daha gösterilmez.</b></p><p class="kod">${e_(S.kod)}</p><div class="iki"><button class="d" data-is="kopyala">Kopyala</button><button class="d k" data-is="kodTamam">Yazdım</button></div>`),
  sifreDegis: () => ust(false) + kart('Şifre değiştir', `<form id="sifreform" class="kart" style="padding:0;border-radius:0"><input type="hidden" autocomplete="username" value="${e_(S.ben.ad)}"><label>Şimdiki şifren<span class="gir"><input id="eskis" type="password" autocomplete="current-password" required></span></label><label>Yeni şifren<span class="gir"><input id="sifre" type="password" autocomplete="new-password" minlength="8" required><button type="button" data-is="goster">Göster</button></span></label><p class="kucuk">En az 8 karakter. Öteki cihazlarında yeni şifreyle bir kez daha girmen gerekir.</p>${uyari()}<button class="d k t" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || 'Değiştir'}</button></form>`, geri('cihazlar')),
  okul: () => S.okulKodu ? ust(false) + kart('Okul kodu', `<p>${e_(S.okul)}</p><div class="kod">${kodYaz(S.okulKodu)}</div><p class="kucuk">Bu kodu öğretmenlere ver. Bir kez girince okuldaki yazıcılardan yazdırabilirler. Kodu değiştirirsen eskisiyle yeni kimse giremez, girmiş olanlar kalır.</p>${uyari()}<button class="d k t" data-is="okulKopya">Kopyala</button><button class="d t" data-is="okulYeni" ${S.mesgul ? 'disabled' : ''}>Kodu değiştir</button>`, geri(S.okulDon))
    : S.okul ? ust(false) + kart('Okulun', `<p>${e_(S.okul)}</p><p class="kucuk">Okuldaki yazıcılardan yazdırabilirsin.</p>`, geri(S.okulDon))
      : ust(false) + kart('Okul kodun var mı?', `<form id="okulform" class="kart" style="padding:0;border-radius:0"><p class="kucuk">Kodu bir kez gir, okuldaki bütün yazıcılardan yazdır. Kodu okulundaki Uçur sorumlusundan alırsın.</p><label>Okul kodu<span class="gir"><input id="okulkod" autocapitalize="characters" autocorrect="off" autocomplete="off" spellcheck="false" maxlength="12" required></span></label>${uyari()}<button class="d k t" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || 'Gir'}</button></form><button class="link" data-is="okulSonra">Şimdi değil</button>`),
  yeniKod: () => ust(false) + kart('Yeni kurtarma kodu', `<form id="kodform" class="kart" style="padding:0;border-radius:0"><p class="kucuk">Eski kod geçersiz olur.</p><input type="hidden" autocomplete="username" value="${e_(S.ben.ad)}"><label>@${e_(S.ben.ad)} şifresi<span class="gir"><input id="sifre" type="password" autocomplete="current-password" required><button type="button" data-is="goster">Göster</button></span></label>${uyari()}<button class="d k t" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || 'Kod al'}</button></form>`, geri('cihazlar')),
  cihaz: () => ust(false) + kart('Bu cihaz hangisi?', `<div class="iki">${[['telefon', 'Telefon', TEL], ['bilgisayar', 'Bilgisayar', PC]].map(([k, a, s]) => `<button class="kisi" data-is="tur" data-d="${k}" aria-pressed="${S.tur === k}">${simge(s)}<span>${a}</span></button>`).join('')}</div>
<p class="kucuk">${S.tur === 'telefon' ? 'Telefonda dosya saklanmaz; gelen dosyayı paylaşır ya da kaydedersin.' : 'Gelen dosyaları bu tarayıcıdan indirirsin.'}</p>${uyari()}<button class="d k t" data-is="cihazTamam" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || 'Devam'}</button>`),
  kur: () => ust() + kart('Ana ekrana ekle', '<p>Eklersen Uçur, WhatsApp’taki ve diğer uygulamalardaki <b>Paylaş</b> menüsünde de çıkar.</p><div class="iki"><button class="d k" data-is="kur">Ekle</button><button class="d" data-is="kurGec">Şimdi değil</button></div>'),
  gonder: () => { const d = S.dosyalar, t = d.length ? parca(d[0].name) : null, top = d.reduce((n, x) => n + x.size, 0);
    let k = S.kisiler.filter((x) => x.durum === 'kabul').map((x) => x.ad); if (S.kime !== S.ben.ad && k.indexOf(S.kime) > 3) k = [S.kime, ...k.filter((x) => x !== S.kime)]; if (S.kime !== S.ben.ad && !k.includes(S.kime)) k.unshift(S.kime);
    const satir = d.length ? `<button class="sat" data-is="sec" ${S.mesgul ? 'disabled' : ''}>${DOSYA}<div><div class="a">${d.length > 1 ? d.length + ' dosya' : e_(t.a)}</div><div class="b">${d.length > 1 ? boy(top) : t.t + ', ' + boy(top)}</div></div><span class="kucuk">Değiştir</span></button>` : `<button class="sat bos" data-is="sec">${DOSYA}<div><div class="a">Dosya seç</div><div class="b">En çok 50 MB</div></div></button>`;
    return ust() + kart('Kime uçsun?', satir + `<div class="iki alti">
<button class="kisi" data-is="kime" data-d="${e_(S.ben.ad)}" aria-pressed="${S.kime === S.ben.ad}" ${S.mesgul ? 'disabled' : ''}>${simge(S.ben.tur === 'telefon' ? PC : TEL)}<span>Kendime</span></button>
${k.slice(0, 4).map((a) => `<button class="kisi" data-is="kime" data-d="${e_(a)}" aria-pressed="${S.kime === a}" ${S.mesgul ? 'disabled' : ''}>${yuz(a)}<span>${e_(a)}</span></button>`).join('')}
<button class="kisi" data-is="git" data-d="kisi" ${S.mesgul ? 'disabled' : ''}>${ARTI}<span>Yeni kişi</span></button></div><div class="uc" role="group" aria-label="Bilgisayarda ne olsun">${[['', 'Kaydet'], ['yazdir', 'Yazdır'], ['ikisi', 'İkisi de']].map(([v, a]) => `<button data-is="yap" data-d="${v}" aria-pressed="${S.yap === v}" ${S.mesgul ? 'disabled' : ''}>${a}</button>`).join('')}</div><button class="tercih" data-is="git" data-d="hedef" ${S.mesgul || (S.kime !== S.ben.ad && !hedefPc()) ? 'disabled' : ''}><span>${e_(hedefYaz())}</span>${S.kime !== S.ben.ad && !hedefPc() ? '' : '<u>Değiştir</u>'}</button>${uyari()}
${S.mesgul ? `<div role="status" class="gidis"><p class="kucuk" id="durum" style="margin-bottom:8px">${S.mesgul}</p><div class="cubuk"><i id="cubuk"></i></div></div>` : `<button class="d k t" data-is="ucur" ${d.length ? '' : 'disabled'}>Uçur</button>`}`)
      + `<p class="alt">${S.ben.tur === 'telefon' ? 'Dosya telefonda ayrıca saklanmaz.' : ''}</p>` + sek(); },
  gelen: () => { const [l, alt] = sayfala(gelenler(), innerHeight > 760 ? 3 : 2), tel = S.ben.tur === 'telefon';
    const ic = l.map((g) => { const p = parca(g.ad), kim = g.kendim ? (g.cihaz ? e_(g.cihaz) : 'Kendinden') : '@' + e_(g.kimden), m = S.mesgul === g.id, dis = S.mesgul ? 'disabled' : '';
      const dug = g.bozuk ? `<button class="d t" data-is="kaldir" data-d="${g.id}" ${dis}>Listeden kaldır</button>`
        : !g.onay ? `<div class="iki"><button class="d k" data-is="karar" data-d="${g.id}" data-k="kabul" ${dis}>Kabul et</button><button class="d" data-is="karar" data-d="${g.id}" data-k="red" ${dis}>Reddet</button></div>`
          : m ? '<button class="d t" disabled>İniyor…</button>'
            : tel && paylasilir(g) ? `<div class="iki"><button class="d k" data-is="paylas" data-d="${g.id}" ${dis}>Paylaş</button><button class="d" data-is="kaydet" data-d="${g.id}" ${dis}>Telefona kaydet</button></div>`
              : !tel && yazdirilir(g) ? `<div class="iki"><button class="d k" data-is="yazdir" data-d="${g.id}" ${dis}>Yazdır</button><button class="d" data-is="kaydet" data-d="${g.id}" ${dis}>Kaydet</button></div>`
              : `<button class="d k t" data-is="kaydet" data-d="${g.id}" ${dis}>${tel ? 'Telefona kaydet' : 'Bilgisayara kaydet'}</button>`;
      return `<div class="dosya"><div class="sat">${DOSYA}<div><div class="a">${e_(p.a)}</div><div class="b">${g.bozuk ? '' : p.t + ', '}${kim}${g.onay ? '' : ', ilk kez gönderiyor'}${new Date(g.biter) - Date.now() < 1728e5 ? `, <b class="acil">${kalan(g)}</b>` : ''}</div></div>${g.bozuk || !g.onay ? '' : `<button class="nok" data-is="detay" data-d="${g.id}" aria-label="Beklet ya da sil: ${e_(p.a)}" ${dis}><svg width="20" height="6" viewBox="0 0 20 6" fill="#2a1a33" aria-hidden="true"><circle cx="3" cy="3" r="2.4"/><circle cx="10" cy="3" r="2.4"/><circle cx="17" cy="3" r="2.4"/></svg></button>`}</div>${dug}</div>`; }).join('');
    const bosluk = `<p>Bekleyen dosya yok.</p>${bildirimOlur() && !S.bildirim ? '<button class="d t" data-is="bildirim">Dosya gelince haber ver</button>' : ''}${WIN ? '<p class="kucuk">Dosyalar masaüstüne kendiliğinden insin, istersen hemen yazdırılsın:</p><a class="d t" href="indir.html">Windows programını indir</a>' : ''}`;
    return ust() + kart(l.length ? 'Sana dosya geldi' : 'Gelenler', (ic || bosluk) + uyari() + alt) + `<p class="alt">${l.length ? 'Almazsan burada bekler, alınca listeden kalkar.' : ''}</p>` + sek(); },
  tercih: () => { const t = S.taslak, sec = (ad, bas, l) => `<div class="grup" role="group" aria-label="${bas}">${bas}<div class="uc iki2">${l.map(([v, a]) => `<button data-is="tercihSec" data-d="${ad}:${v}" aria-pressed="${String(t[ad]) === v}">${a}</button>`).join('')}</div></div>`;
    return ust() + kart('Yazdırma tercihi', sec('kagit', 'Kâğıt', [['A4', 'A4'], ['A3', 'A3']]) + sec('renk', 'Renk', [['true', 'Renkli'], ['false', 'Siyah beyaz']]) + sec('yuz', 'Yüz', [['1', 'Tek yüz'], ['2', 'Arkalı önlü']])
      + `<div class="grup" role="group" aria-label="Adet">Adet<div class="adet"><button data-is="tercihAdet" data-d="-1" aria-label="Azalt" ${t.adet > 1 ? '' : 'disabled'}>−</button><b aria-live="polite">${t.adet}</b><button data-is="tercihAdet" data-d="1" aria-label="Artır" ${t.adet < 20 ? '' : 'disabled'}>+</button></div></div>
<p class="kucuk">PDF, resim, Word, Excel ve PowerPoint’te geçerli. iPhone kestirmesi de bunu kullanır.</p>${uyari()}<button class="d k t" data-is="tercihYaz" ${S.mesgul ? 'disabled' : ''}>${S.mesgul ? 'Kaydediliyor…' : 'Kaydet'}</button>${S.yazdir ? `<button class="link" data-is="tercihSil" ${S.mesgul ? 'disabled' : ''}>Yazıcının kendi ayarına dön</button>` : ''}`, `<button class="link" data-is="tercihGeri">Geri</button>`); },
  yaziciSecim: () => { const p = hedefPc(); return ust() + kart(e_(p.ad), yazicilar(p, innerHeight > 700 ? 5 : 4) + uyari() + '<button class="d k t" data-is="git" data-d="hedef">Tamam</button>'); },
  hedef: () => { const p = hedefPc(), [l, alt] = sayfala(hedefler(), innerHeight > 700 ? 5 : 3), sec = (id, ad, alt, bas) => `<button class="kisi" data-is="hedefSec" data-d="${id}" aria-pressed="${bas}">${simge(PC)}<span class="iki3"><span>${e_(ad)}</span>${alt}</span></button>`;
    return ust() + kart('Nereye?', `<div class="liste">${S.yap ? '' : sec('', 'Bütün cihazlarım', '', !p)}${l.map((c) => sec(c.id, c.ad, `<small>${c.kimin ? 'Okul bilgisayarı, ' + gunYaz(c.son).toLocaleLowerCase('tr') : gunYaz(c.son)}</small>`, p?.id === c.id)).join('') || (S.yap ? `<p>${S.okul ? 'Açık yazıcı yok.' : 'Okuldaki yazıcılar için okul kodu gerekir.'}</p>` : '')}</div>${alt}${uyari()}
${S.yap && !S.okul && S.kime === S.ben.ad ? '<button class="d t" data-is="okul" data-d="hedef">Okul kodu gir</button>' : ''}${S.yap && p?.yazicilar?.length ? `<button class="d t" data-is="git" data-d="yaziciSecim"><span class="kes">Yazıcı: ${e_(p.yazici || 'o bilgisayarda seçili olan')}</span></button>` : ''}${S.yap ? '<button class="d t" data-is="tercih" data-d="hedef">Kâğıt, renk, adet</button>' : ''}<button class="d k t" data-is="git" data-d="gonder">Tamam</button>`); },
  cihazDuzen: () => { const c = S.cihazlar.find((x) => x.id === S.cihazId), bu = c.id === S.ben.cihaz;
    return ust() + kart('Cihazı düzenle', `<form id="cihazform" class="kart" style="padding:0;border-radius:0"><label>Adı<span class="gir"><input id="cad" maxlength="40" autocomplete="off" required value="${e_(c.ad)}"><button>Kaydet</button></span></label></form>${c.tur === 'bilgisayar' ? yazicilar(c, 3) : ''}${uyari()}${bu ? '<p class="kucuk">Şu an bu cihazdasın.</p>' : '<button class="d t" data-is="cihazSor" data-d="' + c.id + '">Hesabımdan çıkar</button>'}`, `<button class="link" data-is="cihazlar">Geri</button>`); },
  giden: () => { const [l, alt] = sayfala(S.giden || [], innerHeight > 700 ? 4 : 3);
    return ust() + kart('Gönderdiklerim', (S.giden ? l.map((g) => `<div class="sat">${DOSYA}<div><div class="a">${e_(g.ad || 'Adı bu cihazda görünmüyor')}</div><div class="b">${g.kendim ? 'Bekleyen: ' + e_((g.bekleyen || []).join(', ')) : e_(g.pc || '@' + g.kime)}, ${boy(g.boyut)}, ${kalan(g)}</div></div><button class="d m" data-is="gidenSil" data-d="${g.id}" ${S.mesgul ? 'disabled' : ''}>Sil</button></div>`).join('') || '<p>Bekleyen dosyan yok.</p>' : '<p>Yükleniyor…</p>') + alt + uyari() + `<p class="kucuk">Yalnızca henüz alınmamış olanlar. Alınan dosya sunucudan kendiliğinden silinir.</p>${S.giden?.length > 1 ? `<button class="d t" data-is="gidenHepsi" ${S.mesgul ? 'disabled' : ''}>Hepsini sil</button>` : ''}`, geri('hesaplar')); },
  arkadas: () => { const k = S.kisiler.find((x) => x.ad === S.kisiAd), en = k?.durum === 'engelli';
    return ust() + kart('@' + e_(S.kisiAd), `${en ? '<p>Engelledin. Sana dosya gönderemez.</p>' : '<button class="d k t" data-is="arkGonder">Dosya gönder</button>'}${uyari()}<div class="iki"><button class="d" data-is="kisiSil" data-d="${e_(S.kisiAd)}">${en ? 'Engeli kaldır' : 'Çıkar'}</button>${en ? '' : '<button class="d" data-is="kisiEngel">Engelle</button>'}</div>`, geri('kisiler')); },
  detay: () => { const g = bul(S.detay), p = parca(g.ad);
    return ust() + kart('Beklesin mi?', `<div class="sat">${DOSYA}<div><div class="a">${e_(p.a)}</div><div class="b">${kalan(g)}</div></div></div><p class="kucuk">Dosya burada kilitli bekler. Silinmeden bir gün önce bildirim gelir${S.bildirim ? '' : ' (bildirimi açarsan)'}.</p>${uyari()}
<div class="iki"><button class="d k" data-is="uzat" ${g.uzar && !S.mesgul ? '' : 'disabled'}>${g.uzar ? '7 gün daha beklet' : 'En çok 30 gün'}</button><button class="d" data-is="sil" ${S.mesgul ? 'disabled' : ''}>Sil</button></div>`, geri('gelen')); },
  kestirme: () => ust(false) + kart('iPhone kestirmesi', `<p class="kucuk">WhatsApp’ta Paylaş’a basınca Uçur da çıkar. iOS 27 gerekir, eskisinde <a href="kestirme.html">elle kurulur</a>.</p>
<div class="sat"><div><div class="a">1. Komutu yapıştır</div><div class="b2">Kestirmeler’de + ile yeni kestirme aç, sağ üstteki çiçek simgesine bas, yapıştır</div></div></div><button class="d k t" data-is="kesKomut">Komutu kopyala</button>
<div class="sat"><div><div class="a">2. Anahtarı yapıştır</div><div class="b2">En üstteki kutuda BURAYA_ANAHTAR yazısını sil, yerine yapıştır</div></div></div><button class="d t" data-is="kesAl" ${S.mesgul ? 'disabled' : ''}>${S.mesgul ? 'Hazırlanıyor…' : 'Anahtarı kopyala'}</button>
<p class="kucuk">Yeni anahtar alınca eskisi çalışmaz. Anahtarını kimseye verme.</p>${uyari()}`, geri('cihazlar')),
  kisi: () => ust() + kart('Kime?', `<form id="kisiform" class="kart" style="padding:0;border-radius:0"><label>Kullanıcı adı<span class="gir"><input id="ad" autocapitalize="none" autocorrect="off" autocomplete="off" spellcheck="false" maxlength="24" required value="${e_(S.form.kisi)}"></span></label><div id="bul" class="liste">${bulYaz(S.form.kisi)}</div>${uyari()}<button class="d k t" ${S.mesgul ? 'disabled' : ''}>${S.mesgul || 'Seç'}</button></form>
<button class="d t" data-is="davetGonder" ${S.mesgul ? 'disabled' : ''}>Davet bağlantısı gönder</button><p class="kucuk">Uçur’u olmayana da gönderebilirsin. Dokunup girince birbirinize eklenirsiniz.</p>
${S.kisiler.length ? '<button class="link" data-is="git" data-d="kisiler">Arkadaşlarım</button>' : ''}`, geri('gonder')),
  kisiler: () => { const [l, alt] = sayfala(S.kisiler, innerHeight > 700 ? 6 : 4);
    return ust() + kart('Arkadaşlar', `<div class="liste">${l.map((k) => `<button class="kisi" data-is="arkadas" data-d="${e_(k.ad)}">${yuz(k.ad)}<span class="iki3"><span>${e_(k.ad)}</span>${k.durum === 'engelli' ? '<small>Engelli</small>' : ''}</span></button>`).join('') || '<p>Henüz kimse yok.</p>'}</div>` + alt + uyari() + '<button class="d t" data-is="git" data-d="kisi">Arkadaş ekle</button>', geri(S.arkDon)); },
  hesaplar: () => { const [l, alt] = sayfala(S.hesaplar, innerHeight > 700 ? 3 : 2);
    return ust(false) + kart('Hesaplar', l.map((h) => { const n = gelenler(h).length; return `<button class="kisi" data-is="gec" data-d="${e_(h.ad)}" aria-pressed="${h === S.ben}">${yuz(h.ad)}<span style="flex:1">${e_(h.ad)}</span>${n ? `<span class="sayi">${n}</span>` : ''}</button>`; }).join('') + alt + `<button class="kisi" data-is="ekle">${ARTI}<span>Başka hesap ekle</span></button>
<div class="iki"><button class="d" data-is="arkadaslar">Arkadaşlar</button><button class="d" data-is="giden">Gönderdiklerim</button><button class="d" data-is="cihazlar">Cihazlarım</button>${bildirimOlur() ? `<button class="d" data-is="bildirim">${S.bildirim ? 'Bildirimi kapat' : 'Bildirimi aç'}</button>` : S.kurIstem ? '<button class="d" data-is="kur">Ana ekrana ekle</button>' : `<button class="d" data-is="cik">Çıkış yap</button>`}</div>
${S.kurIstem && bildirimOlur() ? '<button class="d t" data-is="kur">Ana ekrana ekle</button>' : ''}${uyari()}<button class="link" data-is="ses">${sesAcik() ? 'Uçur’un sesini kapat' : 'Uçur’un sesini aç'}</button>${bildirimOlur() || S.kurIstem ? `<button class="link" data-is="cik">@${e_(S.ben.ad)} hesabından çık</button>` : ''}`, geri('gonder')); },
  cihazlar: () => { const o = S.yeni || S.ben, [l, alt] = sayfala(S.cihazlar || [], 4);
    return ust(false) + kart('Cihazlarım', (S.cihazlar ? `<div class="liste">${l.map((c) => { const ic = `${simge(c.tur === 'telefon' ? TEL : PC)}<span class="iki3"><span>${e_(c.ad)}</span><small>${c.id === o.cihaz ? 'Bu cihaz' : gunYaz(c.son)}${c.yazicilar?.length ? `, ${c.yazicilar.length} yazıcı` : ''}</small></span>`; return S.yeni ? `<div class="kisi">${ic}<button class="d m" data-is="cihazSil" data-d="${c.id}">Çıkar</button></div>` : `<button class="kisi" data-is="cihazAc" data-d="${c.id}">${ic}<span class="kucuk">Düzenle</span></button>`; }).join('')}</div>` : '<p>Yükleniyor…</p>') + alt + (S.yeni ? '' : `<button class="d t" data-is="tercih" data-d="cihazlar">Yazdırma tercihi</button>${IOS ? '<button class="d t" data-is="kestirme">iPhone kestirmesi</button>' : ''}<div class="iki"><button class="link" data-is="git" data-d="sifreDegis">Şifre değiştir</button><button class="link" data-is="git" data-d="yeniKod">Kurtarma kodu al</button></div><button class="link" data-is="okul" data-d="cihazlar">${S.okulKodu ? 'Okul kodu' : S.okul ? 'Okulun' : 'Okul kodu gir'}</button>`) + uyari(), S.yeni ? '' : geri('hesaplar')); },
};
const gunYaz = (t) => { const g = Math.floor((Date.now() - new Date(t)) / 36e5); return g < 1 ? 'Az önce açıktı' : g < 24 ? g + ' saat önce açıktı' : 'Son: ' + new Date(t).toLocaleDateString('tr', { day: 'numeric', month: 'long' }); };
// Bilgisayarın bildirdiği yazıcılar. Seçim o bilgisayara kaydedilir, kestirme de onu kullanır.
function yazicilar(c, n) {
  if (!c.yazicilar?.length) return '<p class="kucuk">Yazıcıları görmek için o bilgisayarda Uçur’un yeni sürümü açık olmalı.</p>';
  const [l, alt] = sayfala([{ ad: '', etiket: 'O bilgisayarda seçili olan' }, ...c.yazicilar], n);
  return `<div class="grup" role="group" aria-label="Yazıcı">Yazıcı<div class="liste">${l.map((y) => `<button class="kisi" data-is="yaziciSec" data-d="${e_(y.ad)}" data-c="${c.id}" aria-pressed="${(c.yazici || '') === y.ad}"><span class="iki3"><span>${e_(y.etiket || y.ad)}</span>${y.etiket ? '' : `<small>${[y.renk ? 'Renkli' : 'Siyah beyaz', y.arkali && 'arkalı önlü', y.a3 && 'A3'].filter(Boolean).join(', ')}</small>`}</span></button>`).join('')}</div>${alt}</div>`;
}
let sonEkran;
function ciz() {
  const f = document.activeElement?.dataset, k = f?.is && `[data-is="${f.is}"]${f.d ? `[data-d="${CSS.escape(f.d)}"]` : ''}`;
  kok.innerHTML = EKRAN[S.ekran](); if (k && sonEkran === S.ekran) kok.querySelector(k)?.focus();
  if (sonEkran !== S.ekran && !MOBIL) kok.querySelector('input')?.focus(); sonEkran = S.ekran;
}
let bz;
function bildir(m, dugme, is) {
  $('bild')?.remove(); clearTimeout(bz); const b = document.createElement('div'); b.id = 'bild'; b.setAttribute('role', 'status'); b.append(Object.assign(document.createElement('span'), { textContent: m }));
  if (dugme) { const x = Object.assign(document.createElement('button'), { textContent: dugme }); x.onclick = () => { b.remove(); is(); }; b.append(x); }
  document.body.append(b); bz = setTimeout(() => b.remove(), dugme ? 7000 : 4000);
}
const goster = (e) => { S.mesgul = ''; S.uyari = mesaj(e); ciz(); };

// Oturum düştüyse ya da cihaz başka yerden çıkarıldıysa yeniden giriş istenir.
async function dustu(o, e, gelenden) {
  if (e.kod !== 'giris_gerekli' && !(gelenden && e.kod === 'cihaz_yok')) return false;
  if (o !== S.ben) return true;
  git('giris', { mod: 'gir', form: { ad: o.ad, sifre: '' } }); S.uyari = HATA.giris_gerekli; ciz(); return true;
}
let tazeleniyor, tekrar;
// Ses yalnızca Uçur ekrandayken çalar. Tarayıcı ilk dokunuştan önce sese izin vermez.
let sesOrt, sesVeri, gorundu = Date.now(); const duyulan = {};
const sesAcik = () => hafiza.oku('ses') !== 'kapali';
const sesHazirla = () => { try { if (!sesAcik()) return; sesOrt ??= new AudioContext(); if (sesOrt.state !== 'running') sesOrt.resume().catch(() => {}); sesVeri ??= fetch('ucus.mp3').then((c) => c.arrayBuffer()).then((b) => sesOrt.decodeAudioData(b)).catch(() => { sesVeri = null; }); } catch { /* ses yok */ } };
async function sesCal() { const v = await sesVeri; if (!v || !sesAcik() || document.hidden || sesOrt.state !== 'running') return; const k = sesOrt.createBufferSource(); k.buffer = v; k.connect(sesOrt.destination); k.start(); }
// Uygulama arkadayken gelen dosyanın bildirimi zaten duyuldu; öne gelince bir daha çalmaz.
const yeniDuy = (o, l) => { const e = duyulan[o.ad]; duyulan[o.ad] = new Set(l.map((g) => g.id)); return !!e && Date.now() - gorundu > 3000 && l.some((g) => !e.has(g.id)); };
function tazele(hepsi = true) {
  if (tazeleniyor) { tekrar = true; return tazeleniyor; }
  return tazeleniyor = (async () => {
    const once = JSON.stringify([S.gelen, S.kisiler], (k, v) => k === 'h' ? 0 : v);
    await Promise.all(S.hesaplar.filter((h) => hepsi || h === S.ben).map(async (o) => {
      try {
        const [g, k] = await Promise.all([api.gelenler(o), o === S.ben ? api.kisiler(o) : null]);
        S.gelen[o.ad] = g; if (yeniDuy(o, g)) sesCal(); if (k && o === S.ben) { S.kisiler = k; ekranSakla(); }
      } catch (e) { await dustu(o, e, true); }
    }));
    if (!S.mesgul && ['gonder', 'gelen', 'hesaplar'].includes(S.ekran) && once !== JSON.stringify([S.gelen, S.kisiler], (k, v) => k === 'h' ? 0 : v)) ciz();
  })().finally(() => { tazeleniyor = null; if (tekrar) { tekrar = false; tazele(); } });
}
// Kişiler bir dahaki açılışta hemen çizilsin, ekran sonradan büyüyüp oynamasın.
const ekranSakla = () => hafiza.yaz('ekran-' + S.ben.ad, JSON.stringify({ kisiler: S.kisiler, pcler: S.pcler, ortak: S.ortak, ortakYaz: S.ortakYaz, hedef: S.hedef, yazdir: S.yazdir, okul: S.okul, okulKodu: S.okulKodu }));
// Aynı okul kodunu girenler; harf yazdıkça süzülür, başı tutan önce gelir.
const bulYaz = (s) => { const a = adDuzelt(s || ''); return S.okuldakiler.filter((x) => x.includes(a)).sort((x, y) => y.startsWith(a) - x.startsWith(a) || (x < y ? -1 : 1)).slice(0, innerHeight > 700 ? 4 : 3).map((x) => `<button type="button" class="kisi" data-is="kisiSec" data-d="${e_(x)}">${e_(x)}</button>`).join(''); };
const okulBak = (o) => api.okuldakiler(o).then((l) => { if (S.ben !== o) return; S.okuldakiler = l; if ($('bul') && !S.mesgul) $('bul').innerHTML = bulYaz($('ad').value); }).catch(() => {});
const ortakBak = (o) => api.ortaklar(o).then((l) => { if (S.ben !== o) return; const eski = JSON.stringify(S.ortak); S.ortak = l.map((c) => ({ ...c, yazici: S.ortakYaz[c.id] || '' })); if (eski === JSON.stringify(S.ortak)) return; ekranSakla(); if (['gonder', 'hedef'].includes(S.ekran) && !S.mesgul) ciz(); }).catch(() => {});
const pcKoy = (l) => { S.pcler = l.filter((c) => c.tur === 'bilgisayar' && c.id !== S.ben.cihaz); };
function gec(o, ekran) {
  S.ben = o; S.kime = o.ad; { let e = {}; try { e = JSON.parse(hafiza.oku('ekran-' + o.ad)) || {}; } catch { /* ilk açılış */ } S.kisiler = e.kisiler || []; S.pcler = e.pcler || []; S.okul = e.okul || ''; S.okulKodu = e.okulKodu || ''; S.ortak = e.ortak || []; S.ortakYaz = e.ortakYaz || {}; S.hedef = e.hedef || ''; S.hedefK = ''; S.okuldakiler = []; S.yazdir = e.yazdir || null; } S.yap = ''; hafiza.yaz('secili', o.ad); hazir.clear();
  git(ekran || (!S.dosyalar.length && gelenler(o).length ? 'gelen' : 'gonder'));
  api.ben(o).then((b) => { if (S.ben === o) { S.yazdir = b.yazdir; S.okul = b.okul || ''; S.okulKodu = b.okul_kodu || ''; pcKoy(b.cihazlar); ekranSakla(); if (!S.okul && !hafiza.oku('okulgec-' + o.ad) && ['gonder', 'gelen'].includes(S.ekran) && !S.mesgul && !S.dosyalar.length) return git('okul', { okulDon: S.ekran }); if (S.ekran === 'gonder' && !S.mesgul) ciz(); } }).catch(() => {});
  ortakBak(o);
  // Bekleyen dosya varsa önce o görünür.
  tazele().then(() => { if (S.ben === o && S.ekran === 'gonder' && !ekran && !S.mesgul && !S.dosyalar.length && gelenler(o).length) git('gelen'); });
}

const cihazAdi = () => S.tur === 'telefon' ? (/iPhone/.test(UA) ? 'iPhone' : IOS ? 'iPad' : ANDROID ? 'Android telefon' : 'Telefon') : /Windows/.test(UA) ? 'Windows tarayıcısı' : 'Bilgisayar tarayıcısı';
async function giris() {
  const ad = adDuzelt($('ad').value), sifre = $('sifre').value; S.form = { ad, sifre, kod: $('kod')?.value }; S.uyari = '';
  if (S.mod === 'ac' && (ad.length < 3 || ad.length > 20 || !/^[a-z0-9]+([._][a-z0-9]+)*$/.test(ad))) return goster(hata('ad_gecersiz'));
  if (S.mod !== 'gir' && sifre.length < 8) return goster(hata('sifre_kisa'));
  S.mesgul = S.mod === 'ac' ? 'Açılıyor…' : S.mod === 'kurtar' ? 'Değişiyor…' : 'Giriliyor…'; ciz();
  try {
    if (S.mod !== 'gir') { S.kod = (S.mod === 'ac' ? await api.hesapAc(ad, sifre) : await api.kurtar(ad, S.form.kod, sifre)).kod; S.mod = 'gir'; }
    S.yeni = await api.gir(ad, sifre); if (S.kod) git('kod'); else await girildi();
  } catch (e) { goster(e); }
}
async function girildi() {
  const o = S.yeni, ad = o.ad; S.yeni = null;
  try {
    const eski = S.hesaplar.find((h) => h.ad === ad);
    S.form = { ad: '', sifre: '' };
    if (eski) {
      if ((await api.ben(o)).cihazlar.some((c) => c.id === eski.cihaz)) { Object.assign(eski, { erisim: o.erisim, yenile: o.yenile, biter: o.biter }); await depo.yaz('hesaplar', ad, eski); return gec(eski); }
      S.hesaplar = S.hesaplar.filter((h) => h !== eski); await depo.sil('hesaplar', ad);
    }
    S.yeni = o;
    if (S.hesaplar.length || eski) { S.tur = (S.hesaplar[0] || eski).tur; await cihazTamam(); } else git('cihaz');
  } catch (e) { goster(e); }
}
async function cihazTamam() {
  const o = S.yeni; S.uyari = ''; S.mesgul = 'Hazırlanıyor…'; if (S.ekran === 'cihaz') ciz();
  try { await api.cihazEkle(o, S.tur, cihazAdi()); } catch (e) {
    if (e.kod !== 'cihaz_siniri') { if (S.ekran !== 'cihaz') git('cihaz'); return goster(e); }
    git('cihazlar', { cihazlar: (await api.ben(o)).cihazlar }); S.uyari = mesaj(e); return ciz();
  }
  S.hesaplar.push(o); S.yeni = null; S.mesgul = '';
  if (S.bildirim) abone().then((a) => api.bildirimYaz(o, a)).catch(() => {});
  if (S.davet) return davetEkle();
  gec(o, S.kurIstem && !hafiza.oku('kurgec') ? 'kur' : undefined);
}
const davetSil = () => { S.davet = null; hafiza.yaz('davet', ''); };
// Hesap yeni açıldıysa da, zaten varsa da davet edenle karşılıklı eklenir ve o kişi seçili gelir.
async function davetEkle() {
  const o = S.ben || S.hesaplar.at(-1), kod = S.davet.kod; S.ben = o; S.mesgul = 'Ekleniyor…'; if (S.ekran === 'davet') ciz();
  try {
    const ad = await api.davetKabul(o, kod); davetSil(); const kur = !kurulu && !hafiza.oku('kurgec') && (IOS ? 'iosKur' : S.kurIstem && 'kur');
    gec(o, kur || 'gonder'); S.kime = ad; ciz(); bildir(`@${ad} listende. Dosya seç, uçur.`);
  } catch (e) { if (e.kod !== 'baglanti') davetSil(); if (await dustu(o, e)) return; if (e.kod === 'baglanti' && S.ekran === 'davet') return goster(e); gec(o); bildir(mesaj(e)); }
}
async function davetGonder() {
  const o = S.ben; S.mesgul = 'davet'; S.uyari = ''; ciz(); let url;
  try { url = new URL('./?davet=' + await api.davetAc(o), location.href).href; } catch (e) { if (!await dustu(o, e)) goster(e); return; }
  S.mesgul = ''; ciz(); const text = `Sana Uçur’dan dosya göndermek istiyorum. Bağlantıya dokun, kendine bir ad seç, birbirimize eklenelim. Ücretsiz, mağazadan bir şey indirmiyorsun. Uçur’daki adım: @${o.ad}`;
  const kopya = async () => { try { await navigator.clipboard.writeText(text + '\n' + url); bildir('Davet kopyalandı. İstediğin yere yapıştır.'); } catch { bildir('Davet kopyalanamadı.'); } };
  if (!navigator.share || !MOBIL) return kopya();
  try { await navigator.share({ text, url }); } catch (e) { if (e.name === 'NotAllowedError') bildir('Davet hazır.', 'Gönder', () => navigator.share({ text, url }).catch(() => {})); else if (e.name !== 'AbortError') kopya(); }
}
async function ucur() {
  const o = S.ben, kime = S.kime, yap = S.yap || undefined, pc = hedefPc(), l = [...S.dosyalar]; let n = 0;
  if (yap && !pc && !S.okul) return IS.okul('gonder');
  if (yap && !pc) return kime === o.ad ? git('hedef') : bildir(hedefYaz() + '.');
  if (yap && pc?.kimin && l.some((d) => !(pc.dost ? /\.(pdf|jpe?g|png|gif|bmp|tiff?|docx?|rtf|odt|txt|xlsx?|ods|csv|pptx?|odp)$/i : /\.(pdf|jpe?g|png|gif|bmp|tiff?)$/i).test(d.name))) return bildir(HATA.ortak_tur); S.uyari = ''; S.mesgul = 'Hazırlanıyor…'; ciz();
  const birak = (e) => e.preventDefault(); addEventListener('beforeunload', birak);
  try {
    for (const d of l) {
      const etiket = l.length > 1 ? `Uçuyor, ${n + 1} / ${l.length}` : 'Uçuyor…';
      if (pc?.kimin && yap === 'ikisi') await api.gonder(o, pc.kimin, d, () => {}, { hedef: pc.id });
      await api.gonder(o, pc?.kimin && !yap ? pc.kimin : kime, d, (p) => { if ($('cubuk')) { $('cubuk').style.width = ((n + p) / l.length * 100) + '%'; $('durum').textContent = S.mesgul = etiket; } }, { yap: pc?.kimin && yap ? 'yazdir' : yap, ayar: S.yazdir, yazici: pc?.yazici, hedef: pc?.id, ortak: pc?.kimin && yap ? pc : undefined });
      n++; S.dosyalar = l.slice(n);
    }
    S.mesgul = ''; S.kime = o.ad; S.yap = ''; if (pc?.kimin) S.hedefK = ''; ciz(); bildir(pc?.kimin && yap !== 'yazdir' && !pc.dost ? `Uçtu: ${pc.ad}. İlk seferde orada Kabul et’e basılmalı.` : yap ? `Uçtu, ${pc.ad} yazdıracak.` : pc ? `Uçtu: ${pc.ad}` : kime === o.ad ? 'Uçtu, diğer cihazlarına iniyor.' : `Uçtu: @${kime}`); tazele();
  } catch (e) { if (!await dustu(o, e)) { goster(e); if (n) bildir(`${n} dosya gitti, ${l.length - n} dosya kaldı.`); } }
  finally { removeEventListener('beforeunload', birak); }
}
const hazir = new Map(), bul = (id) => gelenler().find((g) => g.id === id);
async function al(id, yol) {
  const o = S.ben, g = bul(id); if (!g) return; S.uyari = '';
  let d = hazir.get(id);
  if (!d) { S.mesgul = id; ciz(); try { d = await api.indir(o, g); hazir.clear(); hazir.set(id, d); } catch (e) { if (!await dustu(o, e)) goster(e); return; } S.mesgul = ''; ciz(); }
  try {
    // iPhone'da ana ekran uygulaması doğrudan indirmez; paylaş penceresindeki "Dosyalar'a Kaydet" kullanılır.
    if (yol === 'yazdir') {
      const u = URL.createObjectURL(d), f = document.createElement('iframe'), pdf = d.name.toLowerCase().endsWith('.pdf'); $('yazici')?.remove(); f.id = 'yazici';
      f.onload = () => { f.contentWindow.focus(); f.contentWindow.print(); }; if (pdf) f.src = u; else f.srcdoc = `<body style="margin:0"><img src="${u}" style="max-width:100%;max-height:100vh">`;
      document.body.append(f); return bildir('Yazdırınca listeden kaldırabilirsin.', 'Kaldır', () => kaldir(o, g));
    }
    if (yol === 'paylas' || (IOS && navigator.canShare?.({ files: [d] }))) await navigator.share({ files: [d] });
    else { const u = URL.createObjectURL(d), a = Object.assign(document.createElement('a'), { href: u, download: d.name }); document.body.append(a); a.click(); a.remove(); setTimeout(() => URL.revokeObjectURL(u), 60000); }
  } catch (e) {
    if (e.name === 'NotAllowedError') bildir('Dosya hazır. Düğmeye bir kez daha bas.'); // indirme uzun sürünce tarayıcı yeni dokunuş ister
    else if (e.name !== 'AbortError') goster({ kod: 'x' });
    return;
  }
  await kaldir(o, g); if (yol !== 'paylas' && !IOS) bildir(o.tur === 'telefon' ? 'İndirilenler’e kaydedildi.' : 'Kaydedildi.');
}
async function kaldir(o, g) {
  hazir.delete(g.id); S.gelen[o.ad] = gelenler(o).filter((x) => x.id !== g.id); ciz();
  try { await api.alindi(o, g); } catch (e) { if (!await dustu(o, e)) bildir(mesaj(e)); }
}

const bildirimOlur = () => 'serviceWorker' in navigator && 'PushManager' in self && 'Notification' in self && Notification.permission !== 'denied';
async function abone() {
  const r = await navigator.serviceWorker.ready, v = await r.pushManager.getSubscription(); if (v) return v.toJSON();
  const k = await api.bildirimAnahtari(), b = Uint8Array.from(atob(k.replace(/-/g, '+').replace(/_/g, '/')), (c) => c.charCodeAt(0));
  return (await r.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: b })).toJSON();
}
async function bildirimDegis() {
  try {
    if (S.bildirim) {
      await Promise.all(S.hesaplar.map((o) => api.bildirimYaz(o, null)));
      await (await (await navigator.serviceWorker.ready).pushManager.getSubscription())?.unsubscribe(); S.bildirim = false; bildir('Bildirim kapandı.');
    } else {
      if (await Notification.requestPermission() !== 'granted') { bildir('Bildirime izin verilmedi. Tarayıcı ayarlarından açabilirsin.'); return ciz(); }
      const a = await abone(); await Promise.all(S.hesaplar.map((o) => api.bildirimYaz(o, a))); S.bildirim = true; bildir('Dosya gelince haber verilecek.');
    }
    ciz();
  } catch (e) { goster(e); }
}

const IS = {
  anasayfa: () => { if (!S.mesgul && S.ekran !== 'gonder') git('gonder'); },
  davetEkle, davetGonder, davetBasla: (d) => git('giris', { mod: d }), davetGec: () => { davetSil(); gec(S.ben); },
  kisiSec: (d) => { $('ad').value = d; $('kisiform').requestSubmit(); },
  git: (d) => { if (d === 'hedef') ortakBak(S.ben); if (d === 'kisi') okulBak(S.ben); return git(d, d === 'kisi' ? { form: { ...S.form, kisi: '' } } : d === 'kisiler' && S.ekran === 'kisi' ? { arkDon: 'kisi' } : {}); }, hesaplar: () => { git('hesaplar'); },
  async kopyala() { try { await navigator.clipboard.writeText(S.kod); bildir('Kopyalandı.'); } catch { bildir('Kopyalanamadı, elle yaz.'); } },
  kodTamam() { S.kod = ''; if (S.yeni) girildi(); else git('hesaplar'); },
  mod: (d) => git('giris', { mod: d, form: { ad: $('ad').value, sifre: $('sifre').value } }),
  goster: (_, b) => { const i = $('sifre'), g = i.type === 'password'; i.type = g ? 'text' : 'password'; b.textContent = g ? 'Gizle' : 'Göster'; },
  tur: (d) => { S.tur = d; ciz(); }, cihazTamam, sec: () => sec.click(), kime: (d) => { if (S.kime !== d) S.yap = ''; S.kime = d; S.uyari = ''; ciz(); if (d !== S.ben.ad) ortakBak(S.ben); }, ucur,
  tercih: (d) => git('tercih', { don: d, taslak: { kagit: 'A4', renk: true, yuz: 1, adet: 1, ...S.yazdir } }),
  tercihSec: (d) => { const [k, v] = d.split(':'); S.taslak[k] = k === 'renk' ? v === 'true' : k === 'yuz' ? +v : v; ciz(); }, tercihAdet: (d) => { S.taslak.adet = Math.min(20, Math.max(1, S.taslak.adet + +d)); ciz(); },
  tercihGeri: () => S.don === 'cihazlar' ? IS.cihazlar() : git(S.don),
  async tercihYaz(_, b, bos) { const o = S.ben, t = bos ? null : { ...S.taslak }; S.mesgul = 'tercih'; S.uyari = ''; ciz(); try { await api.yazdirAyar(o, t); S.yazdir = t; ekranSakla(); S.mesgul = ''; IS.tercihGeri(); bildir(t ? 'Tercihin kaydedildi.' : 'Yazıcının kendi ayarı kullanılacak.'); } catch (e) { if (!await dustu(o, e)) goster(e); } },
  tercihSil: () => IS.tercihYaz(null, null, true),
  sayfa: (d) => { S.sayfa += +d; ciz(); }, paylas: (d) => al(d, 'paylas'), kaydet: (d) => al(d, 'kaydet'), yazdir: (d) => al(d, 'yazdir'), yap: (d) => { S.yap = d; S.uyari = ''; ciz(); }, detay: (d) => git('detay', { detay: d }),
  async uzat() { const o = S.ben, g = bul(S.detay); S.mesgul = 'uzat'; ciz(); try { g.biter = await api.uzat(o, g); g.uzar = new Date(g.an).getTime() + 29 * 864e5 > new Date(g.biter); git('gelen'); bildir(`Beklesin: ${kalan(g)}.`); } catch (e) { if (!await dustu(o, e)) goster(e); } },
  // Kendi gönderdiğim dosya bütün cihazlarımdan, başkasınınki yalnızca benim bu cihazımdan silinir.
  sil: () => { const o = S.ben, g = bul(S.detay); git('gelen'); if (g.kendim) { S.gelen[o.ad] = gelenler(o).filter((x) => x.id !== g.id); ciz(); api.gonderiSil(o, g.id).then(() => bildir('Bütün cihazlarından silindi.')).catch((e) => bildir(mesaj(e))); } else { kaldir(o, g); bildir('Silindi.'); } },
  // Kaydetme seçimi yazdırmadan ayrı durur ve ortak bilgisayarsa gönderince sıfırlanır: dosya sonradan yanlışlıkla ortak bilgisayara inmesin.
  hedefSec: (d) => { S[S.yap ? 'hedef' : 'hedefK'] = d; S.uyari = ''; ekranSakla(); ciz(); },
  async yaziciSec(d, b) { const o = S.ben, id = b.dataset.c, ort = S.ortak.find((c) => c.id === id); if (ort) { ort.yazici = S.ortakYaz[id] = d; ekranSakla(); return ciz(); } const l = [...S.pcler, ...(S.cihazlar || [])].filter((c) => c.id === id), eski = l[0].yazici; l.forEach((c) => { c.yazici = d || null; }); S.uyari = ''; ciz(); try { await api.cihazYazici(o, id, d); ekranSakla(); } catch (e) { l.forEach((c) => { c.yazici = eski; }); if (!await dustu(o, e)) goster(e); } },
  cihazAc: (d) => git('cihazDuzen', { cihazId: d }),
  arkadaslar: () => git('kisiler', { arkDon: 'hesaplar' }), arkadas: (d) => git('arkadas', { kisiAd: d }), arkGonder: () => git('gonder', { kime: S.kisiAd }),
  async kisiEngel() { const o = S.ben, d = S.kisiAd; try { await api.kisiKarar(o, d, 'engelli'); S.kisiler.forEach((k) => { if (k.ad === d) k.durum = 'engelli'; }); if (S.kime === d) S.kime = o.ad; git('kisiler'); bildir(`@${d} engellendi.`); tazele(); } catch (e) { goster(e); } },
  async giden() { const o = S.ben; git('giden', { giden: null }); try { const l = await api.gidenler(o); if (S.ben === o && S.ekran === 'giden') { S.giden = l; ciz(); } } catch (e) { if (!await dustu(o, e)) { S.giden = []; goster(e); } } },
  async gidenSil(d) { const o = S.ben; S.mesgul = 'sil'; ciz(); try { await api.gonderiSil(o, d); S.giden = S.giden.filter((g) => g.id !== d); S.mesgul = ''; ciz(); bildir('Silindi, artık alınamaz.'); } catch (e) { if (!await dustu(o, e)) goster(e); } },
  gidenHepsi: () => bildir(`${S.giden.length} dosya silinsin mi?`, 'Hepsini sil', async () => { const o = S.ben; S.mesgul = 'sil'; ciz(); try { for (const g of [...S.giden]) { await api.gonderiSil(o, g.id); S.giden = S.giden.filter((x) => x !== g); } S.mesgul = ''; ciz(); bildir('Hepsi silindi.'); } catch (e) { if (!await dustu(o, e)) goster(e); } }),
  async kesKomut() { try { await navigator.clipboard.writeText(KOMUT); bildir('Komut kopyalandı.'); } catch { bildir('Kopyalanamadı, yeniden dene.'); } },
  kestirme: () => git('kestirme', { kesAnahtar: '' }), 
  // Safari panoya yazmaya yalnızca dokunuş anında izin verir; anahtar sonradan gelince yazılsın diye söz verilir.
  async kesAl() {
    const o = S.ben, soz = S.kesAnahtar ? Promise.resolve(S.kesAnahtar) : api.kestirmeAc(o); soz.catch(() => {});
    const pano = (async () => { try { await navigator.clipboard.write([new ClipboardItem({ 'text/plain': soz.then((k) => new Blob([k], { type: 'text/plain' })) })]); return true; } catch { return false; } })();
    S.mesgul = 'al'; ciz();
    try { const k = await soz, oldu = await pano; S.kesAnahtar = k; S.mesgul = ''; S.uyari = ''; ciz(); bildir(oldu ? 'Anahtar kopyalandı.' : 'Bir kez daha bas, kopyalansın.'); } catch (e) { if (!await dustu(o, e)) goster(e); }
  },
  async karar(d, b) {
    const o = S.ben, g = bul(d), k = b.dataset.k; if (!g) return;
    try {
      await api.kisiKarar(o, g.kimden, k);
      if (k === 'red') { S.gelen[o.ad] = gelenler(o).filter((x) => x.kimden !== g.kimden); bildir('Reddedildi.', 'Engelle', async () => { try { await api.kisiKarar(o, g.kimden, 'engelli'); bildir(`@${g.kimden} engellendi.`); tazele(); } catch (e) { bildir(mesaj(e)); } }); } else gelenler(o).forEach((x) => { if (x.kimden === g.kimden) x.onay = true; });
      ciz(); tazele();
    } catch (e) { if (!await dustu(o, e)) goster(e); }
  },
  async kisiSil(d) { const o = S.ben; try { await api.kisiKarar(o, d, 'sil'); S.kisiler = S.kisiler.filter((k) => k.ad !== d); if (S.kime === d) S.kime = o.ad; git('kisiler'); } catch (e) { goster(e); } },
  gec: (d) => gec(S.hesaplar.find((h) => h.ad === d)), ekle: () => git('giris', { mod: 'gir', form: { ad: '', sifre: '' } }),
  async cihazlar() { git('cihazlar', { cihazlar: null }); try { S.cihazlar = (await api.ben(S.ben)).cihazlar; pcKoy(S.cihazlar); ekranSakla(); ciz(); } catch (e) { if (!await dustu(S.ben, e)) goster(e); } },
  okul: (d) => git('okul', { okulDon: d || 'gonder' }),
  okulSonra: () => { hafiza.yaz('okulgec-' + S.ben.ad, '1'); if (S.okulDon === 'cihazlar') IS.cihazlar(); else git(S.okulDon); },
  async okulKopya() { try { await navigator.clipboard.writeText(kodYaz(S.okulKodu)); bildir('Okul kodu kopyalandı.'); } catch { bildir('Kopyalanamadı, elle yaz.'); } },
  okulYeni: () => bildir('Okul kodu değişsin mi?', 'Değiştir', async () => { const o = S.ben; S.mesgul = 'okul'; ciz(); try { S.okulKodu = await api.okulYenile(o); S.mesgul = ''; ekranSakla(); ciz(); bildir('Yeni kod hazır.'); } catch (e) { if (!await dustu(o, e)) goster(e); } }),
  cihazSor: (d) => bildir('Bu cihaz hesabından çıkarılsın mı?', 'Çıkar', () => IS.cihazSil(d)),
  async cihazSil(d) { const o = S.yeni || S.ben; try { await api.cihazSil(o, d); S.cihazlar = S.cihazlar.filter((c) => c.id !== d); if (S.yeni) await cihazTamam(); else { pcKoy(S.cihazlar); ekranSakla(); git('cihazlar'); bildir('Cihaz hesabından çıkarıldı.'); } } catch (e) { goster(e); } },
  async cik() {
    const o = S.ben; try { await api.cihazSil(o, o.cihaz); } catch (e) { if (e.kod !== 'giris_gerekli') return goster(e); }
    o.cikti = true; await depo.sil('hesaplar', o.ad); S.hesaplar = S.hesaplar.filter((h) => h !== o); delete S.gelen[o.ad]; hafiza.yaz('ekran-' + o.ad, ''); hazir.clear();
    if (S.hesaplar[0]) gec(S.hesaplar[0]); else { S.ben = null; git('giris', { mod: 'gir' }); }
  },
  bildirim: bildirimDegis,
  ses() { hafiza.yaz('ses', sesAcik() ? 'kapali' : ''); ciz(); if (sesAcik()) { sesHazirla(); setTimeout(sesCal, 300); } },
  async kur() { const p = S.kurIstem; S.kurIstem = null; if (p) { p.prompt(); await p.userChoice; } git('gonder'); },
  kurGec() { hafiza.yaz('kurgec', '1'); if (S.ben) gec(S.ben); else git('giris', { mod: 'ac' }); },
};
document.addEventListener('click', (e) => { const b = e.target.closest('[data-is]'); if (b && !b.disabled) $('bild')?.remove(); if (b && !b.disabled) IS[b.dataset.is](b.dataset.d, b); });
document.addEventListener('submit', async (e) => {
  e.preventDefault(); if (S.mesgul) return; if (e.target.id === 'giris') return giris();
  if (e.target.id === 'kodform') {
    const h = S.ben, sifre = $('sifre').value; S.mesgul = 'Alınıyor…'; S.uyari = ''; ciz();
    try { const k = (await api.yeniKod(h.ad, sifre)).kod; git('kod', { kod: k, yeni: null }); } catch (x) { goster(x); } return;
  }
  if (e.target.id === 'okulform') {
    const h = S.ben, kod = $('okulkod').value; S.mesgul = 'Bakılıyor…'; S.uyari = ''; ciz();
    try { const ad = await api.okulGir(h, kod); if (!ad) throw hata('okul_yanlis'); S.okul = ad; ekranSakla(); const d = S.okulDon; if (d === 'cihazlar') { S.mesgul = ''; IS.cihazlar(); } else git(d); ortakBak(h); bildir('Tamam: ' + ad); } catch (x) { if (!await dustu(h, x)) goster(x); } return;
  }
  if (e.target.id === 'sifreform') {
    const h = S.ben, eski = $('eskis').value, yeni = $('sifre').value; if (yeni.length < 8) return goster(hata('sifre_kisa')); S.mesgul = 'Değişiyor…'; S.uyari = ''; ciz();
    try { await api.sifreDegis(h, eski, yeni); S.mesgul = ''; IS.cihazlar(); bildir('Şifren değişti.'); } catch (x) { if (!await dustu(h, x)) goster(x.kod === 'yanlis_sifre' ? hata('sifre_eski') : x); } return;
  }
  if (e.target.id === 'cihazform') {
    const h = S.ben, c = S.cihazlar.find((x) => x.id === S.cihazId), ad = $('cad').value.trim(); if (!ad) return;
    try { c.ad = await api.cihazAd(h, c.id, ad); pcKoy(S.cihazlar); ekranSakla(); S.uyari = ''; ciz(); bildir('Adı değişti.'); } catch (x) { if (!await dustu(h, x)) goster(x); } return;
  }
  const o = S.ben, ad = adDuzelt($('ad').value); S.form.kisi = ad; if (!ad) return; S.mesgul = 'Bakılıyor…'; S.uyari = ''; ciz();
  try { const a = await api.alici(o, ad); if (ad !== o.ad && !a.cihazlar.length) throw hata('cihaz_yok'); git('gonder', { kime: ad }); } catch (x) { if (!await dustu(o, x)) goster(x); }
});
const dosyaKoy = (l) => { l = [...l]; const b = l.filter((d) => d.size + 65 > 5e7).length; S.dosyalar = l.filter((d) => d.size && d.size + 65 <= 5e7).slice(0, 20); if (b) bildir(b > 1 ? `${b} dosya 50 MB’tan büyük, alınmadı.` : HATA.buyuk); else if (l.length > 20) bildir('Bir kerede en çok 20 dosya gider.'); };
sec.addEventListener('change', () => { if (sec.files.length) dosyaKoy(sec.files); sec.value = ''; S.uyari = ''; ciz(); });
// iPhone sayfanın iki parmakla büyütülmesini etiketle engellemiyor.
document.addEventListener('input', (e) => { if (e.target.id === 'ad' && $('bul')) $('bul').innerHTML = bulYaz(e.target.value); });
document.addEventListener('gesturestart', (e) => e.preventDefault());
document.addEventListener('dragover', (e) => e.preventDefault());
document.addEventListener('drop', (e) => { e.preventDefault(); if (S.ben && !S.mesgul && e.dataTransfer.files.length) { dosyaKoy(e.dataTransfer.files); git('gonder'); } });
addEventListener('beforeinstallprompt', (e) => { e.preventDefault(); S.kurIstem = e; if (S.ekran === 'hesaplar') ciz(); });
addEventListener('appinstalled', () => { S.kurIstem = null; });
document.addEventListener('visibilitychange', () => { if (!document.hidden) { gorundu = Date.now(); tazele(); } });
document.addEventListener('click', sesHazirla);
setInterval(() => { if (!document.hidden && !S.mesgul) tazele(); }, 20000);

(async () => {
  const q = new URLSearchParams(location.search); if (location.search && !self.UCUR_AYAR) history.replaceState(null, '', './');
  if ('serviceWorker' in navigator && !self.UCUR_AYAR) {
    navigator.serviceWorker.register('sw.js').catch(() => {});
    navigator.serviceWorker.addEventListener('message', (e) => { if (e.data.is === 'ac') { const h = S.hesaplar.find((x) => x.ad === e.data.hesap); if (h && !S.mesgul) gec(h, 'gelen'); } else tazele(); });
  }
  S.hesaplar = await depo.hepsi('hesaplar').catch(() => []);
  const p = await depo.oku('gecici', 'paylasim').catch(() => null); if (p) { await depo.sil('gecici', 'paylasim'); if (Date.now() - p.an < 6e5) dosyaKoy(p.dosyalar); }
  if (q.get('paylasim') === 'hata') bildir('Paylaşılan dosya alınamadı. Buradan seçebilirsin.');
  try { S.bildirim = bildirimOlur() && Notification.permission === 'granted' && !self.UCUR_AYAR && !!await (await navigator.serviceWorker.getRegistration())?.pushManager.getSubscription(); } catch { /* bildirim yok */ }
  const ad = q.get('gelen') || hafiza.oku('secili'), o = S.hesaplar.find((h) => h.ad === ad) || S.hesaplar[0];
  const dk = q.get('davet') || hafiza.oku('davet');
  if (dk && /^[0-9a-f]{20}$/.test(dk)) {
    try {
      const d = await api.davetBak(dk); if (d && !S.hesaplar.some((h) => h.ad === d)) { hafiza.yaz('davet', dk); S.davet = { kod: dk, ad: d }; if (o) { S.ben = o; S.kime = o.ad; } return git('davet'); }
      hafiza.yaz('davet', ''); if (q.has('davet')) bildir(d ? HATA.davet_kendin : HATA.davet_bitti);
    } catch (e) { if (q.has('davet')) { hafiza.yaz('davet', dk); bildir(mesaj(e)); } }
  }
  if (o) gec(o, q.has('gelen') ? 'gelen' : undefined); else git(IOS && !kurulu && !hafiza.oku('kurgec') && !self.UCUR_AYAR ? 'iosKur' : 'giris', { mod: 'ac' });
})();
