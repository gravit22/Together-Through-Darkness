using UnityEngine;
using System;

public class OpenGate : MonoBehaviour
{
    public event Action GateOpened;
    
    [SerializeField] private GameObject gate;
    [SerializeField] private PlayInGameSound _playInGameSound;

    public bool isGateOpen = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Open()
    {
        gate.SetActive(false);
        isGateOpen = true;
        _playInGameSound.PlayGateCrashed();
        GateOpened?.Invoke();
    }
}
