# SpeechApp

Windows Forms (WinForms) tabanlı, Metinden Sese ve Sesten Metne dönüşüm özelliklerini bir arada sunan bir masaüstü uygulamasıdır.

---

## Kullanılan Teknolojiler ve NuGet Paketleri

- **Platform:** .NET 10.0 (`net10.0-windows`) — C# / Windows Forms
- **NuGet Paketleri:**
  - [`NAudio`](https://www.nuget.org/packages/NAudio) (`3.3.0`) — Mikrofondan 16 kHz, 16-bit, mono WAV formatında ses kaydı alma
  - [`System.Speech`](https://www.nuget.org/packages/System.Speech) (`11.0.0`) — Metinden ses ve Microsoft tabanlı konuşma tanıma
  - [`Whisper.net`](https://www.nuget.org/packages/Whisper.net) (`1.9.1`) — OpenAI Whisper GGML modelleri ile ses dosyalarını metne dönüştürme.
  - [`Whisper.net.Runtime`](https://www.nuget.org/packages/Whisper.net.Runtime) (`1.9.1`) — `Whisper.net` için yerel çalışma zamanı kütüphanesi.

---

## Kurulum ve Çalıştırma

### Gereksinimler
- **İşletim Sistemi:** Windows
- **.NET SDK:** .NET 10.0 SDK
- **Donanım:** Sesten metne özelliği için çalışan bir mikrofon
- **İnternet Bağlantısı:** Whisper modellerini ilk kez kullanırken model dosyasının indirilmesi için gereklidir

### Adımlar

1. **Projeyi klonlayın veya proje dizinine gidin:**
   ```powershell
   git clone https://github.com/skulleven/YMH219-SpeechApp.git
   cd SpeachApp
   ```

2. **NuGet paketlerini geri yükleyin:**
   ```powershell
   dotnet restore
   ```

3. **Uygulamayı derleyin ve çalıştırın:**
   ```powershell
   dotnet run
   ```
   Alternatif olarak `SpeachApp.slnx` dosyasını Visual Studio ile açıp uygulamayı başlatabilirsiniz.

---

## Uygulamanın Temel Özellikleri

### 1. Metinden Sese (Text-to-Speech)
- Sistemde yüklü sesleri (`InstalledVoice`) otomatik olarak listeler ve `Voice` açılır menüsünden seçim yapmaya imkân tanır.

### 2. Sesten Metne (Speech-to-Text)
- Çoklu Model Desteği (`Model` seçimi):
  - `Microsoft`: `System.Speech.Recognition` (İngilizce) kullanarak konuşma tanıma.
  - `ggml-base` ve `ggml-medium`: `Whisper.net` kullanarak Türkçe dilinde yerel konuşma tanıma.
- Hugging Face üzerinden otomatik olarak indirilir ve ilerleme çubuğunda yüzdelik durum gösterilir.
- `NAudio` ile 16 kHz / 16-bit / mono formatında geçici ses kaydı alınır.

### 3. Metinleri Dosyaya Kaydetme (`Ctrl + S`)

## Ekran Görüntüleri
<img width="691" height="283" alt="image" src="https://github.com/user-attachments/assets/41ffc0ec-fd43-4be9-957d-5e45ac307e9e" />
<img width="709" height="232" alt="image" src="https://github.com/user-attachments/assets/8208f5df-d5f3-443d-b06d-b30ca437156c" />
<img width="712" height="224" alt="image" src="https://github.com/user-attachments/assets/6c70f109-9170-47ab-8029-41922074dfc9" />


## Ek notlar
`ggml-medium` modeli yüksek CPU performansı gerektirdiği için bazı sistemlerde çalışmayabilir. İnternet bağlantısı gerektirdiği için bazı durumlarda işlevsiz kalabilir. `ggml-base` modeli Türkçe'de sıkıntı çıkarabiliyor.

250541110 Melik Buğra Kara
