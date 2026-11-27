# YMH219 - Flappy Bird

Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilen, Flappy Bird benzeri basit bir Windows Forms oyunu. Kuş klavye ile zıplatılır, yer çekimiyle aşağı düşer ve sağdan gelen borulara çarpmadan geçilmeye çalışılır.

## Kullanılan Teknolojiler
- C# / .NET 10.0
- Windows Forms (Timer, KeyDown olayı, PictureBox, Label, Button)
- Visual Studio 2022
- Harici NuGet paketi kullanılmamıştır.

## Kurulum ve Çalıştırma
1. Depoyu indirin: `git clone https://github.com/elifikrac/YMH219-FlappyBird.git`
   (veya GitHub'da **Code → Download ZIP**)
2. `FlappyBird.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.
4. **Space** veya **↑** tuşu ile kuşu zıplatın.

## Temel Özellikler
- Kuş klavye ile yukarı hareket eder, yer çekimi etkisiyle aşağı iner.
- İki engel sağdan sola hareket eder; ekrandan çıkan engel rastgele boşlukla yeniden konumlandırılır.
- Kuş boruya veya zemine çarptığında oyun durur ve **GAME OVER** gösterilir.
- Her geçilen engel için skor 1 artar.
- **Yeni Oyun** butonu ile oyun yeniden başlatılır.
- Skor, hız ve oyun durumu `GameState` sınıfının özellikleriyle yönetilir.

## Sınıf Yapısı
| Sınıf | Görevi |
|---|---|
| `GameObject` | Kuş ve boruların ortak konum/boyut özelliklerini ve çarpışma kontrolünü içeren soyut (abstract) sınıf |
| `Bird` | `GameObject`'ten türetilir; yer çekimi ve zıplama hareketi |
| `Pipe` | `GameObject`'ten türetilir; sağdan sola hareket eden engel |
| `GameState` | Skor, hız ve oyun durumu bilgileri |
| `GameStatus` | Oyun durumları (Ready, Running, GameOver) için enum |
| `Form1` | Arayüz, Timer ile oyun döngüsü ve klavye olayları |

## Ekran Görüntüleri
**Başlangıç ekranı**

![Başlangıç ekranı](screenshots/Start.png)

**Oyun sırasında**

![Oyun ekranı](screenshots/Game.png)

**Game Over ekranı**

![Game Over ekranı](screenshots/GameOver.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Kuş ve borular basit renkli kutular olarak gösterilmektedir.
- En yüksek skor kaydedilmemektedir; oyunun hızı sabittir.

## Öğrenci Bilgileri
- **Ad Soyad:** Elif İkra Çakmak
- **Öğrenci No:** 250541010
