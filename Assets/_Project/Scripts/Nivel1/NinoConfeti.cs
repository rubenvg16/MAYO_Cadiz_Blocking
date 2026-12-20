using UnityEngine;

public class NinoConfeti : MonoBehaviour
{
    public PopuloLevel nivel;
    public SpriteRenderer dibujo;
    public Sprite normal, aviso, lanzando;
    public GameObject confeti;
    public GameObject iconoAviso;

    const float Ciclo = 3f;
    const float EmpiezaAviso = 1.4f;
    const float Lanza = 2f;
    const float TerminaCaida = 2.8f;
    const float VelocidadCaida = 7f;

    float tiempo;
    bool yaHaDado;

    void Update()
    {
        tiempo += Time.deltaTime;
        if (tiempo >= Ciclo)
        {
            tiempo = 0;
            yaHaDado = false;
        }

        bool avisando = tiempo >= EmpiezaAviso && tiempo < Lanza;
        bool cayendo = tiempo >= Lanza && tiempo < TerminaCaida;

        if (avisando) dibujo.sprite = aviso;
        else if (cayendo) dibujo.sprite = lanzando;
        else dibujo.sprite = normal;

        iconoAviso.SetActive(avisando);
        confeti.SetActive(cayendo);
        if (!cayendo) return;

        float bajada = (tiempo - Lanza) * VelocidadCaida;
        confeti.transform.position = transform.position + Vector3.down * bajada;
        confeti.transform.localScale = Vector3.one * (1 + bajada * .15f);

        Vector2 cabeza = nivel.player.position + Vector2.up * 1.3f;
        float distancia = Vector2.Distance(confeti.transform.position, cabeza);
        if (!yaHaDado && distancia < .7f)
        {
            yaHaDado = true;
            nivel.PerderVoz();
        }
    }
}
