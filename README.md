# Son Aday

**Bursa Teknik Üniversitesi – BLM0364 Oyun Programlama Dersi Dönem Projesi**

Son Aday, oyun süresince öğrenen yapay zekâ tabanlı bir rakibe karşı oynanan, üstten görünümlü iki boyutlu bir arena dövüş oyunudur.

- **Oynanabilir sürüm (itch.io):** [Son Aday – itch.io](https://vera-degerli.itch.io/sonaday)
- **Oynanış videosu:** [Son Aday – Oynanış Videosu](https://youtu.be/QPeyZS-1BvA)

![Son Aday – arena](<docs/screenshots/Ekran görüntüsü 2026-12-16 181543.png>)

---

## İçindekiler

1. [Hikâye](#1-hikâye)
2. [Oynanış](#2-oynanış)
3. [Kontroller](#3-kontroller)
4. [Yapay Zekâ Modeli](#4-yapay-zekâ-modeli)
5. [Ekran Görüntüleri](#5-ekran-görüntüleri)
6. [Teknik Yapı](#6-teknik-yapı)
7. [Geliştirme Süreci, Testler ve Sürekli Entegrasyon](#7-geliştirme-süreci-testler-ve-sürekli-entegrasyon)
8. [Projenin Çalıştırılması](#8-projenin-çalıştırılması)
9. [Kaynaklar ve Lisanslar](#9-kaynaklar-ve-lisanslar)
10. [Proje Ekibi](#10-proje-ekibi)

---

## 1. Hikâye

Oyun, 2087 yılında geçmektedir. Bu dönemde savaşlar insanlar yerine androidler tarafından yürütülmektedir.

Bir şirket, geliştirdiği yeni muharebe androidini eğitmek amacıyla gerçek bir rakip aramaktadır. Adaya yüksek miktarda maddi ödül vaat edilmekle birlikte, sözleşmenin 7. maddesi eğitim sırasında meydana gelebilecek yaralanma ve ölümlerden şirketin sorumlu tutulamayacağını açıkça belirtmektedir.

Bu göreve daha önce başvuran adayların hiçbiri eğitimi tamamlayamamıştır. Oyuncu, programa kabul edilen son adaydır. Sözleşmeyi imzalayan oyuncu, her karşılaşmada öğrenen ve oyuncunun hamlelerini hatırlayan androide karşı arenada mücadele eder. Mücadelenin sonunda oyuncu ya sözleşmeyi başarıyla tamamlar ya da sözleşmenin 7. maddesiyle karşı karşıya kalır.

---

## 2. Oynanış

### 2.1. Oyun Akışı

1. **Ana menü:** Oyuncu, rakip androidin kullanacağı yapay zekâ modelini seçer.
   - **Ön Eğitimli Robot:** Android, önceden eğitilmiş bir modelle başlar ve ilk andan itibaren öğrenilmiş stratejiyi uygular.
   - **Eğitimsiz Robot:** Android, boş bir modelle ve tamamen rastgele kararlarla başlar; oyun ilerledikçe oyuncuya karşı öğrenir.
2. **Sözleşme sahnesi:** Oyunun hikâyesi daktilo efektiyle aktarılır. Oyuncu metni tıklayarak ilerletir ve **İmzala** butonuyla karşılaşmayı başlatır.
3. **Arena:** Oyuncu ile android, engellerle donatılmış arenada karşılaşır.
4. **Maç sonu ekranı:** Oyuncu kazandığında "Sözleşme Tamamlandı", kaybettiğinde "Öldün" ekranı görüntülenir. Bu ekrandan maç yeniden başlatılabilir veya ana menüye dönülebilir.

### 2.2. Maç Kuralları

- Canı tükenen taraf **turu** kaybeder.
- İki turu ilk kazanan taraf **seti** kazanır.
- İki seti ilk kazanan taraf **maçı** kazanır. Bir maç en fazla dokuz tur sürer.
- Ekranın üst kısmında güncel set, tur ve skor bilgisi gösterilir.
- Arenadaki engeller mermileri durdurur ve siper olarak kullanılabilir.

### 2.3. Aksiyonlar

Oyuncu ve android aynı üç aksiyona sahiptir. Android bu aksiyonları yalnızca yapay zekâ modelinin verdiği kararlar doğrultusunda kullanır.

| Aksiyon | Açıklama | Hasar | Bekleme Süresi |
|---|---|---|---|
| Yumruk | Yakın mesafedeki rakibe uygulanan vuruş | 12 | 0,5 sn |
| Ateş | Nişan yönünde ilerleyen mermi | 8 | 0,4 sn |
| Dash | Hızlı kaçış hareketi (dodge); hareket süresince hasar alınmaz | – | 1,2 sn |

### 2.4. Menüler

| Menü | Seçenekler |
|---|---|
| Ana menü | Nasıl Oynanır?, Ön Eğitimli Robot, Eğitimsiz Robot, Çıkış |
| Duraklatma menüsü (Esc) | Devam Et, Yeniden Başlat, Ana Menü |
| Maç sonu ekranı | Tekrar Oyna, Ana Menü |

### 2.5. Ses ve Görsel Öğeler

- Yumruk, ateş, dash, hasar alma ve ölüm durumları için ayrı ses efektleri kullanılmıştır.
- Arena sahnesinde döngü hâlinde çalan bir arka plan müziği bulunmaktadır.
- Karakterler, durma ve yürüme animasyonlarına sahiptir ve hareket yönüne göre yön değiştirir.
- Ekranın sağ alt köşesinde androidin yapay zekâ durumunu (model türü, rastgele karar oranı, toplam karar sayısı ve son karar) anlık olarak gösteren bir bilgi paneli yer almaktadır.

---

## 3. Kontroller

| Tuş | İşlev |
|---|---|
| W, A, S, D | Hareket |
| Fare | Nişan alma |
| Sol tık (basılı tutularak) | Ateş |
| Sağ tık | Yumruk |
| Space | Dash |
| Esc | Duraklatma menüsü |

Sözleşme sahnesinde metin, sol tık veya Space tuşu ile ilerletilir.

---

## 4. Yapay Zekâ Modeli

Rakip androidin karar mekanizması, herhangi bir harici kütüphane veya API kullanılmadan C# dilinde geliştirilmiş bir **Q-Learning** (pekiştirmeli öğrenme) modelidir. Model tamamen oyuncunun cihazında çalışmakta ve oyun süresince eğitilmektedir.

### 4.1. Çalışma Prensibi

Android her 0,2 saniyede bir karar verir. Her karar adımı üç aşamadan oluşur:

1. **Durumun gözlemlenmesi.** Oyun durumu aşağıdaki özellikler kullanılarak 64 farklı duruma indirgenir:
   - Oyuncuya olan mesafe (dört kademe)
   - Oyuncunun görüş alanında olup olmadığı (arada engel bulunup bulunmadığı)
   - Oyuncunun yakın zamanda saldırı gerçekleştirip gerçekleştirmediği
   - Androidin canının kritik seviyenin altında olup olmadığı
   - Androidin canının oyuncunun canından fazla olup olmadığı
2. **Aksiyonun seçilmesi.** Model yedi aksiyon arasından seçim yapar: dört hareket (yaklaşma, uzaklaşma, sola kayma, sağa kayma) ve üç saldırı/kaçış aksiyonu (yumruk, ateş, dash). Seçim ε-açgözlü (epsilon-greedy) stratejiyle yapılır: ε olasılıkla rastgele bir aksiyon denenir, aksi hâlde o ana kadar öğrenilen en iyi aksiyon seçilir.
3. **Öğrenme.** Elde edilen ödüle göre Q-tablosu aşağıdaki formülle güncellenir:

   `Q(s, a) ← Q(s, a) + α · [ r + γ · max Q(s', a') − Q(s, a) ]`

### 4.2. Ödül Yapısı

| Olay | Ödül |
|---|---|
| Oyuncuya hasar verme | + (hasar × 0,1) |
| Hasar alma | − (hasar × 0,1) |
| Turu kazanma | + 10 |
| Turu kaybetme | − 10 |
| Her karar adımı | − 0,01 |

Her karar adımında verilen küçük negatif ödül, androidin pasif kalmasını önlemeye yöneliktir.

### 4.3. Model Parametreleri

| Parametre | Değer |
|---|---|
| Öğrenme oranı (α) | 0,15 |
| İndirim katsayısı (γ) | 0,9 |
| Başlangıç rastgele karar oranı (ε) | 1,0 |
| ε azalma çarpanı (her kararda) | 0,997 |
| En düşük ε | 0,05 |

Eğitimsiz model tamamen rastgele kararlarla başlar. Rastgele karar oranı her kararda azaltılır ve android zamanla öğrendiği stratejiyi uygulamaya başlar. Öğrenilen model her turun sonunda ve oyundan çıkışta kaydedilir; böylece oyun yeniden başlatıldığında da öğrenme devam eder.

### 4.4. Kural Tabanlı Karar Mekanizmasının Bulunmaması

Androidin hangi aksiyonu hangi durumda kullanacağına yalnızca Q-Learning modeli karar verir. Kodda koşula dayalı bir aksiyon seçimi bulunmamaktadır. Modele uygulanan tek kısıt, bekleme süresi dolmamış aksiyonların seçilememesidir (action masking). Bu kısıt bir karar kuralı değil, oyuncu için de geçerli olan bir oyun kuralıdır.

### 4.5. Ön Eğitimli ve Eğitimsiz Model

- İki seçenek de aynı model türünü (`QAgent`) kullanır; aralarındaki tek fark başlangıçtaki Q-tablosudur.
- Ön eğitimli model `Assets/Resources/robot_onegitimli.txt` dosyasında saklanmaktadır. Oyun bu dosyayı yalnızca okur ve dosyanın üzerine hiçbir koşulda yazmaz.
- Eğitimsiz modun ilerlemesi ayrı bir kayıtta tutulur. Dolayısıyla eğitimsiz modda oynanması ön eğitimli modeli etkilemez.
- Ön eğitimli model, yalnızca Unity editöründe çalışan bir eğitim botu (`TrainingBot`) aracılığıyla üretilmiştir. Bu bot androidi değil oyuncu karakterini kontrol eder ve kural tabanlı çalışır. Android, hızlandırılmış oyun ortamında bu bota karşı çok sayıda tur oynayarak eğitilmiştir. Eğitim botu, oyunun yayımlanan sürümünde devre dışıdır.

---

## 5. Ekran Görüntüleri

### Ana Menü
Rakip androidin yapay zekâ modelinin seçildiği ana menü.

![Ana menü](<docs/screenshots/Ekran görüntüsü 2026-12-16 181426.png>)

### Nasıl Oynanır?
Ana menüden açılan kontroller ekranı.

![Nasıl oynanır ekranı](<docs/screenshots/Ekran görüntüsü 2026-12-16 181436.png>)

### Sözleşme Sahnesi
Hikâye daktilo efektiyle aktarılır; son satırda **İmzala** butonu görünür.

| Giriş | İmza |
|---|---|
| ![Sözleşme sahnesi – giriş](<docs/screenshots/Ekran görüntüsü 2026-12-16 181504.png>) | ![Sözleşme sahnesi](<docs/screenshots/Ekran görüntüsü 2026-12-16 181522.png>) |

### Arena
Üstte set, tur ve skor bilgisi; sol ve sağ üstte can göstergeleri; sağ altta androidin yapay zekâ paneli (model türü, rastgele karar oranı, toplam karar sayısı ve son karar) yer alır.

![Arena](<docs/screenshots/Ekran görüntüsü 2026-12-16 181543.png>)

### Tur Sonu
Bir tur bittiğinde sonucu ekranda gösterilir; kısa bir bekleme sonrasında yeni tur başlar.

![Tur sonu – Robot kazandı](<docs/screenshots/Ekran görüntüsü 2026-12-16 181701.png>)

### Duraklatma Menüsü
Esc tuşuyla açılan duraklatma menüsü.

![Duraklatma menüsü](<docs/screenshots/Ekran görüntüsü 2026-12-16 181726.png>)

---

## 6. Teknik Yapı

| Bileşen | Kullanılan Teknoloji |
|---|---|
| Oyun motoru | Unity 6 (6000.6.2f1), Universal 2D (URP) |
| Programlama dili | C# |
| Girdi sistemi | Unity Input System |
| Test altyapısı | NUnit |
| Sürekli entegrasyon | GitHub Actions |

### 6.1. Klasör Yapısı

```
Assets/
├── Scenes/
│   ├── MainMenu.unity          Ana menü
│   ├── Sozlesme.unity          Sözleşme (hikâye) sahnesi
│   └── Game.unity              Arena
├── Scripts/
│   ├── Core/                   Unity'den bağımsız, test edilebilir oyun mantığı
│   │   ├── QAgent.cs           Q-Learning modeli
│   │   ├── RobotAI.cs          Durum kodlama, aksiyon listesi ve ödüller
│   │   ├── Actions.cs          Aksiyon türleri ve bekleme süresi sayacı
│   │   ├── Health.cs           Can sistemi
│   │   ├── Match.cs            Setli maç sistemi ve maç metinleri
│   │   ├── MenuLogic.cs        Duraklatma durumu ve arayüz metinleri
│   │   ├── Dialogue.cs         Sözleşme metni akışı ve daktilo efekti
│   │   └── TrainingPlan.cs     Ön eğitim oturumu planı
│   ├── Fighter.cs              Oyuncu ve androidin ortak dövüşçü sınıfı
│   ├── PlayerController.cs     Klavye ve fare kontrolü
│   ├── RobotBrain.cs           Yapay zekâ modelinin androide bağlanması
│   ├── ModelStore.cs           Modellerin kaydedilmesi ve yüklenmesi
│   ├── RoundManager.cs         Tur, set ve maç yönetimi
│   ├── Bullet.cs               Mermi davranışı
│   ├── GameUI.cs               Can göstergeleri, skor ve yapay zekâ paneli
│   ├── PauseMenu.cs            Duraklatma menüsü
│   ├── MatchEndPanel.cs        Maç sonu ekranı
│   ├── MainMenu.cs             Ana menü
│   ├── IntroScene.cs           Sözleşme sahnesi
│   ├── FighterAudio.cs         Aksiyon ses efektleri
│   ├── FighterAnimator.cs      Karakter animasyonları
│   └── TrainingBot.cs          Ön eğitim botu (yalnızca editörde)
├── Tests/EditMode/             Birim testleri
├── Resources/
│   └── robot_onegitimli.txt    Ön eğitimli model
├── Animation/                  Animasyon klipleri ve Animator Controller dosyaları
├── Prefabs/                    Oyuncu, Robot, Mermi ve Blok prefab'ları
├── Sounds/                     Ses efektleri ve müzik
└── Sprites/                    Karakter, arena ve menü görselleri
```

---

## 7. Geliştirme Süreci, Testler ve Sürekli Entegrasyon

Proje, geliştirme sürecinin başından itibaren bu GitHub deposu üzerinden yürütülmüştür.

- Her özellik ayrı bir dalda (`feature/...`, `fix/...`) geliştirilmiş ve Pull Request aracılığıyla `main` dalına aktarılmıştır. Oyun koduna ait değişikliklerin tamamı Pull Request ile birleştirilmiştir.
- Oyun mantığı, Unity'den bağımsız `SonAday.Core` katmanında toplanmıştır. Bu yapı sayesinde her özellik için birim testleri yazılabilmiştir.
- GitHub Actions üzerinde tanımlı iş akışı (`.github/workflows/ci.yml`), her Pull Request'te testleri otomatik olarak çalıştırmaktadır.

| Test Dosyası | Kapsam |
|---|---|
| `HealthTests` | Can sistemi |
| `ActionTests` | Aksiyonlar ve bekleme süreleri |
| `RobotAITests` | Q-Learning modeli, durum kodlama, ödüller, model kaydetme ve yükleme |
| `MenuTests` | Duraklatma menüsü ve arayüz metinleri |
| `DialogueTests` | Sözleşme sahnesi metin akışı |
| `TrainingTests` | Ön eğitim planı |
| `MatchTests` | Set ve maç sistemi, maç sonu metinleri |

---

## 8. Projenin Çalıştırılması

1. Depo klonlanır:
   ```
   git clone https://github.com/yagmurabdil/SonAday.git
   ```
2. Unity Hub üzerinden **Add project from disk** seçeneğiyle `SonAday` klasörü eklenir.
3. Proje, Unity **6000.6.2f1** sürümüyle açılır.
4. `Assets/Scenes/MainMenu.unity` sahnesi açılarak **Play** butonuna basılır.

Birim testleri Unity içinde **Window → General → Test Runner → EditMode → Run All** yoluyla veya komut satırından aşağıdaki komutla çalıştırılabilir:

```
dotnet test CI/SonAday.Tests.csproj
```

---

## 9. Kaynaklar ve Lisanslar

| Varlık | Nerede kullanıldı | Kaynak | Lisans |
|---|---|---|---|
| Karakter, zemin ve engel görselleri | Oyuncu ve android karakterleri, arena zemini ve arenadaki engeller | [Neo Zero – Cyberpunk City Top-Down Tileset](https://yaninyunus.itch.io/neo-zero-cyberpunk-city-tileset), yanin | Ücretsiz sürüm; ticari olmayan kullanım, kaynak gösterilmesi zorunlu |
| Ana menü arka planı ve arka plan müziği | Ana menü ve sözleşme sahnesinin şehir arka planı, oyun içi arka plan müziği | [Warped City 2](https://ansimuz.itch.io/warped-city-2), Luis Zuno (ansimuz) | Kişisel ve ticari projelerde kullanılabilir, kaynak gösterilmesi zorunlu değil |
| Ses efektleri | Yumruk, ateş, dash, hasar alma ve ölüm ses efektleri | [Combat Impacts SFX (Free)](https://synthforge-sfx.itch.io/combat-impacts-sfx-free), SynthForge SFX | SES_LISANSI |

Projedeki kaynak kodun tamamı bu proje kapsamında yazılmıştır.

<!-- İSTEĞE BAĞLI: Dersin yapay zekâ kullanım politikasına göre aşağıdaki bölümü açın ya da silin.
## Yapay Zekâ Asistanı Kullanımı
Geliştirme sürecinde bir yapay zekâ asistanından yardım alınmıştır.
-->

---

## 10. Proje Ekibi

| Ad Soyad | GitHub |
|---|---|
| Yağmur Derin Abdil | [@yagmurabdil](https://github.com/yagmurabdil) |
| Nurseza Karakaya | [@nursezakarakaya](https://github.com/nursezakarakaya) |
| Vera Değerli | [@veradgrl](https://github.com/veradgrl) |
