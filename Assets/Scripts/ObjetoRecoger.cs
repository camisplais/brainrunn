using UnityEngine;

public class ObjetoRecoger : MonoBehaviour
{
    //Battle: objeto en la pista; el jugador lo recoge al pasar encima
    //tipo: 0 = bomba, 1 = bate, 2 = zapatilla, 3 = zapatilla de ballet, 4 = capuccino
    public ModoJuego modoJuego;
    public int tipo = 0;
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
        ControlCarro carro = other.GetComponentInParent<ControlCarro>();

        //solo el jugador recoge objetos (si ya tiene 3 de ese tipo, no lo recoge)
        if (carro != null && modoJuego.RecogerObjeto(tipo))
        {
            if (carro.soundScript != null)
            {
                if (tipo == 0)
                {
                    carro.soundScript.PlayRecogerBomba();    //bomba
                }
                else
                {
                    carro.soundScript.PlayPowerup();  //bate, zapatillas, capuccino
                }
            }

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
