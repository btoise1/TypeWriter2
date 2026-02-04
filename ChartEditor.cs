using UnityEngine;
using System.Collections.Generic;

public class ChartEditor : MonoBehaviour
{
    public GameObject cameraObject;
    public KeyCode scrollKeyCode = KeyCode.Space;
    public ChartInfo chartInfo;
    public float scrollSpeed = 10f;
    public float smoothTime = 0.2f;
    private float beatTime;
    private float currentTime;
    private bool isScrolling = false;
    private Vector3 velocity = Vector3.zero;
    public AudioManager audioManager; // Reference to the AudioManager
    public NoteList noteList;
    public GameObject notePrefab; // Updated variable name
    public TickSoundManager tickSoundManager;
    public float Zoom = 1f;
    private HashSet<KeyCode> validKeys = new HashSet<KeyCode>();
    
    private void Awake()
    {
        // Initialize validKeys with valid key codes
        for (KeyCode keyCode = KeyCode.A; keyCode <= KeyCode.Z; keyCode++)
        {
            validKeys.Add(keyCode);
        }
        for (KeyCode keyCode = KeyCode.Alpha0; keyCode <= KeyCode.Alpha9; keyCode++)
        {
            validKeys.Add(keyCode);
        }
    }
    
    private void Update()
    {
        if (Input.GetKeyDown(scrollKeyCode))
        {
            if (isScrolling)
            {
                RoundCameraPosition();
                StopScrolling();
            }
            else
            {
                beatTime = 60f / chartInfo.bpm;
                currentTime = cameraObject.transform.position.x / scrollSpeed; // Get the current time based on the camera's x position
                StartScrolling();
                audioManager.PlayMusicAtTime(currentTime); // Play the music at the current time
            }
        }
        
        foreach (KeyCode keyCode in validKeys)
        {
            if (Input.GetKeyDown(keyCode))
            {
                string keyToPress = keyCode.ToString();
                float spawnTime = cameraObject.transform.position.x / Zoom;
                RemoveNoteAtTime(spawnTime);
                SpawnNoteAtTime(spawnTime, keyToPress);
            }
        }
        
        if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
        {
            if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.KeypadPlus))
            {
                if (Zoom >= 1f && Zoom <= 3f)
                {
                    Zoom += 1f;
                    SpawnNotes();
                }
            }
            else if (Input.GetKeyDown(KeyCode.Minus) || Input.GetKeyDown(KeyCode.KeypadMinus))
            {
                if (Zoom >= 2f && Zoom <= 4f)
                {
                    Zoom -= 1f;
                    SpawnNotes();
                }
            }
        }
        
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput > 0f)
        {
            cameraObject.transform.position += new Vector3(1f, 0f, 0f);
        }
        else if (scrollInput < 0f)
        {
            cameraObject.transform.position -= new Vector3(1f, 0f, 0f);
        }
        
        if (Input.GetKeyDown(KeyCode.Delete))
        {
            float deleteTime = cameraObject.transform.position.x / Zoom;
            RemoveNoteAtTime(deleteTime);
        }
    }
    
    private void RemoveNoteAtTime(float time)
    {
        NoteData noteToRemove = noteList.noteDataList.Find(note => note.time == time);
        if (noteToRemove != null)
        {
            noteList.noteDataList.Remove(noteToRemove);
            SpawnNotes();
        }
    }
    
    public void SpawnNotes()
    {
        // Remove existing notes
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
        
        // Spawn new notes
        foreach (NoteData noteData in chartInfo.noteDataList)
        {
            GameObject newNote = Instantiate(notePrefab, new Vector3(noteData.time * Zoom, 0f, 1f), Quaternion.identity);
            newNote.transform.parent = transform; // Set ChartEditor as the parent of the instantiated note
            
            // Remove the animation script from the cloned notes            
            Note noteComponent = newNote.GetComponent<Note>();
            if (noteComponent != null)
            {
                noteComponent.keytopress = noteData.keyToPress;
            }
        }
    }
    
    private void RoundCameraPosition()
    {
        Vector3 roundedPosition = new Vector3(Mathf.Round(cameraObject.transform.position.x), Mathf.Round(cameraObject.transform.position.y), Mathf.Round(cameraObject.transform.position.z));
        cameraObject.transform.position = roundedPosition;
    }
    
    private void SpawnNoteAtTime(float spawnTime, string keyToPress)
    {
        NoteData newNote = new NoteData(spawnTime, keyToPress); // Pass spawnTime as the first argument
        noteList.noteDataList.Add(newNote);
        SpawnNotes();
    }
    
    private void StartScrolling()
    {
        isScrolling = true;
        currentTime = cameraObject.transform.position.x / scrollSpeed / Zoom; // Update the current time based on the camera's x position
    }
    
    private void StopScrolling()
    {
        isScrolling = false;
        currentTime = cameraObject.transform.position.x / scrollSpeed / Zoom; // Update the current time based on the camera's x position
        audioManager.PauseMusic(); // Pause the music
    }
    
    private bool hasPlayedTickSound = false;
    
    private void LateUpdate()
    {
        if (isScrolling)
        {
            currentTime += Time.deltaTime;
            float targetX = currentTime * scrollSpeed * Zoom;
            Vector3 newPosition = new Vector3(targetX, 0f, 0f);
            cameraObject.transform.position = Vector3.SmoothDamp(cameraObject.transform.position, newPosition, ref velocity, smoothTime);
            
            float errorMargin = 0.03f; // Adjust the error margin as needed
            bool shouldPlayTickSound = false;
            
            foreach (Transform child in transform)
            {
                float noteX = child.position.x;
                if (Mathf.Abs(noteX - targetX) < errorMargin)
                {
                    shouldPlayTickSound = true;
                    break;
                }
            }
            
            if (shouldPlayTickSound && !hasPlayedTickSound)
            {
                tickSoundManager.PlayTickSound();
                hasPlayedTickSound = true;
            }
            else if (!shouldPlayTickSound)
            {
                hasPlayedTickSound = false;
            }
        }
    }
}