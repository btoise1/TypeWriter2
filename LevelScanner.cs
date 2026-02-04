using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class LevelScanner : MonoBehaviour
{
    public string levelFolderPath;
    public List<ChartData> chartDataList = new List<ChartData>();

    public void ScanLevelFolder()
    {
        chartDataList.Clear(); // Clear the old list
        if (!Directory.Exists(levelFolderPath))
        {
            Debug.LogError("Level folder not found at " + levelFolderPath);
            return;
        }
        string[] levelDirectories = Directory.GetDirectories(levelFolderPath);
        foreach (string directoryPath in levelDirectories)
        {
            string[] jsonFiles = Directory.GetFiles(directoryPath, "*.json");
            foreach (string filePath in jsonFiles)
            {
                string json = File.ReadAllText(filePath);
                ChartData data = JsonUtility.FromJson<ChartData>(json);
                chartDataList.Add(data);
            }
        }
        Debug.Log("Level folder scanned. Found " + chartDataList.Count + " JSON files.");
    }
}