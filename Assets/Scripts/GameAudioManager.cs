using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip treasureFound;
    public AudioClip detectorSignal;
    public AudioClip diggingSound;

    public void PlayTreasureFound()
    {
        PlaySound(treasureFound);
    }

    public void PlayDetectorSignal()
    {
        PlaySound(detectorSignal);
    }

    public void PlayDigging()
    {
        PlaySound(diggingSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
