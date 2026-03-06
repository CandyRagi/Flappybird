using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    // Global game speed multiplier. Values >1 speed up, <1 slow down.
    public float gameSpeed = 1.5f;
    public int playerScore;
    public Text scoreText;
    public GameObject GameOverScreen;

    void Start()
    {
        // Ensure game time is running when the scene starts or restarts
        Time.timeScale = gameSpeed;
    }


    [ContextMenu("Increase")]
    public void addScore()
    {
        playerScore += 1;
        scoreText.text = playerScore.ToString();
    }

    public void restartGame()
    {
        // Resume time before reloading the scene (use configured gameSpeed)
        Time.timeScale = gameSpeed;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void gameOver()
    {
        // Pause the game and show the game over UI
        GameOverScreen.SetActive(true);
        Time.timeScale = 0f;
    }

}
