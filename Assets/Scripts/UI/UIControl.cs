using System;
using TMPro;
using UnityEngine;

public class UIControl : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI healsAmount;
    [SerializeField] private GameObject wonScreen;
    [SerializeField] private GameObject lostScreen;
    [SerializeField] private GameObject restartScreen;
    [SerializeField] private GameObject restartButton;
    
    [SerializeField] private PlayInterfaceSound playInterfaceSound;
    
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
        GameManager.Instance.HealsAmountChanged += OnHealingAmountChanged;
        GameManager.Instance.PlayerWonGame += OnPlayerWonGame;
        GameManager.Instance.PlayerLostGame += OnPlayerLostGame;
    }

    private void OnDisable()
    {
        GameManager.Instance.HealsAmountChanged -= OnHealingAmountChanged;
        GameManager.Instance.PlayerWonGame -= OnPlayerWonGame;
        GameManager.Instance.PlayerLostGame -= OnPlayerLostGame;
    }

    private void OnHealingAmountChanged()
    {
        healsAmount.text = GameManager.Instance.HealsAmount.ToString();
    }
    
    private void OnPlayerWonGame()
    {
        wonScreen.SetActive(true);
        restartScreen.SetActive(true);
    }
    
    private void OnPlayerLostGame()
    {
        lostScreen.SetActive(true);
        restartScreen.SetActive(true);
    }

    public void OnRestartPressed()
    {
        GameManager.Instance.RestartGame();
        playInterfaceSound.PlayClick();
    }
}
