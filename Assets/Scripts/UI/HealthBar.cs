using System;
using Giant;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GiantInstance giantInstance;
    private Slider _healthBar;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _healthBar = GetComponent<Slider>();

        _healthBar.maxValue = giantInstance.Giant.maxHealth;
        _healthBar.value = giantInstance.Giant.Health;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        giantInstance.Giant.HealthChanged += OnHealthChanged;
    }

    private void OnDisable()
    {
        giantInstance.Giant.HealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged()
    {
        _healthBar.value = giantInstance.Giant.Health;
    }
}
