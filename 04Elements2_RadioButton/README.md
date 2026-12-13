# Ders 4: Elementler 2 (RadioButton ve CheckBox)

**Video:** [C# Windows Forms Dersleri | Elementler 2 | Ders 4](https://www.youtube.com/watch?v=zVm0RSYbQ2U) (Mehmet Mert Gunduz, 7 dk)

> Bu not videonun özetidir, birebir metni değildir. "Ek not" yazan yerler videoda yoktur.

## Kısaca

Bu derste kullanıcıya **seçim yaptırmayı** öğreniyoruz:

- **RadioButton:** Seçeneklerden **yalnızca biri** seçilir.
- **CheckBox:** **Hiçbiri, biri ya da hepsi** seçilebilir.
- **MessageBox:** Sonucu küçük bir pencerede gösterir.

![Dersin formu](ekran.png)

## Programın yaptığı iş

1. Kullanıcı cinsiyetini seçer (RadioButton).
2. Takip etmek istediği konuları işaretler (CheckBox).
3. **Kaydet** butonuna basar.
4. Seçimleri bir mesaj kutusunda görür.

## Video akışı

| Dakika | Konu |
|---|---|
| [0:40](https://www.youtube.com/watch?v=zVm0RSYbQ2U&t=40s) | Formun rengi, boyutu ve ekranın ortasında açılması |
| [0:55](https://www.youtube.com/watch?v=zVm0RSYbQ2U&t=55s) | RadioButton |
| [2:06](https://www.youtube.com/watch?v=zVm0RSYbQ2U&t=126s) | CheckBox ve Kaydet butonu |
| [3:33](https://www.youtube.com/watch?v=zVm0RSYbQ2U&t=213s) | Kodun yazılması |
| [5:53](https://www.youtube.com/watch?v=zVm0RSYbQ2U&t=353s) | Test ve kodun tekrar anlatılması |

## Hocanın anlattıkları

### 1. Form ayarları

- Form küçültülür, `BackColor` ile rengi değiştirilir.
- `StartPosition = CenterScreen` yapılır. Form artık ekranın ortasında açılır.

### 2. RadioButton

- Birbiriyle ilişkili seçeneklerden **tek bir tanesi** seçilecekse kullanılır.
- Hocanın örneği: Sosyal medyada hesap açarken cinsiyet seçmek.
- Birini seçince diğerinin seçimi kendiliğinden kalkar. Bunun için kod yazmayız.
- Pratik yol: Bir tane ekle, sonra `Ctrl+C` / `Ctrl+V` ile çoğalt.

> **Ek not:** Aynı formdaki bütün RadioButton'lar tek grup sayılır. İki ayrı soru soracaksan her grubu kendi `GroupBox` veya `Panel`'ine koy. `GroupBox` bir sonraki derste anlatılıyor.

### 3. CheckBox

- Seçeneklerin ilişkili olması gerekmez. İstediğin kadarını seçebilir, hepsini boş da bırakabilirsin.
- Hocanın örneği: Takip edilecek konular (Teknoloji, Müzik, Spor).

### 4. İsim vermek

Kodda kullanacağımız her elementin `(Name)` özelliğini değiştiririz. `radioButton1` yerine `erkekRadioButton` yazınca kod kendini anlatır.

| Ekrandaki yazı (`Text`) | Koddaki ad (`Name`) |
|---|---|
| Erkek / Kadın / Diğer | `erkekRadioButton` / `kadinRadioButton` / `digerRadioButton` |
| Teknoloji / Müzik / Spor | `teknolojiCheckBox` / `muzikCheckBox` / `sporCheckBox` |
| Kaydet | `kaydetButton` |

### 5. Kodun mantığı

Fikir şu: Boş bir metinle başla, her seçim için sonuna bir satır ekle, en sonda hepsini göster.

```csharp
string totalString = string.Empty;          // boş metin

if (erkekRadioButton.Checked)               // seçili mi? true / false
{
    totalString += "Cinsiyet: Erkek\n";     // sonuna ekle, alt satıra geç
}
```

| Kod | Anlamı |
|---|---|
| `.Checked` | Seçiliyse `true`, değilse `false` |
| `+=` | Var olan metnin sonuna ekler |
| `\n` | Alt satıra geçer |
| `MessageBox.Show(metin, başlık)` | Mesaj kutusunu açar |

**Dersin en önemli noktası:**

- RadioButton için `if / else if / else` kullanılır, çünkü yalnızca **biri** doğru olabilir.
- CheckBox için **ayrı ayrı `if`** kullanılır, çünkü **birden fazlası** doğru olabilir. Burada `else if` yazarsan ilk işaretliyi bulunca durur, diğerlerini atlar.

## Bu projede videodan farklı olanlar

- **`totalString` metodun içinde.** Videoda sınıfın içinde (metodun dışında) tanımlı. O durumda değer tıklamalar arasında silinmez ve Kaydet'e ikinci basışta yeni sonuç eskisinin altına eklenir. Metodun içinde olunca her tıklamada sıfırdan başlar.
- Ekrandaki yazılarda Türkçe karakter var (Kadın, Diğer, Müzik).

## Kendini dene

1. Kullanıcı tek bir ödeme yöntemi seçecek. RadioButton mı, CheckBox mı?
2. CheckBox'larda neden `else if` kullanmadık?
3. `totalString`'i metodun dışına taşı ve Kaydet'e iki kez bas. Ne değişti?

<details>
<summary>Cevaplar</summary>

1. RadioButton, çünkü yalnızca biri seçilecek.
2. Aynı anda birden fazlası işaretli olabilir. `else if` ilk doğruda durur.
3. İkinci mesajda eski sonuç da görünür, çünkü değişken artık sıfırlanmaz.

</details>
