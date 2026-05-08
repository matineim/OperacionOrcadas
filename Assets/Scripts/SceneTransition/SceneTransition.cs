using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneTransition : MonoBehaviour
{
    [Header("Configuracion")]
    [SerializeField] private string targetScene = "Laberinto";

    private bool transitioning = false;

    void OnTriggerEnter(Collider other)
    {
        if (transitioning) return;
        if (!other.CompareTag("Player")) return;

        transitioning = true;

        if (FlareInventory.Instance != null)
            PlayerState.flareCount = FlareInventory.Instance.GetCurrentFlares();
        else
            PlayerState.flareCount = 0;
        PlayerState.hasPickaxe = WeaponHolder.Instance != null && WeaponHolder.Instance.HasPickaxe();
        PlayerState.initialized = true;

        StartCoroutine(TransitionSequence());
    }

    IEnumerator TransitionSequence()
    {
        if (FadeManager.Instance != null)
        {
            bool fadeOutDone = false;
            FadeManager.Instance.FadeOut(() => fadeOutDone = true);

            while (!fadeOutDone)
                yield return null;
        }

        AsyncOperation load = SceneManager.LoadSceneAsync(targetScene);
        load.allowSceneActivation = false;

        while (load.progress < 0.9f)
            yield return null;

        load.allowSceneActivation = true;
    }
}
