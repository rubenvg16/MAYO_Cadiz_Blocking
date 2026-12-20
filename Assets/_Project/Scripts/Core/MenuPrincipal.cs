using MapaDeBits.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    public const string ClaveUltimoNivel = "Cadiz_UltimoNivel";

    [SerializeField] MapaDeBitsHudCanvas menu;

    void Start()
    {
        FilaEntreNiveles.Vaciar();

        bool hayPartida = PlayerPrefs.HasKey(ClaveUltimoNivel);
        menu.ConfigurarMenu(hayPartida, true, false);

        menu.Boton("jugar").onClick.AddListener(Jugar);
        menu.Boton("continuar_nivel").onClick.AddListener(Continuar);
        menu.Boton("cenital").onClick.AddListener(() => SceneManager.LoadScene("Cenital"));
        menu.Boton("configuracion").onClick.AddListener(() => Debug.Log("Configuración: pendiente"));
        menu.Boton("creditos").onClick.AddListener(() => Debug.Log("Créditos: pendiente"));
        menu.Boton("mapa").onClick.AddListener(() => Debug.Log("Volver al mapa: pendiente"));

        menu.Boton("jugar").Select();
    }

    void Jugar()
    {
        PlayerPrefs.DeleteKey(ClaveUltimoNivel);
        SceneManager.LoadScene("Nivel_1");
    }

    void Continuar()
    {
        SceneManager.LoadScene(PlayerPrefs.GetString(ClaveUltimoNivel, "Nivel_1"));
    }
}
