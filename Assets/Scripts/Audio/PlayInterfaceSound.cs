using UnityEngine;

public class PlayInterfaceSound : MonoBehaviour
{
    private AudioSource _audioSource;
    
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip pickUp;

    [SerializeField] private AudioClip stoneImpact;
    
    [SerializeField] private AudioClip victory;
    
    [Range(0f, 1f)][SerializeField] private static float volume = 0.5f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = volume;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayClick()
    {
        _audioSource.PlayOneShot(click);
    }

    public void PlayPickUp()
    {
        _audioSource.PlayOneShot(pickUp);
    }

    public void PlayStoneImpact()
    {
        _audioSource.PlayOneShot(stoneImpact);
    }

    public void PlayVictory()
    {
        _audioSource.PlayOneShot(victory);
    }
}
