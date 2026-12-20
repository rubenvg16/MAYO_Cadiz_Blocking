using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MunicipalCenital : MonoBehaviour
{
    [Header("Tipo")]
    public bool esDeOido;

    [Header("Referencias")]
    public Transform manolo;
    [Tooltip("Donde vuelve Manolo si le pillan.")]
    public Transform puerta;
    [Tooltip("Puntos de la ronda, en orden (solo el de patrulla).")]
    public Transform[] ruta;
    public SpriteRenderer cuerpo;
    [Tooltip("8 dibujos en este orden: derecha, arriba-derecha, arriba, arriba-izquierda, izquierda, abajo-izquierda, abajo, abajo-derecha. Vacío = círculo.")]
    public Sprite[] dibujosPorDireccion;
    [Tooltip("Dibuja el cono de vista o el círculo de oído.")]
    public LineRenderer dibujoSentido;

    [Header("Ajustes")]
    public float alcanceVista = 7;
    public float anguloVista = 60;
    public float radioOido = 3;
    public float velocidadRonda = 1.5f;
    public float velocidadPersigue = 2.6f;
    [Tooltip("Segundos detectando a Manolo hasta que la detección llega a 1 y pita.")]
    public float segundosParaPillar = 1;

    public MaquinaDeEstados Maquina { get; private set; }
    public float Deteccion { get; set; }
    public Vector2 Mirando { get; private set; } = Vector2.down;
    public int PuntoDeRuta { get; set; }

    Rigidbody2D cuerpoFisico;
    Vector3 posicionInicial, manoloAntes;
    bool manoloSeMueve;

    void Awake()
    {
        cuerpoFisico = GetComponent<Rigidbody2D>();
        cuerpoFisico.gravityScale = 0;
        cuerpoFisico.freezeRotation = true;
        posicionInicial = transform.position;

        Maquina = new MaquinaDeEstados();
        Maquina.Agregar(EstadoMunicipal.Ronda, new EstadoRonda(this));
        Maquina.Agregar(EstadoMunicipal.Sospecha, new EstadoSospecha(this));
        Maquina.Agregar(EstadoMunicipal.Pitido, new EstadoPitido(this));
        Maquina.Agregar(EstadoMunicipal.Persigue, new EstadoPersigue(this));
    }

    void Start()
    {
        manoloAntes = manolo.position;
        Maquina.CambiarA(EstadoMunicipal.Ronda);
    }

    void Update()
    {
        manoloSeMueve = (manolo.position - manoloAntes).sqrMagnitude > 0.000001f;
        manoloAntes = manolo.position;

        Maquina.Actualizar();
        ElegirDibujo();
        DibujarSentido();
    }

    public void Andar(Vector2 destino, float velocidad)
    {
        Vector2 direccion = destino - (Vector2)transform.position;
        if (direccion.sqrMagnitude < 0.01f)
        {
            Parar();
            return;
        }
        direccion.Normalize();
        cuerpoFisico.linearVelocity = direccion * velocidad;
        Mirando = direccion;
    }

    public void Parar()
    {
        cuerpoFisico.linearVelocity = Vector2.zero;
    }

    public void MirarHacia(Vector2 punto)
    {
        Vector2 direccion = punto - (Vector2)transform.position;
        if (direccion.sqrMagnitude > 0.01f) Mirando = direccion.normalized;
    }

    public void Girar(float gradosPorSegundo)
    {
        Mirando = Quaternion.Euler(0, 0, gradosPorSegundo * Time.deltaTime) * Mirando;
    }

    public bool Detecta() => esDeOido ? OyeAManolo() : VeAManolo();

    public bool HaAlcanzadoAManolo() => Vector2.Distance(transform.position, manolo.position) < 1.5f;

    public void PillarAManolo()
    {
        var cuerpoManolo = manolo.GetComponent<Rigidbody2D>();
        manolo.position = puerta.position;
        cuerpoManolo.position = puerta.position;
        cuerpoManolo.linearVelocity = Vector2.zero;
        manoloAntes = manolo.position;

        transform.position = posicionInicial;
        cuerpoFisico.position = posicionInicial;
        PuntoDeRuta = 0;
        Maquina.CambiarA(EstadoMunicipal.Ronda);
    }

    bool VeAManolo()
    {
        Vector2 ojos = transform.position;
        Vector2 hastaManolo = (Vector2)manolo.position - ojos;

        if (hastaManolo.magnitude > alcanceVista) return false;
        if (Vector2.Angle(Mirando, hastaManolo) > anguloVista / 2) return false;

        foreach (var choque in Physics2D.LinecastAll(ojos, manolo.position))
        {
            if (choque.collider.isTrigger || choque.transform == transform) continue;
            return choque.transform == manolo;
        }
        return true;
    }

    bool OyeAManolo()
    {
        return manoloSeMueve && Vector2.Distance(transform.position, manolo.position) <= radioOido;
    }

    void ElegirDibujo()
    {
        if (dibujosPorDireccion == null || dibujosPorDireccion.Length != 8) return;

        float angulo = Mathf.Atan2(Mirando.y, Mirando.x) * Mathf.Rad2Deg;
        int direccion = Mathf.RoundToInt(angulo / 45f);
        direccion = (direccion % 8 + 8) % 8;
        cuerpo.sprite = dibujosPorDireccion[direccion];
    }

    void DibujarSentido()
    {
        Color color = Maquina.EstadoActual switch
        {
            EstadoMunicipal.Ronda => new Color(1, .9f, .2f, .8f),
            EstadoMunicipal.Sospecha => new Color(1, .55f, .1f, .9f),
            _ => new Color(1, .15f, .1f, 1)
        };
        dibujoSentido.startColor = dibujoSentido.endColor = color;

        const int Puntos = 24;
        Vector3 centro = transform.position;
        if (esDeOido)
        {
            dibujoSentido.positionCount = Puntos;
            dibujoSentido.loop = true;
            for (int i = 0; i < Puntos; i++)
            {
                float angulo = i * Mathf.PI * 2 / Puntos;
                dibujoSentido.SetPosition(i, centro + new Vector3(Mathf.Cos(angulo), Mathf.Sin(angulo)) * radioOido);
            }
        }
        else
        {
            dibujoSentido.positionCount = Puntos + 3;
            dibujoSentido.loop = false;
            dibujoSentido.SetPosition(0, centro);
            for (int i = 0; i <= Puntos; i++)
            {
                float angulo = -anguloVista / 2 + anguloVista * i / Puntos;
                Vector3 direccion = Quaternion.Euler(0, 0, angulo) * Mirando;
                dibujoSentido.SetPosition(i + 1, centro + direccion * alcanceVista);
            }
            dibujoSentido.SetPosition(Puntos + 2, centro);
        }
    }
}
