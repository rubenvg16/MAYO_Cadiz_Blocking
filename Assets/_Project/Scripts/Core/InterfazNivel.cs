using MapaDeBits.UI;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class InterfazNivel : MonoBehaviour
{
    [SerializeField] MapaDeBitsHudCanvas hud;
    [SerializeField] GameObject pausa;
    [SerializeField] Button continuar, reiniciar, opciones, volverAlMapa;
    [SerializeField] int etapa;
    [Tooltip("Tiempo que queda para el pase (segundos). Solo se muestra, no hace perder.")]
    [SerializeField] float segundosDelPase = 900;

    PopuloLevel populo;
    int papelesTotales;

    public string TextoReloj { get; private set; } = "15:00";

    void Start()
    {
        populo = FindAnyObjectByType<PopuloLevel>();
        papelesTotales = FindObjectsByType<Papeles>(FindObjectsSortMode.None).Length;

        pausa.SetActive(false);
        hud.Boton("pausa").onClick.AddListener(Pausar);
        continuar.onClick.AddListener(Continuar);
        reiniciar.onClick.AddListener(() => Cargar(SceneManager.GetActiveScene().name));
        opciones.onClick.AddListener(() => Debug.Log("Opciones: pendiente"));
        volverAlMapa.onClick.AddListener(() => Cargar("Menu"));

        if (etapa > 0)
        {
            hud.CambiarTexto("nivel", $"Etapa {etapa}/5");
            hud.CambiarRelleno("etapa_progreso", etapa / 5f);
        }
    }

    void Update()
    {
        bool teclaPausa = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
                          (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
        if (teclaPausa)
        {
            if (pausa.activeSelf) Continuar();
            else Pausar();
        }

        if (etapa > 0) ActualizarLateral();
        else ActualizarCenital();
    }

    void ActualizarLateral()
    {
        segundosDelPase = Mathf.Max(0, segundosDelPase - Time.deltaTime);
        int s = Mathf.CeilToInt(segundosDelPase);
        TextoReloj = $"{s / 60:00}:{s % 60:00}";
        hud.CambiarTexto("valor_reloj_del_pase", TextoReloj);

        int fila = populo ? populo.Members : 0;
        int voz = populo ? populo.Voice : 3;
        int hojas = etapa - 1 + (populo && populo.HasPage ? 1 : 0);

        hud.CambiarTexto("valor_plumero", $"{fila}/5");
        hud.CambiarTexto("estado_valor", $"{voz}/3");
        for (int i = 0; i < 3; i++)
            hud.CambiarVariante($"estado_{i + 1}", i < voz ? 0 : 2);
        hud.CambiarTexto("valor_hoja_cuple", $"{hojas}/5");
    }

    void ActualizarCenital()
    {
        int quedan = FindObjectsByType<Papeles>(FindObjectsSortMode.None).Length;
        hud.CambiarTexto("valor_papeles_recogidos", $"{papelesTotales - quedan}/{papelesTotales}");
        hud.CambiarTexto("valor_miembros_en_fila", "0");
    }

    void Pausar()
    {
        if (pausa.activeSelf) return;
        pausa.SetActive(true);
        Time.timeScale = 0;
        continuar.Select();
    }

    void Continuar()
    {
        pausa.SetActive(false);
        Time.timeScale = 1;
    }

    void Cargar(string escena)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(escena);
    }
}
