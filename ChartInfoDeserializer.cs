using UnityEngine;
using System.IO;

public class ChartInfoDeserializer : MonoBehaviour
{
    public ChartInfo chartInfo;
    public string path;

    public void DeserializeChartInfo()
    {
        if (!string.IsNullOrEmpty(path))
        {
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                ChartData data = JsonUtility.FromJson<ChartData>(json);
                chartInfo.SetChartData(data);
                Debug.Log("ChartInfo deserialized from " + path);
            }
            else
            {
                Debug.LogError("ChartInfo file not found at " + path);
            }
        }
        else
        {
            Debug.LogError("Path is not set for deserialization.");
        }
    }
}