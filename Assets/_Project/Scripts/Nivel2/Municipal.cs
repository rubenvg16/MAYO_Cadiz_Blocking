using UnityEngine;

public class Municipal : MonoBehaviour
{
    enum Estado { Ronda, Mirando, Pitando }

    public PopuloLevel nivel;
    public SpriteRenderer zonaDeVista;
    public Collider2D[] tapan;
    public Sprite[] rondaDer, rondaIzq, mirandoDer, mirandoIzq, pitidoDer, pitidoIzq;

    public float xMinimo = 72, xMaximo = 91;
    public float velocidad = 1.2f;
    public float alcance = 4;
    [Tooltip("Segundos que pita antes de devolver a Manolo al punto de control.")]
    public float segundosHastaDevolver = 2.5f;

    Estado estado = Estado.Ronda;
    bool miraDerecha;
    float tiempo;
    SpriteRenderer dibujo;

    void Awake()
    {
        dibujo = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        tiempo += Time.deltaTime;

        switch (estado)
        {
            case Estado.Ronda:
                Animar(miraDerecha ? rondaDer : rondaIzq, 10, true);
                float paso = velocidad * Time.deltaTime * (miraDerecha ? 1 : -1);
                transform.position += Vector3.right * paso;
                bool enElExtremo = miraDerecha ? transform.position.x >= xMaximo : transform.position.x <= xMinimo;
                if (enElExtremo) CambiarA(Estado.Mirando);
                if (VeAManolo()) CambiarA(Estado.Pitando);
                break;

            case Estado.Mirando:
                Animar(miraDerecha ? mirandoDer : mirandoIzq, 8, false);
                if (VeAManolo()) CambiarA(Estado.Pitando);
                else if (tiempo > 1)
                {
                    miraDerecha = !miraDerecha;
                    CambiarA(Estado.Ronda);
                }
                break;

            case Estado.Pitando:
                Animar(miraDerecha ? pitidoDer : pitidoIzq, 4, false);
                if (!VeAManolo())
                    CambiarA(Estado.Ronda);
                else if (tiempo > segundosHastaDevolver)
                {
                    nivel.VolverAlPuntoDeControl();
                    CambiarA(Estado.Ronda);
                }
                break;
        }

        ColocarZonaDeVista();
    }

    void CambiarA(Estado nuevo)
    {
        estado = nuevo;
        tiempo = 0;
    }

    bool VeAManolo()
    {
        Vector2 ojos = (Vector2)transform.position + Vector2.up * 1.5f;
        Vector2 manolo = nivel.player.position + Vector2.up * 1f;
        float distancia = manolo.x - ojos.x;

        if (miraDerecha && distancia < 0) return false;
        if (!miraDerecha && distancia > 0) return false;
        if (Mathf.Abs(distancia) > alcance) return false;
        if (Mathf.Abs(manolo.y - ojos.y) > 1.5f) return false;

        foreach (var choque in Physics2D.LinecastAll(ojos, manolo))
            if (System.Array.IndexOf(tapan, choque.collider) >= 0) return false;
        return true;
    }

    void ColocarZonaDeVista()
    {
        float lado = miraDerecha ? 1 : -1;
        zonaDeVista.transform.position = transform.position + new Vector3(lado * alcance / 2, 1.25f, 0);
        zonaDeVista.transform.localScale = new Vector3(alcance, 2.5f, 1);
        zonaDeVista.color = estado == Estado.Pitando ? new Color(1, .2f, .1f, .35f) : new Color(1, .9f, .2f, .25f);
    }

    void Animar(Sprite[] fotogramas, float porSegundo, bool bucle)
    {
        int i = (int)(tiempo * porSegundo);
        i = bucle ? i % fotogramas.Length : Mathf.Min(i, fotogramas.Length - 1);
        dibujo.sprite = fotogramas[i];
    }
}
