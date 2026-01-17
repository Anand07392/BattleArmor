using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform gunPoint;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] Transform player;

    [Header("Settings")]
    [SerializeField] float force = 200f;
    [SerializeField] float cooldown = 2f;

    [Header("Audio")]
    [SerializeField] AudioSource shotAudio;
    [SerializeField] AudioClip shotClip;

    [SerializeField] ParticleSystem muzzleFlash;

    float nextShootTime;

    public void TryShoot()
    {
        if (Time.time < nextShootTime) return;

        Shoot();
        nextShootTime = Time.time + cooldown;
    }

    void Shoot()
    {
        GameObject bullet =
            Instantiate(bulletPrefab, gunPoint.position, gunPoint.rotation);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.AddForce(gunPoint.forward * force, ForceMode.Impulse);

        if (shotAudio != null && shotClip != null)
            shotAudio.PlayOneShot(shotClip);
        if (muzzleFlash != null)
            muzzleFlash.Play();
    }
}
