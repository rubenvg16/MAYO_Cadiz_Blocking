using UnityEngine;

public class EstadoRonda : STATE
{
    public EstadoRonda(MunicipalCenital municipal) : base(municipal) { }

    public override void Entrar()
    {
        municipal.Deteccion = 0;
    }

    public override void Actualizar()
    {
        if (municipal.esDeOido)
        {
            municipal.Parar();
            municipal.Girar(30);
        }
        else
        {
            Vector2 destino = municipal.ruta[municipal.PuntoDeRuta].position;
            municipal.Andar(destino, municipal.velocidadRonda);
            if (Vector2.Distance(municipal.transform.position, destino) < .2f)
                municipal.PuntoDeRuta = (municipal.PuntoDeRuta + 1) % municipal.ruta.Length;
        }

        if (municipal.Detecta())
            municipal.Maquina.CambiarA(EstadoMunicipal.Sospecha);
    }
}
