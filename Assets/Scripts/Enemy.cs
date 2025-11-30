using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public AudioClip explosionSound;
    public Transform target;
    public int damageAmount = 1;
    public GameObject explosionEffect;

    void Start()
    {
         target = GameObject.Find("Kale").transform;
      
    }

    void Update()
    {
        transform.position = Vector2.MoveTowards(transform.position, target.position, speed * Time.deltaTime);
    }

    void OnMouseDown()
    {
        if (Time.timeScale == 0f) return;

        Castle castle = FindObjectOfType<Castle>();
        if (castle != null)
        {
            castle.AddScore(10);
        }

        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        if (explosionSound != null)
        {
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        }

        Destroy(gameObject);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("Castle"))
        {

            
            Castle castleScript = other.gameObject.GetComponent<Castle>();

         
            if (castleScript != null)
            {
                castleScript.TakeDamage(damageAmount);
            }
            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, transform.position);
            }

            if (explosionEffect != null)
            {
                Instantiate(explosionEffect, transform.position, Quaternion.identity);
            }

            Destroy(gameObject); 
           
        }
    }
}