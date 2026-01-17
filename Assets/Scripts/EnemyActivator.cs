using UnityEngine;

public class EnemyActivator : MonoBehaviour
{
    public GameObject[] enemies;

    void Start()
    {
        // Disable enemies at start
        foreach (GameObject e in enemies)
            e.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            foreach (GameObject e in enemies)
                e.SetActive(true);

            Destroy(gameObject); // trigger used once
        }
    }
}