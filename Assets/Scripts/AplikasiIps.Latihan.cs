using System.Collections;
using UnityEngine;
using static IpsKelasSembilan.Tampilan;

namespace IpsKelasSembilan
{
    public sealed partial class AplikasiIps
    {
        private void DaftarPermainan()
        {
            BuatBadan();
            Judul("Bermain", "Gunakan petunjuk dalam peristiwa untuk memilih jawaban.");
            KartuPermainan(0, "Cocok Pasangan",
                "Pasangkan istilah dengan contoh atau petunjuknya. Ada dua ronde dengan empat pasangan pada tiap ronde.",
                "Mulai memasangkan", MulaiPasangan);
            KartuPermainan(610, "Lompat Sungai",
                "Pilih batu yang berisi jawaban. Bantu pelajar melewati lima pos dengan tiga nyawa.",
                "Mulai menyeberang", MulaiSungai);
            Kaki("Latihan mandiri • Bentuk, penyebab, dan dampak perubahan sosial");
        }

        private void KartuPermainan(int x, string judul, string keterangan, string label, System.Action mulai)
        {
            var kartu = ui.Panel(badan, x, 122, 590, 345, Putih).transform;
            ui.Teks(kartu, judul, 24, 23, 542, 65, 34, Tinta, true);
            ui.Teks(kartu, keterangan, 24, 107, 542, 111, 23, Redup);
            ui.Tombol(kartu, label, 24, 248, 542, 64, mulai, Hijau, Putih, 22);
        }


        private void MulaiPasangan()
        {
            sesi.ResetPasangan();
            istilahDipilih = -1;
            umpanPasangan = "";
            Tampilkan(Layar.Pasangan);
        }

        private void CocokPasangan()
        {
            BuatBadan();
            Judul("Cocok Pasangan", "Ronde " + (sesi.Ronde + 1) + " / 2  •  Ketuk istilah lalu petunjuknya, atau seret kartu istilah.");
            var kiri = ui.Panel(badan, 0, 105, 505, 350, Putih).transform;
            var kanan = ui.Panel(badan, 525, 105, 675, 350, Putih).transform;
            ui.Teks(kiri, "ISTILAH", 20, 10, 465, 47, 17, Hijau, true);
            ui.Teks(kanan, "PETUNJUK", 20, 10, 635, 47, 17, Hijau, true);
            for (int i = 0; i < sesi.Pasangan.Length; i++)
            {
                int indeks = i;
                int petunjuk = MateriIps.UrutanPetunjuk[sesi.Ronde][i];
                string istilah = MateriIps.Istilah[sesi.Ronde][i];
                int y = 60 + 69 * i;
                bool berpasangan = sesi.Pasangan[i];
                bool terpilih = istilahDipilih == i;
                System.Action pilihIstilah = berpasangan ? null : () =>
                {
                    istilahDipilih = indeks;
                    umpanPasangan = "Istilah dipilih. Sekarang pilih petunjuknya.";
                    Tampilkan(Layar.Pasangan);
                };
                var sumber = ui.Tombol(kiri, berpasangan ? "✓  " + istilah : istilah, 16, y, 473, 59,
                    pilihIstilah, terpilih ? Hijau : Pucat, terpilih ? Putih : Tinta, 20, true);
                if (!berpasangan)
                    sumber.gameObject.AddComponent<KartuPasangan>().Atur(ui, panggung, istilah, tujuan => Pasangkan(indeks, tujuan));

                string isi = MateriIps.Petunjuk[sesi.Ronde][petunjuk];
                bool terkunci = sesi.Pasangan[petunjuk];
                var target = ui.Tombol(kanan, terkunci ? "✓  " + isi : isi, 16, y, 643, 59,
                    terkunci ? null : () =>
                    {
                        if (istilahDipilih >= 0)
                            Pasangkan(istilahDipilih, petunjuk);
                        else
                        {
                            umpanPasangan = "Pilih satu kartu istilah terlebih dahulu.";
                            Tampilkan(Layar.Pasangan);
                        }
                    }, Pucat, Tinta, 20, true);
                if (!terkunci)
                    target.gameObject.AddComponent<TujuanPasangan>().Indeks = petunjuk;
            }
            var info = ui.Panel(badan, 0, 469, Isi, 66, Kertas).transform;
            ui.Teks(info, umpanPasangan, 12, 0, 1176, 66, 20, Tinta, true);

            if (sesi.RondeSelesai && sesi.Ronde == 0)
                Kaki("Empat pasangan terkunci.", "Ronde berikutnya", () =>
                {
                    sesi.RondeBerikut();
                    umpanPasangan = "";
                    Tampilkan(Layar.Pasangan);
                });
            else if (sesi.RondeSelesai)
                Kaki("Kedua ronde selesai.", terpandu ? "Lanjut ke Lompat Sungai" : "Pilih permainan",
                    terpandu ? new System.Action(MulaiSungai) : () => Tampilkan(Layar.Bermain));
            else
                Kaki("Kartu yang cocok akan terkunci.");
        }

        private void Pasangkan(int istilah, int petunjuk)
        {
            umpanPasangan = sesi.Cocokkan(istilah, petunjuk)
                ? "Pasangan tepat. Kedua kartu terkunci."
                : "Belum cocok. Baca kembali petunjuk dan coba pasangan lain.";
            istilahDipilih = -1;
            Tampilkan(Layar.Pasangan);
        }

        private void MulaiSungai()
        {
            sesi.ResetSungai();
            umpanSungai = "";
            lompatanDari = -1;
            Tampilkan(Layar.Sungai);
        }

        private void LompatSungai()
        {
            BuatBadan();
            int jumlah = MateriIps.Sungai.Length;
            bool menunggu = umpanSungai.Length > 0;
            int posTampil = menunggu ? lompatanDari + 1 : Mathf.Min(sesi.PosSungai + 1, jumlah);
            Judul("Lompat Sungai", "Pos " + posTampil + " / " + jumlah + "     •     Nyawa " + sesi.Nyawa + " / 3");
            var sungai = ui.Panel(badan, 0, 105, Isi, 119, Warna("#C4E5EA")).transform;
            ui.Panel(sungai, 8, 8, 87, 103, Pucat);
            ui.Panel(sungai, 1105, 8, 87, 103, Pucat);
            ui.Panel(sungai, 112, 36, 980, 3, Warna("#E8F7F7"), false);
            ui.Panel(sungai, 112, 82, 980, 3, Warna("#E8F7F7"), false);
            for (int i = 0; i < jumlah; i++)
            {
                int x = 172 + 187 * i;
                ui.Panel(sungai, x, 45, 108, 59, i < sesi.PosSungai ? Hijau : Putih);
                ui.Teks(sungai, (i + 1).ToString(), x, 58, 108, 39, 21, i < sesi.PosSungai ? Putih : Tinta,
                    true, TextAnchor.MiddleCenter);
            }

            int asal = menunggu ? lompatanDari : sesi.PosSungai;
            var tokoh = ui.Panel(sungai, PosisiTokoh(asal), 6, 54, 42, Madu).rectTransform;
            ui.Panel(tokoh, 19, 16, 17, 18, Hijau);
            ui.Panel(tokoh, 21, 5, 13, 13, Tinta);
            ui.Panel(tokoh, 18, 29, 8, 9, Tinta);
            ui.Panel(tokoh, 29, 29, 8, 9, Tinta);
            if (menunggu)
                StartCoroutine(AnimasiLompat(tokoh, asal, sungaiBenar));

            if (menunggu)
            {
                var info = ui.Panel(badan, 0, 242, Isi, 238, sungaiBenar ? Pucat : MerahMuda).transform;
                ui.Teks(info, sungaiBenar ? "Lompatan berhasil" : "Tokoh tercebur", 24, 20, 1152, 55, 31,
                    sungaiBenar ? Hijau : Merah, true);
                ui.Teks(info, umpanSungai, 24, 80, 1152, 114, 25, Tinta);
                if (sesi.SungaiSelesai)
                    Kaki("Lima pos berhasil dilewati.", terpandu ? "Lanjut ke kuis" : "Pilih permainan",
                        terpandu ? new System.Action(MulaiKuis) : () => Tampilkan(Layar.Bermain));
                else if (sesi.Nyawa == 0)
                    Kaki("Nyawa habis. Ulangi perjalanan dari pos pertama.", "Ulangi perjalanan", MulaiSungai);
                else
                    Kaki(sungaiBenar ? "Siap ke pos berikutnya." : "Satu nyawa berkurang.",
                        sungaiBenar ? "Pos berikutnya" : "Coba lagi", () =>
                        {
                            umpanSungai = "";
                            Tampilkan(Layar.Sungai);
                        });
                return;
            }

            var soal = MateriIps.Sungai[sesi.PosSungai];
            ui.Teks(badan, soal.Pertanyaan, 0, 238, Isi, 98, 27, Tinta, true);
            for (int i = 0; i < soal.Pilihan.Length; i++)
            {
                int pilihan = i;
                ui.Tombol(badan, soal.Pilihan[i], i * 405, 355, 390, 125, () => Lompati(pilihan), Putih, Tinta, 23);
            }
            Kaki("Ketuk satu batu untuk menjawab.");
        }

        private void Lompati(int pilihan)
        {
            if (umpanSungai.Length > 0)
                return;
            lompatanDari = sesi.PosSungai;
            var soal = MateriIps.Sungai[lompatanDari];
            sungaiBenar = sesi.JawabSungai(pilihan);
            umpanSungai = sungaiBenar ? soal.Alasan : "Petunjuk. " + soal.Alasan;
            Tampilkan(Layar.Sungai);
        }

        private static float PosisiTokoh(int pos) => pos == 0 ? 22 : 199 + (pos - 1) * 187;

        private static IEnumerator AnimasiLompat(RectTransform tokoh, int asal, bool benar)
        {
            const float durasi = .46f;
            float awal = PosisiTokoh(asal);
            float akhir = benar ? PosisiTokoh(asal + 1) : awal + 97;
            for (float waktu = 0; waktu < durasi && tokoh != null; waktu += Time.unscaledDeltaTime)
            {
                float t = waktu / durasi;
                tokoh.anchoredPosition = new Vector2(Mathf.Lerp(awal, akhir, t),
                    benar ? -6 + 24 * Mathf.Sin(t * Mathf.PI) : -6 - 48 * t + 18 * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            if (tokoh != null)
                tokoh.anchoredPosition = new Vector2(akhir, benar ? -6 : -54);
        }

        private void MulaiKuis()
        {
            sesi.ResetKuis();
            jawabanDipilih = -1;
            Tampilkan(Layar.Kuis);
        }

        private void BukaKuis()
        {
            BuatBadan();
            Judul("Kuis", "Soal " + (sesi.Nomor + 1) + " / " + sesi.Jawaban.Length + "     •     Benar " + sesi.Benar + "     •     Skor " + sesi.Skor + " / 100");
            var soal = MateriIps.Kuis[sesi.Nomor];
            var kartu = ui.Panel(badan, 0, 101, Isi, 430, Putih).transform;
            ui.Teks(kartu, soal.Pertanyaan, 20, 11, 1160, 103, 26, Tinta, true);
            bool terkirim = sesi.SudahDikirim;
            for (int i = 0; i < soal.Pilihan.Length; i++)
            {
                int pilih = i;
                Color warna = Pucat;
                Color huruf = Tinta;
                if (terkirim && i == soal.Kunci)
                {
                    warna = Hijau;
                    huruf = Putih;
                }
                else if (terkirim && i == jawabanDipilih)
                {
                    warna = MerahMuda;
                    huruf = Merah;
                }
                else if (i == jawabanDipilih)
                {
                    warna = Hijau;
                    huruf = Putih;
                }
                string label = (char)('A' + i) + "   " + soal.Pilihan[i];
                int x = 20 + (i % 2) * 586;
                int y = 123 + (i / 2) * 84;
                if (terkirim)
                {
                    ui.Panel(kartu, x, y, 574, 72, warna);
                    ui.Teks(kartu, label, x + 13, y, 548, 72, 21, huruf, true);
                }
                else
                    ui.Tombol(kartu, label, x, y, 574, 72, () =>
                    {
                        jawabanDipilih = pilih;
                        Tampilkan(Layar.Kuis);
                    }, warna, huruf, 21, true);
            }

            if (terkirim)
            {
                bool benar = sesi.Jawaban[sesi.Nomor] == soal.Kunci;
                ui.Teks(kartu, (benar ? "Tepat. " : "Belum tepat. ") + soal.Alasan, 20, 302, 1160, 109, 21, benar ? Hijau : Merah, true);
                Kaki("Pembahasan tersedia di halaman hasil.", sesi.Nomor + 1 == sesi.Jawaban.Length ? "Lihat hasil" : "Soal berikutnya", () =>
                {
                    sesi.SoalBerikut();
                    jawabanDipilih = -1;
                    Tampilkan(sesi.KuisSelesai ? Layar.Hasil : Layar.Kuis);
                });
            }
            else
                Kaki("Pilih satu jawaban, lalu kirim.", "Kirim jawaban", jawabanDipilih < 0 ? null : new System.Action(() =>
                {
                    sesi.Kirim(jawabanDipilih);
                    Tampilkan(Layar.Kuis);
                }));
        }

        private void HasilKuis()
        {
            BuatBadan(234 + sesi.Jawaban.Length * 174);
            Judul("Hasil kuis", "Geser ke bawah untuk meninjau jawaban dan pembahasan kelima soal.");
            var skor = ui.Panel(badan, 0, 101, Isi, 111, Hijau).transform;
            ui.Teks(skor, sesi.Skor + " / 100", 24, 8, 410, 95, 52, Putih, true);
            ui.Teks(skor, sesi.Benar + " dari " + sesi.Jawaban.Length + " jawaban tepat", 445, 12, 730, 87,
                25, Putih, true, TextAnchor.MiddleRight);
            for (int i = 0; i < sesi.Jawaban.Length; i++)
            {
                var soal = MateriIps.Kuis[i];
                int pilihan = sesi.Jawaban[i];
                var kartu = ui.Panel(badan, 0, 226 + i * 174, Isi, 162, Putih).transform;
                ui.Teks(kartu, (i + 1) + ". " + soal.Pertanyaan, 18, 7, 1164, 53, 21, Tinta, true);
                ui.Teks(kartu, "Jawabanmu • " + soal.Pilihan[pilihan] + "     |     Kunci • " + soal.Pilihan[soal.Kunci],
                    18, 62, 1164, 42, 19, pilihan == soal.Kunci ? Hijau : Merah, true);
                ui.Teks(kartu, soal.Alasan, 18, 109, 1164, 43, 19, Redup);
            }
            Kaki("Skor ini adalah nilai latihan dalam aplikasi.", "Kembali ke beranda", AkhiriSesi);
        }
    }
}
