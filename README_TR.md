# FactoryWorld Unity Prototipi (TR)

Bu proje, FactoryWorld oyununun Unity 2022 LTS odaklı erken prototip altyapısını içerir.

## 1) Unity 2022 LTS ile açma

1. Unity Hub'ı açın.
2. **Open** ile `/home/ubuntu/FactoryWorld_Unity` klasörünü seçin (veya kendi makinenize kopyaladığınız klasörü seçin).
3. Unity sürümü olarak **2022.3.21f1** (LTS) seçin.
4. Proje ilk açılışta paketleri import edecektir; tamamlanmasını bekleyin.

## 2) URP kurulumu

`Packages/manifest.json` içinde URP paketleri tanımlıdır. Unity açıldıktan sonra:

1. `Window > Package Manager` açın.
2. `Universal RP` paketinin kurulu olduğunu doğrulayın.
3. Gerekirse `Edit > Project Settings > Graphics` bölümünde URP Render Pipeline Asset atayın.
4. `Project` penceresinde URP Pipeline Asset oluşturup (Create > Rendering > URP Pipeline Asset), Graphics ve Quality ayarlarına bağlayın.

## 3) İlk sahne kurulumu (önerilen hızlı setup)

1. Yeni bir sahne oluşturun (`MainScene`).
2. Boş bir `GameObject` açın: **GameManager**, üzerine:
   - `GameManager`
   - `GridSystem`
   - `ItemDatabase`
3. UI için `Canvas` oluşturun, içine:
   - Sol panel: `BuildMenuUI`
   - Üst sağ HUD: `ResourceHUD`
   - Genel kontrol objesi: `UIManager`
4. Oyuncu için:
   - `Capsule` veya karakter prefabı ekleyin.
   - `CharacterController` + `PlayerController` ekleyin.
5. Kamera için:
   - `Main Camera` üzerine `CameraController` ekleyin.
   - `CameraController.target` alanına oyuncu transformunu bağlayın.
6. `ScriptableObjects` altında `ItemData` ve `BuildingData` varlıklarını oluşturun.
7. `BuildMenuUI` içindeki 5 butonun her birini ilgili `BuildingData` ile eşleyin:
   - Madenci (Miner)
   - Fırın (Furnace)
   - Konveyör (Conveyor)
   - Sandık (StorageChest)
   - Araştırma Lab (ResearchLab)
8. Eğer prefab yoksa `BuildManager` yerleştirmede otomatik primitive placeholder üretir.

## 4) Makine Inspector ayarları

### Miner
- `targetResource`: üretilecek ham kaynak (ör. Iron Ore)
- `mineRate`: saniye başı üretim
- `outputTargets`: ürün gönderilecek makineler

### Furnace
- `recipes`: giriş/çıkış reçeteleri
- giriş/çıkış slot limitleri

### ConveyorBelt
- `inputMachine` ve `outputMachine` referanslarını sürükleyip bırakın

### StorageChest
- slot sayısı ve stack limitleri

### ResearchLab
- `sciencePackItem`: tüketilecek science item
- `researchPointsPerSecond`

## 5) Kontroller

| Kontrol | Aksiyon |
|---|---|
| W A S D | Hareket |
| Shift | Sprint |
| Sağ Fare + Mouse | Kamera döndürme |
| Mouse Wheel | Kamera zoom |
| E | Yakındaki makineyle etkileşim |
| Tab | Envanter paneli aç/kapat |
| ESC | Menü aç/kapat |
| R | Build modunda bina döndür |
| Sol Tık | Seçili binayı yerleştir |
| Sağ Tık | Build modunu iptal |

## 6) Prototipte çalışan sistemler

- Grid tabanlı yerleştirme (50x50, hücre boyutu 2x2)
- Hologram önizleme (mavi uygun / kırmızı engelli)
- 5 temel makine sınıfı
- Tick tabanlı üretim/işleme altyapısı (1 saniye)
- Global kaynak sayaçları ve araştırma puanı
- Basit kaydet/yükle (PlayerPrefs JSON)
- Temel UI yönetimi (menü, HUD, makine detay panel tetikleme)
- 3. şahıs kamera + CharacterController hareketi

## 7) Sonraki aşamada eklenecekler

- Gerçek prefab/animasyon/VFX/SFX paketleri
- Gelişmiş envanter UI (sürükle-bırak slot sistemi)
- Elektrik/enerji şebekesi simülasyonu
- Çok oyunculu ağ senkronizasyonu
- Pathfinding ve otomatik lojistik optimizasyonu
- Save sistemi için dosya tabanlı sürümleme

## 8) Bilinen sorunlar ve çözümleri

1. **URP shader bulunamıyor (pembe materyal):**
   - URP paketini ve Render Pipeline Asset atamasını kontrol edin.
2. **UI metinleri görünmüyor:**
   - TextMeshPro Essentials import edin (`Window > TextMeshPro > Import TMP Essential Resources`).
3. **Build modunda yerleştirme olmuyor:**
   - `GridSystem` sahnede aktif mi, `BuildingData` prefab/size doğru mu kontrol edin.
4. **Conveyor item hareket görseli görünmüyor:**
   - `inputMachine` ve `outputMachine` referansları boş olabilir.
5. **Makine detay paneli açılmıyor:**
   - `UIManager` üzerindeki `machineDetailPanel` referansı atanmış olmalı.

---

Bu yapı prototip odaklıdır; temiz ayrışmış C# mimarisi ile hızlı iterasyon için hazırlanmıştır.
