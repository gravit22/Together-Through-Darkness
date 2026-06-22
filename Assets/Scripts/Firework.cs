using System;
using UnityEngine;
using System.Collections.Generic;
using Random = UnityEngine.Random;

public class Firework : MonoBehaviour
{
    [SerializeField] private List<ParticleSystem> fireworkParticles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        GameManager.Instance.PlayerWonGame += OnGameWon;
    }

    private void OnDisable()
    {
        GameManager.Instance.PlayerWonGame -= OnGameWon;
    }

    public void StartFirework()
    {
        InvokeRepeating("FireRandomFirework", 0, 0.2f);
    }
    
    private void FireRandomFirework()
    {
        var fierwork = fireworkParticles[Random.Range(0, fireworkParticles.Count)];
        fierwork.Play();
    }
    
    private void OnGameWon()
    {
        StartFirework();
    }
}
