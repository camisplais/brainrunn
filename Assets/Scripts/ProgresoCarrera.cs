using UnityEngine;

public class ProgresoCarrera : MonoBehaviour
{
    //va en cada carro (jugador y compu) para saber por donde va
    public RutaPista ruta;
    public float radioPunto = 0.6f; //que tan cerca hay que pasar de cada punto

    public int siguientePunto = 0;
    public int vueltas = 0;

    // Update is called once per frame
    void Update()
    {
        if (ruta == null)
        {
            return;
        }

        //si ya paso cerca del punto que sigue, avanza al otro
        if (siguientePunto < ruta.puntos.Length)
        {
            float distancia = Vector2.Distance(transform.position, ruta.puntos[siguientePunto]);
            if (distancia < radioPunto)
            {
                siguientePunto++;
            }
        }
    }

    //cuando el carro cruza la meta
    private void OnTriggerEnter2D(Collider2D other)
    {
        //la vuelta solo cuenta si paso por TODOS los puntos (asi no se puede hacer trampa)
        if (other.CompareTag("Meta") && siguientePunto >= ruta.puntos.Length)
        {
            vueltas++;
            siguientePunto = 0;
        }
    }

    //el punto al que tiene que ir el carro
    public Vector2 PuntoObjetivo()
    {
        //si ya paso todos, el siguiente es el primero (despues de la meta)
        if (siguientePunto >= ruta.puntos.Length)
        {
            return ruta.puntos[0];
        }
        return ruta.puntos[siguientePunto];
    }

    //numero para saber quien va adelante en la carrera (mas grande = mas adelante)
    public float Avance()
    {
        float avance = vueltas * ruta.puntos.Length + siguientePunto;

        //si dos carros van al mismo punto, va adelante el que esta mas cerca de el
        float distancia = Vector2.Distance(transform.position, PuntoObjetivo());
        avance = avance - distancia * 0.1f;

        return avance;
    }
}
