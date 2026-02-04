using UnityEngine;
using UnityEditor;
using System.IO;

[CustomEditor(typeof(NoteManager))]
public class NoteManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        NoteManager noteManager = (NoteManager)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Save NoteData"))
        {
            noteManager.SaveNoteData();
        }

        if (GUILayout.Button("Load NoteData"))
        {
            noteManager.LoadNoteData();
        }
    }
}

public class NoteManager : MonoBehaviour
{
    public NoteData[] noteDataArray;
    public string songName = "song";
    public AudioSource audioSource;

    public float bpm;
    public float brakeDistance;
    public float scrollSpeed;
    public string songAuthor;
    public string mapper;

    // Save the NoteData array and song information to a JSON file
    public void SaveNoteData()
    {
        SongData songData = new SongData();
        songData.noteDataArray = noteDataArray;
        songData.bpm = bpm;
        songData.brakeDistance = brakeDistance;
        songData.scrollSpeed = scrollSpeed;
        songData.songAuthor = songAuthor;
        songData.mapper = mapper;

        string json = JsonUtility.ToJson(songData);
        string folderPath = Path.Combine(Application.persistentDataPath, songName);

        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }

        string filePath = Path.Combine(folderPath, songName + ".json");
        File.WriteAllText(filePath, json);
        Debug.Log("NoteData saved to: " + filePath);
    }

    // Load the NoteData array and song information from a JSON file
    public void LoadNoteData()
    {
        string folderPath = Path.Combine(Application.persistentDataPath, songName);
        string filePath = Path.Combine(folderPath, songName + ".json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            SongData songData = JsonUtility.FromJson<SongData>(json);
            noteDataArray = songData.noteDataArray;
            bpm = songData.bpm;
            brakeDistance = songData.brakeDistance;
            scrollSpeed = songData.scrollSpeed;
            songAuthor = songData.songAuthor;
            mapper = songData.mapper;

            Debug.Log("NoteData loaded from: " + filePath);
        }
        else
        {
            Debug.LogWarning("NoteData file not found at: " + filePath);
        }

        // Load the song.ogg file into the AudioSource component
        string audioFilePath = Path.Combine(folderPath, songName + ".ogg");
        if (File.Exists(audioFilePath))
        {
            AudioClip audioClip = LoadAudioClip(audioFilePath);
            if (audioClip != null)
            {
                audioSource.clip = audioClip;
                Debug.Log("Audio clip loaded from: " + audioFilePath);
            }
            else
            {
                Debug.LogWarning("Failed to load audio clip from: " + audioFilePath);
            }
        }
        else
        {
            Debug.LogWarning("Audio file not found at: " + audioFilePath);
        }
    }

    // Load an audio clip from file
    private AudioClip LoadAudioClip(string filePath)
    {
        WWW www = new WWW("file:///" + filePath);
        while (!www.isDone) { }

        if (string.IsNullOrEmpty(www.error))
        {
            return www.GetAudioClip();
        }

        Debug.LogError("Failed to load audio clip: " + www.error);
        return null;
    }

    // Rest of the code...

    [System.Serializable]
    public class SongData
    {
        public NoteData[] noteDataArray;
        public float bpm;
        public float brakeDistance;
        public float scrollSpeed;
        public string songAuthor;
        public string mapper;
    }
}