# ScriptableObjects Klasörü

Bu klasör, FactoryWorld prototipinde kullanılan veri varlıklarını içerir.

## Oluşturulacak Varlık Tipleri

- `ItemData` (ham madde, işlenmiş ürün, bileşen, bilim)
- `BuildingData` (bina prefabı, grid boyutu, enerji tüketimi, maliyet)

## Önerilen Örnek ItemData Varlıkları

- `item_iron_ore`
- `item_copper_ore`
- `item_iron_plate`
- `item_copper_wire`
- `item_science_pack`

## Notlar

- Her `itemId` benzersiz olmalıdır.
- `ItemDatabase` bileşenine tüm `ItemData` varlıklarını eklemeyi unutmayın.
- Bu klasörde dosyaları alt klasörlere ayırabilirsiniz: `Items/`, `Buildings/`.
