using UnityEngine;
using System.IO;

public class ChartInfoSerializer : MonoBehaviour
{
    public ChartInfo chartInfo;
    public string level;

    public void SerializeChartInfo()
    {
        string directoryPath = $"Assets/Level/{chartInfo.songName}";
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        string savePath = $"{directoryPath}/{chartInfo.songName}.json";
        string json = JsonUtility.ToJson(chartInfo);
        File.WriteAllText(savePath, json);
        Debug.Log("ChartInfo serialized and saved to " + savePath);
    }

    public void DeserializeChartInfo(string songName)
    {
        string loadPath = $"Assets/Level/{songName}/{songName}.json";
        if (File.Exists(loadPath))
        {
            string jsonData = File.ReadAllText(loadPath);
            ChartInfo loadedChartInfo = JsonUtility.FromJson<ChartInfo>(jsonData);
            // You might need to do additional checks or handle loaded data appropriately
            // For now, simply replacing the chartInfo with the loaded data
            chartInfo = loadedChartInfo;
            Debug.Log("ChartInfo loaded from " + loadPath);
        }
        else
        {
            Debug.LogWarning("ChartInfo file not found at path: " + loadPath);
        }
    }
}
