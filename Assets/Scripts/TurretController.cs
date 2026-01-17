using UnityEngine;

public class TurretController : MonoBehaviour
{
    [Header("REFERENCES")]
    [SerializeField] Transform Turrent;
    [SerializeField] Transform gunPoint;
    [SerializeField] Camera cam;
    [SerializeField] GameObject bulletPrefab;

    [SerializeField] AudioClip Shot;
    [SerializeField] AudioSource shotAudio;

    [SerializeField] ParticleSystem muzzleFlash;

    [Header("SETTINGS")]
    [SerializeField] float force = 20f;
    [SerializeField] float cooldown = 2f;
    [SerializeField] float rotateSpeed = 5f;

    private float lastShootTime=0f;

    // Update is called once per frame
    void Update()
    {
        RotateTurret();
        HandleShooting();
    }
    void RotateTurret()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Vector3 targetPoint = hit.point;

            Vector3 direction = targetPoint - Turrent.position;
            direction.y = 0; // Keep only horizontal rotation

            Quaternion targetRotation = Quaternion.LookRotation(direction);
            Turrent.rotation = Quaternion.Slerp(Turrent.rotation, targetRotation, rotateSpeed * Time.deltaTime);
        }
    }
    void HandleShooting()
    {
        if (Input.GetMouseButton(0))
        {
            if(Time.time >= lastShootTime+ cooldown)
            {
                Shooting();
                lastShootTime = Time.time;
            }
        }
    }
    void Shooting()
    {
        GameObject bullet= Instantiate(bulletPrefab, gunPoint.position, gunPoint.rotation);
        Rigidbody rb= bullet.GetComponent<Rigidbody>();
        rb.AddForce(gunPoint.forward * force, ForceMode.Impulse);
        shotAudio.PlayOneShot(Shot);
        muzzleFlash.Play();
    }
}
