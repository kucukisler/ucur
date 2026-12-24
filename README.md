# Uçur

Kullanıcı adıyla dosya gönderme uygulaması (telefon ve tarayıcı).

- `cekirdek.js`: şifreleme ve sunucu bağlantısı. Kilitli dosya biçimi dosyanın başında yazılı; Windows programı da bunu kullanacak.
- `uygulama.js`, `stil.css`: ekranlar.
- `sw.js`: Paylaş menüsü, bildirim, çevrimdışı açılış. `depo.js`: cihazdaki oturum kaydı.
- `sunucu/`: Supabase işlevleri. `kayit.ts` hesap açar ve kurtarma kodunu yönetir, `bildir.ts` ile `push.js` bildirim gönderir.
