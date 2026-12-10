using UnityEngine;

public class ObjetoArrojable : MonoBehaviour
{
    //Battle: bomba, bate, zapatilla, zapatilla de ballet o capuccino
    //se LANZA hacia adelante o se COLOCA en la pista como trampa
    //si es del jugador le pega a la compu; si es de la compu le pega al jugador
    public float velocidad = 2.8f;
    public float duracionLanzado = 1.6f; //segundos que vuela antes de desaparecer
    public float duracionTrampa = 10f;   //segundos que se queda en la pista

    Vector2 direccion;
    ModoJuego modoJuego;

    //carro de la compu que lo lanzo o lo dejo (vacio si es del jugador)
    [HideInInspector] public CarroCPU dueno;
    bool esTrampa = false;
    bool delJugador = false;

    //ModoJuego llama esto para lanzarlo
    public void Lanzar(Vector2 nuevaDireccion, ModoJuego modo, bool esDelJugador)
    {
        direccion = nuevaDireccion;
        modoJuego = modo;
        delJugador = esDelJugador;
        esTrampa = false;
        Destroy(gameObject, duracionLanzado);

         //sonido de lanzar (solo cuando lanza el jugador)
        if (delJugador)
        {
            SoundScript sonido = FindAnyObjectByType<SoundScript>();
            if (sonido != null)
            {
                sonido.PlayLanzarObjeto();
            }
        }
    }

    //ModoJuego llama esto para dejarlo en la pista
    public void Colocar(ModoJuego modo, bool esDelJugador)
    {
        modoJuego = modo;
        delJugador = esDelJugador;
        esTrampa = true;
        Destroy(gameObject, duracionTrampa);
    }

    // Update is called once per frame
    void Update()
    {
        //si lo lanzaron, avanza en linea recta girando
        if (esTrampa == false)
        {
            transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
            transform.Rotate(0, 0, 400 * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (delJugador)
        {
            //objeto del jugador: aturde a la compu y suma un impacto
            CarroCPU cpu = other.GetComponent<CarroCPU>();
            if (cpu != null && cpu.EstaAturdido() == false)
            {
                cpu.Aturdir();
                modoJuego.Impacto();
                Destroy(gameObject);
            }
        }
        else
        {
            //objeto de la compu: le pega al jugador
            if (other.GetComponent<ControlCarro>() != null)
            {
                modoJuego.GolpeJugador(dueno);
                Destroy(gameObject);
            }
        }
    }
}
