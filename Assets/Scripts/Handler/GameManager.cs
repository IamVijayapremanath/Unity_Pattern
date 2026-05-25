using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; } // singleton pattern

    public int Score { get; private set; } = 0;
    public bool IsGameOver { get; private set; } = false;

    public delegate void GameStateChanged();
    public static event GameStateChanged OnScoreUpdated;
    public static event GameStateChanged OnGameOverTriggered;


    private void Awake()
    {
        // Singleton Protection
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddScore(int points)
    {
        if (IsGameOver) return;
        Score += points;

        // Notify Observers
        OnScoreUpdated?.Invoke();
    }

    public void TriggerGameOver()
    {
        if (IsGameOver) return;
        IsGameOver = true;

        // Notify Observers
        OnGameOverTriggered?.Invoke();
    }
}
