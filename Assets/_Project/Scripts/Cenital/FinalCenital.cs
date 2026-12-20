using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FinalCenital : MonoBehaviour
{
    public GameObject pantallaVictoria;
    public Button volverAlMenu;

    bool terminado;

    void Start()
    {
        pantallaVictoria.SetActive(false);
        volverAlMenu.onClick.AddListener(VolverAlMenu);
    }

    void Update()
    {
        if (terminado) return;

        int papelesQueQuedan = FindObjectsByType<Papeles>(FindObjectsSortMode.None).Length;
        if (papelesQueQuedan == 0) Ganar();
    }

    void Ganar()
    {
        terminado = true;
        pantallaVictoria.SetActive(true);
        Time.timeScale = 0;
        volverAlMenu.Select();
    }

    void VolverAlMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}
