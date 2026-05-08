using UnityEngine;
using System;
using System.Collections.Generic;

public class AudioSensor : MonoBehaviour
{
    public static AudioSensor Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    public float detectionRange = 20f;
    public Action<Vector3> onNoiseEmitted;

    private List<SoundEnemy> listeners = new List<SoundEnemy>();

    public void EmitNoise(Vector3 pos, float radius)
    {
        foreach (var listener in listeners)
        {
            if (listener == null) continue;

            float dist = Vector3.Distance(pos, listener.transform.position);
            if (dist <= radius)
                listener.OnSoundHeard(pos);
        }

        onNoiseEmitted?.Invoke(pos);
    }

    public void RegisterListener(SoundEnemy enemy)
    {
        if (!listeners.Contains(enemy))
            listeners.Add(enemy);
    }
}
