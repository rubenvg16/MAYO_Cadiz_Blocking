using UnityEngine;
using UnityEngine.UI;

public class CartelConcurso : MonoBehaviour
{
    public PopuloLevel nivel;
    public InterfazNivel interfaz;
    public GameObject panel;
    public Text hora;

    Collider2D zona;

    void Start()
    {
        zona = GetComponent<Collider2D>();
        panel.SetActive(false);
    }

    void Update()
    {
        bool delante = nivel.TocaA(zona);
        panel.SetActive(delante);
        if (delante) hora.text = interfaz.TextoReloj;
    }
}
