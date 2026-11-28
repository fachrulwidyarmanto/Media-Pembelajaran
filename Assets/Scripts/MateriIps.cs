namespace IpsKelasSembilan
{
    internal static class MateriIps
    {
        internal const string Buku = "Buku IPS SMP/MTs Kelas IX • Tema 01 • Edisi 2022";
        internal const string TautanBuku = "https://penerbitcmedia.com/download1/BSE/SMP/IPS-BS-KLS-IX.pdf";

        internal static readonly string[] Topik = { "Pengertian", "Bentuk dan contoh", "Penyebab", "Dampak", "Modernisasi" };
        internal static readonly string[] Halaman = { "4–5", "5–14", "14–18", "19–23", "23–33" };
        internal static readonly string[] Ringkasan =
        {
            "Perubahan sosial terjadi ketika pola kehidupan bersama berubah, misalnya kebiasaan, cara berinteraksi, aturan, atau pembagian peran. Bandingkan apa yang dilakukan warga pada dua waktu untuk menemukan perubahan yang terjadi.",
            "Satu peristiwa dapat digolongkan menurut beberapa dasar. Pilih satu dasar penggolongan dan cari bukti yang mendukungnya.",
            "Faktor internal berasal dari dalam masyarakat, seperti pertambahan penduduk, penemuan baru, atau konflik. Faktor eksternal berasal dari luar, seperti pengaruh masyarakat lain, perang, atau perubahan lingkungan alam.",
            "Perubahan dapat membuka kesempatan, meningkatkan partisipasi, atau memudahkan kegiatan. Perubahan juga dapat memperbesar kesenjangan atau menggeser kebiasaan gotong royong. Jelaskan kelompok yang mendapat manfaat dan kelompok yang menghadapi kesulitan.",
            "Modernisasi mengubah cara masyarakat bekerja, belajar, dan memenuhi kebutuhan melalui cara baru, misalnya penggunaan teknologi dan pengelolaan yang lebih teratur. Di Indonesia, perubahan ini berlangsung dalam beragam bidang dan kecepatannya berbeda antarwilayah."
        };

        internal static readonly string[] Fokus =
        {
            "Di balai warga, perhatikan perubahan cara undangan disebar dan siapa yang dapat membaca undangan.",
            "",
            "Usul pemuda setempat berasal dari dalam masyarakat. Di pasar, cara bayar baru diperkenalkan pengunjung dari luar.",
            "Grup pesan mempercepat undangan bagi anggota. Jika satu-satunya saluran adalah grup, warga tanpa akses bisa melewatkan jadwal.",
            "Seorang pedagang mulai menerima pembayaran digital sambil tetap melayani pembeli tunai. Apa yang berubah dalam pekerjaannya? Siapa yang perlu belajar keterampilan baru?"
        };

        internal static readonly string[] Dasar = { "Waktu", "Cakupan", "Perencanaan", "Arah perkembangan" };
        internal static readonly string[] Bentuk =
        {
            "Evolusi berlangsung perlahan melalui rangkaian perubahan. Revolusi berlangsung relatif cepat dan mengubah sendi penting kehidupan masyarakat. Undangan yang beralih sedikit demi sedikit ke grup pesan menunjukkan perubahan bertahap.",
            "Perubahan kecil berdampak terbatas pada bagian tertentu dari masyarakat. Perubahan besar memengaruhi banyak aspek atau lembaga sosial. Perubahan cara bayar di 3 dari 40 kios dalam kasus ini memiliki cakupan terbatas.",
            "Perubahan direncanakan didahului tujuan dan persiapan. Pada bank sampah, warga bermusyawarah dan menyepakati jadwal sebelum mulai menyetor. Perubahan dapat pula terjadi tanpa rencana, misalnya perubahan pola kehidupan warga setelah banjir.",
            "Perubahan progres membawa kemajuan atau manfaat. Perubahan regres menimbulkan kemunduran. Grup pesan memberi manfaat bagi anggota yang menerima kabar lebih cepat. Akses warga lain tetap perlu diperiksa."
        };

        internal sealed class Kasus
        {
            internal readonly string Nama, Id, Dahulu, Sekarang, Refleksi;
            internal readonly string[] Analisis, Opsi, Akibat;

            internal Kasus(string nama, string id, string dahulu, string sekarang, string[] analisis,
                string refleksi, string[] opsi, string[] akibat)
            {
                Nama = nama;
                Id = id;
                Dahulu = dahulu;
                Sekarang = sekarang;
                Analisis = analisis;
                Refleksi = refleksi;
                Opsi = opsi;
                Akibat = akibat;
            }
        }

        internal static readonly string[] TabKasus = { "Peristiwa", "Bentuk", "Penyebab", "Dampak" };
        internal static readonly Kasus[] KasusWarga =
        {
            new Kasus("Balai warga", "balai",
                "Pengurus menyampaikan undangan dari rumah ke rumah.",
                "Pengurus mulai mengirim undangan melalui grup pesan.",
                new[] {
                    "Peralihan berlangsung bertahap. Kabar yang lebih cepat sampai bermanfaat bagi warga yang sudah bergabung dalam grup.",
                    "Dari arah perkembangan, kabar yang lebih cepat diterima memberi manfaat bagi anggota grup. Dari waktu, perpindahannya bertahap.",
                    "Pengurus dan warga menggunakan telepon seluler sebagai sarana komunikasi bersama.",
                    "Anggota grup segera mendapat jadwal. Warga tanpa ponsel atau akses grup berisiko melewatkan undangan." },
                "Bagaimana pengurus menjangkau warga yang tidak memiliki ponsel?",
                new[] { "Kirim undangan hanya lewat grup", "Gunakan grup dan papan pengumuman" },
                new[] { "Anggota grup cepat menerima kabar. Warga yang tidak terhubung bisa melewatkan jadwal rapat.",
                    "Saluran tambahan membantu warga yang tidak terhubung ke grup. Pengurus perlu menjaga agar jadwal di kedua tempat selalu sama." }),
            new Kasus("Pasar kampung", "pasar",
                "Pembeli menyerahkan uang tunai kepada pedagang.",
                "Sebagian kios menerima pembayaran digital dan tunai.",
                new[] {
                    "Pengunjung dari luar daerah memperkenalkan pembayaran digital. Tiga dari empat puluh kios mulai menyediakan pilihan itu.",
                    "Berdasarkan cakupan, perubahan masih kecil dalam skenario ini. Baru tiga kios yang mengubah cara bertransaksi.",
                    "Dilihat dari komunitas pasar, kontak dengan pengunjung dari luar daerah merupakan faktor eksternal.",
                    "Pilihan pembayaran bertambah. Jika kios menghapus opsi tunai, sebagian pembeli dapat kesulitan bertransaksi." },
                "Bukti apa yang menunjukkan bahwa cakupan perubahan masih kecil?",
                new[] { "Terima pembayaran digital saja", "Sediakan tunai dan digital" },
                new[] { "Pembeli yang siap membayar digital tetap terlayani. Pembeli yang hanya membawa uang tunai kesulitan membayar.",
                    "Lebih banyak pembeli dapat bertransaksi. Pedagang perlu mencatat dua jenis pembayaran agar pencatatan tetap rapi." }),
            new Kasus("Bank sampah", "sampah",
                "Warga mencampur kertas dan plastik di wadah yang sama.",
                "Warga memilah sampah. Petugas menimbang dan mencatat setoran.",
                new[] {
                    "Pemuda mengusulkan bank sampah. Warga bermusyawarah dan menyepakati jadwal setoran serta pembagian tugas.",
                    "Perubahannya direncanakan. Musyawarah dan penetapan jadwal terjadi sebelum tempat setoran dibuka.",
                    "Usulan pemuda setempat merupakan faktor internal karena gagasan berasal dari dalam masyarakat.",
                    "Pemilahan menjadi kebiasaan bersama. Warga baru memerlukan panduan agar dapat menyetor bahan ke wadah yang benar." },
                "Apa bukti perencanaan? Apa akibatnya jika petunjuk pemilahan tidak diberikan?",
                new[] { "Buka tempat setoran tanpa panduan", "Beri contoh pemilahan dan label wadah" },
                new[] { "Setoran dapat dimulai segera. Peserta baru berisiko mencampur kertas dan plastik sehingga petugas harus memilah ulang.",
                    "Contoh dan label membantu peserta baru. Pengurus perlu menyiapkan label dan meluangkan waktu untuk memberi contoh." })
        };

        internal sealed class Soal
        {
            internal readonly string Pertanyaan, Alasan;
            internal readonly string[] Pilihan;
            internal readonly int Kunci;

            internal Soal(string pertanyaan, string[] pilihan, int kunci, string alasan)
            {
                Pertanyaan = pertanyaan;
                Pilihan = pilihan;
                Kunci = kunci;
                Alasan = alasan;
            }
        }

        internal static readonly Soal[] Kuis =
        {
            new Soal("Warga bermusyawarah dan menyusun jadwal sebelum bank sampah dibuka. Menurut perencanaan, perubahan apa yang terjadi?",
                new[] { "Perubahan besar", "Perubahan direncanakan", "Perubahan tidak direncanakan", "Perubahan regres" }, 1,
                "Musyawarah dan penetapan jadwal sebelum kegiatan menjadi bukti bahwa warga menyiapkan perubahan."),
            new Soal("Usulan bank sampah berasal dari pemuda setempat. Apa jenis faktor penyebabnya?",
                new[] { "Pengaruh pengunjung luar", "Perubahan lingkungan alam", "Perang antarmasyarakat", "Faktor internal" }, 3,
                "Usulan bermula di dalam komunitas warga, sehingga merupakan faktor internal."),
            new Soal("Tiga dari empat puluh kios menambah pilihan bayar digital. Menurut cakupan, perubahan apa yang ditunjukkan dalam kasus ini?",
                new[] { "Perubahan kecil", "Perubahan besar", "Revolusi", "Perubahan regres" }, 0,
                "Jumlah kios menunjukkan bahwa cara bayar baru masih terbatas pada bagian kecil pasar."),
            new Soal("Jadwal rapat hanya dikirim melalui grup pesan. Siapa yang paling berisiko melewatkan jadwal?",
                new[] { "Pengurus yang mengirim pesan", "Anggota yang membaca pesan", "Warga tanpa akses ke grup", "Warga yang sudah menerima jadwal" }, 2,
                "Jika grup menjadi satu-satunya saluran, warga tanpa akses belum tentu menerima jadwal."),
            new Soal("Warga baru sering tertukar antara wadah kertas dan plastik. Tindakan mana yang langsung membantu mereka?",
                new[] { "Perpendek jam setoran", "Tambahkan label dan contoh pemilahan", "Hentikan pencatatan setoran", "Pindahkan wadah tanpa pengumuman" }, 1,
                "Label dan peragaan memberi petunjuk yang dapat digunakan warga saat memilah.")
        };

        internal static readonly Soal[] Sungai =
        {
            new Soal("Undangan rumah ke rumah beralih sedikit demi sedikit ke grup pesan. Menurut waktu, ini termasuk …",
                new[] { "Revolusi", "Perubahan besar", "Evolusi" }, 2, "Kata ‘sedikit demi sedikit’ menunjukkan proses bertahap."),
            new Soal("Pedagang mengenal pembayaran digital dari pelanggan luar kampung. Dari mana faktor itu berasal?",
                new[] { "Dari luar komunitas pasar", "Dari perubahan cuaca", "Dari rapat internal pedagang" }, 0, "Pelanggan luar kampung memperkenalkan cara baru."),
            new Soal("Warga mengadakan pelatihan sebelum bank sampah dibuka. Menurut perencanaan, jenis perubahannya adalah …",
                new[] { "Tidak direncanakan", "Direncanakan", "Revolusi" }, 1, "Pelatihan sebelum pembukaan menunjukkan persiapan."),
            new Soal("Anggota grup membaca undangan lebih cepat. Menurut arah perkembangan, manfaat tersebut menunjukkan …",
                new[] { "Regres", "Revolusi", "Progres" }, 2, "Kemudahan menerima informasi merupakan manfaat bagi anggota grup."),
            new Soal("Apa kesulitan yang mungkin dihadapi warga jika bank sampah dibuka tanpa panduan?",
                new[] { "Peserta baru keliru memilah", "Jadwal rapat dikirim lebih cepat", "Semua kios beralih ke tunai" }, 0, "Warga baru perlu tahu jenis sampah yang masuk ke setiap wadah.")
        };

        internal static readonly string[][] Istilah =
        {
            new[] { "Evolusi", "Perubahan kecil", "Direncanakan", "Regres" },
            new[] { "Faktor internal", "Faktor eksternal", "Dampak positif", "Dampak negatif" }
        };

        internal static readonly string[][] Petunjuk =
        {
            new[] { "Undangan beralih secara bertahap", "Hanya tiga kios menambah cara bayar", "Musyawarah sebelum membuka bank sampah", "Kebiasaan gotong royong melemah" },
            new[] { "Gagasan pemuda setempat", "Kontak dengan pengunjung dari luar", "Undangan lebih cepat terbaca anggota grup", "Warga tanpa akses grup melewatkan kabar" }
        };

        internal static readonly int[][] UrutanPetunjuk =
        {
            new[] { 2, 0, 3, 1 },
            new[] { 1, 3, 0, 2 }
        };
    }
}
