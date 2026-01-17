using UnityEngine;

public class PlayerMovements : MonoBehaviour
{
    [SerializeField] float speed = 5f;
    [SerializeField] float rotateSpeed = 200f;

    [SerializeField] AudioSource engineAudio;
    [SerializeField] AudioClip engineClip;
    //private bool isPlaying = false;

    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb= GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        Movements();
        EngineSoundControl();
    }
    void Movements()
    {
        float move = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        float rotate = Input.GetAxis("Horizontal") * rotateSpeed * Time.deltaTime;
        rb.linearVelocity = transform.forward * move;
        if (move > 0)
        {
            transform.Rotate(Vector3.up * rotate * Time.deltaTime);
        }
    }
    void EngineSoundControl()
    {
        // check movement based on velocity magnitude (very reliable)
        bool isMoving = rb.linearVelocity.magnitude > 0.1f;

        if (isMoving)
        {
            if (!engineAudio.isPlaying)
                engineAudio.Play();
        }
        else
        {
            if (engineAudio.isPlaying)
                engineAudio.Stop();
        }
    }
}
