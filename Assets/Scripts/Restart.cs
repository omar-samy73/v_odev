using UnityEngine;
using UnityEngine.SceneManagement; 
public class RestartGame : MonoBehaviour
{
    public void ReloadLevel()
    {
      
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        
        Time.timeScale = 1f;
    }

    public void GoToMenu()
    {
       
        Time.timeScale = 1f;

      
        SceneManager.LoadScene(0);
    }
}