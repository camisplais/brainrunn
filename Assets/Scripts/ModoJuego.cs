using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ModoJuego : MonoBehaviour
{
    //controla la partida segun el modo elegido en ElegirModo
    //0 = Grand Prix (contra la compu), 1 = Trial (contra el reloj), 2 = Battle (objetos)
    int modo;

    public ControlCarro jugador;
    public ProgresoCarrera progresoJugador;
    public CarroCPU[] carrosCPU;
    public RutaPista ruta;
    public RankingScript rankingScript;
    public SoundScript soundScript;

    //carro de cada personaje (mismo orden que en ElegirPersonaje)
    public Sprite[] carrosPersonajes;

    //textos de la pantalla
    public TextMeshProUGUI textoCentro; //cuenta regresiva y avisos
    public TextMeshProUGUI textoInfo;   //vuelta, lugar, objetos...

    public GameObject panelPausa;

    //el cronometro (texto TIME, numero y reloj): solo se ve en Trial
    public GameObject[] cronometro;

    //paisaje de cada modo (la pista es la misma, lo de alrededor cambia)
    public GameObject paisajeGrandPrix; //pasto, arboles y gradas
    public GameObject paisajeTrial;     //oceano
    public GameObject paisajeBattle;    //tierra y rocas
    public GameObject[] decoracionOceano; //Fondo, Decor y Agua: el paisaje original, solo en Trial

    //vueltas de cada modo
    public int vueltasTrial = 2;
    public int vueltasGrandPrix = 2;

    //Grand Prix: turbos y obstaculos (plantillas desactivadas en la escena)
    public GameObject powerUpVelocidad;
    public GameObject manchaAceite;
    public GameObject cercaRompible;
    //en que puntos de la ruta va cada cosa (ver la linea amarilla de RutaPista)
    public int[] puntosTurbo = { 9, 27, 50, 63 };
    public int[] puntosAceite = { 14, 32, 55, 68 };
    public int[] puntosCerca = { 20, 36, 59 };
    public float separacionDelCentro = 0.2f; //cuanto se recorren hacia un lado del carril

    //Battle: objetos que se recogen, se lanzan (X) o se dejan atras (C)
    //tipos: 0 = bomba, 1 = bate, 2 = zapatilla, 3 = zapatilla de ballet, 4 = capuccino
    //(del 1 al 4 es el mismo orden que los personajes: Tung, Tralalero, Capuccina, Assasino)
    public Sprite[] spritesObjetos;
    public string[] nombresObjetos = { "BOMBA", "BATE", "ZAPATILLA", "BALLET", "CAPUCCINO" };
    public GameObject objetoRecoger;     //plantilla del objeto que esta en la pista
    public GameObject objetoArrojable;   //plantilla del objeto que se lanza o se deja
    public int cadaCuantosPuntosObjeto = 6;
    public int maxPorObjeto = 3;         //maximo que se puede cargar de cada uno
    int[] inventario = new int[5];       //cuantos tienes de cada tipo
    int seleccionado = 0;                //cual se lanza con X o se deja con C
    int impactos = 0;

    //Battle: dura 3 minutos (o hasta que pierdas todas las vidas)
    public int duracionBattle = 180;     //segundos

    //Battle: vidas del jugador
    public int vidasIniciales = 3;
    public int golpesPorCorazon = 3;     //cada corazon aguanta 3 golpes
    public GameObject[] corazones;       //imagenes de los corazones en pantalla
    public float velocidadCPUBattle = 1.4f;
    int vidas;
    int golpes = 0;

    //instructivo que aparece al iniciar cada partida (una imagen por modo: 0 GP, 1 Trial, 2 Battle)
    public GameObject panelInstrucciones;
    public UnityEngine.UI.Image imagenInstrucciones;
    public Sprite[] instruccionesPorModo;
    bool mostrandoInstrucciones = false;

    //musica de fondo de cada modo (0 GP, 1 Trial, 2 Battle); si una esta vacia se queda la que ya tiene la camara
    public AudioSource musica;
    public AudioClip[] musicaPorModo;

    //nombres de los personajes (mismo orden que en ElegirPersonaje) para la tabla de resultados
    public string[] nombresPersonajes = { "TUNG TUNG", "TRALALERO", "BALLERINA", "ASSASINO" };

    //Battle: como se calculan los puntos
    public int puntosPorImpacto = 100;   //lo que mas cuenta es el dano que haces
    public int puntosPorLugar = 75;      //1er lugar = 3 x 75, 2do = 2 x 75, 3ro = 75, 4to = 0
    public int puntosPorVuelta = 50;

    int vueltasTotales;
    int vueltasAnteriores = 0;
    float tiempoCuenta = 3f;  //cuenta regresiva 3, 2, 1
    float tiempoAviso = 0;    //cuanto tiempo le queda al aviso en pantalla
    bool enCarrera = false;
    bool terminado = false;
    bool pausado = false;

    //Awake corre antes que el Start de los demas scripts
    private void Awake()
    {
        Time.timeScale = 1;
        modo = PlayerPrefs.GetInt("Modo", 1);

        //prender solo el paisaje del modo elegido
        paisajeGrandPrix.SetActive(modo == 0);
        paisajeTrial.SetActive(modo == 1);
        paisajeBattle.SetActive(modo == 2);
        for (int i = 0; i < decoracionOceano.Length; i++)
        {
            decoracionOceano[i].SetActive(modo == 1);
        }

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
                carrosCPU[k].spriteObjeto = spritesObjetos[i + 1]; //su objeto (bate, zapatilla...)
                carrosCPU[k].nombre = nombresPersonajes[i];
                k++;
            }
        }

        //musica del modo
        if (musica != null && modo < musicaPorModo.Length && musicaPorModo[modo] != null)
        {
            musica.clip = musicaPorModo[modo];
            musica.Play();
        }

        if (modo == 0)
        {
            vueltasTotales = vueltasGrandPrix;
        }

        if (modo == 1)
        {
            vueltasTotales = vueltasTrial;
            //en Trial vas solo
            for (int i = 0; i < carrosCPU.Length; i++)
            {
                carrosCPU[i].gameObject.SetActive(false);
            }
        }

        //el cronometro solo se ve en Trial
        for (int i = 0; i < cronometro.Length; i++)
        {
            cronometro[i].SetActive(modo == 1);
        }

        //los corazones solo se ven en Battle
        vidas = vidasIniciales;
        for (int i = 0; i < corazones.Length; i++)
        {
            corazones[i].SetActive(modo == 2);
        }

        if (modo == 2)
        {
            //en Battle la compu ataca
            for (int i = 0; i < carrosCPU.Length; i++)
            {
                carrosCPU[i].modoAtaque = true;
                carrosCPU[i].jugador = jugador.transform;
                carrosCPU[i].modoJuego = this;
                carrosCPU[i].velMaxima = velocidadCPUBattle;
            }
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        panelPausa.SetActive(false);
        panelInstrucciones.SetActive(false);
        textoInfo.SetText("");

        //si venimos del boton "Records" del menu, solo mostramos el ranking
        //(sin instructivo, sin HUD y solo con el boton de regresar)
        if (PlayerPrefs.GetInt("SoloVerRanking", 0) == 1)
        {
            PlayerPrefs.SetInt("SoloVerRanking", 0);
            terminado = true;
            textoCentro.SetText("");
            for (int i = 0; i < corazones.Length; i++)
            {
                corazones[i].SetActive(false);
            }
            for (int i = 0; i < cronometro.Length; i++)
            {
                cronometro[i].SetActive(false);
            }
            rankingScript.MostrarSoloRanking();
            return;
        }

        if (modo == 0)
        {
            ColocarObstaculos();
        }
        if (modo == 2)
        {
            ColocarObjetos();
        }

        //antes de empezar se muestra el instructivo del modo
        imagenInstrucciones.sprite = instruccionesPorModo[modo];
        panelInstrucciones.SetActive(true);
        mostrandoInstrucciones = true;
        textoCentro.SetText("");
    }

    //boton "A JUGAR" del instructivo (o Enter / Espacio): empieza la cuenta regresiva
    public void EmpezarPartida()
    {
        if (mostrandoInstrucciones == false)
        {
            return;
        }
        mostrandoInstrucciones = false;
        panelInstrucciones.SetActive(false);
        soundScript.PlayClickButton();
        textoCentro.SetText("3");
    }

    // Update is called once per frame
    void Update()
    {
        //mientras se ve el instructivo, Enter o Espacio empiezan la partida
        if (mostrandoInstrucciones)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space))
            {
                EmpezarPartida();
            }
            return;
        }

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

        if (enCarrera == false)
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

        if (modo == 2)
        {
            ActualizarBattle();
        }
        else
        {
            ActualizarCarrera();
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
            enCarrera = true;
            Aviso("¡GO!", 1);
            soundScript.PlayClickButton();

            jugador.IniciarCarrera();
            for (int i = 0; i < carrosCPU.Length; i++)
            {
                carrosCPU[i].puedeMoverse = true;
            }
        }
    }

    void ActualizarCarrera()
    {
        //avisos al completar una vuelta
        if (progresoJugador.vueltas != vueltasAnteriores)
        {
            vueltasAnteriores = progresoJugador.vueltas;
            if (vueltasAnteriores == vueltasTotales - 1)
            {
                Aviso("¡ÚLTIMA VUELTA!", 2);
            }
            else if (vueltasAnteriores < vueltasTotales)
            {
                Aviso("VUELTA " + (vueltasAnteriores + 1), 1.5f);
            }
        }

        int vuelta = progresoJugador.vueltas + 1;
        if (vuelta > vueltasTotales)
        {
            vuelta = vueltasTotales;
        }

        string info = "VUELTA " + vuelta + "/" + vueltasTotales;
        if (modo == 0)
        {
            info += "\nLUGAR " + Lugar() + "/" + (carrosCPU.Length + 1);
        }
        else
        {
            int mejor = rankingScript.MejorValor();
            if (mejor != -1)
            {
                info += "\n<size=70%>RÉCORD " + rankingScript.FormatoValor(mejor) + "</size>";
            }
        }
        textoInfo.SetText(info);

        //Trial: termina cuando completas tus vueltas
        if (modo == 1 && progresoJugador.vueltas >= vueltasTotales)
        {
            Terminar(jugador.ObtenerTiempo());
        }

        //Grand Prix: termina cuando el LIDER (tu o la compu) completa la ultima vuelta
        //en ese momento las posiciones se congelan (vueltas completadas + posicion en la pista)
        if (modo == 0 && AlguienTermino())
        {
            int lugar = Lugar();
            //se guarda primero el lugar y luego el tiempo: 1er lugar en 1:20 = 10080
            Terminar(lugar * 10000 + jugador.ObtenerTiempo());
        }
    }

    //Grand Prix: true si algun carro ya completo todas las vueltas
    bool AlguienTermino()
    {
        if (progresoJugador.vueltas >= vueltasTotales)
        {
            return true;
        }
        for (int i = 0; i < carrosCPU.Length; i++)
        {
            if (carrosCPU[i].progreso.vueltas >= vueltasTotales)
            {
                return true;
            }
        }
        return false;
    }

    //en que lugar va el jugador (1 = primero)
    int Lugar()
    {
        int lugar = 1;
        float avanceJugador = progresoJugador.Avance();
        for (int i = 0; i < carrosCPU.Length; i++)
        {
            if (carrosCPU[i].progreso.Avance() > avanceJugador)
            {
                lugar++;
            }
        }
        return lugar;
    }

    void ActualizarBattle()
    {
        //Q: cambiar de objeto
        if (Input.GetKeyDown(KeyCode.Q))
        {
            seleccionado = (seleccionado + 1) % inventario.Length;
        }

        //X: lanzarlo hacia adelante
        if (Input.GetKeyDown(KeyCode.X) && inventario[seleccionado] > 0)
        {
            LanzarObjetoJugador();
        }

        //C: dejarlo atras como trampa para la compu
        if (Input.GetKeyDown(KeyCode.C) && inventario[seleccionado] > 0)
        {
            DejarObjetoJugador();
        }

        //tiempo que le queda a la batalla (el reloj del jugador cuenta hacia arriba)
        int restante = duracionBattle - jugador.ObtenerTiempo();
        if (restante <= 0)
        {
            restante = 0;
            rankingScript.tituloBattle = "¡SE ACABÓ EL TIEMPO!";
            Terminar(PuntosBattle());
            return;
        }

        string colorTiempo = "#FFFFFF";
        if (restante <= 30)
        {
            colorTiempo = "#DB41BC"; //los ultimos 30 segundos en rosa
        }

        textoInfo.SetText("<color=" + colorTiempo + ">TIEMPO " + rankingScript.FormatoTiempo(restante) + "</color>" +
                          "\nDAÑO " + impactos +
                          "\n<color=#FFD700>" + nombresObjetos[seleccionado] + " " + inventario[seleccionado] + "/" + maxPorObjeto + "</color>" +
                          "\n<size=60%>Q CAMBIAR  X LANZAR  C DEJAR</size>");
    }

    //Battle: un objeto de la compu le pego al jugador
    public void GolpeJugador(CarroCPU quien)
    {
        if (terminado || jugador.EstaInvencible())
        {
            return;
        }

        //anotar quien le pego (para la tabla de resultados)
        if (quien != null)
        {
            quien.golpesDados++;
        }

        golpes++;
        jugador.RecibirGolpe();
        soundScript.PlayClickButton();

        //cada 3 golpes se pierde un corazon
        if (golpes % golpesPorCorazon == 0)
        {
            vidas--;
            if (vidas >= 0 && vidas < corazones.Length)
            {
                corazones[vidas].SetActive(false);
            }
        }

        if (vidas <= 0)
        {
            rankingScript.tituloBattle = "¡TE QUEDASTE SIN VIDAS!";
            Terminar(PuntosBattle());
        }
        else
        {
            int faltan = golpesPorCorazon - (golpes % golpesPorCorazon);
            Aviso("<size=60%>¡AUCH! " + faltan + " PARA PERDER UN CORAZÓN</size>", 1f);
        }
    }

    //Battle: un carro de la compu lanza su objeto hacia el jugador
    public void LanzarObjetoCPU(CarroCPU cpu, Vector2 direccion)
    {
        Vector3 posicion = cpu.transform.position + (Vector3)(direccion * 0.3f);
        GameObject objeto = Instantiate(objetoArrojable, posicion, Quaternion.identity);
        objeto.GetComponent<SpriteRenderer>().sprite = cpu.spriteObjeto;
        objeto.GetComponent<ObjetoArrojable>().Lanzar(direccion, this, false);
        objeto.GetComponent<ObjetoArrojable>().dueno = cpu;
        objeto.SetActive(true);
    }

    //Battle: un carro de la compu deja su objeto atras, como trampa
    public void ColocarTrampaCPU(CarroCPU cpu)
    {
        Vector2 frente = cpu.transform.TransformDirection(cpu.frenteSprite).normalized;
        Vector3 posicion = cpu.transform.position - (Vector3)(frente * 0.35f);
        posicion.z = -0.03f;
        GameObject objeto = Instantiate(objetoArrojable, posicion, cpu.transform.rotation);
        objeto.GetComponent<SpriteRenderer>().sprite = cpu.spriteObjeto;
        objeto.GetComponent<ObjetoArrojable>().Colocar(this, false);
        objeto.GetComponent<ObjetoArrojable>().dueno = cpu;
        objeto.SetActive(true);
    }

    //Grand Prix: pone turbos, manchas de aceite y cercas en la pista
    void ColocarObstaculos()
    {
        for (int i = 0; i < puntosTurbo.Length; i++)
        {
            Colocar(powerUpVelocidad, puntosTurbo[i], i);
        }
        for (int i = 0; i < puntosAceite.Length; i++)
        {
            Colocar(manchaAceite, puntosAceite[i], i + 1);
        }
        for (int i = 0; i < puntosCerca.Length; i++)
        {
            Colocar(cercaRompible, puntosCerca[i], i);
        }
    }

    //crea una copia de la plantilla en un punto de la ruta, de un lado del carril
    void Colocar(GameObject plantilla, int punto, int numero)
    {
        Vector2 aqui = ruta.puntos[punto];
        Vector2 siguiente = ruta.puntos[(punto + 1) % ruta.puntos.Length];
        Vector2 direccion = (siguiente - aqui).normalized;
        Vector2 lado = new Vector2(-direccion.y, direccion.x);

        //uno a la izquierda, el otro a la derecha
        if (numero % 2 == 0)
        {
            lado = -lado;
        }

        Vector2 posicion = aqui + lado * separacionDelCentro;
        //girarlo para que quede alineado con la pista
        float angulo = Vector2.SignedAngle(Vector2.up, direccion);

        GameObject copia = Instantiate(plantilla, posicion, Quaternion.Euler(0, 0, angulo));
        copia.SetActive(true);
    }

    //para que otros scripts (turbo, cerca) puedan mostrar un aviso
    public void MostrarAviso(string texto, float segundos)
    {
        Aviso(texto, segundos);
    }

    //pone objetos en la pista, repartidos en los puntos de la ruta (uno de cada tipo, en orden)
    void ColocarObjetos()
    {
        int tipo = 0;
        for (int i = 4; i < ruta.puntos.Length; i += cadaCuantosPuntosObjeto)
        {
            GameObject objeto = Instantiate(objetoRecoger, ruta.puntos[i], Quaternion.identity);
            objeto.GetComponent<ObjetoRecoger>().tipo = tipo;
            objeto.GetComponent<SpriteRenderer>().sprite = spritesObjetos[tipo];
            objeto.SetActive(true);

            tipo = (tipo + 1) % spritesObjetos.Length;
        }
    }

    void LanzarObjetoJugador()
    {
        inventario[seleccionado]--;

        //sale un poco adelante del carro, hacia donde apunta
        Vector2 frente = jugador.transform.TransformDirection(jugador.frenteSprite).normalized;
        Vector3 posicion = jugador.transform.position + (Vector3)(frente * 0.35f);

        GameObject objeto = Instantiate(objetoArrojable, posicion, Quaternion.identity);
        objeto.GetComponent<SpriteRenderer>().sprite = spritesObjetos[seleccionado];
        objeto.GetComponent<ObjetoArrojable>().Lanzar(frente, this, true);
        objeto.SetActive(true);
        soundScript.PlayFlechas();
    }

    void DejarObjetoJugador()
    {
        inventario[seleccionado]--;

        //se queda un poco atras del carro
        Vector2 frente = jugador.transform.TransformDirection(jugador.frenteSprite).normalized;
        Vector3 posicion = jugador.transform.position - (Vector3)(frente * 0.35f);
        posicion.z = -0.03f;

        GameObject objeto = Instantiate(objetoArrojable, posicion, jugador.transform.rotation);
        objeto.GetComponent<SpriteRenderer>().sprite = spritesObjetos[seleccionado];
        objeto.GetComponent<ObjetoArrojable>().Colocar(this, true);
        objeto.SetActive(true);
        soundScript.PlayFlechas();
    }

    //ObjetoRecoger llama esto; regresa false si ya tienes 3 de ese objeto
    public bool RecogerObjeto(int tipo)
    {
        if (inventario[tipo] >= maxPorObjeto)
        {
            return false;
        }
        inventario[tipo]++;
        seleccionado = tipo; //queda listo para usarse
        Aviso("+1 " + nombresObjetos[tipo], 0.8f);
        soundScript.PlayFlechas();
        return true;
    }

    //un objeto del jugador le pego a un carro de la compu
    public void Impacto()
    {
        impactos++;
        Aviso("¡IMPACTO!", 0.8f);
        soundScript.PlayClickButton();
    }

    //Battle: puntos = dano + lugar + vueltas
    int PuntosBattle()
    {
        int lugar = Lugar();
        return impactos * puntosPorImpacto + (carrosCPU.Length + 1 - lugar) * puntosPorLugar + progresoJugador.vueltas * puntosPorVuelta;
    }

    void Terminar(int valor)
    {
        terminado = true;
        jugador.TerminarCarrera();
        textoCentro.SetText("");

        //los carros de la compu se detienen (las posiciones quedan congeladas)
        for (int i = 0; i < carrosCPU.Length; i++)
        {
            carrosCPU[i].puedeMoverse = false;
        }

        if (modo == 0)
        {
            rankingScript.lugarGrandPrix = Lugar();
        }
        if (modo == 2)
        {
            rankingScript.detalleBattle = "DAÑO " + impactos + "  LUGAR " + Lugar() + "°  VUELTAS " + progresoJugador.vueltas;
        }

        //en Trial vas solo, asi que no hay tabla de posiciones
        if (modo == 1)
        {
            rankingScript.TerminarPartida(valor, "");
        }
        else
        {
            rankingScript.TerminarPartida(valor, TablaResultados());
        }
    }

    //tabla de posiciones de esta partida; "{JUGADOR}" se cambia por tu nombre al guardarlo
    string TablaResultados()
    {
        //juntar a todos los carros que corrieron
        int total = 1;
        if (modo != 1)
        {
            total += carrosCPU.Length;
        }
        string[] nombres = new string[total];
        float[] avances = new float[total];
        int[] vueltas = new int[total];
        int[] dano = new int[total];
        bool[] esJugador = new bool[total];

        nombres[0] = "{JUGADOR}";
        avances[0] = progresoJugador.Avance();
        vueltas[0] = progresoJugador.vueltas;
        dano[0] = impactos;
        esJugador[0] = true;
        for (int i = 1; i < total; i++)
        {
            CarroCPU cpu = carrosCPU[i - 1];
            nombres[i] = cpu.nombre;
            avances[i] = cpu.progreso.Avance();
            vueltas[i] = cpu.progreso.vueltas;
            dano[i] = cpu.golpesDados;
            esJugador[i] = false;
        }

        //ordenar del que va mas adelante al que va mas atras (ordenamiento burbuja)
        for (int a = 0; a < total - 1; a++)
        {
            for (int b = 0; b < total - 1 - a; b++)
            {
                if (avances[b] < avances[b + 1])
                {
                    float f = avances[b]; avances[b] = avances[b + 1]; avances[b + 1] = f;
                    string n = nombres[b]; nombres[b] = nombres[b + 1]; nombres[b + 1] = n;
                    int v = vueltas[b]; vueltas[b] = vueltas[b + 1]; vueltas[b + 1] = v;
                    int d = dano[b]; dano[b] = dano[b + 1]; dano[b + 1] = d;
                    bool j = esJugador[b]; esJugador[b] = esJugador[b + 1]; esJugador[b + 1] = j;
                }
            }
        }

        //armar el texto
        string columna = "VUELTAS";
        if (modo == 2)
        {
            columna = "DAÑO";
        }
        string texto = "<size=70%><color=#BFAEEB>#<pos=10%>PILOTO<pos=62%>VUELTAS";
        if (modo == 2)
        {
            texto = "<size=70%><color=#BFAEEB>#<pos=10%>PILOTO<pos=55%>VUELTAS<pos=80%>" + columna;
        }
        texto += "</color></size>\n";

        for (int i = 0; i < total; i++)
        {
            string renglon = (i + 1) + ".<pos=10%>" + nombres[i];
            if (modo == 2)
            {
                renglon += "<pos=55%>" + vueltas[i] + "<pos=80%>" + dano[i];
            }
            else if (modo == 1)
            {
                renglon += "<pos=62%>" + vueltas[i] + "   " + rankingScript.FormatoTiempo(jugador.ObtenerTiempo());
            }
            else
            {
                renglon += "<pos=62%>" + vueltas[i];
            }

            if (esJugador[i])
            {
                renglon = "<color=#FFD700>" + renglon + "</color>";
            }
            texto += renglon + "\n";
        }
        return texto;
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

    //boton "Continuar" del panel de pausa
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
