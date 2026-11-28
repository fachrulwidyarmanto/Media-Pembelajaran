using UnityEngine;
using static IpsKelasSembilan.Tampilan;

namespace IpsKelasSembilan
{
    public sealed partial class AplikasiIps
    {
        private void DaftarLokasi()
        {
            BuatBadan();
            Judul("Misi Warga", "Pilih satu lokasi. Bandingkan keadaan dahulu dan sekarang, lalu coba satu tindakan.");
            for (int i = 0; i < MateriIps.KasusWarga.Length; i++)
            {
                int index = i;
                int x = 405 * i;
                var kasus = MateriIps.KasusWarga[i];
                var kartu = ui.Panel(badan, x, 110, 390, 405, Putih).transform;
                Ilustrasi(kartu, kasus.Id + "-sekarang", 12, 12, 366, 251);
                ui.Teks(kartu, kasus.Nama, 16, 270, 358, 54, 27, Tinta, true);
                string label = sesi.Keputusan[i] >= 0 ? "Buka lagi" : "Amati kasus";
                ui.Tombol(kartu, label, 16, 335, 358, 55, () => MulaiMisi(index), Pucat, Tinta);
            }
            Kaki("Kasus rekaan berdasarkan Bab IV skripsi. Amati bukti dalam tiap skenario.");
        }

        private void MulaiMisi(int index)
        {
            lokasi = index;
            tab = 0;
            opsi = terpandu ? -1 : sesi.Keputusan[index];
            Tampilkan(Layar.Amati);
        }

        private void Amati()
        {
            BuatBadan();
            var kasus = MateriIps.KasusWarga[lokasi];
            ui.Teks(badan, kasus.Nama, 0, 0, 820, 57, 40, Tinta, true);
            ui.Teks(badan, "Bandingkan tindakan warga pada kedua gambar.", 0, 57, 845, 35, 21, Redup);
            ui.Tombol(badan, "Putar video kasus", 948, 22, 252, 53,
                () => PutarVideo("kasus-" + kasus.Id, kasus.Nama), Pucat, Tinta);
            GambarKasus(0, kasus.Id + "-dahulu", "DAHULU", kasus.Dahulu);
            GambarKasus(361, kasus.Id + "-sekarang", "SEKARANG", kasus.Sekarang);

            var kartu = ui.Panel(badan, 723, 102, 477, 427, Putih).transform;
            const int lebarTab = 108;
            for (int i = 0; i < MateriIps.TabKasus.Length; i++)
            {
                int index = i;
                ui.Tombol(kartu, MateriIps.TabKasus[i], 13 + i * 114, 14, lebarTab, 50,
                    () => { tab = index; Tampilkan(Layar.Amati); }, tab == i ? Hijau : Pucat,
                    tab == i ? Putih : Tinta, 15);
            }

            ui.Teks(kartu, MateriIps.TabKasus[tab], 20, 82, 437, 52, 26, Tinta, true);
            ui.Teks(kartu, kasus.Analisis[tab], 20, 141, 437, 123, 21, Tinta, false, TextAnchor.UpperLeft);
            var diskusi = ui.Panel(kartu, 13, 269, 451, 141, Kertas).transform;
            ui.Teks(diskusi, "Pertanyaan pengamatan", 12, 4, 427, 43, 19, Hijau, true);
            ui.Teks(diskusi, kasus.Refleksi, 12, 49, 427, 81, 20, Tinta);
            Kaki("Misi Warga • Pengamatan", "Pilih tindakan", () => Tampilkan(Layar.Keputusan));
        }

        private void GambarKasus(int x, string id, string judul, string uraian)
        {
            var kartu = ui.Panel(badan, x, 102, 347, 427, Putih).transform;
            ui.Teks(kartu, judul, 14, 10, 319, 39, 17, Hijau, true);
            Ilustrasi(kartu, id, 12, 53, 323, 266);
            ui.Teks(kartu, uraian, 14, 329, 319, 87, 20, Tinta);
        }

        private void PilihTindakan()
        {
            BuatBadan();
            var kasus = MateriIps.KasusWarga[lokasi];
            Judul("Keputusan warga", "Pilih tindakan di " + kasus.Nama.ToLowerInvariant() + " dan perhatikan akibatnya.");
            var pilihan = ui.Panel(badan, 0, 108, 522, 403, Putih).transform;
            ui.Teks(pilihan, "Apa yang akan kamu lakukan?", 18, 13, 482, 62, 24, Tinta, true);
            for (int i = 0; i < kasus.Opsi.Length; i++)
            {
                int index = i;
                ui.Tombol(pilihan, kasus.Opsi[i], 18, 89 + 99 * i, 486, 82,
                    () => { opsi = index; Tampilkan(Layar.Keputusan); },
                    opsi == i ? Hijau : Pucat, opsi == i ? Putih : Tinta, 21, true);
            }
            ui.Tombol(pilihan, "Kembali ke pengamatan", 18, 310, 350, 55,
                () => Tampilkan(Layar.Amati), Kertas, Tinta, 18);

            var hasil = ui.Panel(badan, 542, 108, 658, 403, Putih).transform;
            ui.Teks(hasil, "Akibat tindakan", 24, 13, 610, 62, 28, Tinta, true);
            if (opsi < 0)
                ui.Teks(hasil, "Pilih tindakan untuk melihat manfaat dan kesulitan yang mungkin dialami warga.", 24, 80, 610, 121, 23, Redup);
            else
            {
                var akibat = ui.Panel(hasil, 18, 89, 622, 158, opsi == 0 ? MerahMuda : Pucat).transform;
                ui.Teks(akibat, kasus.Akibat[opsi], 16, 5, 590, 148, 24, Tinta);
                ui.Tombol(hasil, "Putar video akibat", 18, 261, 272, 53,
                    () => PutarVideo("akibat-" + kasus.Id + "-" + opsi, "Akibat di " + kasus.Nama.ToLowerInvariant()), Pucat, Tinta, 18);
                ui.Teks(hasil, "Coba pilihan lain sebelum menyimpan keputusan.", 19, 319, 620, 62, 19, Redup);
            }
            Kaki("Misi Warga • Simulasi keputusan", terpandu ? "Simpan dan lanjut ke latihan" : "Simpan keputusan",
                opsi >= 0 ? new System.Action(SimpanKeputusan) : null);
        }

        private void SimpanKeputusan()
        {
            if (opsi < 0)
                return;
            sesi.Keputusan[lokasi] = opsi;
            if (terpandu)
                MulaiPasangan();
            else
                Tampilkan(Layar.Lokasi);
        }
    }
}
