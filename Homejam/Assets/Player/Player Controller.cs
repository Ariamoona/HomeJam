using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private Image[] heartImages; 
    [SerializeField] private Sprite fullHeartSprite;
    [SerializeField] private Sprite emptyHeartSprite;

    [Header("Game Over Settings")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("Level Complete Settings")]
    [SerializeField] private GameObject levelCompletePanel;

    [Header("Debug")]
    [SerializeField] private bool debugMode = true;

    private Rigidbody2D rb;
    private Animator animator;
    private int currentHealth;
    private bool isGrounded;
    private bool isDead = false;
    private float moveInput;
    private SpriteRenderer spriteRenderer;
    private bool isInvulnerable = false;
    private float invulnerabilityTime = 1f; 

   
    public bool IsDead => isDead;
    public int CurrentHealth => currentHealth;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        UpdateHeartsDisplay();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (levelCompletePanel != null)
            levelCompletePanel.SetActive(false);

        Debug.Log($"Player started with {currentHealth} health");

        if (heartImages == null || heartImages.Length == 0)
        {
            Debug.LogError("Сердечки не назначены в инспекторе!");
        }
        else
        {
            Debug.Log($"Найдено {heartImages.Length} сердечек");
        }
    }

    void Update()
    {
        if (isDead) return;

        moveInput = Input.GetAxisRaw("Horizontal");

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        if (animator != null)
        {
            animator.SetFloat("Speed", Mathf.Abs(moveInput));
            animator.SetBool("IsGrounded", isGrounded);
        }

        if (moveInput != 0)
        {
            transform.localScale = new Vector3(Mathf.Sign(moveInput), 1, 1);
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;

        rb.velocity = new Vector2(moveInput * moveSpeed, rb.velocity.y);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (debugMode) Debug.Log($"Trigger Enter: {other.gameObject.name}, Tag: {other.tag}");

        if (other.CompareTag("Obstacle") && !isInvulnerable && !isDead)
        {
            Debug.Log($"Obstacle trigger detected! Taking damage from: {other.gameObject.name}");
            TakeDamage(1);

            StartCoroutine(Knockback(other.transform.position));
        }
        else if (other.CompareTag("LevelEnd"))
        {
            Debug.Log("Level end reached!");
            CompleteLevel();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (debugMode) Debug.Log($"Collision Enter: {collision.gameObject.name}, Tag: {collision.gameObject.tag}");

        if (collision.gameObject.CompareTag("Obstacle") && !isInvulnerable && !isDead)
        {
            Debug.Log($"Obstacle collision detected! Taking damage from: {collision.gameObject.name}");
            TakeDamage(1);

            StartCoroutine(Knockback(collision.transform.position));
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || isInvulnerable)
        {
            Debug.Log($"Damage ignored: isDead={isDead}, isInvulnerable={isInvulnerable}");
            return;
        }

        Debug.Log($"Taking {damage} damage! Current health: {currentHealth}");

        currentHealth -= damage;

        UpdateHeartsDisplay();

        StartCoroutine(DamageEffect());

        Debug.Log($"Health after damage: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHeartsDisplay()
    {
        Debug.Log($"Updating hearts display. Current health: {currentHealth}, Max health: {maxHealth}");

        if (heartImages == null || heartImages.Length == 0)
        {
            Debug.LogError("Массив сердечек не назначен!");
            return;
        }

        for (int i = 0; i < heartImages.Length; i++)
        {
            if (heartImages[i] == null)
            {
                Debug.LogError($"Сердечко с индексом {i} не назначено!");
                continue;
            }

            if (i < currentHealth)
            {
                heartImages[i].sprite = fullHeartSprite;
                heartImages[i].color = Color.white; 
                Debug.Log($"Сердечко {i}: ПОЛНОЕ");
            }
            else
            {
                heartImages[i].sprite = emptyHeartSprite;
                heartImages[i].color = Color.white;
                Debug.Log($"Сердечко {i}: ПУСТОЕ");
            }

            heartImages[i].enabled = true;
        }
    }

    IEnumerator DamageEffect()
    {
        isInvulnerable = true;

        if (spriteRenderer != null)
        {
            for (int i = 0; i < 5; i++)
            {
                spriteRenderer.color = new Color(1, 1, 1, 0.3f); 
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.color = Color.white;
                yield return new WaitForSeconds(0.1f);
            }
        }

        yield return new WaitForSeconds(invulnerabilityTime);

        isInvulnerable = false;
    }

    IEnumerator Knockback(Vector3 obstaclePosition)
    {
        float knockbackForce = 10f;
        Vector2 knockbackDirection = (transform.position - obstaclePosition).normalized;
        knockbackDirection.y = 0.5f; 

        rb.velocity = Vector2.zero;
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        Debug.Log($"Knockback applied: {knockbackDirection * knockbackForce}");

        yield return null;
    }

    void Die()
    {
        Debug.Log("Player died!");
        isDead = true;
        rb.velocity = Vector2.zero;

        if (animator != null)
            animator.SetTrigger("Die");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Game Over panel activated");
        }
    }

    void CompleteLevel()
    {
        Debug.Log("Level complete!");

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("Level complete panel activated");
        }
    }

    public void Heal(int amount)
    {
        if (isDead) return;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHeartsDisplay();
        Debug.Log($"Healed! Current health: {currentHealth}");
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}