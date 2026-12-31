# Binary Eye V1 · 1.6.0

Windows x64 için fareyi takip eden, 0 ve 1 ile çizilen canlı duvar kâğıdı. Kaynak kodu MIT lisanslıdır. Harici video, ses ve üçüncü taraf görselleri bu lisansın dışındadır.

## Derleme

Windows 10/11, .NET Framework 4.8 Developer Pack ve Windows SDK 10.0.26100.0 gerekir. Kaynak klasöründe PowerShell ile çalıştırın.

```powershell
.\build.ps1
```

Çıktı BinaryEye-V1.exe dosyasıdır. Varsayılan açık kaynak derlemesi medya olmadan çalışır. Kök animasyonu kaldırıldı. Bir video eklemek için kullanım hakkınız olan H.264/AAC biçimindeki dosyayı clip.mp4 adıyla bu klasöre koyun. MP4 dosyasını herkese açık kaynak paketine eklemeyin.

```powershell
.\build.ps1 -WithClip
```

Windows Media Foundation videoyu özgün kare hızında oynatır. Donanım hızlandırma desteği sürücüye ve Windows'a bağlıdır. Geçici MP4 dosyası oynatıcı kapanırken silinir. Sekiz saniyede üç göz tıklaması videoyu bir kez başlatır. Özür tepkisi varsa önce o tamamlanır. Kapat veya Esc ile çıkabilirsiniz. Korku replikleri, argo, kırmızı rakam efektleri ve ani sesli video içerir.

## İzinler

Fare konumu ve sol tıklama, Windows medya oturumları ve ses seviyesi yerel olarak okunur. Beyin izniyle ruh hali ve sayaçlar, tercihlerle birlikte %LOCALAPPDATA%\BinaryEye içinde tutulur. Üstte gösterme ve pencere kapatma isteği ayrı seçeneklerdir. Kamera kullanılmaz.

Güncellemeler TuanaPeeks/github.io GitHub Releases üzerinden kontrol edilir. Güncelle düğmesi, GitHub SHA-256 özetini denetleyip EXE dosyasını değiştirir. Bu kontrol yayıncı imzası değildir. Kendi dağıtımınız için updates.cs içindeki kaynağı değiştirin. Derleme imzasızdır. Güvenlik uyarılarını göz ardı etmeyin.


## Başarılar

V1.6 sürümünde iki başarım bulunur. İ was machine. üç tıklama sonrasında video gerçekten oynatılmaya başladığında, New Skin! göz görünümü değiştiğinde açılır. Başarılar Windows kullanıcı profilinde yerel olarak saklanır ve Başarılar düğmesinden görülebilir. Kimlik özelliği bulunmaz.

## Dil ve açılış
Türkçe ve İngilizce seçenekleri Dil / Language düğmesinde bulunur. Seçim kaydedilir ve sonraki açılışta uygulanır. Açılış terminal animasyonu yaklaşık 2,5 saniye sürer; ESC veya tıklama ile atlanabilir.
