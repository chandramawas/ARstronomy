# ARstronomy

ARstronomy adalah aplikasi pembelajaran Tata Surya berbasis Augmented Reality (AR). Aplikasi ini menggunakan metode marker-based tracking melalui flashcard untuk menampilkan visualisasi 3D Matahari dan planet secara real-time.

Proyek ini dikembangkan sebagai media edukasi interaktif untuk siswa Sekolah Dasar (SD) dan sebagai tugas Ujian Akhir Semester (UAS) mata kuliah Virtual dan Augmented Reality.

## Fitur Utama

- Marker-based AR tracking untuk mendeteksi flashcard Matahari dan 8 planet.
- Visualisasi objek 3D planet yang muncul di atas kartu.
- Animasi rotasi planet dengan karakteristik yang disesuaikan dengan data sains.
- Panel informasi edukatif berisi julukan dan fun fact planet.
- Audio pendukung berupa background music, sound effect UI, dan voice over narasi planet.
- Scene utama untuk menu, tutorial, dan pengalaman AR.

## Teknologi

- Unity 6000.3.13f1
- Vuforia Engine 11.4.4
- Universal Render Pipeline (URP)
- Unity Input System
- TextMeshPro
- C#
- Target platform: Android

## Struktur Proyek

```text
Assets/
  Audio/              Aset musik, sound effect, dan voice over
  Fonts/              Font dan aset TextMeshPro
  Resources/          Aset yang dimuat saat runtime
  Scenes/             Scene Unity seperti MainMenu, Tutorial, dan ARCamera
  Scripts/            Script C# aplikasi
  Sprites/            Aset gambar untuk UI
  StreamingAssets/    Aset runtime, termasuk data yang diperlukan plugin
Packages/             Daftar package Unity yang digunakan
ProjectSettings/      Konfigurasi project Unity
```

## Cara Menjalankan Aplikasi

1. Buka aplikasi ARstronomy di perangkat Android.
2. Pada menu utama, tekan tombol Mulai Jelajah.
3. Arahkan kamera smartphone ke flashcard planet yang telah dicetak.
4. Objek 3D planet akan muncul di atas kartu.
5. Ketuk objek planet untuk membuka panel informasi.
6. Gunakan tombol audio pada panel informasi untuk mendengarkan narasi planet.

## Panduan untuk Developer

1. Pastikan Unity Hub sudah terpasang.
2. Instal Unity Editor versi `6000.3.13f1` atau versi yang kompatibel.
3. Clone repository ini:

   ```bash
   git clone https://github.com/chandramawas/ARstronomy.git
   ```

4. Buka folder proyek melalui Unity Hub.
5. Tunggu Unity melakukan import asset dan package.
6. Pastikan package Vuforia Engine tersedia sesuai konfigurasi di `Packages/manifest.json`.
7. Buka `File > Build Settings`, lalu ubah platform ke Android.
8. Pada `Player Settings > Other Settings`, gunakan konfigurasi berikut:
   - Scripting Backend: IL2CPP
   - Target Architecture: ARM64
   - Minimum API Level: Android 10.0 atau lebih tinggi

## Scene Penting

- `Assets/Scenes/MainMenu.unity`: tampilan menu utama.
- `Assets/Scenes/Tutorial.unity`: panduan penggunaan aplikasi.
- `Assets/Scenes/ARCamera.unity`: scene pengalaman AR dengan kamera dan tracking.