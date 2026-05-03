using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Audio Sources")]
    public AudioSource sfxSource; 
    public AudioSource bgmSource; 

    [Header("Audio Clips")]
    public AudioClip punchHitClip;
    public AudioClip dashClip;
    public AudioClip chessMoveClip;
    public AudioClip chessCaptureClip; 
    public AudioClip bellClip;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip); 
        }
    }
}