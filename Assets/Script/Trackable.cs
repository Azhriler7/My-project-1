using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Trackable : DefaultObserverEventHandler
{
    public Transform TheCanvas;

    // Menyembunyikan UI saat aplikasi pertama kali dijalankan
    protected override void Start()
    {
        base.Start();
        if (TheCanvas != null)
        {
            TheCanvas.gameObject.SetActive(false);
        }
    }

    // Menampilkan Canvas tombol saat marker terdeteksi
    protected override void OnTrackingFound()
    {
        base.OnTrackingFound();
        if (TheCanvas != null)
        {
            TheCanvas.gameObject.SetActive(true);
        }
    }

    // Menyembunyikan Canvas tombol saat marker hilang dari kamera
    protected override void OnTrackingLost()
    {
        base.OnTrackingLost();
        if (TheCanvas != null)
        {
            TheCanvas.gameObject.SetActive(false);
        }
    }
}
