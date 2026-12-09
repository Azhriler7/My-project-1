using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class VideoScript : MonoBehaviour
{
    public static VideoScript instance;
    public VideoPlayer _video;

    // Mengatur fungsi stop, play, dan pause berdasarkan ID tombol
    public void btn_sentuh(int id)
    {
        if (id == 0)
        {
            _video.Stop();
        }
        else if (id == 1)
        {
            _video.Play();
        }
        else if (id == 2)
        {
            _video.Pause();
        }
    }
}
