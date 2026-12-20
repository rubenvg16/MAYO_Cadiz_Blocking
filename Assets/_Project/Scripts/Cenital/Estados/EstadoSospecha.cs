using UnityEngine;

public class EstadoSospecha : STATE
{
    float segundosSinNotarle;

    public EstadoSospecha(MunicipalCenital municipal) : base(municipal) { }

    public override void Entrar()
    {
        segundosSinNotarle = 0;
        municipal.Parar();
    }

    public override void Actualizar()
    {
        municipal.Parar();

        if (municipal.Detecta())
        {
            segundosSinNotarle = 0;
            municipal.MirarHacia(municipal.manolo.position);
            municipal.Deteccion += Time.deltaTime / municipal.segundosParaPillar;
        }
        else
        {
            segundosSinNotarle += Time.deltaTime;
            municipal.Deteccion = Mathf.Max(0, municipal.Deteccion - Time.deltaTime * .5f);
            municipal.Girar(60);
        }

        if (municipal.Deteccion >= 1)
            municipal.Maquina.CambiarA(EstadoMunicipal.Pitido);
        else if (segundosSinNotarle >= 3)
            municipal.Maquina.CambiarA(EstadoMunicipal.Ronda);
    }
}
