using UnityEngine;
using System;

public class SoundSourceSpawner : MonoBehaviour
{
    public static event Action<Vector3> SoundSourceSpawned;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    // create sound source at currents object location
    public void SpawnSoundSource()
    {
        SoundSourceSpawned?.Invoke(gameObject.transform.position);
    }
}
