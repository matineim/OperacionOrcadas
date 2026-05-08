using UnityEngine;

public class SoundEnemy : EnemyAI
{
    [Header("Deteccion por Sonido")]
    [SerializeField] private float hearingRadius = 15f;
    [SerializeField] private float alertLevel = 0f;
    private Vector3 lastHeardPosition;
    private AudioSensor audioSensor;

    private bool hasHeardSound;

    protected override void Start()
    {
        base.Start();
        audioSensor = AudioSensor.Instance;
        if (audioSensor != null)
            audioSensor.RegisterListener(this);
    }

    protected override bool DetectTarget(out Vector3 detectedPosition)
    {
        detectedPosition = lastHeardPosition;

        if (hasHeardSound && alertLevel > 0f)
            return true;

        return false;
    }

    public void OnSoundHeard(Vector3 pos)
    {
        float dist = Vector3.Distance(transform.position, pos);
        if (dist > hearingRadius) return;

        lastHeardPosition = pos;
        hasHeardSound = true;
        alertLevel = 1f;
    }

    public void InvestigateSound()
    {
        if (agent != null && hasHeardSound)
            agent.SetDestination(lastHeardPosition);
    }

    public void ResetAlert()
    {
        alertLevel = 0f;
        hasHeardSound = false;
    }

    protected override void Update()
    {
        base.Update();

        if (alertLevel > 0f)
            alertLevel -= Time.deltaTime * 0.2f;

        if (alertLevel <= 0f && hasHeardSound)
            ResetAlert();
    }

    protected override void OnLoseTarget()
    {
        if (hasHeardSound)
            InvestigateSound();
        else
            base.OnLoseTarget();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, hearingRadius);
    }
}
