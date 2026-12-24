# Uçur

Kullanıcı adıyla dosya gönderme uygulaması (telefon ve tarayıcı).

- `cekirdek.js`: şifreleme ve sunucu bağlantısı. Kilitli dosya biçimi dosyanın başında yazılı; Windows programı da bunu kullanacak.
- `uygulama.js`, `stil.css`: ekranlar.
- `sw.js`: Paylaş menüsü, bildirim, çevrimdışı açılış. `depo.js`: cihazdaki oturum kaydı.
- `sunucu/`: Supabase işlevleri. `kayit.ts` hesap açar ve kurtarma kodunu yönetir, `bildir.ts` ile `push.js` bildirim gönderir.
- `kestirme.html`: iPhone kestirmesi rehberi. `indir.html`: Windows programının indirme sayfası.
- `windows/`: Windows programının kaynağı, `derle.sh` ile derlenir. PDF yazdırma için pdfium (BSD-3-Clause / Apache-2.0), yazı tipi için Lexend (OFL) kullanır.
- `sunucu/kestirme.ts` iPhone kestirmesinden gelen dosyayı kilitleyip gönderir, `bakim.ts` süresi biteni siler.
