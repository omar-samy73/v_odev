using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class PauseSystem : MonoBehaviour
{
    private bool isPaused = false;
    public TextMeshProUGUI buttonText; 

    public GameObject pauseMenuPanel; 


    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

   
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        isPaused = false;
        if (buttonText != null) buttonText.text = "II";
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(false); 
    }

    
    private void PauseGame()
    {
        Time.timeScale = 0f;
        isPaused = true;
        if (buttonText != null) buttonText.text = "▶";
        if (pauseMenuPanel != null) pauseMenuPanel.SetActive(true); 
    }


    public void GoToMenu()
    {
        Time.timeScale = 1f; 
        SceneManager.LoadScene(0);  
    }
}