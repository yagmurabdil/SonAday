# SonAday

> **Yıl 2087. Savaşlar artık insanlarla değil, androidlerle yapılıyor.**
> Şirket, yeni muharebe androidini eğitecek son bir aday arıyor. O aday sensin.

**SonAday**, yukarıdan bakışlı bir 2D dövüş oyunu. Arenada **Q-Learning ile seninle dövüştükçe öğrenen** bir robota karşı savaşıyorsun. Robotun hazır kuralları yok; ne yapacağını deneyerek öğreniyor ve her hamleni hatırlıyor.

Oyun Programlama dersi dönem projesi olarak Unity ile geliştirildi.

<!-- 📸 EKRAN GÖRÜNTÜSÜ 1 — KAPAK
     Ne çekilmeli: Oyuncu ile robotun arenada karşı karşıya olduğu, mermilerin uçtuğu, can
     çubuklarının ve skor tablosunun göründüğü hareketli bir an. README'nin en dikkat çekici
     görseli bu olacak. Mümkünse kısa bir GIF (5-10 saniye) daha da iyi olur.
     Dosya: docs/screenshots/kapak.png (veya kapak.gif) -->
![SonAday oynanış](docs/screenshots/kapak.png)

---

## İçindekiler
- [Hikâye](#hikâye)
- [Nasıl Oynanır](#nasıl-oynanır)
- [Öğrenen Robot](#öğrenen-robot)
- [Kurulum](#kurulum)
- [Proje Yapısı](#proje-yapısı)
- [Testler](#testler)
- [Ön Eğitimli Modeli Yeniden Üretmek](#ön-eğitimli-modeli-yeniden-üretmek)


---

## Hikâye

Oyun bir **sözleşme sahnesiyle** başlar. Metinler daktilo efektiyle tek tek yazılır: şirket sana ömür boyu yetecek bir ödül vaat eder, ama sözleşmenin 7. maddesi eğitim sırasında yaşanacak ölümlerden şirketin sorumlu tutulamayacağını söyler. **İmzala** dediğin anda arenaya girersin.

<!-- 📸 EKRAN GÖRÜNTÜSÜ 2 — SÖZLEŞME SAHNESİ
     Ne çekilmeli: Sozlesme sahnesinde son satır ("Sözleşmeyi imzalıyor musun?") tamamen yazılmış
     ve "İmzala" butonu görünür halde. İstersen "Madde 7" satırının göründüğü ikinci bir görüntü ekle.
     Dosya: docs/screenshots/sozlesme.png -->
![Sözleşme sahnesi](docs/screenshots/sozlesme.png)

---

## Nasıl Oynanır

### Kontroller

| Tuş | Aksiyon |
|---|---|
| `W` `A` `S` `D` | Hareket |
| Fare | Nişan alma |
| Sol tık (basılı tutulabilir) | **Ateş**: uzak mesafe, düşük hasar |
| Sağ tık | **Yumruk**: yakın mesafe, yüksek hasar |
| `Boşluk` | **Dash**: hızlı atılma, uzun bekleme süresi |
| `Esc` | Duraklatma menüsü |

Sen ve robot aynı üç aksiyonu kullanırsınız, ikiniz de 100 canla başlarsınız. Her aksiyonun bir bekleme süresi (cooldown) vardır.

| Aksiyon | Hasar | Bekleme süresi |
|---|---|---|
| Yumruk | 12 | 0.5 sn |
| Ateş | 8 | 0.4 sn |
| Dash | – | 1.2 sn |

### Maç sistemi

Maçlar tenis gibi **setli** oynanır:
- Bir **turu**, rakibinin canını sıfıra indiren kazanır.
- **2 turu** ilk kazanan **seti** alır.
- **2 seti** ilk kazanan **maçı** alır.

Maçı kazanırsan sözleşme tamamlanır. Kaybedersen... Madde 7'yi hatırla.

<!-- 📸 EKRAN GÖRÜNTÜSÜ 3 — OYUN EKRANI (HUD)
     Ne çekilmeli: Oyun sırasında can çubukları, set/tur skoru ve sağdaki "Robot yapay zekâsı"
     bilgi paneli net görünecek şekilde. Ekrandaki önemli yerleri okla işaretlersen daha anlaşılır olur.
     Dosya: docs/screenshots/hud.png -->
![Oyun ekranı](docs/screenshots/hud.png)

<!-- 📸 EKRAN GÖRÜNTÜSÜ 4 — MAÇ SONU
     Ne çekilmeli: Maç sonu paneli. Yan yana iki görüntü güzel olur: kazanınca
     "Sözleşme tamamlandı", kaybedince "Öldün" ekranı.
     Dosyalar: docs/screenshots/kazandin.png ve docs/screenshots/oldun.png -->
| Kazanınca | Kaybedince |
|---|---|
| ![Kazandın](docs/screenshots/kazandin.png) | ![Öldün](docs/screenshots/oldun.png) |

---

## Öğrenen Robot

Robotun kodunda *"yakınsa yumruk at"* gibi **hiçbir hazır kural yok**. Bütün kararlarını bir **Q-Learning** modeli veriyor ve her 0.2 saniyede bir şu döngüyü tekrarlıyor:

1. **Gözlem**: Dünyayı tek bir durum numarasına çevirir.
2. **Öğrenme**: Bir önceki kararın sonucunda aldığı ödülle modelini günceller.
3. **Karar**: Bir hareket ya da aksiyon seçer.
4. **Uygulama**: Seçtiği kararı uygular.

### Robot neyi "görüyor"? (64 durum)

| Özellik | Değerler |
|---|---|
| Rakibe mesafe | Yumruk mesafesi / yakın / orta / uzak |
| Görüş hattı açık mı | Evet / Hayır |
| Tehdit altında mı | Evet / Hayır |
| Kendi canı düşük mü (< %35) | Evet / Hayır |
| Can üstünlüğü kendisinde mi | Evet / Hayır |

### Robot ne yapabiliyor? (7 aksiyon)
`Yaklaş` · `Uzaklaş` · `Sola kay` · `Sağa kay` · `Yumruk` · `Ateş` · `Dash`

### Ödül ve cezalar

| Olay | Puan |
|---|---|
| Turu kazanmak | +10 |
| Turu kaybetmek | −10 |
| Rakibe hasar vermek | +0.1 / hasar puanı |
| Hasar almak | −0.1 / hasar puanı |
| Her karar (oyalanmasın diye) | −0.01 |

### Model parametreleri

| Parametre | Değer | Anlamı |
|---|---|---|
| α (alpha) | 0.15 | Öğrenme hızı |
| γ (gamma) | 0.9 | Geleceğe verilen önem |
| ε (epsilon) | 1 → 0.05 | Rastgele karar oranı, her kararda ×0.997 azalır |

### İki mod

Ana menüde robotun nasıl başlayacağını seçersin:

- **Ön eğitimli robot**: Kural tabanlı bir eğitim botuna karşı yaklaşık 150 tur oynayarak önceden eğitilmiş modelle başlar.
- **Eğitimsiz robot**: Sıfırdan başlar. İlk kararları tamamen rastgeledir, seninle dövüştükçe öğrenir. Öğrenmeyi canlı izlemek için bu modu öneriyoruz.

Oyun ekranındaki yapay zekâ panelinde robotun **rastgele karar oranının** zamanla düştüğünü ve son kararının *rastgele* mi yoksa *öğrenilmiş* mi olduğunu görebilirsin.

<!-- 📸 EKRAN GÖRÜNTÜSÜ 5 — ANA MENÜ
     Ne çekilmeli: "Ön eğitimli robot" ve "Eğitimsiz robot" butonlarının ve altlarındaki
     açıklama yazısının göründüğü ana menü.
     Dosya: docs/screenshots/ana-menu.png -->
![Ana menü](docs/screenshots/ana-menu.png)

<!-- 📸 EKRAN GÖRÜNTÜSÜ 6 — ÖĞRENME KARŞILAŞTIRMASI (isteğe bağlı ama etkileyici)
     Ne çekilmeli: Eğitimsiz modda yapay zekâ panelinin iki ayrı anı: oyunun başında
     (rastgele karar oranı ~%100) ve birkaç tur sonra (oran belirgin şekilde düşmüş).
     Robotun öğrendiğini görsel olarak kanıtlar.
     Dosyalar: docs/screenshots/ai-baslangic.png ve docs/screenshots/ai-sonra.png -->
| Başlangıçta | Birkaç tur sonra |
|---|---|
| ![Yapay zekâ başlangıç](docs/screenshots/ai-baslangic.png) | ![Yapay zekâ sonra](docs/screenshots/ai-sonra.png) |

---

## Kurulum

### Gereksinimler
- [Unity Hub](https://unity.com/download)
- **Unity 6000.6.2f1**: Farklı bir sürüm projeyi yükseltmeye çalışır, ekipte herkes aynı sürümü kullanmalı.
- [Git](https://git-scm.com) veya [GitHub Desktop](https://desktop.github.com)

### Adımlar

```bash
git clone https://github.com/yagmurabdil/SonAday.git
```

1. Unity Hub → **Projects → Add → Add project from disk** → `SonAday` klasörünü seç.
2. Projeyi aç. İlk açılışta paketler indirileceği için birkaç dakika sürebilir.
3. TextMesh Pro "Import TMP Essentials" diye sorarsa kabul et.
4. `Assets/Scenes/MainMenu.unity` sahnesini aç ve **Play** düğmesine bas.

### Güncellemeleri çekmek

Unity'yi kapat, sonra:

```bash
git pull
```

---

## Proje Yapısı

```
Assets/
├── Scenes/
│   ├── MainMenu.unity       # Ana menü: model seçimi
│   ├── Sozlesme.unity       # Giriş/sözleşme sahnesi
│   └── Game.unity           # Arena
├── Scripts/
│   ├── Core/                # Unity'den bağımsız, test edilebilir mantık
│   │   ├── QAgent.cs        # Q-Learning modeli
│   │   ├── RobotAI.cs       # Durum kodlama, aksiyonlar, ödüller
│   │   ├── Match.cs         # Setli maç sistemi
│   │   ├── Actions.cs       # Aksiyonlar ve bekleme süreleri
│   │   ├── Health.cs        # Can sistemi
│   │   └── ...
│   ├── Fighter.cs           # Oyuncu ve robotun ortak savaşçı sınıfı
│   ├── PlayerController.cs  # Klavye/fare kontrolü
│   ├── RobotBrain.cs        # Robotun karar döngüsü
│   ├── RoundManager.cs      # Tur ve set yönetimi
│   ├── TrainingBot.cs       # Ön eğitim için kural tabanlı rakip
│   ├── ModelStore.cs        # Modelin kaydedilmesi ve yüklenmesi
│   └── ...                  # Arayüz, ses, menüler
├── Prefabs/                 # Oyuncu, Robot, Mermi, Blok
├── Resources/
│   └── robot_onegitimli.txt # Ön eğitimli Q tablosu
├── Sounds/
└── Tests/EditMode/          # Birim testleri
```

**Mimari not:** Oyun mantığının önemli kısmı (`Scripts/Core`) Unity'ye bağımlı değil. Bu sayede bu kodlar Unity açılmadan, sıradan .NET testleriyle test edilebiliyor. `Fighter` sınıfı kimin kontrol ettiğini bilmez: `PlayerController` da `RobotBrain` da ona yalnızca "şu aksiyonu kullan" der.

---

## Testler

Birim testleri `Assets/Tests/EditMode` klasöründe: aksiyonlar, can, maç sistemi, menü mantığı, diyalog, yapay zekâ ve eğitim planı.

**Unity içinde:** Window → General → **Test Runner** → EditMode → **Run All**

**Unity olmadan (komut satırı):**
```bash
dotnet test CI/SonAday.Tests.csproj
```

Her push ve Pull Request'te testler **GitHub Actions** üzerinde otomatik çalışır.


---

## Ön Eğitimli Modeli Yeniden Üretmek

Ödül değerlerini ya da durum yapısını değiştirirsen eski model geçersiz kalır ve yeniden eğitilmesi gerekir.

1. `Game` sahnesinde **TrainingBot** bileşenini etkinleştir.
2. Inspector'dan tur sayısını (`targetRounds`, varsayılan 150) ve oyun hızını (`speed`, 1-10 arası) ayarla.
3. **Play**'e bas. Eğitim botu oyuncunun yerine geçer ve oyun hızlanır.
4. Eğitim bitince model otomatik olarak `Assets/Resources/robot_onegitimli.txt` dosyasına kaydedilir.

> TrainingBot yalnızca Unity editöründe çalışır, oyunun build'inde kendini kapatır. Kendisi bir yapay zekâ değildir, sadece robota rakip olur.

<!-- 📸 EKRAN GÖRÜNTÜSÜ 8 — EĞİTİM OTURUMU (isteğe bağlı)
     Ne çekilmeli: Eğitim sırasında oyun ekranı ve Inspector'da TrainingBot ayarları yan yana.
     İlerleme / kazanma oranı görünüyorsa daha iyi.
     Dosya: docs/screenshots/egitim.png -->
![Eğitim oturumu](docs/screenshots/egitim.png)

Not: Oynarken öğrenilenler `PlayerPrefs` içine kaydedilir. Ön eğitimli dosyanın üzerine oyun sırasında **asla** yazılmaz. Menüden yeni oyun başlatmak, seçilen modu başlangıç haline döndürür.

---

Geliştiriciler
<table> <tr> <td align="center"> <a href="https://github.com/yagmurabdil"> <img src="https://github.com/yagmurabdil.png" width="100" alt="Yağmur Abdil"/><br/> <b>Yağmur Abdil</b> </a><br/> <a href="https://github.com/yagmurabdil">@yagmurabdil</a> </td> <td align="center"> <a href="https://github.com/nursezakarakaya"> <img src="https://github.com/nursezakarakaya.png" width="100" alt="Nurseza Karakaya"/><br/> <b>Nurseza Karakaya</b> </a><br/> <a href="https://github.com/nursezakarakaya">@nursezakarakaya</a> </td> <td align="center"> <a href="https://github.com/veradgrl"> <img src="https://github.com/veradgrl.png" width="100" alt="Vera Değerli"/><br/> <b>Vera Değerli</b> </a><br/> <a href="https://github.com/veradgrl">@veradgrl</a> </td> </tr> </table>




## Lisans ve Kaynaklar

<!-- ✏️ BURAYI DOLDUR: Kullanılan görsel/ses paketlerini ve lisanslarını yaz
     (ör. "Sprite'lar: Kenney - Top-down Shooter (CC0)"). -->
