using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerLife : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    public int lives = 3;
    private Vector3 checkpointPosition;
    public GameObject[] hearts;

    [SerializeField] private Animator cp;




    void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        checkpointPosition = transform.position;
    }

    void Update()
    {
        if (transform.position.y < -10)
        {
            TakeDamage();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            TakeDamage();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Checkpoint"))
        {
            Debug.Log("Halo");
            cp.SetTrigger("checkpoint");
            checkpointPosition = collision.transform.position;
        }
    }

    public void TakeDamage()
    {
        if (lives <= 0) return;

        lives--;

        // Nonaktifkan hati terakhir
        if (lives >= 0 && lives < hearts.Length)
        {
            hearts[lives].SetActive(false);
        }

        // Jika nyawa habis
        if (lives <= 0)
        {
            Die();
        }
        else
        {
            transform.position = checkpointPosition;
        }
    }

    void Die()
    {
        anim.SetTrigger("death");
        rb.bodyType = RigidbodyType2D.Static;
        Debug.Log("Player mati");
    }

    private void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
