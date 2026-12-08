using UnityEngine;

public class VueltasTrial : MonoBehaviour
{
    //en Trial: cuando el jugador completa las vueltas, termina y pide su nombre para el record
    public ControlCarro jugador;
    public ProgresoCarrera progresoJugador;
    public RankingScript rankingScript;
    public int vueltas = 2;

    bool terminado = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //si venimos del boton "Records" del menu, solo mostramos el ranking
        if (PlayerPrefs.GetInt("SoloVerRanking", 0) == 1)
        {
            PlayerPrefs.SetInt("SoloVerRanking", 0);
            terminado = true;
            jugador.TerminarCarrera();
            rankingScript.MostrarRanking();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (terminado)
        {
            return;
        }

        //ya completo todas las vueltas
        if (progresoJugador.vueltas >= vueltas)
        {
            terminado = true;
            jugador.TerminarCarrera();
            rankingScript.TerminarPartida(jugador.ObtenerTiempo());
        }
    }
}
