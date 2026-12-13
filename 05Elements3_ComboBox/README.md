# Ders 5: Elementler 3 (GroupBox, MaskedTextBox, ComboBox, ListBox)

**Video:** [C# Windows Forms Dersleri | Elementler 3 | Ders 5](https://www.youtube.com/watch?v=H46W89k8WUs) (Mehmet Mert Gunduz, 11 dk)

> Bu not videonun özetidir, birebir metni değildir. "Ek not" yazan yerler videoda yoktur.

## Kısaca

Bu derste dört yeni element öğrenip bunlarla **basit bir hesap makinesi** yapıyoruz:

- **GroupBox:** Elementleri başlıklı bir çerçevede toplar.
- **MaskedTextBox:** Belli bir kalıba uyan girişi kabul eder (örneğin sadece rakam).
- **ComboBox:** Açılır listeden seçim yaptırır.
- **ListBox:** Satırları alt alta gösterir.

![Dersin formu](ekran.png)

## Programın yaptığı iş

1. Kullanıcı iki sayı yazar.
2. Listeden bir operatör seçer (`+ - / *`).
3. **İşlemi Yap** butonuna basar.
4. Sonuç, Sonuçlar listesine yeni bir satır olarak eklenir.

Örnek: `120`, `+`, `50` girilince listeye `170` eklenir.

## Video akışı

| Dakika | Konu |
|---|---|
| [0:38](https://www.youtube.com/watch?v=H46W89k8WUs&t=38s) | Form ayarları |
| [0:50](https://www.youtube.com/watch?v=H46W89k8WUs&t=50s) | GroupBox |
| [1:23](https://www.youtube.com/watch?v=H46W89k8WUs&t=83s) | MaskedTextBox ve maske ayarı |
| [3:48](https://www.youtube.com/watch?v=H46W89k8WUs&t=228s) | ComboBox |
| [5:03](https://www.youtube.com/watch?v=H46W89k8WUs&t=303s) | ListBox |
| [5:40](https://www.youtube.com/watch?v=H46W89k8WUs&t=340s) | Buton ve isimlendirme |
| [7:16](https://www.youtube.com/watch?v=H46W89k8WUs&t=436s) | Kodun yazılması |
| [10:15](https://www.youtube.com/watch?v=H46W89k8WUs&t=615s) | Test |

## Hocanın anlattıkları

### 1. GroupBox

- `Panel` gibi, içine başka elementler koyabildiğin bir alandır.
- Panel'den farkı: Üstünde bir **başlık yazısı** vardır. Kullanıcı o bölümün ne işe yaradığını görür.
- Bu formda üç tane var: Sayılar, Operatör, Sonuçlar.

### 2. MaskedTextBox

- `TextBox` gibi kullanıcıdan veri alır. Farkı, girişin **biçimini** (maskesini) senin belirlemendir.
- Sayı, saat, tarih, telefon gibi hazır maskeler vardır.
- Faydası: Yanlış karakter en baştan yazılamaz, kodda daha az kontrol gerekir.

**Maske nasıl verilir?**

1. Elementi seç, sağ üstündeki küçük oka tıkla ve **Set Mask** de.
2. **Numeric (5-digits)** seç.
3. Hoca `Mask` kutusundaki 5 sıfıra 3 tane daha ekler: `00000000`, yani 8 rakam.

Hoca farkı görmek için önce yalnızca üstteki kutuya maske verir. Üsttekine harf yazılamaz, alttaki normal TextBox gibi davranır. Sonra alttakine de aynı maskeyi verir.

> **Ek not:** Maske harfi engeller ama kutunun **boş** kalmasını engellemez. Boşluk için kodda yine kontrol gerekir.

### 3. ComboBox

- Elindeki seçenekleri açılır listede gösterir. Şehir seçme listeleri buna örnektir.
- Öğeler genelde birbiriyle ilişkilidir ama bu zorunlu değildir.
- Öğe eklemek için: Elementin küçük oku > **Edit Items**. Her satıra bir öğe yazılır.
- Seçilen değer kodda `operatorComboBox.Text` ile okunur.

### 4. ListBox

- ComboBox'a çok benzer, öğeleri aynı yolla eklenir.
- Farkı: Liste kapalı durmaz, satırlar sürekli görünür.
- Hoca önce deneme satırları ekler, sonra siler. Çünkü satırları artık **kod** ekleyecek:

```csharp
resultsListBox.Items.Add(result.ToString());
```

### 5. İsim vermek

| Element | Koddaki ad (`Name`) |
|---|---|
| 1. ve 2. sayı | `number1MaskedTextBox` / `number2MaskedTextBox` |
| Operatör listesi | `operatorComboBox` |
| İşlemi Yap butonu | `processButton` |
| Sonuç listesi | `resultsListBox` |

### 6. Kodun mantığı

1. **Sayıları al.** Kutudan gelen her değer `string`'dir, hesap için sayıya çevrilmesi gerekir.
2. **Operatörü al.**
3. **Operatöre göre hesapla:** `if / else if` ile `-`, `+`, `/`, `*` sırayla kontrol edilir.
4. **Hiçbiri değilse** `else` içinde operatör seçilmesini isteyen bir hata mesajı gösterilir.
5. **Sonucu listeye ekle.**

Hocanın çevirme yöntemi:

```csharp
int number1 = Convert.ToInt32(number1MaskedTextBox.Text);
char pickedOperator = Convert.ToChar(operatorComboBox.Text);
```

`operator`, C#'ta ayrılmış bir kelimedir ve değişken adı olamaz. Hoca bu yüzden `pickedOperator` adını kullanır.

## Bu projede videodan farklı olanlar

| Durum | Videodaki kod | Bu projedeki kod |
|---|---|---|
| Sayı kutusu boş | Program hata verir | Uyarı mesajı gösterir |
| Operatör seçilmemiş | Program hata verir, `else` mesajına ulaşamaz | Uyarı mesajı gösterir |
| Sıfıra bölme | Program hata verir | Uyarı mesajı gösterir |
| `5 / 2` | `2` (`int` küsuratı atar) | `2.5` (`double`) |

Bunun için `Convert.ToInt32` yerine `double.TryParse` kullanıldı:

```csharp
if (!double.TryParse(number1MaskedTextBox.Text, out double number1))
```

- `Convert.ToInt32("")` hata fırlatır. `TryParse` hata fırlatmaz, çeviremezse `false` döner.
- Çevirebilirse sonucu `out` ile `number1` değişkenine yazar.
- Uyarıdan sonraki `return` metottan çıkar, böylece listeye yanlış sonuç eklenmez.

## Kendini dene

1. GroupBox ile Panel arasındaki fark nedir?
2. Maske olduğu hâlde neden boş giriş kontrolü yaptık?
3. ComboBox'a `%` ekle ve kalan bulma işlemini yaz. Hangi iki yeri değiştirmen gerekir?

<details>
<summary>Cevaplar</summary>

1. GroupBox'ın üstünde başlık yazısı vardır.
2. Maske yalnızca yazılan karakteri sınırlar, kutunun dolu olmasını garanti etmez.
3. Tasarımda ComboBox'ın öğelerine `%` ekle, kodda `else if (pickedOperator == "%")` dalını yaz: `result = number1 % number2;`

</details>
