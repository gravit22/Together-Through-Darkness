using UnityEngine;

public class Projectile : MonoBehaviour
{
    private PlayInterfaceSound _playInterfaceSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _playInterfaceSound = GameObject.Find("Interface Sounds").GetComponent<PlayInterfaceSound>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        GetComponent<SoundSourceSpawner>().SpawnSoundSource();
        _playInterfaceSound.PlayStoneImpact();
        
        Destroy(gameObject);
    }
}
