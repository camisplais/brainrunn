using UnityEngine;

public class ManchaAceite : MonoBehaviour
{
    //Grand Prix: el carro que pasa encima pierde agarre y se le va de lado
    public float agarreEnAceite = 0.15f; //multiplica el agarre del carro mientras esta encima
    public float giroAlPatinar = 35f;    //grados que se le puede ir el carro al entrar

    private void OnTriggerEnter2D(Collider2D other)
    {
        ControlCarro carro = other.GetComponent<ControlCarro>();
        if (carro != null)
        {
            carro.multAgarre = agarreEnAceite;
            Patinar(other);

            //sonido de patinar en el aceite
            if (carro.soundScript != null)
            {
                carro.soundScript.PlayCharcoAceite();
            }
        }

        CarroCPU cpu = other.GetComponent<CarroCPU>();
        if (cpu != null)
        {
            cpu.multAgarre = agarreEnAceite;
            Patinar(other);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        //al salir del aceite recupera el agarre normal
        ControlCarro carro = other.GetComponent<ControlCarro>();
        if (carro != null)
        {
            carro.multAgarre = 1f;
        }

        CarroCPU cpu = other.GetComponent<CarroCPU>();
        if (cpu != null)
        {
            cpu.multAgarre = 1f;
        }
    }

    //gira el carro un poco hacia un lado al azar
    void Patinar(Collider2D other)
    {
        Rigidbody2D rb = other.attachedRigidbody;
        if (rb != null)
        {
            rb.rotation += Random.Range(-giroAlPatinar, giroAlPatinar);
        }
    }
}
