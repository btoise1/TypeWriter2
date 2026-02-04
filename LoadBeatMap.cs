using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadBeatMap : MonoBehaviour
{
    public GameObject Hitline;
    public GameObject Canvas;
    public SongLoader songLoader;
    public GetReady getReady;

    public void StartLoadBeatMap()
    {
        songLoader.LoadSong();
        Canvas.SetActive(false);
        Hitline.SetActive(true);
        getReady.LevelStart();
    }
}