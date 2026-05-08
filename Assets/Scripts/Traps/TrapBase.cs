using UnityEngine;

public abstract class TrapBase : MonoBehaviour
{
    public bool isTriggered = false;

    public virtual void OnPlayerEnter()
    {
        if (isTriggered) return;
        Trigger();
    }

    public virtual void Trigger()
    {
        isTriggered = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            OnPlayerEnter();
    }
}
