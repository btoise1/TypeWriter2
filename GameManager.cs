using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public NoteList noteList;
    public bool editorMode;

    public void LoadSong()
    {
        LoadLevelData();
    }

    private void LoadLevelData()
    {
        noteList.LoadNoteData();
    }

    public void SetEditorMode(bool value)
    {
        editorMode = value;
    }
}