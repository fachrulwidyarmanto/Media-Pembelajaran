using System;
using System.Linq;

namespace IpsKelasSembilan
{
    internal sealed class SesiBelajar
    {
        internal readonly int[] Keputusan = { -1, -1, -1 };
        internal int Ronde { get; private set; }
        internal readonly bool[] Pasangan = new bool[4];
        internal bool RondeSelesai => Pasangan.All(benar => benar);

        internal bool Cocokkan(int istilah, int petunjuk)
        {
            if (istilah != petunjuk || Pasangan[istilah])
                return false;
            Pasangan[istilah] = true;
            return true;
        }

        internal bool RondeBerikut()
        {
            if (!RondeSelesai || Ronde + 1 >= MateriIps.Istilah.Length)
                return false;
            Ronde++;
            Array.Clear(Pasangan, 0, Pasangan.Length);
            return true;
        }

        internal void ResetPasangan()
        {
            Ronde = 0;
            Array.Clear(Pasangan, 0, Pasangan.Length);
        }

        internal int PosSungai { get; private set; }
        internal int Nyawa { get; private set; } = 3;
        internal bool SungaiSelesai => PosSungai == MateriIps.Sungai.Length;

        internal bool JawabSungai(int pilihan)
        {
            if (Nyawa == 0 || SungaiSelesai)
                return false;
            if (pilihan == MateriIps.Sungai[PosSungai].Kunci)
            {
                PosSungai++;
                return true;
            }
            Nyawa--;
            return false;
        }

        internal void ResetSungai()
        {
            PosSungai = 0;
            Nyawa = 3;
        }

        internal readonly int[] Jawaban = Enumerable.Repeat(-1, MateriIps.Kuis.Length).ToArray();
        internal int Nomor { get; private set; }
        internal bool KuisSelesai => Nomor == Jawaban.Length;
        internal bool SudahDikirim => !KuisSelesai && Jawaban[Nomor] >= 0;
        internal int Benar => Jawaban.Where((jawaban, i) => jawaban == MateriIps.Kuis[i].Kunci).Count();
        internal int Skor => Benar * 20;

        internal bool Kirim(int pilihan)
        {
            if (KuisSelesai || SudahDikirim || pilihan < 0 || pilihan >= MateriIps.Kuis[Nomor].Pilihan.Length)
                return false;
            Jawaban[Nomor] = pilihan;
            return true;
        }

        internal bool SoalBerikut()
        {
            if (!SudahDikirim)
                return false;
            Nomor++;
            return true;
        }

        internal void ResetKuis()
        {
            Nomor = 0;
            for (int i = 0; i < Jawaban.Length; i++)
                Jawaban[i] = -1;
        }
    }
}
