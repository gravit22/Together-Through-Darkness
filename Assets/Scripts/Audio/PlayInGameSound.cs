using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayInGameSound : MonoBehaviour
{
    private AudioSource _audioSource;
    [SerializeField]private AudioSource footstepAudioSource;
    
    [SerializeField] private AudioClip heal;
    [SerializeField] private AudioClip throwSound;
    [SerializeField] private AudioClip playerFootstep;
    [SerializeField] private AudioClip enemyImpact;
    [SerializeField] private AudioClip giantImpact;
    [SerializeField] private AudioClip giantFootstep;
    [SerializeField] private AudioClip gateCrashed;
    [SerializeField] private AudioClip enemyFootstep;
    
    private static float _volume = 1f;

    [SerializeField] private float stepInterval = 0.2f;
    private float _stepTimer = 0f;
    private bool _isFootstepPlaying = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _audioSource.volume = _volume;
        footstepAudioSource.volume = _volume;
    }

    // Update is called once per frame
    void Update()
    {
        RepeatFootstep();
    }
    
    public void PlayHealSound()
    {
        _audioSource.PlayOneShot(heal);
    }

    public void PlayThrowSound()
    {
        _audioSource.PlayOneShot(throwSound);
    }
    
    public void PlayPlayerFootstep()
    {
        footstepAudioSource.clip = playerFootstep;
        _isFootstepPlaying = true;
    }

    public void StopPlayerFootstep()
    {
        footstepAudioSource.Stop();
        _isFootstepPlaying = false;
    }

    public void PlayEnemyImpact()
    {
        _audioSource.PlayOneShot(enemyImpact);
    }

    public void PlayGiantImpact()
    {
        _audioSource.PlayOneShot(giantImpact);
    }

    public void PlayGiantFootstep()
    {
        footstepAudioSource.clip = giantFootstep;
        _isFootstepPlaying = true;
    }

    public void StopGiantFootstep()
    {
        footstepAudioSource.Stop();
        _isFootstepPlaying = false;
    }

    public void PlayGateCrashed()
    {
        _audioSource.PlayOneShot(gateCrashed);
    }

    public void PlayEnemyFootstep()
    {
        footstepAudioSource.clip = enemyFootstep;
        _isFootstepPlaying = true;
    }

    public void StopEnemyFootstep()
    {
        footstepAudioSource.Stop();
        _isFootstepPlaying = false;
    }

    private void RepeatFootstep()
    {
        if (_isFootstepPlaying)
        {
            _stepTimer += Time.deltaTime;
            if (_stepTimer >= stepInterval)
            {
                _stepTimer = 0f;
                footstepAudioSource.Play();
            }
        }
        else
        {
            _stepTimer = 0f;
        }
    }
}
