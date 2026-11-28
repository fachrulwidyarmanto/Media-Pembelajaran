using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static IpsKelasSembilan.Tampilan;

namespace IpsKelasSembilan
{
    public sealed partial class AplikasiIps : MonoBehaviour
    {
        private enum Layar { Beranda, Materi, Lokasi, Amati, Keputusan, Bermain, Pasangan, Sungai, Kuis, Hasil, Referensi }

        private const int Lebar = 1280;
        private const int Tinggi = 720;
        private const int Isi = 1200;
        private const int TinggiIsi = 560;
        private readonly SesiBelajar sesi = new SesiBelajar();
        private Tampilan ui;
        private RectTransform akar, panggung, halaman, badan, modal;
        private Rect areaLayar;
        private Layar layar;
        private bool terpandu;
        private int materi, dasar, lokasi, tab, opsi = -1;
        private int istilahDipilih = -1, jawabanDipilih = -1;
        private string umpanPasangan = "";
        private string umpanSungai = "";
        private bool sungaiBenar;
        private int lompatanDari = -1;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            ui = new Tampilan();
            if (Camera.main == null)
            {
                var latar = new GameObject("Latar layar", typeof(Camera));
                latar.transform.SetParent(transform, false);
                Camera kamera = latar.GetComponent<Camera>();
                kamera.clearFlags = CameraClearFlags.SolidColor;
                kamera.cullingMask = 0;
                kamera.backgroundColor = Tinta;
            }
            var kanvas = new GameObject("Kanvas IPS", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
            kanvas.transform.SetParent(transform, false);
            kanvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            akar = (RectTransform)kanvas.transform;
            panggung = Kotak(akar, "Panggung", 0, 0, Lebar, Tinggi);
            panggung.anchorMin = panggung.anchorMax = Vector2.zero;
            panggung.pivot = new Vector2(.5f, .5f);
            if (EventSystem.current == null)
            {
                var kendali = new GameObject("Sentuhan dan tetikus", typeof(EventSystem), typeof(StandaloneInputModule));
                kendali.transform.SetParent(transform, false);
                kendali.GetComponent<EventSystem>().sendNavigationEvents = false;
            }

            TataLayar();
            Tampilkan(Layar.Beranda);
        }

        private void Update()
        {
            if (Screen.safeArea != areaLayar)
                TataLayar();

            if (!Input.GetKeyDown(KeyCode.Escape))
                return;

            if (modal != null)
                TutupModal();
            else if (terpandu)
                JedaSesi();
            else if (layar != Layar.Beranda)
                Kembali();
        }

        private void TataLayar()
        {
            areaLayar = Screen.safeArea;
            float skala = Mathf.Min(areaLayar.width / Lebar, areaLayar.height / Tinggi);
            panggung.localScale = new Vector3(skala, skala, 1);
            panggung.anchoredPosition = areaLayar.center;
        }

        private void Tampilkan(Layar tujuan)
        {
            TutupModal();
            if (halaman != null)
            {
                halaman.gameObject.SetActive(false);
                Destroy(halaman.gameObject);
            }

            layar = tujuan;
            halaman = Kotak(panggung, tujuan.ToString(), 0, 0, Lebar, Tinggi);
            ui.Panel(halaman, 0, 0, Lebar, Tinggi, Kertas, false);
            ui.Panel(halaman, 0, 0, Lebar, 82, Putih, false);
            ui.Panel(halaman, 40, 18, 64, 46, Hijau);
            ui.Teks(halaman, "IPS", 40, 18, 64, 46, 20, Putih, true, TextAnchor.MiddleCenter);
            ui.Teks(halaman, "Perubahan Sosial", 120, 18, 310, 46, 24, Tinta, true);
            if (terpandu)
            {
                ui.Teks(halaman, Tahap(), 520, 18, 560, 46, 19, Redup, true, TextAnchor.MiddleRight);
                ui.Tombol(halaman, "Jeda", 1098, 18, 142, 46, JedaSesi, Pucat, Tinta);
            }
            else if (layar != Layar.Beranda)
                ui.Tombol(halaman, "Kembali", 1098, 18, 142, 46, Kembali, Pucat, Tinta);
            else
                ui.Tombol(halaman, "Sumber", 1098, 18, 142, 46, () => Tampilkan(Layar.Referensi), Pucat, Tinta);

            switch (layar)
            {
                case Layar.Beranda: Beranda(); break;
                case Layar.Materi: BukaMateri(); break;
                case Layar.Lokasi: DaftarLokasi(); break;
                case Layar.Amati: Amati(); break;
                case Layar.Keputusan: PilihTindakan(); break;
                case Layar.Bermain: DaftarPermainan(); break;
                case Layar.Pasangan: CocokPasangan(); break;
                case Layar.Sungai: LompatSungai(); break;
                case Layar.Kuis: BukaKuis(); break;
                case Layar.Hasil: HasilKuis(); break;
                case Layar.Referensi: Referensi(); break;
            }
        }

        private string Tahap()
        {
            switch (layar)
            {
                case Layar.Materi: return "1 / 5   Materi";
                case Layar.Amati:
                case Layar.Keputusan: return "2 / 5   Misi Warga";
                case Layar.Pasangan: return "3 / 5   Cocok Pasangan";
                case Layar.Sungai: return "4 / 5   Lompat Sungai";
                default: return "5 / 5   Kuis";
            }
        }

        private void Kembali()
        {
            switch (layar)
            {
                case Layar.Amati: Tampilkan(Layar.Lokasi); break;
                case Layar.Keputusan: Tampilkan(Layar.Amati); break;
                case Layar.Pasangan:
                case Layar.Sungai: Tampilkan(Layar.Bermain); break;
                default: Tampilkan(Layar.Beranda); break;
            }
        }

        private void BuatBadan(int tinggi = TinggiIsi)
        {
            var viewport = Kotak(halaman, "Area baca", 40, 94, Isi, TinggiIsi);
            viewport.gameObject.AddComponent<Image>().color = Color.clear;
            viewport.gameObject.AddComponent<RectMask2D>();
            badan = Kotak(viewport, "Isi", 0, 0, Isi, Mathf.Max(TinggiIsi, tinggi));
            if (tinggi > TinggiIsi)
            {
                var scroll = viewport.gameObject.AddComponent<ScrollRect>();
                scroll.viewport = viewport;
                scroll.content = badan;
                scroll.horizontal = false;
                scroll.movementType = ScrollRect.MovementType.Clamped;
                scroll.scrollSensitivity = 32;
            }
        }

        private void Judul(string judul, string keterangan)
        {
            ui.Teks(badan, judul, 0, 0, Isi, 57, 40, Tinta, true);
            ui.Teks(badan, keterangan, 0, 57, Isi, 35, 21, Redup);
        }

        private void Kaki(string catatan, string label = null, Action aksi = null)
        {
            ui.Panel(halaman, 0, 662, Lebar, 58, Putih, false);
            ui.Teks(halaman, catatan, 40, 662, label == null ? Isi : 780, 58, 18, Redup);
            if (label != null)
                ui.Tombol(halaman, label, 846, 669, 394, 45, aksi, Hijau, Putih);
        }

        private void Beranda()
        {
            BuatBadan();
            var hero = ui.Panel(badan, 0, 8, Isi, 356, Tinta).transform;
            Ilustrasi(hero, "balai-sekarang", 637, 12, 551, 332);
            ui.Teks(hero, "IPS KELAS IX  •  TEMA 01", 30, 25, 567, 31, 19, Madu, true);
            ui.Teks(hero, "Perubahan Sosial\nMasyarakat Indonesia", 30, 60, 593, 132, 44, Putih, true);
            ui.Teks(hero, "Amati peristiwa di sekitar warga. Temukan bentuk, penyebab, dan dampaknya.", 30, 206, 565, 67, 22, Putih);
            ui.Tombol(hero, "Mulai Belajar", 30, 287, 280, 49, MulaiTerpandu, Madu, Tinta, 22);

            string[] judul = { "Materi", "Misi Warga", "Bermain", "Kuis" };
            string[] uraian = { "Konsep dan contoh IPS", "Tiga kasus kehidupan warga", "Dua latihan interaktif", "Lima soal dan pembahasan" };
            Action[] buka =
            {
                () => { materi = dasar = 0; Tampilkan(Layar.Materi); },
                () => Tampilkan(Layar.Lokasi),
                () => Tampilkan(Layar.Bermain),
                MulaiKuis
            };
            for (int i = 0; i < judul.Length; i++)
            {
                int x = i * 303;
                var kartu = ui.Panel(badan, x, 390, 291, 144, Putih).transform;
                ui.Tombol(kartu, judul[i], 10, 10, 271, 75, buka[i], Pucat, Tinta, 26, true);
                ui.Teks(kartu, uraian[i], 23, 89, 254, 43, 18, Redup);
            }
            Kaki("Media pembelajaran IPS • SMP Negeri 6 Tasikmalaya");
        }

        private void MulaiTerpandu()
        {
            terpandu = true;
            materi = 1;
            dasar = 2;
            lokasi = 2;
            tab = 0;
            Tampilkan(Layar.Materi);
        }

        private void BukaMateri()
        {
            BuatBadan();
            Judul("Materi", "Pahami konsep sebelum menganalisis peristiwa.");
            for (int i = 0; i < MateriIps.Topik.Length; i++)
            {
                int pilih = i;
                ui.Tombol(badan, MateriIps.Topik[i], 0, 104 + 78 * i, 294, 65,
                    () => { materi = pilih; Tampilkan(Layar.Materi); },
                    materi == i ? Hijau : Putih, materi == i ? Putih : Tinta, 21, true);
            }

            var kartu = ui.Panel(badan, 317, 104, 883, 431, Putih).transform;
            ui.Teks(kartu, MateriIps.Topik[materi], 25, 12, 833, 54, 31, Tinta, true);
            if (materi == 1)
            {
                for (int i = 0; i < MateriIps.Dasar.Length; i++)
                {
                    int pilih = i;
                    ui.Tombol(kartu, MateriIps.Dasar[i], 25 + i * 211, 79, 200, 55,
                        () => { dasar = pilih; Tampilkan(Layar.Materi); },
                        dasar == i ? Hijau : Pucat, dasar == i ? Putih : Tinta, 16);
                }
                ui.Teks(kartu, MateriIps.Ringkasan[materi], 25, 148, 833, 67, 21, Redup);
                var kotak = ui.Panel(kartu, 25, 225, 833, 125, Kertas).transform;
                ui.Teks(kotak, MateriIps.Bentuk[dasar], 16, 4, 801, 117, 21, Tinta);
                if (dasar == 2)
                    ui.Tombol(kartu, "Putar video materi", 25, 365, 255, 48,
                        () => PutarVideo("materi-perencanaan", "Perubahan yang direncanakan"), Pucat, Tinta, 18);
            }
            else
            {
                ui.Teks(kartu, MateriIps.Ringkasan[materi], 25, 82, 833, 133, 24, Tinta);
                var fokus = ui.Panel(kartu, 25, 230, 833, 163, Pucat).transform;
                ui.Teks(fokus, "Perhatikan contoh", 18, 7, 797, 43, 20, Hijau, true);
                ui.Teks(fokus, MateriIps.Fokus[materi], 18, 49, 797, 101, 23, Tinta);
            }

            string rujuk = MateriIps.Buku + " • hlm. " + MateriIps.Halaman[materi];
            if (terpandu)
                Kaki(rujuk, "Lanjut ke bank sampah", () => MulaiMisi(2));
            else
                Kaki(rujuk);
        }

        private void Referensi()
        {
            BuatBadan();
            Judul("Sumber pembelajaran", "Rujukan buku dan ilustrasi di dalam aplikasi.");
            var kartu = ui.Panel(badan, 0, 110, Isi, 400, Putih).transform;
            ui.Teks(kartu, "Ilmu Pengetahuan Sosial untuk SMP/MTs Kelas IX", 24, 15, 1152, 62, 29, Tinta, true);
            ui.Teks(kartu, "Mohammad Rizky Satria, Sari Oktafiana, M. Nursa’ban, dan Supardi. Pusat Perbukuan, 2022. Tema 01 Manusia dan Perubahan, hlm. 4–33.", 24, 77, 1152, 80, 22, Redup);
            ui.Tombol(kartu, "Buka PDF buku", 24, 171, 254, 54, () => Application.OpenURL(MateriIps.TautanBuku), Hijau, Putih);
            ui.Panel(kartu, 24, 250, 1152, 2, Garis, false);
            ui.Teks(kartu, "Skenario dan enam ilustrasi", 24, 265, 1152, 40, 22, Tinta, true);
            ui.Teks(kartu, "Diadaptasi dari Bab IV draf skripsi Fachrul Widyarmanto. Ilustrasi skenario rekaan dibuat berbantuan AI generatif. Video dirakit dari ilustrasi tersebut dengan narasi sintetis.", 24, 306, 1152, 73, 22, Redup);
        }

        private void JedaSesi()
        {
            if (modal != null)
                return;
            BuatModal();
            var kartu = ui.Panel(modal, 310, 195, 660, 330, Putih).transform;
            ui.Teks(kartu, "Sesi dijeda", 30, 30, 600, 70, 43, Tinta, true);
            ui.Teks(kartu, "Posisi, keputusan, dan jawaban tetap tersimpan selama aplikasi terbuka.", 30, 108, 600, 82, 23, Redup);
            ui.Tombol(kartu, "Lanjutkan sesi", 30, 224, 308, 60, TutupModal, Hijau, Putih, 22);
            ui.Tombol(kartu, "Akhiri sesi", 355, 224, 275, 60, AkhiriSesi, Kertas, Merah, 22);
        }

        private void AkhiriSesi()
        {
            terpandu = false;
            Tampilkan(Layar.Beranda);
        }

        private void BuatModal()
        {
            modal = Kotak(panggung, "Dialog", 0, 0, Lebar, Tinggi);
            Image naungan = ui.Panel(modal, 0, 0, Lebar, Tinggi, new Color(.05f, .13f, .12f, .83f), false);
            naungan.raycastTarget = true;
            EventSystem.current.SetSelectedGameObject(null);
        }

        private void TutupModal()
        {
            StopVideo();
            if (modal == null)
                return;
            modal.gameObject.SetActive(false);
            Destroy(modal.gameObject);
            modal = null;
            EventSystem.current.SetSelectedGameObject(null);
        }

        private void OnDestroy()
        {
            StopVideo();
            ui?.Lepas();
        }
    }
}
