using UnityEngine;

public class Componente : MonoBehaviour
{
    public PopuloLevel nivel;
    [Tooltip("Corro en el que está liado. Vacío si espera solo.")]
    public CorroParado corro;
    [Tooltip("Cuántos cuenta en la fila. El de la otra guitarra (nivel 3) vale por 2.")]
    public int valePor = 1;

    Collider2D zona;
    bool enganchado;

    void Awake()
    {
        zona = GetComponent<Collider2D>();
    }

    void FixedUpdate()
    {
        if (enganchado) return;
        if (corro != null && !corro.Abierto) return;
        if (!nivel.TocaA(zona)) return;

        nivel.Reclutar(transform, valePor);
        enganchado = true;
    }
}
