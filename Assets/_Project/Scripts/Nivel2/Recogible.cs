using UnityEngine;

public class Recogible : MonoBehaviour
{
    public PopuloLevel nivel;
    [Tooltip("Marcado = hoja del cuplé. Sin marcar = caramelos (recuperan voz).")]
    public bool esHoja;

    Collider2D zona;

    void Awake()
    {
        zona = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (!nivel.TocaA(zona)) return;

        if (esHoja)
        {
            nivel.CogerHoja();
            gameObject.SetActive(false);
        }
        else if (nivel.Voice < 3)
        {
            nivel.RecuperarVoz();
            gameObject.SetActive(false);
        }
    }
}
