# Perubahan Sosial Masyarakat Indonesia

Media pembelajaran **IPS SMP/MTs kelas IX** untuk **SMP Negeri 6 Tasikmalaya**. Proyek dirancang untuk ponsel Android dalam orientasi mendatar.

## Menjalankan di Unity

1. Ekstrak ZIP ke folder baru. Di Unity Hub, pilih **Add → Add project from disk**, lalu pilih folder yang berisi `Assets`, `Packages`, dan `ProjectSettings`.
2. Buka proyek dengan **Unity 6.0 LTS (6000.0.30f1)**. Tunggu impor aset selesai. Scene pembelajaran akan terbuka otomatis jika Unity menampilkan scene awal `Untitled` yang belum diubah.
3. Pilih **Media IPS → Jalankan Aplikasi** di menu atas Unity. Beranda tampil di tab **Game** dalam Play Mode. Jika scene pembelajaran sudah terbuka, tombol **Play** memberikan hasil yang sama.
4. Gunakan ukuran Game View mendatar, misalnya **1280 × 720**. Klik atau seret dengan tetikus untuk mencoba aplikasi. Pada ponsel, gunakan sentuhan.
5. Jika pengaturan input proyek pernah diubah, atur **Active Input Handling** ke **Input Manager (Old)** atau **Both** di **Edit → Project Settings → Player**.

## Membuat APK Android

1. Di Unity Hub, buka **Installs → Unity 6000.0.30f1 → Add modules**. Pasang **Android Build Support** beserta **Android SDK & NDK Tools** dan **OpenJDK**.
2. Keluar dari Play Mode, lalu pilih **Media IPS → Bangun APK Android**. Menu mengaktifkan target Android dan menunggu impor ulang jika diperlukan. Build menggunakan orientasi mendatar, Android minimum API 23, serta ARMv7 dan ARM64.
3. Setelah build berhasil, Unity membuka lokasi `Builds/PerubahanSosialIPS.apk`. Gunakan APK tersebut untuk pengujian di ponsel. Jika memakai Android Debug Bridge dengan USB debugging aktif, jalankan `adb install -r Builds/PerubahanSosialIPS.apk`.

Jika Unity melaporkan SDK, NDK, atau JDK belum ditemukan, periksa **Edit → Preferences → External Tools** dan gunakan perangkat Android yang dipasang bersama Unity. Buka **Window → General → Console** untuk membaca rincian apabila build gagal.

Aplikasi memuat gambar, video, dan narasi dari aset lokal. Tombol **Buka PDF buku** pada halaman Sumber menggunakan internet.

## Isi dan alur pembelajaran

- **Materi** memuat pengertian (hlm. 4–5), bentuk dan contoh (hlm. 5–14), penyebab (hlm. 14–18), dampak (hlm. 19–23), serta pengayaan modernisasi (hlm. 23–33). Nomor merujuk pada halaman cetak.
- **Misi Warga** memuat balai warga, pasar kampung, dan bank sampah. Setiap kasus menggunakan ilustrasi dahulu–sekarang, tab analisis, pertanyaan pengamatan, dan dua pilihan tindakan dengan akibat masing-masing.
- **Bermain** memuat Cocok Pasangan (dua ronde, empat pasangan per ronde) dan Lompat Sungai (lima pos, tiga nyawa).
- **Kuis** berisi lima soal, empat opsi per soal, dan pembahasan. Setiap jawaban benar bernilai 20 poin.
- **Mulai Belajar** memandu siswa dari konsep perubahan yang direncanakan ke kasus bank sampah, simulasi, Cocok Pasangan, Lompat Sungai, dan kuis. **Jeda** mempertahankan posisi dan pilihan selama sesi aplikasi berjalan.

## Acuan dan cara menyunting

| Bagian | Letak |
| --- | --- |
| Teks materi, skenario, pilihan keputusan, soal, kunci | `Assets/Scripts/MateriIps.cs` |
| Aturan pasangan, sungai, dan kuis | `Assets/Scripts/SesiBelajar.cs` |
| Alur layar, materi, misi, permainan, dan video | `Assets/Scripts/AplikasiIps*.cs` |
| Enam ilustrasi | `Assets/Resources/Ilustrasi/` |
| Sepuluh video WebM (VP8 dan Vorbis) | `Assets/Resources/Video/` |

Acuan pembelajaran adalah buku *Ilmu Pengetahuan Sosial untuk SMP/MTs Kelas IX* (Mohammad Rizky Satria, Sari Oktafiana, M. Nursa’ban, dan Supardi, Pusat Perbukuan, 2022), Tema 01 *Manusia dan Perubahan*. Materi diringkas dengan bahasa aplikasi. [PDF buku siswa](https://penerbitcmedia.com/download1/BSE/SMP/IPS-BS-KLS-IX.pdf)

Alur, skenario rekaan, dan enam ilustrasi diadaptasi dari Bab IV draf skripsi Fachrul Widyarmanto, *Rancang Bangun Multimedia Pembelajaran Perubahan Sosial Masyarakat di Indonesia dengan Metode MDLC*, khususnya Tabel 4.1–4.8 dan Gambar 4.1–4.3. Kredit ilustrasi mengikuti draf, yaitu ilustrasi pembelajaran berbantuan AI generatif (2026). Video berupa slide dari ilustrasi tersebut dengan teks dan narasi sintetis bahasa Indonesia (eSpeak NG). Lisensi font Noto Sans disertakan di folder Fonts.

## Pengujian pada ponsel

Catat model, versi Android, RAM, resolusi, versi APK, keluaran aktual, dan status lulus pada tiap skenario.

| Fungsi | Tindakan | Keluaran yang diharapkan |
| --- | --- | --- |
| Jalur terpandu | Mulai belajar, pilih tindakan di bank sampah, jeda dan lanjutkan. Ulangi ketika berada di soal ketiga. | Posisi dan pilihan dipertahankan. Kedua pilihan bank sampah dapat diteruskan hingga hasil kuis. |
| Materi | Buka lima topik dan keempat dasar penggolongan. | Semua topik terbaca dalam posisi mendatar dan rujukan halaman muncul pada kaki layar. |
| Misi Warga | Pada masing-masing lokasi, coba kedua keputusan dan simpan pilihan terakhir. | Enam akibat dapat dilihat. Saat dibuka kembali, pilihan tersimpan tampil pada lokasi yang benar. |
| Video | Putar video materi, kasus, dan kedua akibat. Jeda, lanjutkan, putar ulang, lalu tutup. | Video dan narasi sesuai layar, kontrol merespons, dan suara berhenti setelah dialog ditutup. |
| Cocok Pasangan | Ketuk pasangan salah, seret kartu yang tepat, lalu selesaikan kedua ronde. | Pasangan tepat terkunci dan ronde berikutnya dapat dibuka setelah empat pasangan benar. |
| Lompat Sungai | Pilih satu batu yang salah, habiskan tiga nyawa, ulangi, dan lewati lima pos. | Setiap kesalahan mengurangi satu nyawa. Ulangi memulai dari pos pertama dengan tiga nyawa. |
| Kuis | Kirim tiga jawaban benar dan dua salah, lalu gulir sampai pembahasan soal kelima. | Skor 60/100, jawaban pengguna dan kunci tampil, dan pembahasan semua soal dapat dibaca. |

Pengujian perangkat, penilaian ahli, serta pengumpulan pre-test dan post-test dilakukan sesuai rancangan penelitian. Skor kuis merupakan nilai latihan di dalam aplikasi.
