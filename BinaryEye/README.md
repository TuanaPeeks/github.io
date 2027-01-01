# Binary Eye V1 · 1.8.0

**Proje durumu: Projeye ara verildi.**

## Uzay roketi / Space rocket

Skinler menüsünden yeni uzay roketini seçin. Beyaz-pembe 0/1 desenli, Starship esintili özgün roket, yıldızlı uzayda siyah Satürn’e doğru 26 saniyelik döngülerle uçar. Tercih kaydedilir, ana ve mini görünümde kullanılır; göz kaplamalarına dönülebilir. Roket modunda göze özel tıklama ve şapka efektleri devre dışıdır.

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

V1.5 sürümünde üç başarım bulunur. İ was machine. üç tıklama sonrasında video gerçekten oynatılmaya başladığında, New Skin! göz görünümü değiştiğinde açılır. Başarılar Windows kullanıcı profilinde yerel olarak saklanır ve Başarılar düğmesinden görülebilir. Kimlik özelliği bulunmaz.

## Dil ve açılış
Türkçe ve İngilizce seçenekleri Dil / Language düğmesinde bulunur. Seçim kaydedilir ve sonraki açılışta uygulanır. Açılış terminal animasyonu yaklaşık 2,5 saniye sürer; ESC veya tıklama ile atlanabilir.

## Robot ve tek yedek

Robot videosu için kullanım hakkınız olan MP4 dosyasını robot.mp4 adıyla kaynak klasörüne yerleştirin. Medya dosyaları kaynak lisansına dahil değildir.
```powershell
.\build.ps1 -WithClip -WithRobot
```
Robot başarımı göz bebeğine tıklanıp yeni video oynatıldığında açılır. Üç dış göz tıklaması eski video başarımını korur. Beyin izni açıkken görevler 6–12 saniye arasında başarıya göre uyarlanır. Sadece görev başarı puanı tutulur; kişisel hareket kaydı yapılmaz. Güncelleme tek BinaryEye-V1.exe.bak dosyası tutar. Eski güncelleyicinin doğrulanabilen yedekleri birleştirilir; kilitli dosyalar atlanır.


## Robot video on YouTube
A pupil click opens https://www.youtube.com/watch?v=9IY5oJ7Y7Q8 in the default browser. Robot achievement is awarded when the browser launch succeeds; the application does not track viewing or download video. The older three-click video is unchanged. Build with -WithClip; RobotClip is no longer needed.

## System antagonist
With brain permission enabled, the fictional eye uses sharper, sarcastic trial feedback and animated laugh/shout reactions in Turkish and English. Lines refer to the simulation, move, or timer, not personal characteristics. Disable brain permission to stop personality reactions.
