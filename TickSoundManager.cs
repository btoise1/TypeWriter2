using UnityEngine;

public class TickSoundManager : MonoBehaviour
{
    public AudioClip tickSound; // The tick sound clip

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayTickSound()
    {
        float pitchVariation = Random.Range(0.8f, 1.2f); // Adjust the range as needed for the desired pitch variation
        audioSource.pitch = pitchVariation;
        audioSource.PlayOneShot(tickSound);
        audioSource.pitch = 1f; // Reset the pitch back to its original value
    }
}