using UnityEngine;

public class GetReady : MonoBehaviour
{
    public AnimationClip animationClip;
    public ChartInfo chartInfo;
    public GameObject notePrefab;

    public AudioSource audioSource; // Make AudioSource public

    private GameObject notesParent;
    private bool notesSpawned;

    public void LevelStart()
    {
        if (animationClip == null)
        {
            Debug.LogError("AnimationClip not assigned to GetReady!");
            return;
        }

        if (audioSource == null)
        {
            Debug.LogError("AudioSource not assigned to GetReady!");
            return;
        }

        // Instantiate the notesParent at x=0
        notesParent = Instantiate(new GameObject("NotesParent"), Vector3.zero, Quaternion.identity);

        // Attach the Animation component to the notesParent
        Animation animation = notesParent.AddComponent<Animation>();
        animation.AddClip(animationClip, "NotesParentAnimation");
        animation.Play("NotesParentAnimation");

        // Set notesSpawned to false initially
        notesSpawned = false;

        // Play the audio
        audioSource.Play();
    }

    void Update()
    {
        // Check if notesParent is not null before accessing its components
        if (notesParent != null)
        {
            // Check if the animation is playing
            if (notesParent.GetComponent<Animation>().isPlaying)
            {
                // Check if the notes haven't been spawned yet
                if (!notesSpawned)
                {
                    // Spawn notes
                    SpawnNotes();

                    // Set notesSpawned to true to avoid spawning again
                    notesSpawned = true;
                }

                // Move notesParent during the animation
                float moveDistance = chartInfo.bpm * chartInfo.scrollSpeed;
                notesParent.transform.Translate(Vector3.right * moveDistance * Time.deltaTime);
            }
        }
    }

    void SpawnNotes()
    {
        Debug.Log("SpawnNotes called");

        foreach (NoteData noteData in chartInfo.noteDataList)
        {
            float noteTime = noteData.time / chartInfo.bpm * 60.0f;
            float spawnPosition = noteTime * chartInfo.scrollSpeed;

            Vector3 spawnPositionVector = new Vector3(spawnPosition, transform.position.y, transform.position.z);
            GameObject spawnedNote = Instantiate(notePrefab, spawnPositionVector, Quaternion.identity);
            spawnedNote.transform.SetParent(notesParent.transform);
        }
    }
}
