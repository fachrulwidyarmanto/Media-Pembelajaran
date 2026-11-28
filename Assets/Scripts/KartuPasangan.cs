using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IpsKelasSembilan
{
    internal sealed class KartuPasangan : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        private Action<int> pasangkan;
        private Tampilan ui;
        private RectTransform panggung;
        private RectTransform bayangan;
        private string istilah;

        internal void Atur(Tampilan tampilan, RectTransform akar, string nama, Action<int> aksi)
        {
            ui = tampilan;
            panggung = akar;
            istilah = nama;
            pasangkan = aksi;
        }

        public void OnBeginDrag(PointerEventData data)
        {
            if (pasangkan == null)
                return;
            bayangan = ui.Panel(panggung, 0, 0, 270, 52, Tampilan.Hijau).rectTransform;
            ui.Teks(bayangan, istilah, 8, 0, 254, 52, 19, Tampilan.Putih, true, TextAnchor.MiddleCenter);
            OnDrag(data);
        }

        public void OnDrag(PointerEventData data)
        {
            if (bayangan != null &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(panggung, data.position, data.pressEventCamera, out Vector2 titik))
                bayangan.anchoredPosition = titik + new Vector2(panggung.rect.width / 2 - 135, -panggung.rect.height / 2 + 26);
        }

        public void OnEndDrag(PointerEventData data)
        {
            HapusBayangan();
            GameObject target = data.pointerCurrentRaycast.gameObject;
            if (target != null && target.TryGetComponent(out TujuanPasangan tujuan))
                pasangkan?.Invoke(tujuan.Indeks);
        }

        private void OnDisable() => HapusBayangan();

        private void HapusBayangan()
        {
            if (bayangan != null)
            {
                Destroy(bayangan.gameObject);
                bayangan = null;
            }
        }
    }
}
