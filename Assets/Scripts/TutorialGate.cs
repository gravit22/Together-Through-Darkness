using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(OpenGate))]
public class TutorialGate : MonoBehaviour
{
    [SerializeField] private List<WorldLabel> worldLabels;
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
        _openGate.GateOpened += OnTutorialGateOpened;
    }

    private void OnDisable()
    {
        _openGate.GateOpened -= OnTutorialGateOpened;
    }

    private void OnTutorialGateOpened()
    {
        foreach (WorldLabel worldLabel in worldLabels)
        {
            worldLabel.Hide();
        }
    }
}
