using UnityEngine;
using UnityEngine.UI; 
using TMPro;         

public class GameUIObserver : MonoBehaviour
{
    [SerializeField] private GameObject scoreTextObject;
    [SerializeField] private GameObject gameOverPanel;
    

    private void OnEnable()
    {
        GameManager.OnScoreUpdated += UpdateScoreUI;
        GameManager.OnGameOverTriggered += DisplayGameOver;
    }

    private void OnDisable()
    {
        GameManager.OnScoreUpdated -= UpdateScoreUI;
        GameManager.OnGameOverTriggered -= DisplayGameOver;
    }

    private void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreTextObject == null || GameManager.Instance == null) return;

        Text legacyText = scoreTextObject.GetComponent<Text>();
        if (legacyText != null)
        {
            legacyText.text = "Score: " + GameManager.Instance.Score;
            return;
        }

        TextMeshProUGUI tmpText = scoreTextObject.GetComponent<TextMeshProUGUI>();
        if (tmpText != null)
        {
            tmpText.text = "Score: " + GameManager.Instance.Score;
        }
    }

    private void DisplayGameOver()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }
    }
}