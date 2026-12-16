using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2D : MonoBehaviour
{
    public GameObject gameOverPanel;
    public Health playerHealth;
    void Start()
    {
        if (playerHealth) playerHealth.Died += GameOver;
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }
    void GameOver() { if (gameOverPanel) gameOverPanel.SetActive(true); }
    public void RestartLevel() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
}