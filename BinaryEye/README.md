# Binary Eye V1 · 1.0.13

Windows x64 için fareyi takip eden, 0 ve 1 ile çizilen canlı duvar kâğıdı. Kaynak kodu MIT lisanslıdır. Harici video, ses ve üçüncü taraf görselleri bu lisansın dışındadır.

## Derleme

Windows 10/11, .NET Framework 4.8 Developer Pack ve Windows SDK 10.0.26100.0 gerekir. Kaynak klasöründe PowerShell ile çalıştırın.

```powershell
.\build.ps1
```

Çıktı BinaryEye-V1.exe dosyasıdır. Varsayılan açık kaynak derlemesi medya olmadan çalışır. Kök animasyonu kaldırıldı. Bir video eklemek için kullanım hakkınız olan yaklaşık 83,5 saniyelik bir klibi FFmpeg ile hazırlayın.

```powershell
ffmpeg -i clip.mp4 -vf "fps=24,scale=960:540" -an -q:v 6 -f mjpeg hd.bin -vn -ar 24000 -ac 1 -c:a pcm_s16le sound.wav
.\build.ps1 -WithClip
```

Video süre sınırı video.cs içinde 83,52 saniyedir. Sekiz saniyede üç göz tıklaması videoyu bir kez başlatır. Özür tepkisi varsa önce o tamamlanır. Kapat veya Esc ile çıkabilirsiniz. Korku replikleri, argo, kırmızı rakam efektleri ve ani sesli video içerir.

## İzinler

Fare konumu ve sol tıklama, Windows medya oturumları ve ses seviyesi yerel olarak okunur. Beyin izniyle ruh hali ve sayaçlar, tercihlerle birlikte %LOCALAPPDATA%\BinaryEye içinde tutulur. Üstte gösterme ve pencere kapatma isteği ayrı seçeneklerdir. Kamera kullanılmaz.

Güncellemeler TuanaPeeks/github.io GitHub Releases üzerinden kontrol edilir. Güncelle düğmesi, GitHub SHA-256 özetini denetleyip EXE dosyasını değiştirir. Bu kontrol yayıncı imzası değildir. Kendi dağıtımınız için updates.cs içindeki kaynağı değiştirin. Derleme imzasızdır. Güvenlik uyarılarını göz ardı etmeyin.
