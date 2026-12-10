using UnityEngine;

public class CarroCPU : MonoBehaviour
{
    //mismas variables que ControlCarro, pero aqui maneja la compu
    public float aceleracion = 0.4f;
    public float velMaxima = 1.5f;
    public float giro = 170f;
    public float agarre = 0.9f;
    public Vector2 frenteSprite = Vector2.up;

    public ProgresoCarrera progreso;
    public bool puedeMoverse = false; //ModoJuego lo prende cuando termina la cuenta regresiva

    //la mancha de aceite lo baja para que resbale
    [HideInInspector] public float multAgarre = 1f;

    //Battle: la compu ataca al jugador (ModoJuego llena estos datos)
    [HideInInspector] public bool modoAtaque = false;
    [HideInInspector] public Transform jugador;
    [HideInInspector] public ModoJuego modoJuego;
    [HideInInspector] public Sprite spriteObjeto;  //su objeto: bate, zapatilla, zapatilla de ballet o capuccino
    [HideInInspector] public string nombre = "CPU"; //nombre del personaje, para la tabla de resultados
    [HideInInspector] public int golpesDados = 0;   //cuantas veces le pego al jugador (Battle)
    public float distanciaPersecucion = 1.6f;   //si el jugador esta mas cerca que esto, lo persigue
    public float distanciaLanzar = 2.2f;        //si esta mas cerca que esto y enfrente, le lanza su objeto
    public float anguloLanzar = 18f;            //que tan derecho enfrente tiene que estar el jugador
    float tiempoLanzar = 6f;                    //al empezar espera unos segundos antes de atacar
    float tiempoTrampa = 9f;

    Rigidbody2D rigidbody;
    SpriteRenderer sprite;
    float aceleracionInput;
    float giroInput;

    //cuando le pega una bomba se queda dando vueltas un rato
    float tiempoAturdido = 0;

    //para saber si se quedo atorado en una pared
    float tiempoAtorado = 0;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        aceleracionInput = 0;
        giroInput = 0;

        if (puedeMoverse == false)
        {
            return;
        }

        //si esta aturdido no maneja (el giro se hace en FixedUpdate)
        if (tiempoAturdido > 0)
        {
            tiempoAturdido -= Time.deltaTime;
            if (tiempoAturdido <= 0)
            {
                sprite.color = Color.white;
            }
            return;
        }

        //hacia donde esta el siguiente punto de la ruta
        Vector2 frente = transform.TransformDirection(frenteSprite).normalized;
        Vector2 objetivo = progreso.PuntoObjetivo();

        //en Battle: perseguir al jugador, lanzarle su objeto y dejar trampas
        if (modoAtaque && jugador != null)
        {
            objetivo = Atacar(frente, objetivo);
        }

        Vector2 haciaPunto = objetivo - (Vector2)transform.position;

        //angulo entre el frente del carro y el punto (positivo = el punto esta a la izquierda)
        float angulo = Vector2.SignedAngle(frente, haciaPunto);

        //girar hacia el punto (en ControlCarro, giro positivo es a la derecha)
        giroInput = Mathf.Clamp(-angulo / 25f, -1f, 1f);

        //acelerar, pero mas despacio si la curva es muy cerrada
        aceleracionInput = 1;
        if (Mathf.Abs(angulo) > 50)
        {
            aceleracionInput = 0.3f;
        }

        //si casi no se mueve por mucho tiempo, esta atorado
        if (rigidbody.linearVelocity.magnitude < 0.1f)
        {
            tiempoAtorado += Time.deltaTime;
        }
        else
        {
            tiempoAtorado = 0;
        }

        if (tiempoAtorado > 2)
        {
            Reacomodar();
        }
    }

    private void FixedUpdate()
    {
        //aturdido: se sacude un poco y se va frenando (ya no da vueltas completas)
        if (tiempoAturdido > 0)
        {
            rigidbody.MoveRotation(rigidbody.rotation + Mathf.Sin(Time.time * 40) * 4);
            rigidbody.linearVelocity = rigidbody.linearVelocity * 0.9f;
            return;
        }

        //la misma fisica que el carro del jugador
        Vector2 frente = transform.TransformDirection(frenteSprite).normalized;
        Vector2 lado = new Vector2(-frente.y, frente.x);

        // Acelerar o frenar
        rigidbody.AddForce(frente * aceleracionInput * aceleracion);

        // Girar solo si el carro se esta moviendo
        float factorGiro = Mathf.Clamp01(rigidbody.linearVelocity.magnitude / 1.5f);
        rigidbody.MoveRotation(rigidbody.rotation - giroInput * giro * factorGiro * Time.fixedDeltaTime);

        //Quitar velocidad lateral
        Vector2 velocidadLateral = lado * Vector2.Dot(rigidbody.linearVelocity, lado);
        rigidbody.linearVelocity -= velocidadLateral * Mathf.Clamp01(agarre * multAgarre);

        // Limitar velocidad
        rigidbody.linearVelocity = Vector2.ClampMagnitude(rigidbody.linearVelocity, velMaxima);
    }

    //Battle: decide a donde ir y cuando lanzar o dejar su objeto
    //regresa el punto al que debe manejar
    Vector2 Atacar(Vector2 frente, Vector2 puntoRuta)
    {
        Vector2 haciaJugador = (Vector2)jugador.position - (Vector2)transform.position;
        float distancia = haciaJugador.magnitude;
        float angulo = Vector2.SignedAngle(frente, haciaJugador);
        bool sinPared = HayParedEntre(transform.position, jugador.position) == false;

        Vector2 objetivo = puntoRuta;

        //si el jugador esta cerca, enfrente y sin pared en medio, va tras el
        if (distancia < distanciaPersecucion && Mathf.Abs(angulo) < 70 && sinPared)
        {
            objetivo = jugador.position;
        }

        //lanzarle su objeto si lo tiene enfrente
        tiempoLanzar -= Time.deltaTime;
        if (tiempoLanzar <= 0 && distancia < distanciaLanzar && Mathf.Abs(angulo) < anguloLanzar && sinPared)
        {
            modoJuego.LanzarObjetoCPU(this, haciaJugador.normalized);
            tiempoLanzar = Random.Range(3.5f, 5.5f);
        }

        //de vez en cuando deja una trampa atras
        tiempoTrampa -= Time.deltaTime;
        if (tiempoTrampa <= 0)
        {
            modoJuego.ColocarTrampaCPU(this);
            tiempoTrampa = Random.Range(8f, 12f);
        }

        return objetivo;
    }

    //revisa si hay una pared de la pista (Edge Collider) entre dos puntos
    bool HayParedEntre(Vector2 desde, Vector2 hasta)
    {
        RaycastHit2D[] golpes = Physics2D.LinecastAll(desde, hasta);
        for (int i = 0; i < golpes.Length; i++)
        {
            if (golpes[i].collider is EdgeCollider2D)
            {
                return true;
            }
        }
        return false;
    }

    //regresa el carro al ultimo punto de la ruta, mirando hacia el siguiente
    void Reacomodar()
    {
        tiempoAtorado = 0;

        int anterior = progreso.siguientePunto - 1;
        if (anterior < 0)
        {
            anterior = 0;
        }

        Vector2 punto = progreso.ruta.puntos[anterior];
        Vector2 direccion = progreso.PuntoObjetivo() - punto;

        rigidbody.position = punto;
        rigidbody.linearVelocity = Vector2.zero;
        rigidbody.rotation = Vector2.SignedAngle(frenteSprite, direccion);
    }

    //lo llama la bomba cuando le pega
    public void Aturdir()
    {
        tiempoAturdido = 1f;
        sprite.color = new Color(1f, 0.4f, 0.4f);
    }

    public bool EstaAturdido()
    {
        return tiempoAturdido > 0;
    }
}
