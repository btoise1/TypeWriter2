using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Note : MonoBehaviour
{
    public string keytopress;
    public float time;
    public NoteGraphicsLoader graphicsLoader;
    public short accuracy = 0; // Accuracy of the note hit, default is 0
    public string keyPressed;
    public string[] tags;
    private void Start()
    {
        graphicsLoader = FindObjectOfType<NoteGraphicsLoader>();
        SetNoteGraphic();
    }

    private void SetNoteGraphic()
    {
        int index = GetNoteGraphicIndex(keytopress);
        if (index != -1)
        {
            Sprite noteGraphic = graphicsLoader.GetNoteGraphic(index);
            if (noteGraphic != null)
            {
                GetComponent<SpriteRenderer>().sprite = noteGraphic;
            }
        }
    }

    private int GetNoteGraphicIndex(string key)
    {
        return graphicsLoader.GetNoteGraphicIndex(key);
    }
}