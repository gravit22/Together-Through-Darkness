using System;
using UnityEngine;

[RequireComponent(typeof(OpenGate))]
public class FinalGate : MonoBehaviour
{
    [SerializeField] private PlayInterfaceSound playInterfaceSound;
    private OpenGate _openGate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _openGate = GetComponent<OpenGate>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnEnable()
    {
        _openGate.GateOpened += OnGateOpened;
    }

    private void OnDisable()
    {
        _openGate.GateOpened -= OnGateOpened;
    }

    private void OnGateOpened()
    {
        playInterfaceSound.PlayVictory();
        GameManager.Instance.GameWon();
    }
}
