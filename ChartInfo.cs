using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class ChartInfo : MonoBehaviour
{
    public string path;
    public string musicFile;
    public float bpm;
    public float brakeDistance;
    public float scrollSpeed;
    public string songName;
    public string artist;
    public string mapper;
    public int score;
    public List<NoteData> noteDataList;

    public void SetChartData(ChartData data)
    {
        bpm = data.bpm;
        brakeDistance = data.brakeDistance;
        scrollSpeed = data.scrollSpeed;
        songName = data.songName;
        artist = data.artist;
        mapper = data.mapper;
        score = data.score;
        noteDataList = data.noteDataList;
    }

    public ChartData GetChartData()
    {
        ChartData chartData = new ChartData();
        chartData.bpm = bpm;
        chartData.brakeDistance = brakeDistance;
        chartData.scrollSpeed = scrollSpeed;
        chartData.songName = songName;
        chartData.artist = artist;
        chartData.mapper = mapper;
        chartData.score = score;
        chartData.noteDataList = noteDataList;
        return chartData;
    }
}