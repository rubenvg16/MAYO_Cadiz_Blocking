using UnityEngine;

public class Corriente : MonoBehaviour
{
    [Tooltip("Velocidad que suma a Manolo. Positivo = hacia la derecha, negativo = hacia la izquierda.")]
    public float empuje = 1.1f;

    float apagadaHasta;
    AreaEffector2D efector;

    public bool Activa => Time.time >= apagadaHasta;

    void Awake()
    {
        efector = GetComponent<AreaEffector2D>();
    }

    void Update()
    {
        if (efector != null) efector.enabled = Activa;
    }

    public void Apagar(float segundos)
    {
        apagadaHasta = Time.time + segundos;
    }
}
