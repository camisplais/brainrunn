using UnityEngine;

public class BombaLanzada : MonoBehaviour
{
    //bomba que lanza el jugador con la tecla X en modo Battle
    public float velocidad = 3.5f;
    public float duracion = 1.2f; //segundos antes de desaparecer si no le pega a nadie

    Vector2 direccion;
    ModoBattle modoJuego;

    //ModoBattle llama esto al crear la bomba
    public void Lanzar(Vector2 nuevaDireccion, ModoBattle modo)
    {
        direccion = nuevaDireccion;
        modoJuego = modo;
        Destroy(gameObject, duracion);
    }

    // Update is called once per frame
    void Update()
    {
        //avanzar en linea recta y girar
        transform.position += (Vector3)(direccion * velocidad * Time.deltaTime);
        transform.Rotate(0, 0, 540 * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //si le pega a un carro de la compu, lo aturde
        CarroCPU cpu = other.GetComponent<CarroCPU>();
        if (cpu != null && cpu.EstaAturdido() == false)
        {
            cpu.Aturdir();
            modoJuego.Impacto();
            Destroy(gameObject);
        }
    }
}
