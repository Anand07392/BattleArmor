using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float damage = 10f;
    [SerializeField] float lifeTime = 4f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth =
                collision.gameObject.GetComponent<PlayerHealth>();

            if (playerHealth != null)
                playerHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
