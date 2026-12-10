using UnityEngine;
using TMPro;

public class Portada : MonoBehaviour
{
    //portada con el logo de la escuela y las integrantes del equipo
    //sale solo una vez, al abrir el juego; con cualquier tecla o clic se pasa al menu
    public GameObject panelPortada;
    public TextMeshProUGUI textoContinuar;   //"PRESIONA CUALQUIER TECLA" (parpadea)
    public float segundosMinimos = 1f;       //para que no se salte sin querer

    //static: se conserva aunque se cambie de escena, asi la portada no vuelve a salir al regresar al menu
    static bool yaSeMostro = false;
    float tiempo = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (yaSeMostro)
        {
            panelPortada.SetActive(false);
            enabled = false;
            return;
        }
        panelPortada.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        tiempo += Time.deltaTime;

        //el aviso parpadea cada medio segundo
        textoContinuar.enabled = (int)(tiempo * 2) % 2 == 0;

        if (tiempo > segundosMinimos && Input.anyKeyDown)
        {
            Cerrar();
        }
    }

    public void Cerrar()
    {
        yaSeMostro = true;
        panelPortada.SetActive(false);
        enabled = false;
    }
}
