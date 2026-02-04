using UnityEngine;
using System.IO;

public class SongLoader : MonoBehaviour
{
    public ChartInfo chartInfo; // Reference to the ChartInfo script
    public string songsFolderPath = ""; // Folder path where the songs are stored
    public string songName = "";
    public NoteList noteList;
    public GameObject hitline;
    public AudioManager audioManager;
    public ChartEditor chartEditor;
    public PauseBool pauseBool;

    public void LoadSong()
    {
        pauseBool.Pause();

        songsFolderPath = Path.Combine("Assets", "Level"); // Construct the path to the song folder based on the input song name
        string songFolderPath = Path.Combine(songsFolderPath, songName);
        if (!Directory.Exists(songFolderPath))
        {
            Debug.LogError("Song folder not found for song: " + songName);
            return;
        }

        // Set the song name in the ChartInfo script
        chartInfo.songName = songName;

        // Set other song-specific properties based on the song folder
        string songJsonPath = Path.Combine(songFolderPath, songName + ".json");
        chartInfo.path = songJsonPath;
        if (File.Exists(songJsonPath))
        {
            string json = File.ReadAllText(songJsonPath);
            ChartData data = JsonUtility.FromJson<ChartData>(json);
            chartInfo.SetChartData(data);
        }
        else
        {
            Debug.LogError("Song JSON file not found for song: " + songName);
        }

        // Set the path to the song music file in the ChartInfo script
        string songMusicPath = Path.Combine(songFolderPath, songName + ".ogg");
        if (File.Exists(songMusicPath))
        {
            chartInfo.musicFile = songMusicPath;
        }
        else
        {
            Debug.LogError("Song music file not found for song: " + songName);
        }

        // Load note data from ChartInfo
        noteList.noteDataList = chartInfo.noteDataList;
        audioManager.LoadMusic();
    }
    public void UnloadSong()
    {
        // Clear the note data list
        noteList.noteDataList.Clear();

        // Reset other song-specific properties
        chartInfo.songName = "";
        chartInfo.path = "";
        chartInfo.musicFile = "";

        // Unload the music
        audioManager.UnloadMusic();
    }
}
