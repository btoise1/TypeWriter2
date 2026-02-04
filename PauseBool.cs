using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PauseBool : MonoBehaviour
{
    public bool Paused = true;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Paused = true;
        }
    }
    public void Ready()
    {
        Paused = false;
    }

    public void Switch()
    {
        if (Paused)
        {
            Paused = false;
        }
        else
        {
            Paused = true;
        }
    }

    public void Pause()
    {
        Paused = true;
    }

    public void Play()
    {
        Paused = false;
    }
}