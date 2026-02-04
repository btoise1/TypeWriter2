using UnityEngine;

public class ScoreCalculator : MonoBehaviour
{
    public float baseScore = 50; // Base score for hitting a note
    public float maxAccuracyScore = 50; // Maximum additional score for maximum accuracy
    public float[] hitMultiplier = { 1, 2, 4, 8 }; // Multiplier based on consecutive hits (index corresponds to the number of hits: 1, 2, 4, 8)
    public float scoreTotal;
    public float accTotal;
    public float accAverage;
    public float noteCount;
    private int consecutiveHits;
    private const string countedTag = "HasBeenCounted"; // Tag for notes that have been counted

    public void NoteHit(float accuracy)
    {
        float totalScore = CalculateScore(accuracy);
        UpdatePlayerScore(totalScore, accuracy);
    }

    public void NoteMiss(float accuracy)
    {
        consecutiveHits = 0;
        UpdatePlayerScore(0, accuracy);
        // Handle note miss if needed
    }

    private float CalculateScore(float accuracy)
    {
        float accuracyScore = Mathf.RoundToInt(accuracy / 100f * maxAccuracyScore);
        float totalScore = baseScore + accuracyScore;
        // Increment consecutive hits
        consecutiveHits++;
        // Check if the consecutive hits is a power of 2
        if ((consecutiveHits & (consecutiveHits - 1)) == 0)
        {
            // If it is a power of 2, increase the multiplier
            int multiplierIndex = Mathf.FloorToInt(Mathf.Log(consecutiveHits, 2));
            totalScore *= hitMultiplier[multiplierIndex];
        }
        return totalScore;
    }

    private void UpdatePlayerScore(float totalScore, float accuracy)
    {
        scoreTotal += totalScore;
        Debug.Log("Updated score added: " + totalScore);
        noteCount += 1f;
        accTotal += accuracy;
        accAverage = accTotal / noteCount;
    }
}