# Ders 6: PictureBox (forma resim ekleme)

**Video:** [C# Windows Forms Dersleri | Picture Box | Ders 6](https://www.youtube.com/watch?v=4RFXqZHPO2M) (Mehmet Mert Gunduz, 6 dk)

> Bu not videonun özetidir, birebir metni değildir. "Ek not" yazan yerler videoda yoktur.

## Kısaca

Bu derste forma **resim ve ikon** koymayı öğreniyoruz. Kod yazılmıyor, her şey tasarım ekranından yapılıyor:

- **PictureBox:** Formda resim gösteren element.
- **Resource dosyası (`.resx`):** Resimleri projenin içinde saklayan dosya.
- **`SizeMode`:** Resmin kutuya nasıl sığacağını belirleyen özellik.

![Dersin formu](ekran.png)

## Video akışı

| Dakika | Konu |
|---|---|
| [0:33](https://www.youtube.com/watch?v=4RFXqZHPO2M&t=33s) | Pichon kurulumu |
| [1:25](https://www.youtube.com/watch?v=4RFXqZHPO2M&t=85s) | Pichon'a genel bakış |
| [2:41](https://www.youtube.com/watch?v=4RFXqZHPO2M&t=161s) | PictureBox |
| [3:16](https://www.youtube.com/watch?v=4RFXqZHPO2M&t=196s) | Projeye resource dosyası ekleme |
| [4:00](https://www.youtube.com/watch?v=4RFXqZHPO2M&t=240s) | PictureBox'a resim verme, `Cursor` ve `SizeMode` |

## Hocanın anlattıkları

### 1. Pichon

- Projelerde kullanılacak ikonları bulmak için bir Windows uygulamasıdır. PNG, SVG gibi biçimlerde ikon verir.
- İkonların bir kısmı ücretsiz, bir kısmı ücretlidir. Hoca küçük boyutların çoğunun ücretsiz olduğunu söylüyor.
- İndirme bağlantısı videonun açıklamasındadır.

> **Ek not:** Pichon şart değildir, elindeki herhangi bir PNG de olur. İnternetten aldığın ikonu herkese açık bir projede kullanmadan önce lisansına bak.

### 2. Resmi projeye eklemek

1. Solution Explorer'da projeye sağ tıkla: **Add > New Item**.
2. **Resources File** seç ve ekle. `Resource1.resx` oluşur.
3. Açılan ekranda tür listesini **Strings**'ten **Images**'a çevir.
4. **Add Resource > Add Existing File** ile resmi seç.
5. Kaydet. Resim, projedeki `Resources` klasörüne kopyalanır.

> **Ek not:** Yeni Visual Studio sürümlerinde bu ekranın görünüşü videodakinden farklı olabilir.

### 3. Resmi PictureBox'ta göstermek

1. Toolbox'tan formuna bir **PictureBox** sürükle.
2. `Image` özelliğinin yanındaki `...` düğmesine tıkla.
3. `Resource1` içinden `camera_icon`'u seç ve **OK** de.

Visual Studio bunu arka planda şu koda çevirir (`Form1.Designer.cs`):

```csharp
pictureBox1.Image = Resource1.camera_icon;
```

### 4. Cursor: resmi tıklanabilir göstermek

- `Cursor = Hand` yapılırsa fare resmin üstüne gelince el işaretine döner.
- Hocanın örneği: Programda resme tıklayarak fotoğraf eklenecekse kullanıcı oraya tıklanabileceğini anlar.

> **Ek not:** `Cursor` yalnızca görünüşü değiştirir. Tıklayınca bir şey olması için `Click` olayına kod yazmak gerekir.

### 5. SizeMode: resmin boyutu

Aşağıda aynı resim, aynı boyuttaki kutularda beş ayarla gösteriliyor. Mavi alan PictureBox'ın kendisidir.

![SizeMode karşılaştırması](sizemode.png)

| Değer | Ne yapar? |
|---|---|
| `Normal` | Resmi kendi boyutunda, sol üst köşeye koyar (varsayılan) |
| `StretchImage` | Kutuyu tamamen doldurur, resmin oranı bozulabilir |
| `AutoSize` | **Kutuyu** resmin boyutuna getirir |
| `CenterImage` | Resmi kendi boyutunda, kutunun ortasına koyar |
| `Zoom` | Oranı bozmadan kutuya sığdırır ve ortalar |

- Hoca `StretchImage`'ı görüntü bozulabildiği için pek tercih etmiyor.
- En çok `AutoSize` kullandığını söylüyor.
- Videonun sonunda form `Zoom` ayarında kalıyor, bu projede de öyle.

> **Ek not:** Küçük bir resmi `Zoom` veya `StretchImage` ile çok büyütürsen bulanıklaşır. Büyük göstereceksen baştan büyük bir resim seçmek gerekir.

## Projedeki dosyalar

| Dosya | Görevi |
|---|---|
| `Resources/camera_icon.png` | Resmin kendisi |
| `Resource1.resx` | Projedeki resimlerin listesi |
| `Resource1.Designer.cs` | Koddan `Resource1.camera_icon` yazabilmemizi sağlar. Otomatik oluşur, elle değiştirilmez |
| `Form1.Designer.cs` | PictureBox'ın ayarları |

## Bu projede videodan farklı olanlar

- Kamera ikonu Pichon'dan alınmadı, bu proje için ayrıca çizildi. Bu yüzden videodakinden biraz farklı görünür.

## Kendini dene

1. Geniş bir kutuya kare bir resmi oranı bozulmadan sığdırmak istiyorsun. Hangi `SizeMode`?
2. `AutoSize` ile `Zoom` arasındaki fark nedir?
3. `Cursor = Hand` yaptın ama resme tıklayınca bir şey olmuyor. Neden?

<details>
<summary>Cevaplar</summary>

1. `Zoom`.
2. `AutoSize` kutuyu resme uydurur, `Zoom` resmi kutuya uydurur.
3. `Cursor` yalnızca fare işaretini değiştirir. `Click` olayına kod yazılmamıştır.

</details>
