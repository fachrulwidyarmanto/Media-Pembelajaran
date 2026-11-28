using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using static IpsKelasSembilan.Tampilan;

namespace IpsKelasSembilan
{
    public sealed partial class AplikasiIps
    {
        private VideoPlayer video;
        private RenderTexture teksturVideo;
        private Text statusVideo, teksKontrolVideo;
        private Button kontrolVideo;
        private Coroutine waktuVideo;
        private bool aplikasiDijeda;
        private bool videoSelesai;

        private void PutarVideo(string id, string judul)
        {
            if (modal != null)
                return;
            BuatModal();
            var bingkai = ui.Panel(modal, 151, 29, 978, 662, Tinta).transform;
            ui.Teks(bingkai, judul, 31, 8, 760, 57, 27, Putih, true);
            ui.Tombol(bingkai, "Tutup", 819, 10, 140, 49, TutupModal, Pucat, Tinta);
            ui.Panel(bingkai, 57, 65, 864, 486, Color.black, false);

            statusVideo = ui.Teks(bingkai, "Menyiapkan video…", 57, 555, 670, 76, 20, Putih);
            kontrolVideo = ui.Tombol(bingkai, "Jeda", 739, 567, 182, 54, GantiPutar, Madu, Tinta);
            kontrolVideo.interactable = false;
            teksKontrolVideo = kontrolVideo.GetComponentInChildren<Text>();

            VideoClip klip = Resources.Load<VideoClip>("Video/" + id);
            if (klip == null)
            {
                statusVideo.text = "Video tidak tersedia. Kamu bisa kembali membaca materi atau kasus.";
                return;
            }

            teksturVideo = new RenderTexture(960, 540, 0) { name = "Bingkai video IPS" };
            var gambar = Kotak(bingkai, "Video", 57, 65, 864, 486).gameObject.AddComponent<RawImage>();
            gambar.texture = teksturVideo;
            gambar.raycastTarget = false;

            video = modal.gameObject.AddComponent<VideoPlayer>();
            video.playOnAwake = false;
            video.source = VideoSource.VideoClip;
            video.clip = klip;
            video.renderMode = VideoRenderMode.RenderTexture;
            video.targetTexture = teksturVideo;
            video.aspectRatio = VideoAspectRatio.FitInside;
            video.audioOutputMode = VideoAudioOutputMode.Direct;
            video.controlledAudioTrackCount = 1;
            video.EnableAudioTrack(0, true);
            video.SetDirectAudioVolume(0, .9f);
            video.prepareCompleted += SaatSiap;
            video.loopPointReached += SaatSelesai;
            video.errorReceived += SaatGagal;
            SiapkanVideo();
        }

        private void SiapkanVideo()
        {
            if (waktuVideo != null)
                StopCoroutine(waktuVideo);
            videoSelesai = false;
            statusVideo.text = "Menyiapkan video…";
            kontrolVideo.interactable = false;
            waktuVideo = StartCoroutine(BatasWaktu());
            video.Prepare();
        }

        private IEnumerator BatasWaktu()
        {
            yield return new WaitForSecondsRealtime(12);
            waktuVideo = null;
            if (video != null && !video.isPrepared)
                SaatGagal(video, "Persiapan video melebihi 12 detik.");
        }

        private void SaatSiap(VideoPlayer pemutar)
        {
            if (pemutar != video)
                return;
            statusVideo.text = "Video dengan narasi dan teks.";
            kontrolVideo.interactable = true;
            if (!aplikasiDijeda && Application.isFocused)
            {
                teksKontrolVideo.text = "Jeda";
                pemutar.Play();
            }
            else
                teksKontrolVideo.text = "Putar";
        }

        private void SaatSelesai(VideoPlayer pemutar)
        {
            if (pemutar != video)
                return;
            videoSelesai = true;
            statusVideo.text = "Video selesai.";
            teksKontrolVideo.text = "Putar ulang";
        }

        private void SaatGagal(VideoPlayer pemutar, string pesan)
        {
            if (pemutar != video)
                return;
            statusVideo.text = "Video gagal diputar. Tutup video untuk kembali.";
            kontrolVideo.interactable = false;
            StopVideo();
            Debug.LogWarning(pesan);
        }

        private void GantiPutar()
        {
            if (video == null)
                return;
            if (videoSelesai)
            {
                video.Stop();
                SiapkanVideo();
                return;
            }
            if (!video.isPrepared)
                return;
            if (video.isPlaying)
            {
                video.Pause();
                teksKontrolVideo.text = "Putar";
                statusVideo.text = "Video dijeda.";
            }
            else
            {
                video.Play();
                teksKontrolVideo.text = "Jeda";
                statusVideo.text = "Video dengan narasi dan teks.";
            }
        }

        private void OnApplicationPause(bool jeda)
        {
            aplikasiDijeda = jeda;
            if (jeda && video != null && video.isPlaying)
                GantiPutar();
        }

        private void StopVideo()
        {
            if (waktuVideo != null)
            {
                StopCoroutine(waktuVideo);
                waktuVideo = null;
            }
            if (video != null)
            {
                video.prepareCompleted -= SaatSiap;
                video.loopPointReached -= SaatSelesai;
                video.errorReceived -= SaatGagal;
                video.Stop();
                video.targetTexture = null;
                Destroy(video);
                video = null;
            }
            if (teksturVideo != null)
            {
                teksturVideo.Release();
                Destroy(teksturVideo);
                teksturVideo = null;
            }
        }
    }
}
