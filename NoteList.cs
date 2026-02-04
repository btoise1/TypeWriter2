using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class NoteList : MonoBehaviour
{
    public ChartInfo chartInfo;
    public List<NoteData> noteDataList;

    public void LoadNoteData()
    {
        noteDataList = chartInfo.noteDataList;
    }

    public void SaveNoteDataToJSON(string path)
    {
        chartInfo.noteDataList = noteDataList;
        string json = JsonUtility.ToJson(chartInfo);
        string fullPath = Path.Combine(Application.dataPath, path);
        File.WriteAllText(fullPath, json);
    }
}