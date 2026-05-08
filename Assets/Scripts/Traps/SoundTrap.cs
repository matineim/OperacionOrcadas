using UnityEngine;

public class SoundTrap : TrapBase
{
    public float noiseRadius = 15f;

    private AudioSensor audioSensor;

    void Start()
    {
        audioSensor = AudioSensor.Instance;
    }

    public override void Trigger()
    {
        base.Trigger();
        AlertNearbyEnemies();
        EmitNoise();
    }

    public void AlertNearbyEnemies()
    {
        EmitNoise();
    }

    public void EmitNoise()
    {
        if (audioSensor != null)
            audioSensor.EmitNoise(transform.position, noiseRadius);
    }
}
