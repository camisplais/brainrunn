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
    }

    // Update is called once per frame
    void Update()
    {
        aceleracionInput = Input.GetAxisRaw("Vertical");
        giroInput = Input.GetAxisRaw("Horizontal");

        //tiempo
        if(Time.time > timer)
        {
            levelTimer++;
            textTimer.SetText("" + levelTimer);
            timer++;

        }
    }

    private void FixedUpdate()
    {
        float mult = multVelocidad * multTurbo;
        Vector2 frente = transform.TransformDirection(frenteSprite).normalized;
        Vector2 lado = new Vector2(-frente.y, frente.x);

        // Acelerar o frenar
        rigidbody.AddForce(frente * aceleracionInput * aceleracion * mult);

        // Girar solo si el carro se esta moviendo
        float factorGiro = Mathf.Clamp01(rigidbody.linearVelocity.magnitude / 1.5f);
        rigidbody.MoveRotation(rigidbody.rotation - giroInput * giro * factorGiro * Time.fixedDeltaTime);

        //Quitar velocidad lateral
        Vector2 velocidadLteral = lado * Vector2.Dot(rigidbody.linearVelocity, lado);
        rigidbody.linearVelocity -= velocidadLteral * Mathf.Clamp01(agarre * multAgarre);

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
