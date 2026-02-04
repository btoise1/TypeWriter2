using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class NoteData
{
    public string keyToPress;
    public float time;
    public bool hasBeenSpawned;

    public NoteData(float time, string keyToPress)
    {
        this.time = time;
        this.keyToPress = keyToPress;
        this.hasBeenSpawned = false;
    }
}