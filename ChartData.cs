using UnityEngine;
using System;
using System.Collections.Generic;

[System.Serializable]
public class ChartData
{
    public float bpm;
    public float brakeDistance;
    public float scrollSpeed;
    public string songName;
    public string artist;
    public string mapper;
    public int score;
    public string path;
    public string musicFile;
    public List<NoteData> noteDataList = new List<NoteData>();
}