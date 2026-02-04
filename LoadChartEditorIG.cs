using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadChartEditorIG : MonoBehaviour
{
    public GameObject chartEditor;
    public GameObject EditGUI;
    public SongLoader songLoader;

    public void Load()
    {
        songLoader.LoadSong();
        chartEditor.SetActive(true);
        EditGUI.SetActive(true);
        chartEditor.GetComponent<ChartEditor>().SpawnNotes();
    }

    public void Unload()
    {
        songLoader.UnloadSong();
        chartEditor.SetActive(false);
        EditGUI.SetActive(false);
    }
}