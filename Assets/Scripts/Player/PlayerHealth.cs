using UnityEngine;
using System.Collections;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;

    public float invincibilityDuration = 2f;
    private bool isInvincible = false;

    public float pushbackForce = 5f;

    private PlayerMovement playerMovement;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        currentHealth = maxHealth;
    }

    public void TakeDamage(Vector2 damageSourcePosition)
    {
        if (isInvincible)
        {
            return;
        }

        currentHealth--;
        Debug.Log("Player Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Debug.Log("Player Died!");
            // Handle player death (e.g., game over screen, restart level)
            // For now, we'll just disable the player
            gameObject.SetActive(false);
        }
        else
        {
            StartCoroutine(BecomeInvincible(damageSourcePosition));
        }
    }

    private IEnumerator BecomeInvincible(Vector2 damageSourcePosition)
    {
        isInvincible = true;

        // Apply pushback
        Vector2 pushbackDirection = ((Vector2)transform.position - damageSourcePosition).normalized;
        playerMovement.ApplyPushback(pushbackDirection, pushbackForce, invincibilityDuration);

        // You might want to add a visual indicator for invincibility, like flashing the sprite
        
        yield return new WaitForSeconds(invincibilityDuration);

        isInvincible = false;
    }
}
