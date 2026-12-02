using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody PlayerRb;

    public float JumpForce;
    public float gravityModifier;
    public bool isOnGround = true;

    public bool gameOver = false;
    public bool gameFinished = false;

    private Animator playerAnimation;

    // UI
    [Header("UI - Panels")]
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("UI - Lives")]
    public TextMeshProUGUI livesText;

    // Lives system (enemies only)
    [Header("Lives")]
    public int maxLives = 3;
    public int currentLives;

    // Audio
    [Header("Audio - Gameplay Loop")]
    public AudioClip gameplayLoopClip;

    [Header("Audio - Impact SFX")]
    public AudioClip hitObstacleSfx;
    public AudioClip hitEnemySfx;
    public AudioClip hitPlatformSideSfx;

    private AudioSource audioSource;

    void Start()
    {
        PlayerRb = GetComponent<Rigidbody>();
        playerAnimation = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        Physics.gravity *= gravityModifier;

        Time.timeScale = 1f;

        // Panels off at start
        if (winPanel != null) winPanel.SetActive(false);
        if (losePanel != null) losePanel.SetActive(false);

        // Lives init
        currentLives = maxLives;
        UpdateLivesUI();

        StartGameplayLoop();
    }

    void Update()
    {
        if (gameOver || gameFinished) return;

        if (Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            PlayerRb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
            isOnGround = false;
            playerAnimation.SetTrigger("Jump_trig");
        }
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Lives: " + currentLives + "/" + maxLives;
    }

    void StartGameplayLoop()
    {
        if (audioSource == null || gameplayLoopClip == null) return;

        audioSource.loop = true;
        audioSource.clip = gameplayLoopClip;

        if (!audioSource.isPlaying)
            audioSource.Play();
    }

    void StopGameplayLoop()
    {
        if (audioSource == null) return;

        if (audioSource.isPlaying)
            audioSource.Stop();

        audioSource.clip = null;
    }

    void PlaySfx(AudioClip clip)
    {
        if (audioSource == null || clip == null) return;

        audioSource.PlayOneShot(clip);
    }

    // Game Over (Lose)
    void Die(AudioClip deathSfx)
    {
        if (gameOver || gameFinished) return;

        gameOver = true;
        Debug.Log("Game Over!");

        StopGameplayLoop();
        PlaySfx(deathSfx);

        playerAnimation.SetBool("Death_b", true);
        playerAnimation.SetInteger("DeathType_int", 1);

        // Show lose panel
        if (losePanel != null) losePanel.SetActive(true);

        // Pause game
        Time.timeScale = 0f;
    }

    // Lose 1 life on enemy hit
    void TakeEnemyHit(GameObject enemy)
    {
        if (gameOver || gameFinished) return;

        currentLives--;
        UpdateLivesUI();

        PlaySfx(hitEnemySfx);

        // Remove enemy so it doesn't hit repeatedly
        KillEnemy(enemy);

        if (currentLives <= 0)
        {
            Die(hitEnemySfx);
        }
    }

    void KillEnemy(GameObject enemy)
    {
        if (enemy == null) return;

        MoveLeft move = enemy.GetComponent<MoveLeft>();
        if (move != null) move.enabled = false;

        Animator enemyAnim = enemy.GetComponentInChildren<Animator>();
        if (enemyAnim != null)
        {
            enemyAnim.SetBool("Death_b", true);
        }

        Destroy(enemy, 0.8f);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (gameOver || gameFinished) return;

        // Ground/Platform: grounded only when landing from above
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
        {
            ContactPoint contact = collision.contacts[0];

            if (contact.normal.y > 0.5f)
            {
                isOnGround = true;
            }
            else
            {
                Die(hitPlatformSideSfx);
            }

            return;
        }

        // Obstacle -> instant lose
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            Die(hitObstacleSfx);
            return;
        }

        // Enemy -> lose life (not instant)
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeEnemyHit(collision.gameObject);
            return;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground") || collision.gameObject.CompareTag("Platform"))
        {
            isOnGround = false;
        }
    }

    // Win
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Finish") && !gameOver && !gameFinished)
        {
            gameFinished = true;
            Debug.Log("FINISH! You won.");

            StopGameplayLoop();

            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }

    // Restart button from UI 
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Loads the next scene in Build Settings order
    public void LoadNextLevel()
    {
        Time.timeScale = 1f;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;

        // If there is a next level, load it
        if (nextIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextIndex);
        }
        else
        {
            // If no next level exists, restart the first scene (optional behavior)
            SceneManager.LoadScene(0);
        }
    }
}
