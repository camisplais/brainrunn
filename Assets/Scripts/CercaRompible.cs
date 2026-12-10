using UnityEngine;

public class CercaRompible : MonoBehaviour
{
    //Grand Prix: cerca en la carretera; si un carro la choca, se rompe y el carro se frena
    public ModoJuego modoJuego;
    public Sprite spriteRota;
    public float frenado = 0.35f;        //el carro se queda con esta parte de su velocidad
    public float tiempoReaparecer = 8f;

    SpriteRenderer sprite;
    Collider2D colisionador;
    Sprite spriteEntera;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        colisionador = GetComponent<Collider2D>();
        spriteEntera = sprite.sprite;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        ControlCarro carro = other.GetComponentInParent<ControlCarro>();
        bool esJugador = other.GetComponent<ControlCarro>() != null;
        bool esCPU = other.GetComponent<CarroCPU>() != null;

        if (esJugador || esCPU)
        {
            //frenar el carro
            Rigidbody2D rb = other.attachedRigidbody;
            rb.linearVelocity = rb.linearVelocity * frenado;

            //la cerca se rompe (quedan los pedazos) y ya no estorba
            sprite.sprite = spriteRota;
            colisionador.enabled = false;
            Invoke(nameof(Arreglar), tiempoReaparecer);

            if (esJugador)
            {
                modoJuego.MostrarAviso("¡CRASH!", 0.8f);
                
                //sonido del choque
                if (carro.soundScript != null)
                {
                    carro.soundScript.PlayCrash();
                }
            }
        }
    }

    void Arreglar()
    {
        sprite.sprite = spriteEntera;
        colisionador.enabled = true;
    }
}
