using UnityEngine;

public class NoteAnimationController : MonoBehaviour
{
    public AnimationCurve animationCurve;
    public Rigidbody2D rb2D;
    public AudioSource audioSource;
    public ChartInfo chartInfo;
    private float animationDuration;
    private float startAnimationPosition;
    private float endAnimationPosition;
    private float startTime;
    private float endTime;

    public void StartPlaying()
    {
        animationDuration = audioSource.clip.length;
        startTime = Time.time;
        endTime = startTime + animationDuration;
        startAnimationPosition = rb2D.position.x;
        endAnimationPosition = -chartInfo.scrollSpeed * (endTime - startTime) * (chartInfo.scrollSpeed / (60f * chartInfo.bpm));
        
        float velocity = chartInfo.scrollSpeed * chartInfo.bpm / chartInfo.bpm;
        rb2D.velocity = new Vector2(-velocity, 0f);
    }

    private void Update()
    {
        float currentTime = Time.time;
        if (currentTime >= endTime)
        {
            // Animation has ended, you can add any necessary logic here
            return;
        }

        float normalizedTime = (currentTime - startTime) / animationDuration;
        float curveValue = animationCurve.Evaluate(normalizedTime);
        float newPosition = Mathf.Lerp(startAnimationPosition, endAnimationPosition, curveValue);

        rb2D.MovePosition(new Vector2(newPosition, rb2D.position.y));
    }
}