using UnityEngine;
using UnityEngine.UI;

public class ChartListUI : MonoBehaviour
{
    public LevelScanner levelScanner;
    public Transform contentParent;
    public GameObject listItemPrefab;
    public float listItemX = 0f;
    public float listItemY = 0f;

    private float contentHeight;
    private int duplicateCount = 0;
    private float yOffset = 170f;

    public void PopulateChartList()
    {
        foreach (ChartData chartData in levelScanner.chartDataList)
        {
            GameObject listItem = Instantiate(listItemPrefab, contentParent);
            RectTransform listItemRect = listItem.GetComponent<RectTransform>();
            listItemRect.localPosition = new Vector3(listItemX, listItemY - duplicateCount * yOffset, 0f);

            Text[] textFields = listItem.GetComponentsInChildren<Text>();
            textFields[0].text = "" + chartData.songName;
            textFields[1].text = "Artist: " + chartData.artist;
            textFields[2].text = "Mapper: " + chartData.mapper;
            textFields[3].text = "BPM: " + chartData.bpm;

            contentHeight += listItemRect.rect.height;
            duplicateCount++;
        }

        // Adjust the height of the content parent to fit the song list items
        RectTransform contentParentRect = contentParent.GetComponent<RectTransform>();
        contentParentRect.sizeDelta = new Vector2(contentParentRect.sizeDelta.x, contentHeight);
    }
}