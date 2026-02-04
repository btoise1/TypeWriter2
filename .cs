using UnityEngine;
using UnityEngine.UI;

public class ChartListItemButton : MonoBehaviour
{
    public Text songNameText;
    public Text usidText;
    public ChartListUI chartListUI;

    public void SetLevelFilePath()
    {
        string songName = songNameText.text;
        string usid = FindUsidBySongName(songName);
        string levelPath = $"Assets/Level/{songName}{usid}/Level.json";
        
        LevelStart.filepath = levelPath;
    }

    private string FindUsidBySongName(string songName)
    {
        for (int i = 0; i < chartListUI.contentParent.childCount; i++)
        {
            Transform listItem = chartListUI.contentParent.GetChild(i);
            Text listItemSongNameText = listItem.GetComponentInChildren<Text>();

            if (listItemSongNameText.text == songName)
            {
                Text listItemUsidText = listItem.GetComponentInChildren<Text>();
                return listItemUsidText.text;
            }
        }

        return string.Empty;
    }
}