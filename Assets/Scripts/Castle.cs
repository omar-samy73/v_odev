using UnityEngine;
using TMPro;

public class Castle : MonoBehaviour
{
    public AudioClip damageSound;
    private AudioSource audioSource;
    public int health = 5;
    public int score = 0;
    public TextMeshProUGUI healthText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI FinalScoreText;
    public GameObject pauseButton;
    [Header("Visual Effects")]
    public Color flashColor = Color.red; 
    private Color originalColor;       
    private SpriteRenderer spriteRenderer; 



    void Start()
    {
        
        spriteRenderer = GetComponent<SpriteRenderer>();
      
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        audioSource = GetComponent<AudioSource>();
    }


    public void TakeDamage(int damage)
    {
        health -= damage;
        StartCoroutine(FlashEffect());

        if (audioSource != null && damageSound != null)
        {
            audioSource.PlayOneShot(damageSound);
        }


      
        if (health <= 0)
        {

            health = 0;
            Die();   
        }
        
         if (healthText != null)
        {
            healthText.text = $"Health: {health}";
        }
    }
    public void AddScore(int amount)
    {
        score += amount;
       
        if (ScoreText != null)
        {
            ScoreText.text = "Score: " + score;
        }
    }

    
    private void Die()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);            
            
        }
        if (FinalScoreText != null)
        {
            FinalScoreText.text = "Your Score: " + score;
        }

        if (ScoreText != null)
        {
            ScoreText.gameObject.SetActive(false);
        }



        if (pauseButton != null)
        {
            pauseButton.SetActive(false);
        }



        Time.timeScale = 0f;

        foreach (var enemy in FindObjectsOfType<Enemy>()) Destroy(enemy.gameObject);


        Debug.Log("Game Over!");
        Destroy(gameObject);
        gameObject.SetActive(false); 
    }


    private System.Collections.IEnumerator FlashEffect()
    {
        if (spriteRenderer != null)
        {
          
            spriteRenderer.color = flashColor;

            
            yield return new WaitForSeconds(0.1f);

       
            spriteRenderer.color = originalColor;
        }
    }


}