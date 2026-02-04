using UnityEngine;

public class HitLine : MonoBehaviour
{
    public ScoreCalculator scoreCalculator;

    private void Update()
    {
        for (char c = 'a'; c <= 'z'; c++)
        {
            if (Input.GetKeyDown(c.ToString()))
            {
                string keyPressed = c.ToString();
                CheckNotesWithinCollider(keyPressed);
            }
        }
    }

    private void CheckNotesWithinCollider(string keyPressed)
    {
        Collider2D[] colliders = Physics2D.OverlapBoxAll(transform.position, transform.localScale, 0f);
        foreach (Collider2D collider in colliders)
        {
            Note note = collider.GetComponent<Note>() as Note;
            if (note != null && note.keytopress.Equals(keyPressed))
            {
                float distanceDifference = Mathf.Abs(collider.transform.position.x - transform.position.x);
                float accuracy = (distanceDifference * 100f);
                Debug.Log("distance difference = " + distanceDifference + ", accuracy = " + accuracy);
                scoreCalculator.NoteHit(accuracy);
                // Destroy the note game object
                Destroy(note.gameObject);
            }
        }
    }
}