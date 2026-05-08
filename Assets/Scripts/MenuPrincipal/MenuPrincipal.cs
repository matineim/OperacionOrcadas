using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public GameObject opcionesMenu;
    public GameObject MainMenu;
    public GameObject Creditos;

    public void OpenOptionsPanel()
    {
        MainMenu.SetActive(false);
        opcionesMenu.SetActive(true);
        Creditos.SetActive(false);
    }
    public void OpenMainMenuPanel()
    {
        MainMenu.SetActive(true);
        opcionesMenu.SetActive(false);
        Creditos.SetActive(false);
    }
    public void OpenCreditosPanel()
    {
        MainMenu.SetActive(false);
        opcionesMenu.SetActive(false);
        Creditos.SetActive(true);
    }
    public void QuitGame()
    { 
        Application.Quit();
     }

    public void PlayGame()
    {
        SceneManager.LoadScene("Afueras");
    }
}