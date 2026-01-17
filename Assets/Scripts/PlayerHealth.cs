using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthSlider;
    [Space(10)]
    [SerializeField] ParticleSystem Explossion;

    GameManager gameManager;

    void Start()
    {
        FindFirstObjectByType<GameManager>();
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        UpdateHealthUI();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;
    }

    void Die()
    {
        Explossion.Play();
        //GetComponent<EnemyAI>().enabled = false;
        //GetComponent<NavMeshAgent>().enabled = false;
      
        StartCoroutine(DeathSequence());
    }
    IEnumerator DeathSequence()
    {
        // Wait for 3 seconds
        yield return new WaitForSeconds(3f);

        if (CompareTag("Player"))
        {
            GameManager.instance.ShowLosePanel();
        }
        gameObject.SetActive(false);
    }

}
