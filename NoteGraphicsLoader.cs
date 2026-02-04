using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteGraphicsLoader : MonoBehaviour
{
    public Sprite[] noteGraphics;

    public Sprite GetNoteGraphic(int index)
    {
        if (index >= 0 && index < noteGraphics.Length)
        {
            return noteGraphics[index];
        }
        return null;
    }

    public int GetNoteGraphicIndex(string key)
    {
        key = key.ToLower();
        char keyChar = key[0];
        if (char.IsLetter(keyChar))
        {
            return keyChar - 'a';
        }
        else if (char.IsDigit(keyChar))
        {
            return keyChar - '0' + 26;
        }
        return -1;
    }
}