using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class RankingScript : MonoBehaviour
{
    public SoundScript soundScript;

    //panel para escribir el nombre al terminar
    public GameObject panelNombre;
    public TMP_InputField inputNombre;
    public TextMeshProUGUI textoTuTiempo;

    //panel que muestra el ranking
    public GameObject panelRanking;
    public TextMeshProUGUI textoRanking;
    public TextMeshProUGUI textoRegistro;

    //cuantos lugares tiene el ranking (como las maquinitas)
    public int lugaresRanking = 10;
    //cuantas partidas se muestran en el registro
    public int partidasEnRegistro = 4;

    //ModoJuego lo llena en Grand Prix (1 = primer lugar)
    [HideInInspector] public int lugarGrandPrix = 0;

    //cada modo guarda sus records aparte:
    //Trial = "" (asi se conservan los records que ya habia), Grand Prix = "GP_", Battle = "Battle_"
    //-1 = usar el modo elegido en el menu; 0, 1 o 2 = fijar el modo de esta escena
    public int modo = -1;
    string prefijo = "";
    string nombreModo = "TRIAL";
    bool mayorEsMejor = false; //en Battle gana el que tiene MAS impactos; en los demas, el MENOR tiempo

    int valorFinal;       //tiempo en segundos, o impactos en Battle
    int ultimoLugar = -1; //lugar que acaba de ganar el jugador (-1 = ninguno)

    //colores del juego (en formato de texto para TextMeshPro)
    string colorRosa = "#DB41BC";   //el mismo rosa del titulo "ELIGE TU PERSONAJE"
    string colorLila = "#BFAEEB";
    string colorApagado = "#6E5A8C";
    string colorOro = "#FFD700";
    string colorPlata = "#C0C0C0";
    string colorBronce = "#CD7F32";

    //Awake corre antes que el Start de los demas scripts
    private void Awake()
    {
        //al iniciar la carrera los paneles estan ocultos
        panelNombre.SetActive(false);
        panelRanking.SetActive(false);

        if (modo == -1)
        {
            modo = PlayerPrefs.GetInt("Modo", 1);
        }
        if (modo == 0)
        {
            prefijo = "GP_";
            nombreModo = "GRAND PRIX";
        }
        if (modo == 2)
        {
            prefijo = "Battle_";
            nombreModo = "BATTLE";
            mayorEsMejor = true;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    //ModoJuego llama esto cuando termina la partida
    public void TerminarPartida(int valor)
    {
        valorFinal = valor;

        //revisar si es el mejor de todos
        string titulo = "¡LLEGASTE A LA META!";
        if (modo == 0)
        {
            titulo = "¡LLEGASTE EN " + lugarGrandPrix + "° LUGAR!";
        }
        if (modo == 2)
        {
            titulo = "¡SE ACABO EL TIEMPO!";
        }
        if (EsMejor(valorFinal, MejorValor()))
        {
            titulo = "¡NUEVO RECORD!";
        }

        string etiqueta = "TU TIEMPO: ";
        if (modo == 2)
        {
            etiqueta = "IMPACTOS: ";
        }

        //<color> cambia el color y <size> el tamaño de una parte del texto
        textoTuTiempo.SetText(
            "<color=" + colorRosa + "><size=120%>" + titulo + "</size></color>\n" +
            etiqueta + "<color=" + colorOro + ">" + FormatoValor(valorFinal) + "</color>\n" +
            "<size=80%><color=" + colorLila + ">ESCRIBE TU NOMBRE</color></size>");

        inputNombre.text = "";
        panelNombre.SetActive(true);

        //poner el cursor en la caja de texto para escribir directo
        inputNombre.ActivateInputField();
    }

    //boton "Guardar" del panel de nombre (tambien se llama al presionar Enter)
    public void GuardarNombre()
    {
        //evita que se guarde dos veces
        if (panelNombre.activeSelf == false)
        {
            return;
        }

        soundScript.PlayClickButton();

        string nombre = inputNombre.text.ToUpper();
        if (nombre == "")
        {
            nombre = "???";
        }

        GuardarEnRegistro(nombre);
        GuardarEnRanking(nombre);

        panelNombre.SetActive(false);
        MostrarRanking();
    }

    //true si "nuevo" es mejor que "guardado" (-1 = lugar vacio, cualquier valor es mejor)
    bool EsMejor(int nuevo, int guardado)
    {
        if (guardado == -1)
        {
            return true;
        }
        if (mayorEsMejor)
        {
            return nuevo > guardado;
        }
        return nuevo < guardado;
    }

    //el mejor valor guardado de este modo (-1 si no hay)
    public int MejorValor()
    {
        return PlayerPrefs.GetInt(prefijo + "RankTiempo0", -1);
    }

    //tiempo como 1:15, o impactos como numero en Battle
    public string FormatoValor(int valor)
    {
        if (mayorEsMejor)
        {
            return "" + valor;
        }
        return FormatoTiempo(valor);
    }

    //guarda TODAS las partidas jugadas, una detras de otra
    void GuardarEnRegistro(string nombre)
    {
        int total = PlayerPrefs.GetInt(prefijo + "TotalPartidas", 0);

        PlayerPrefs.SetString(prefijo + "Partida" + total + "_Nombre", nombre);
        PlayerPrefs.SetString(prefijo + "Partida" + total + "_Personaje", PlayerPrefs.GetString("Player", ""));
        PlayerPrefs.SetInt(prefijo + "Partida" + total + "_Tiempo", valorFinal);
        PlayerPrefs.SetString(prefijo + "Partida" + total + "_Fecha", System.DateTime.Now.ToString("dd/MM/yyyy HH:mm"));

        PlayerPrefs.SetInt(prefijo + "TotalPartidas", total + 1);
        PlayerPrefs.Save();
    }

    //guarda solo los mejores (en "RankTiempo" se guarda el tiempo, o los impactos en Battle)
    void GuardarEnRanking(string nombre)
    {
        //buscar en que lugar queda el valor nuevo
        int lugar = -1;
        for (int i = 0; i < lugaresRanking; i++)
        {
            int guardado = PlayerPrefs.GetInt(prefijo + "RankTiempo" + i, -1);
            if (EsMejor(valorFinal, guardado))
            {
                lugar = i;
                break;
            }
        }

        ultimoLugar = lugar;

        //si no quedo en ningun lugar, no se guarda en el ranking
        if (lugar == -1)
        {
            return;
        }

        //recorrer hacia abajo los que estan despues de ese lugar
        for (int i = lugaresRanking - 1; i > lugar; i--)
        {
            PlayerPrefs.SetString(prefijo + "RankNombre" + i, PlayerPrefs.GetString(prefijo + "RankNombre" + (i - 1), ""));
            PlayerPrefs.SetString(prefijo + "RankPersonaje" + i, PlayerPrefs.GetString(prefijo + "RankPersonaje" + (i - 1), ""));
            PlayerPrefs.SetInt(prefijo + "RankTiempo" + i, PlayerPrefs.GetInt(prefijo + "RankTiempo" + (i - 1), -1));
        }

        //poner el valor nuevo en su lugar
        PlayerPrefs.SetString(prefijo + "RankNombre" + lugar, nombre);
        PlayerPrefs.SetString(prefijo + "RankPersonaje" + lugar, PlayerPrefs.GetString("Player", ""));
        PlayerPrefs.SetInt(prefijo + "RankTiempo" + lugar, valorFinal);
        PlayerPrefs.Save();
    }

    public void MostrarRanking()
    {
        string columna = "TIEMPO";
        if (mayorEsMejor)
        {
            columna = "IMPACTOS";
        }

        //<align=center> centra el titulo
        //<pos=10%> mueve el texto a esa parte del renglon, asi las columnas quedan alineadas
        string texto = "<align=center><size=150%><color=" + colorRosa + ">RECORDS</color></size>\n" +
                       "<size=70%><color=" + colorLila + ">MODO " + nombreModo + "</color></size></align>\n\n";

        texto += "<size=70%><color=" + colorLila + ">#<pos=10%>NOMBRE<pos=48%>" + columna + "<pos=68%>PERSONAJE</color></size>\n";

        for (int i = 0; i < lugaresRanking; i++)
        {
            int valor = PlayerPrefs.GetInt(prefijo + "RankTiempo" + i, -1);

            if (valor == -1)
            {
                //lugar vacio
                texto += "<color=" + colorApagado + ">" + (i + 1) + ".<pos=10%>---</color>\n";
            }
            else
            {
                string nombre = PlayerPrefs.GetString(prefijo + "RankNombre" + i, "");
                string personaje = PlayerPrefs.GetString(prefijo + "RankPersonaje" + i, "").ToUpper();

                //color segun el lugar: oro, plata, bronce y blanco
                string color = "#FFFFFF";
                if (i == 0)
                {
                    color = colorOro;
                }
                if (i == 1)
                {
                    color = colorPlata;
                }
                if (i == 2)
                {
                    color = colorBronce;
                }

                string renglon = "<color=" + color + ">" + (i + 1) + ".<pos=10%>" + nombre +
                                 "<pos=48%>" + FormatoValor(valor) +
                                 "<pos=68%><size=60%>" + personaje + "</size></color>";

                //<mark> resalta el renglon del jugador que acaba de guardar
                if (i == ultimoLugar)
                {
                    renglon = "<mark=" + colorRosa + "66>" + renglon + "</mark>";
                }

                texto += renglon + "\n";
            }
        }
        textoRanking.SetText(texto);

        //armar el texto del registro (las ultimas partidas, de la mas nueva a la mas vieja)
        if (textoRegistro != null)
        {
            int total = PlayerPrefs.GetInt(prefijo + "TotalPartidas", 0);
            string registro = "<color=" + colorRosa + ">ULTIMAS PARTIDAS</color>  (" + total + " jugadas)\n";
            for (int i = total - 1; i >= 0 && i >= total - partidasEnRegistro; i--)
            {
                registro += PlayerPrefs.GetString(prefijo + "Partida" + i + "_Fecha", "") +
                            "<pos=32%>" + PlayerPrefs.GetString(prefijo + "Partida" + i + "_Nombre", "") +
                            "<pos=60%>" + FormatoValor(PlayerPrefs.GetInt(prefijo + "Partida" + i + "_Tiempo", 0)) + "\n";
            }
            textoRegistro.SetText(registro);
        }

        panelRanking.SetActive(true);
    }

    //convierte segundos a minutos:segundos, por ejemplo 75 -> "1:15"
    string FormatoTiempo(int segundosTotales)
    {
        int minutos = segundosTotales / 60;
        int segundos = segundosTotales % 60;
        return minutos + ":" + segundos.ToString("00");
    }

    //boton "Jugar"
    public void JugarOtraVez()
    {
        soundScript.PlayClickButton();
        Invoke(nameof(ReiniciarEscena), 0.5f);
    }

    void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    //boton "Menu"
    public void IrAlMenu()
    {
        soundScript.PlayClickButton();
        Invoke(nameof(CargarMenu), 0.5f);
    }

    void CargarMenu()
    {
        SceneManager.LoadScene(0);
    }
}
