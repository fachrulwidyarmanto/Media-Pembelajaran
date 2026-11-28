using System;
using UnityEngine;
using UnityEngine.UI;

namespace IpsKelasSembilan
{
    internal sealed class Tampilan
    {
        internal static readonly Color Kertas = Warna("#F1F4EE");
        internal static readonly Color Tinta = Warna("#193735");
        internal static readonly Color Redup = Warna("#496460");
        internal static readonly Color Hijau = Warna("#156C60");
        internal static readonly Color Pucat = Warna("#DAEEE4");
        internal static readonly Color Garis = Warna("#DDE7DF");
        internal static readonly Color Madu = Warna("#F5CE7D");
        internal static readonly Color Putih = Color.white;
        internal static readonly Color Merah = Warna("#8B3D2B");
        internal static readonly Color MerahMuda = Warna("#F9E9E1");

        private readonly Font biasa = Resources.Load<Font>("Fonts/NotoSans-Regular");
        private readonly Font tebal = Resources.Load<Font>("Fonts/NotoSans-Bold");
        private readonly Sprite sudut;

        internal Tampilan()
        {
            const int ukuran = 40;
            const int radius = 15;
            var tex = new Texture2D(ukuran, ukuran, TextureFormat.RGBA32, false)
            {
                name = "Sudut panel",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            var piksel = new Color[ukuran * ukuran];
            for (int y = 0; y < ukuran; y++)
            for (int x = 0; x < ukuran; x++)
            {
                float dx = x - Mathf.Clamp(x, radius, ukuran - radius - 1);
                float dy = y - Mathf.Clamp(y, radius, ukuran - radius - 1);
                piksel[y * ukuran + x] = new Color(1, 1, 1, Mathf.Clamp01(radius + 0.5f - Mathf.Sqrt(dx * dx + dy * dy)));
            }
            tex.SetPixels(piksel);
            tex.Apply(false, true);
            sudut = Sprite.Create(tex, new Rect(0, 0, ukuran, ukuran), new Vector2(.5f, .5f),
                100, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        }

        internal void Lepas()
        {
            UnityEngine.Object.Destroy(sudut.texture);
            UnityEngine.Object.Destroy(sudut);
        }

        internal static Color Warna(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color hasil);
            return hasil;
        }

        internal static RectTransform Kotak(Transform induk, string nama, float x, float y, float lebar, float tinggi)
        {
            var objek = new GameObject(nama, typeof(RectTransform));
            var r = (RectTransform)objek.transform;
            r.SetParent(induk, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(lebar, tinggi);
            return r;
        }

        internal static void Rentang(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }

        internal Image Panel(Transform induk, float x, float y, float w, float h, Color warna, bool bulat = true)
        {
            var r = Kotak(induk, "Panel", x, y, w, h);
            var gambar = r.gameObject.AddComponent<Image>();
            gambar.color = warna;
            gambar.raycastTarget = false;
            if (bulat)
            {
                gambar.sprite = sudut;
                gambar.type = Image.Type.Sliced;
            }
            return gambar;
        }

        internal Text Teks(Transform induk, string isi, float x, float y, float w, float h, int ukuran, Color warna,
            bool bold = false, TextAnchor rata = TextAnchor.MiddleLeft)
        {
            var r = Kotak(induk, "Teks", x, y, w, h);
            var teks = r.gameObject.AddComponent<Text>();
            teks.font = bold ? tebal : biasa;
            teks.fontSize = ukuran;
            teks.color = warna;
            teks.alignment = rata;
            teks.horizontalOverflow = HorizontalWrapMode.Wrap;
            teks.verticalOverflow = VerticalWrapMode.Truncate;
            teks.supportRichText = false;
            teks.text = isi;
            teks.raycastTarget = false;
            return teks;
        }

        internal Button Tombol(Transform induk, string isi, float x, float y, float w, float h, Action klik,
            Color latar, Color huruf, int ukuran = 20, bool rataKiri = false)
        {
            var panel = Panel(induk, x, y, w, h, latar);
            panel.gameObject.name = isi;
            panel.raycastTarget = true;
            var btn = panel.gameObject.AddComponent<Button>();
            btn.targetGraphic = panel;
            ColorBlock warna = btn.colors;
            warna.highlightedColor = Warna("#EEF3E8");
            warna.pressedColor = Warna("#C8D6C7");
            warna.selectedColor = Warna("#F0F2E9");
            warna.disabledColor = Warna("#BFC9C4");
            btn.colors = warna;
            Teks(panel.transform, isi, 13, 0, w - 26, h, ukuran, huruf, true,
                rataKiri ? TextAnchor.MiddleLeft : TextAnchor.MiddleCenter);
            btn.interactable = klik != null;
            if (klik != null)
                btn.onClick.AddListener(() => klik());
            return btn;
        }

        internal static void Ilustrasi(Transform induk, string nama, float x, float y, float w, float h)
        {
            Texture2D tekstur = Resources.Load<Texture2D>("Ilustrasi/" + nama);
            if (tekstur == null)
                return;
            var gambar = Kotak(induk, nama, x, y, w, h).gameObject.AddComponent<RawImage>();
            gambar.texture = tekstur;
            gambar.raycastTarget = false;
            float rasio = (float)tekstur.width / tekstur.height;
            if (rasio > w / h)
            {
                float lebar = h * rasio;
                gambar.uvRect = new Rect((lebar - w) / (2 * lebar), 0, w / lebar, 1);
            }
            else
            {
                float tinggi = w / rasio;
                gambar.uvRect = new Rect(0, (tinggi - h) / (2 * tinggi), 1, h / tinggi);
            }
        }
    }
}
