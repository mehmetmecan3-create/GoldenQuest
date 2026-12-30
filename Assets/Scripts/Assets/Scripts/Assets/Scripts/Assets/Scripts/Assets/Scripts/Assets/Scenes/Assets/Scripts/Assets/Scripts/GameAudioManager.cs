
using UnityEngine;

public class GameAudioManager : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioSource effectsSource;

    public AudioClip treasureFound;
    public AudioClip detectorSignal;
    public AudioClip diggingSound;

    public void PlayTreasureFound()
    {
        PlayEffect(treasureFound);
    }

    public void PlayDetectorSignal()
    {
        PlayEffect(detectorSignal);
    }

    public void PlayDigging()
    {
        PlayEffect(diggingSound);
    }

    private void PlayEffect(AudioClip clip)
    {
        if (effectsSource != null && clip != null)
            effectsSource.PlayOneShot(clip);
    }
}
