using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI rushTitleText;
    public TextMeshProUGUI rushDescText;

    public GameObject gameOverButtons;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        Instance = this;
    }

    public void SetGameOverScreen()
    {
        scoreText.gameObject.SetActive(false);

        gameOverText.gameObject.SetActive(true);
        gameOverButtons.SetActive(true);

        finalScoreText.text = "Final Score: " + ScoreManager.Instance.currentScore;
        finalScoreText.gameObject.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
