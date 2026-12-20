using UnityEngine;

public class EstadoPersigue : STATE
{
    const float SegundosParaRendirse = 4;
    float segundosSinNotarle;

    public EstadoPersigue(MunicipalCenital municipal) : base(municipal) { }

    public override void Entrar()
    {
        segundosSinNotarle = 0;
    }

    public override void Actualizar()
    {
        municipal.Andar(municipal.manolo.position, municipal.velocidadPersigue);

        if (municipal.HaAlcanzadoAManolo())
        {
            municipal.PillarAManolo();
            return;
        }

        if (municipal.Detecta()) segundosSinNotarle = 0;
        else segundosSinNotarle += Time.deltaTime;

        if (segundosSinNotarle >= SegundosParaRendirse)
            municipal.Maquina.CambiarA(EstadoMunicipal.Ronda);
    }

    public override void Salir()
    {
        municipal.Parar();
    }
}
