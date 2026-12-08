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
    public bool puedeMoverse = false; //ModoBattle lo prende cuando termina la cuenta regresiva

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
        Vector2 haciaPunto = progreso.PuntoObjetivo() - (Vector2)transform.position;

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
        //aturdido: da vueltas y se va frenando
        if (tiempoAturdido > 0)
        {
            rigidbody.MoveRotation(rigidbody.rotation + 720 * Time.fixedDeltaTime);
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
        rigidbody.linearVelocity -= velocidadLateral * agarre;

        // Limitar velocidad
        rigidbody.linearVelocity = Vector2.ClampMagnitude(rigidbody.linearVelocity, velMaxima);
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
        tiempoAturdido = 1.2f;
        sprite.color = new Color(1f, 0.4f, 0.4f);
    }

    public bool EstaAturdido()
    {
        return tiempoAturdido > 0;
    }
}
