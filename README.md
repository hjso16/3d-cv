# Hasan Bayram · 3D özgeçmiş

[Çalışma odasını gez](https://hjso16.github.io/3d-cv/)

Denizaltı penceresinden dalış eğitmenliğime, monitörden Mess Notes'a, kitaplıktan eğitimime ulaşabilirsin. Bilgisayar kasası becerilerimi, radyo iletişim bilgilerimi açar.

![Unity sahnesi](docs/room.png)

## Kontroller

- Odayı döndürmek için sürükle. Yakınlaştırmak için fare tekerleğini veya `+` ve `-` tuşlarını kullan.
- Mavi işaretlerden birini seç veya alt menüden bir bölüme geç. Klavyede `1`–`5` aynı bölümleri açar.
- Odaya dönmek için `Esc` tuşuna bas veya **Oda** düğmesini seç.

## Unity projesi

1. Unity Hub'dan bu klasörü aç. Proje Unity 6000.2.2f1 ve Web Build Support ile hazırlandı.
2. `Assets/Scenes/Studio.unity` sahnesini açıp Play'e bas. Editördeki sade menüyle web arayüzü aynı CV verilerini kullanır.
3. Metinler için `Assets/Resume.json` dosyasını, web arayüzü için `Assets/WebGLTemplates/Studio` klasörünü düzenle.
4. Web platformuna geç ve **3D CV → WebGL derle** komutunu seç. Çıktı `docs` klasörüne yazılır.

Odadaki modeller C# ile üretilir. `Assets/Editor/Room.cs` içindeki geometriyi değiştirirsen **3D CV → Odayı yeniden oluştur** komutu sahneyi ve modelleri yeniden yazar. Işık ve gölgeler derlemeden önce köşe renklerine işlenir. Kamera ve balık hareketleri `Assets/Scripts/Studio.cs` içindedir.

## Yerel test ve yayın

Proje kökünde `python -m http.server 8372 --bind 127.0.0.1 --directory docs` komutunu çalıştır ve [önizlemeyi aç](http://127.0.0.1:8372/). GitHub Pages, `main` dalındaki `/docs` klasörünü kullanır.
