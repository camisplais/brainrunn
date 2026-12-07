using UnityEngine;
using TMPro;

public class ControlCarro : MonoBehaviour
{

    public float aceleracion = 15f;
    public float velMaxima = 8f;
    public float giro = 150f;
    public float agarre = 0.9f; // en 0 resbala y en 1 no resbala
    public Vector2 frenteSprite = Vector2.up;
    Rigidbody2D rigidbody;
    float aceleracionInput;
    float giroInput;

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
        aceleracionInput = Input.GetAxis("Vertical");
        giroInput = Input.GetAxis("Horizontal");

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
        Vector2 frente = transform.TransformDirection(frenteSprite).normalized;
        Vector2 lado = new Vector2(-frente.y, frente.x);

        // Acelerar o frenar
        rigidbody.AddForce(frente * aceleracionInput * aceleracion);

        // Girar solo si el carro se esta moviendo
        float factorGiro = Mathf.Clamp01(rigidbody.linearVelocity.magnitude / 1.5f);
        rigidbody.MoveRotation(rigidbody.rotation - giroInput * giro * factorGiro * Time.fixedDeltaTime);

        //Quitar velocidad lateral
        Vector2 velocidadLteral = lado * Vector2.Dot(rigidbody.linearVelocity, lado);
        rigidbody.linearVelocity -= velocidadLteral * agarre;

        // Limitar velocidad
        rigidbody.linearVelocity = Vector2.ClampMagnitude(rigidbody.linearVelocity, velMaxima);
    }
}
