using UnityEngine;
using UnityEngine.UI;

public class UISongLoadGo : MonoBehaviour
{
    public GameManager gameManager; // Reference to the GameManager script
    public Text songNameText; // Reference to the UI text element that contains the song name
    public SongLoader songLoader;
    public LoadBeatMap loadBeatMap;
    public LoadChartEditorIG loadChartEditorIG;

    public void LoadSongFromUI()
    {
        string songName = songNameText.text;
        songLoader.songName = songName;
        songLoader.LoadSong();

        if (!gameManager.editorMode)
        {
            loadBeatMap.StartLoadBeatMap();
        }
        else
        {
            loadChartEditorIG.Load();
        }
    }
}