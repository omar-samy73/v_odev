using UnityEngine;
using UnityEngine.SceneManagement; 
using System.Collections;

public class MainMenu : MonoBehaviour
{
   
    public AudioClip playSound; 
    private AudioSource audioSource;
    private bool isLoading = false;

    void Start()
    {
       
        audioSource = GetComponent<AudioSource>();
    }

    public void PlayGame()
    {
        if (isLoading)
        {
            return; // لا تفعل شيئاً
        }
                
        isLoading = true;
        
        StartCoroutine(PlayGameSequence());
    }

    private IEnumerator PlayGameSequence()
    {
     
        if (audioSource != null && playSound != null)
        {
            audioSource.PlayOneShot(playSound);
        }

      
        yield return new WaitForSeconds(3f); 

       
        SceneManager.LoadScene(1);
    }

    
    public void QuitGame()
    {
        Debug.Log("QUIT GAME!"); 
        Application.Quit();
    }
}