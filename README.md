# Uçur

Kullanıcı adıyla dosya gönderme uygulaması (telefon ve tarayıcı).

- `cekirdek.js`: şifreleme ve sunucu bağlantısı. Kilitli dosya biçimi dosyanın başında yazılı; Windows programı da bunu kullanacak.
- `uygulama.js`, `stil.css`: ekranlar.
- `sw.js`: Paylaş menüsü, bildirim, çevrimdışı açılış. `depo.js`: cihazdaki oturum kaydı.
- `sunucu/`: Supabase işlevleri. `kayit.ts` hesap açar ve kurtarma kodunu yönetir, `bildir.ts` ile `push.js` bildirim gönderir.
- `kestirme.html`: iPhone kestirmesi rehberi. `indir.html`: Windows programının indirme sayfası.
- `windows/`: Windows programının kaynağı, `derle.sh` ile derlenir. PDF yazdırma için pdfium (BSD-3-Clause / Apache-2.0) kullanır.
- `sunucu/kestirme.ts` iPhone kestirmesinden gelen dosyayı kilitleyip gönderir, `bakim.ts` süresi biteni siler.
- `sunucu/surum.ts` Windows sürümünü imzalar ve bildirir. Yayın: `Guncelle.cs` içindeki `Surum`, `AssemblyVersion`, `surum.txt` artırılır; exe gönderilir; veritabanına tek kullanımlık `surum_jeton` konur; işleve jeton, sürüm, sha256 ve commit'e sabit adres yollanır.
