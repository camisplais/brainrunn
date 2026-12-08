using UnityEngine;

public class BombaRecoger : MonoBehaviour
{
    //bomba que esta en la pista en modo Battle; el jugador la recoge al pasar encima
    public ModoBattle modoJuego;
    public float tiempoReaparecer = 5f;

    SpriteRenderer sprite;
    Collider2D colisionador;
    float escalaNormal;

    private void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        colisionador = GetComponent<Collider2D>();
        escalaNormal = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        //late (crece y se encoge) para que se note en la pista
        float escala = escalaNormal * (1 + 0.15f * Mathf.Sin(Time.time * 6));
        transform.localScale = new Vector3(escala, escala, 1);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //solo el jugador recoge bombas (si ya tiene el maximo, no la recoge)
        if (other.GetComponent<ControlCarro>() != null && modoJuego.RecogerBomba())
        {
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
