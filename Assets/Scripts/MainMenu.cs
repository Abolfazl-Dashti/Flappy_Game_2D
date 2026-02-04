using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public static int currentScore;
    public int highScore;
    public Text currentScoreText;
    public Text highScoreText;
    
    void Start()
    {
        currentScore = 0;
        currentScoreText.text = currentScore.ToString();
        highScore = PlayerPrefs.GetInt("highScore");
        highScoreText.text = highScore.ToString();
    }
    
    void Update()
    {
        if (currentScore > PlayerPrefs.GetInt("highScore"))
        {
            PlayerPrefs.SetInt("highScore", currentScore);
        }
        currentScoreText.text = currentScore.ToString();
        highScoreText.text = highScore.ToString();
    }

    public void playGame()
    {
        SceneManager.LoadScene(1);
    }

    public void resetScore()
    {
        PlayerPrefs.SetInt("highScore", 0);
        highScore = 0;
    }

    public void backToMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
