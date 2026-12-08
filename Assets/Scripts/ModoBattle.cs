using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ModoBattle : MonoBehaviour
{
    //controla el modo Battle: 90 segundos para pegarle con bombas a los carros de la compu

    public ControlCarro jugador;
    public CarroCPU[] carrosCPU;
    public RutaPista ruta;
    public RankingScript rankingScript;
    public SoundScript soundScript;

    //carro de cada personaje (mismo orden que en ElegirPersonaje)
    public Sprite[] carrosPersonajes;

    //textos de la pantalla
    public TextMeshProUGUI textoCentro; //cuenta regresiva y avisos
    public TextMeshProUGUI textoInfo;   //bombas e impactos

    public GameObject panelPausa;

    public int duracion = 90;            //segundos
    public GameObject bombaRecoger;      //plantilla de la bomba que esta en la pista
    public GameObject bombaLanzada;      //plantilla de la bomba que se lanza
    public int cadaCuantosPuntosBomba = 9;
    public int maxBombas = 3;
    int bombas = 0;
    int impactos = 0;

    float tiempoCuenta = 3f;  //cuenta regresiva 3, 2, 1
    float tiempoAviso = 0;    //cuanto tiempo le queda al aviso en pantalla
    bool enJuego = false;
    bool terminado = false;
    bool pausado = false;

    //Awake corre antes que el Start de los demas scripts
    private void Awake()
    {
        Time.timeScale = 1;

        //poner el carro del personaje elegido
        int personaje = PlayerPrefs.GetInt("PlayerIndex", 0);
        jugador.GetComponent<SpriteRenderer>().sprite = carrosPersonajes[personaje];

        //los carros de la compu usan los otros personajes
        int k = 0;
        for (int i = 0; i < carrosPersonajes.Length; i++)
        {
            if (i != personaje && k < carrosCPU.Length)
            {
                carrosCPU[k].GetComponent<SpriteRenderer>().sprite = carrosPersonajes[i];
                k++;
            }
        }

        //el reloj va de 90 a 0
        jugador.cuentaAtras = true;
        jugador.tiempoNivel = duracion;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelPausa.SetActive(false);

        //si venimos del boton "Records" del menu, solo mostramos el ranking
        if (PlayerPrefs.GetInt("SoloVerRanking", 0) == 1)
        {
            PlayerPrefs.SetInt("SoloVerRanking", 0);
            terminado = true;
            textoCentro.SetText("");
            textoInfo.SetText("");
            rankingScript.MostrarRanking();
            return;
        }

        ColocarBombas();

        //mientras la cuenta regresiva, recordar los controles
        textoInfo.SetText("<size=60%>ESPACIO: DERRAPAR\nX: LANZAR BOMBA\nESC: PAUSA</size>");
        textoCentro.SetText("3");
    }

    // Update is called once per frame
    void Update()
    {
        //pausa con Esc
        if (Input.GetKeyDown(KeyCode.Escape) && terminado == false)
        {
            if (pausado)
            {
                Continuar();
            }
            else
            {
                Pausar();
            }
        }

        if (pausado || terminado)
        {
            return;
        }

        if (enJuego == false)
        {
            CuentaRegresiva();
            return;
        }

        //borrar el aviso cuando se le acaba el tiempo
        if (tiempoAviso > 0)
        {
            tiempoAviso -= Time.deltaTime;
            if (tiempoAviso <= 0)
            {
                textoCentro.SetText("");
            }
        }

        //lanzar bomba con X
        if (Input.GetKeyDown(KeyCode.X) && bombas > 0)
        {
            LanzarBomba();
        }

        textoInfo.SetText("BOMBAS " + bombas + "/" + maxBombas +
                          "\nIMPACTOS " + impactos +
                          "\n<size=60%>[X] LANZAR BOMBA</size>");

        //se acabo el tiempo
        if (jugador.ObtenerTiempo() <= 0)
        {
            Terminar();
        }
    }

    void CuentaRegresiva()
    {
        int numeroAntes = Mathf.CeilToInt(tiempoCuenta);
        tiempoCuenta -= Time.deltaTime;
        int numero = Mathf.CeilToInt(tiempoCuenta);

        //cambio de numero: 3 -> 2 -> 1
        if (numero != numeroAntes && numero > 0)
        {
            textoCentro.SetText("" + numero);
            soundScript.PlayFlechas();
        }

        if (tiempoCuenta <= 0)
        {
            enJuego = true;
            Aviso("¡GO!", 1);
            soundScript.PlayClickButton();

            jugador.IniciarCarrera();
            for (int i = 0; i < carrosCPU.Length; i++)
            {
                carrosCPU[i].puedeMoverse = true;
            }
        }
    }

    //pone bombas en la pista, repartidas en los puntos de la ruta
    void ColocarBombas()
    {
        for (int i = 4; i < ruta.puntos.Length; i += cadaCuantosPuntosBomba)
        {
            GameObject bomba = Instantiate(bombaRecoger, ruta.puntos[i], Quaternion.identity);
            bomba.SetActive(true);
        }
    }

    void LanzarBomba()
    {
        bombas--;

        //sale un poco adelante del carro, hacia donde apunta
        Vector2 frente = jugador.transform.TransformDirection(jugador.frenteSprite).normalized;
        Vector3 posicion = jugador.transform.position + (Vector3)(frente * 0.35f);

        GameObject bomba = Instantiate(bombaLanzada, posicion, Quaternion.identity);
        bomba.GetComponent<BombaLanzada>().Lanzar(frente, this);
        bomba.SetActive(true);
        soundScript.PlayFlechas();
    }

    //BombaRecoger llama esto; regresa false si ya no caben mas bombas
    public bool RecogerBomba()
    {
        if (bombas >= maxBombas)
        {
            return false;
        }
        bombas++;
        Aviso("+1 BOMBA", 0.8f);
        soundScript.PlayFlechas();
        return true;
    }

    //BombaLanzada llama esto cuando le pega a un carro
    public void Impacto()
    {
        impactos++;
        Aviso("¡IMPACTO!", 0.8f);
        soundScript.PlayClickButton();
    }

    void Terminar()
    {
        terminado = true;
        jugador.TerminarCarrera();
        textoCentro.SetText("");

        //los carros de la compu tambien se detienen
        for (int i = 0; i < carrosCPU.Length; i++)
        {
            carrosCPU[i].puedeMoverse = false;
        }

        rankingScript.TerminarPartida(impactos);
    }

    //muestra un mensaje en el centro por unos segundos
    void Aviso(string texto, float segundos)
    {
        textoCentro.SetText(texto);
        tiempoAviso = segundos;
    }

    public void Pausar()
    {
        pausado = true;
        Time.timeScale = 0;
        panelPausa.SetActive(true);
    }

    //boton "Seguir" del panel de pausa
    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1;
        panelPausa.SetActive(false);
    }

    //boton "Menu" del panel de pausa
    public void SalirAlMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }
}
