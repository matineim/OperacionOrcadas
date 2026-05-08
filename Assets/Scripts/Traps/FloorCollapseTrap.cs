using UnityEngine;
using System.Collections;

public class FloorCollapseTrap : TrapBase
{
    public float collapseDelay = 1f;

    public override void Trigger()
    {
        base.Trigger();
        StartCoroutine(CollapseSequence());
    }

    IEnumerator CollapseSequence()
    {
        yield return new WaitForSeconds(collapseDelay);
        KillPlayer();
    }

    private void KillPlayer()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Renderer rend = GetComponent<Renderer>();
        if (rend != null) rend.enabled = false;

        Collider[] hits = Physics.OverlapBox(
            transform.position,
            transform.localScale / 2f,
            transform.rotation
        );

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Player"))
            {
                Health health = hit.GetComponent<Health>();
                if (health != null)
                    health.TakeDamage(health.GetMaxHealth());
            }
        }
    }
}
