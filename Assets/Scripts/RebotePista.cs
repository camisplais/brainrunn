using UnityEngine;

public class RebotePista : MonoBehaviour
{
    public LayerMask capaPista;
    [Range(0f, 1f)] public float rebote = 0.5f;

    Rigidbody2D rigidbody;
    Vector2 ultimaPosicionEnPista; 

    void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        ultimaPosicionEnPista = rigidbody.position;
    }

    private void FixedUpdate()
    {
        bool enPista = Physics2D.OverlapPoint(rigidbody.position,capaPista) != null;

        if (enPista)
        {
            ultimaPosicionEnPista = rigidbody.position;
        }
        else
        {
            //Regresa al carro a la pista e invierte su velocidad 
            rigidbody.position = ultimaPosicionEnPista;
            rigidbody.linearVelocity = -rigidbody.linearVelocity * rebote;
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
