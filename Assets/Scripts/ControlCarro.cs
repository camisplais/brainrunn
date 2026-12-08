using UnityEngine;
using TMPro;
using System.Collections;

public class ControlCarro : MonoBehaviour
{

    public float aceleracion = 15f;
    public float velMaxima = 8f;
    public float giro = 150f;
    public float agarre = 0.9f; // en 0 resbala y en 1 no resbala
    public Vector2 frenteSprite = Vector2.up;

    [HideInInspector] public float multVelocidad = 1f;
    [HideInInspector] public float multAgarre = 1f;
    float multTurbo = 1f; // powerups

    Rigidbody2D rigidbody;
    float aceleracionInput;
    float giroInput;
    Coroutine turboActivo;

    //tiempo de juego
    public TextMeshProUGUI textTimer;
    float timer;
    int levelTimer;
    public int tiempoNivel;

    //en Battle el tiempo va hacia atras (de 90 a 0)
    public bool cuentaAtras = false;

    //si esta prendido, el carro espera a que ModoBattle diga "GO" (cuenta regresiva 3, 2, 1)
    //apagado = funciona como siempre (Trial y Pista)
    public bool esperarCuentaRegresiva = false;
    bool carreraIniciada = true;
    bool carreraTerminada = false;

    //derrape con la barra espaciadora (apagado = como siempre)
    public bool permitirDerrape = false;
    public float agarreDerrape = 0.3f; //agarre mientras derrapa (mas bajo = resbala mas)
    public float giroDerrape = 1.4f;   //multiplica el giro mientras derrapa (gira mas cerrado)
    bool derrapando = false;

    //marcas de llanta al derrapar (plantilla desactivada en la escena; puede quedar vacio)
    public GameObject marcaLlanta;
    float tiempoMarca = 0;

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //inicializar el tiempo del nivel
        timer=Time.time;
        levelTimer=tiempoNivel;
        textTimer.SetText("" + levelTimer);

        if (esperarCuentaRegresiva)
        {
            carreraIniciada = false;
        }
    }

    //ModoBattle llama esto al decir "GO"
    public void IniciarCarrera()
    {
        carreraIniciada = true;
        timer = Time.time + 1;
        levelTimer = tiempoNivel;
        textTimer.SetText("" + levelTimer);
    }

    //se llama al terminar la partida (Trial al completar las vueltas, Battle al acabarse el tiempo)
    public void TerminarCarrera()
    {
        carreraTerminada = true;

        //detener el carro
        aceleracionInput = 0;
        giroInput = 0;
        derrapando = false;
        rigidbody.linearVelocity = Vector2.zero;
    }

    public int ObtenerTiempo()
    {
        return levelTimer;
    }

    // Update is called once per frame
    void Update()
    {
        //antes del GO o despues de terminar, el carro no se mueve ni avanza el tiempo
        if (carreraIniciada == false || carreraTerminada)
        {
            return;
        }

        aceleracionInput = Input.GetAxisRaw("Vertical");
        giroInput = Input.GetAxisRaw("Horizontal");

        //derrapa mientras se mantiene presionado el espacio
        derrapando = permitirDerrape && Input.GetKey(KeyCode.Space);

        //dejar marcas de llanta mientras derrapa
        if (derrapando && marcaLlanta != null && rigidbody.linearVelocity.magnitude > 0.4f)
        {
            tiempoMarca -= Time.deltaTime;
            if (tiempoMarca <= 0)
            {
                tiempoMarca = 0.03f;
                DejarMarca(new Vector3(-0.05f, -0.11f, 0)); //llanta trasera izquierda
                DejarMarca(new Vector3(0.05f, -0.11f, 0));  //llanta trasera derecha
            }
        }

        //tiempo
        if(Time.time > timer)
        {
            if (cuentaAtras)
            {
                levelTimer--;
            }
            else
            {
                levelTimer++;
            }
            textTimer.SetText("" + levelTimer);
            timer++;

        }
    }

    void DejarMarca(Vector3 llanta)
    {
        //TransformPoint convierte la posicion de la llanta (relativa al carro) a posicion en el mundo
        Vector3 posicion = transform.TransformPoint(llanta);
        posicion.z = -0.02f;

        GameObject marca = Instantiate(marcaLlanta, posicion, transform.rotation);
        marca.SetActive(true);
        Destroy(marca, 2f); //desaparece despues de 2 segundos
    }

    private void FixedUpdate()
    {
        float mult = multVelocidad * multTurbo;
        Vector2 frente = transform.TransformDirection(frenteSprite).normalized;
        Vector2 lado = new Vector2(-frente.y, frente.x);

        // Si esta derrapando, el carro gira mas y resbala mas
        float giroActual = giro;
        float agarreActual = agarre;
        if (derrapando)
        {
            giroActual = giro * giroDerrape;
            agarreActual = agarreDerrape;
        }

        // Acelerar o frenar
        rigidbody.AddForce(frente * aceleracionInput * aceleracion * mult);

        // Girar solo si el carro se esta moviendo
        float factorGiro = Mathf.Clamp01(rigidbody.linearVelocity.magnitude / 1.5f);
        rigidbody.MoveRotation(rigidbody.rotation - giroInput * giroActual * factorGiro * Time.fixedDeltaTime);

        //Quitar velocidad lateral
        Vector2 velocidadLteral = lado * Vector2.Dot(rigidbody.linearVelocity, lado);
        rigidbody.linearVelocity -= velocidadLteral * Mathf.Clamp01(agarreActual * multAgarre);

        // Limitar velocidad
        rigidbody.linearVelocity = Vector2.ClampMagnitude(rigidbody.linearVelocity, velMaxima * mult);
    }

    public void Turbo(float multiplicador, float segundos)
    {
        if (turboActivo != null)
        {
            StopCoroutine(turboActivo);
        }
        turboActivo = StartCoroutine(TurboRutina(multiplicador, segundos));
    }

    IEnumerator TurboRutina ( float multiplicador, float segundos)
    {
        multTurbo = multiplicador;
        yield return new WaitForSeconds(segundos);
        multTurbo = 1f;
        turboActivo = null;
    }
}
