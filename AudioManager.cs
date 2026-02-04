using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;
    public NoteManager noteManager; // Reference to the NoteManager
    public PauseBool pauseBool;
    public bool isPaused;
    public float currentTime; // Public float to store the current time

    public void PlayMusicAtTime(float time)
    {
        // Ensure that the NoteManager has loaded the audio clip
        if (noteManager.audioSource.clip != null)
        {
            audioSource.clip = noteManager.audioSource.clip;
            audioSource.time = time;
            audioSource.Play();
            isPaused = false;
            currentTime = time; // Update the public float with the current time
        }
    }

    public void PauseMusic()
    {
        if (audioSource.isPlaying)
        {
            isPaused = true;
            audioSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (isPaused)
        {
            isPaused = false;            
            audioSource.UnPause();
        }
    }

    private void Update()
    {
        // Pause and play music based on user input
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isPaused)
                ResumeMusic();
            else
                PauseMusic();
        }

        // Update the current time only when the music is playing
        if (!isPaused && audioSource.isPlaying)
        {
            currentTime = audioSource.time;
        }
    }

    public void UnloadMusic()
    {
        audioSource.Stop();
        audioSource.clip = null;
    }

    public float GetCurrentTime()
    {
        return currentTime;
    }
}
