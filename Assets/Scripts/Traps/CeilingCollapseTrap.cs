using UnityEngine;

public class CeilingCollapseTrap : TrapBase
{
    public float damageAmount = 50f;
    public float fallSpeed = 20f;

    private Rigidbody rb;
    private bool falling;
    private AudioSensor audioSensor;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb != null) rb.isKinematic = true;

        audioSensor = AudioSensor.Instance;
    }

    public override void Trigger()
    {
        base.Trigger();
        falling = true;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.AddForce(Vector3.down * fallSpeed, ForceMode.VelocityChange);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!falling) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            Health health = collision.gameObject.GetComponent<Health>();
            if (health != null)
                health.TakeDamage(damageAmount);
        }

        falling = false;
        EmitNoise();
    }

    private void EmitNoise()
    {
        if (audioSensor != null)
            audioSensor.EmitNoise(transform.position, 15f);
    }
}
