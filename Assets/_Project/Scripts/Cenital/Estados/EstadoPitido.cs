public class EstadoPitido : STATE
{
    const float DuracionPitido = 1;
    float tiempo;

    public EstadoPitido(MunicipalCenital municipal) : base(municipal) { }

    public override void Entrar()
    {
        tiempo = 0;
        municipal.Parar();
    }

    public override void Actualizar()
    {
        tiempo += UnityEngine.Time.deltaTime;
        municipal.MirarHacia(municipal.manolo.position);

        if (tiempo >= DuracionPitido)
            municipal.Maquina.CambiarA(EstadoMunicipal.Persigue);
    }
}
