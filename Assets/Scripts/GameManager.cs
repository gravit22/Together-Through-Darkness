using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager
{
    public event Action HealsAmountChanged;
    public event Action PlayerWonGame;
    public event Action PlayerLostGame;
    
    
    private static GameManager _instance;
    
    public  static GameManager Instance
    {
        get
        {
            _instance ??= new GameManager();
            return _instance;
        }
    }

    private int _healsAmount = 0;
    public int HealsAmount
    {
        get => _healsAmount;
        set
        {
            _healsAmount = value;
            HealsAmountChanged?.Invoke();
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        Time.timeScale = 0;
        PlayerLostGame?.Invoke();
    }

    public void GameWon()
    {
        Debug.Log("Game Won");
        Time.timeScale = 0;
        PlayerWonGame?.Invoke();
    }
    
    private void ResetParams()
    {
        HealsAmount = 0;
    }

    public void RestartGame()
    {
        ResetParams();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1;
    }
}
