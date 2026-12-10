using UnityEngine;

public class PowerUpVelocidad : MonoBehaviour
{
    //Grand Prix: al pasar encima, el jugador recibe un turbo (usa el Turbo() de ControlCarro)
    public ModoJuego modoJuego;
    public float multiplicador = 1.6f;   //que tanto mas rapido va
    public float segundos = 2f;          //cuanto dura el turbo
    public float tiempoReaparecer = 6f;

    SpriteRenderer sprite;
    Collider2D colisionador;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        colisionador = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ControlCarro carro = other.GetComponent<ControlCarro>();
        if (carro != null)
        {
            carro.Turbo(multiplicador, segundos);
            modoJuego.MostrarAviso("¡TURBO!", 0.8f);

            //sonido de recoger power-up
            if (carro.soundScript != null)
            {
                carro.soundScript.PlayPowerup();
            }

            //desaparece un rato
            sprite.enabled = false;
            colisionador.enabled = false;
            Invoke(nameof(Aparecer), tiempoReaparecer);
        }
    }

    void Aparecer()
    {
        sprite.enabled = true;
        colisionador.enabled = true;
    }
}
