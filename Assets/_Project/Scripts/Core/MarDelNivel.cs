using Cadiz;
using UnityEngine;

// Decide cuándo cambia el mar en la partida: pone la Intensidad de todas las AguaDelPaseo de la escena
// según el tramo donde está Manolo (0 = Paseo, 1 = Marejada). El paso de un estado a otro lo suaviza
// cada AguaDelPaseo con sus «Segundos De Transicion».
public sealed class MarDelNivel : MonoBehaviour
{
    [System.Serializable]
    public struct Tramo
    {
        public string nombre;
        public float desdeX, hastaX;
        [Range(0, 1)] public float intensidad;
    }

    [Tooltip("Tramos del recorrido, en metros. Si se solapan, manda el de mayor intensidad.")]
    public Tramo[] tramos = new Tramo[0];

    [Tooltip("Intensidad fuera de los tramos.")]
    [Range(0, 1)] public float intensidadFuera;

    [Tooltip("Quién marca la posición. Vacío = el protagonista del nivel o, si no hay, la cámara principal.")]
    public Transform referencia;

    AguaDelPaseo[] aguas;

    public float Intensidad { get; private set; }

    void Start()
    {
        aguas = FindObjectsByType<AguaDelPaseo>(FindObjectsSortMode.None);
        if (referencia) return;
        var nivel = FindAnyObjectByType<PopuloLevel>();
        if (nivel && nivel.player) referencia = nivel.player.transform;
        else if (Camera.main) referencia = Camera.main.transform;
    }

    void Update()
    {
        if (!referencia) return;
        float x = referencia.position.x, valor = intensidadFuera;
        foreach (var t in tramos)
            if (x >= t.desdeX && x <= t.hastaX) valor = Mathf.Max(valor, t.intensidad);
        Intensidad = valor;
        foreach (var agua in aguas) agua.Intensidad = valor;
    }
}
