using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    private AudioSource _source;

    [Header("Combat Sounds")]
    public AudioClip shootBasic;
    public AudioClip shootStrong;
    public AudioClip railgun;
    public AudioClip bomb;
    public AudioClip dash;
    public AudioClip energyEmpty;

    [Header("Feedback Sounds")]
    public AudioClip enemyHit;
    public AudioClip enemyDeath;
    public AudioClip playerHurt;

    void Awake()
    {
        if (Instance == null) Instance = this;
        _source = GetComponent<AudioSource>();
    }

    public void PlaySound(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            _source.PlayOneShot(clip, volume);
        }
    }
}