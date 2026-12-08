using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ElegirPersonajeScript : MonoBehaviour
{
    public SoundScript soundScript;
    //personajes
    public GameObject canvas_menu;  
    public Animator personajeGrande;
    public RuntimeAnimatorController[] animaciones;   // una por personaje
    public string[] nombres;
    public GameObject[] carros;
    public TextMeshProUGUI textoNombre;
    int actual = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Seleccionar(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Seleccionar(int i)
    {
        actual = i;
        personajeGrande.runtimeAnimatorController = animaciones[i];
        textoNombre.text = nombres[i];
        for (int k = 0; k < carros.Length; k++)
        {
            carros[k].SetActive(k == i);
        }
    }
    public void Siguiente() 
    { 
        Seleccionar((actual + 1) % animaciones.Length); 
        soundScript.PlayFlechas();
    }
    public void Anterior()  
    { 
        Debug.Log("ANTERIOR llamado");
        Seleccionar((actual - 1 + animaciones.Length) % animaciones.Length); 
        soundScript.PlayFlechas();

    }

    public void elegirPersonaje()
    {
        PlayerPrefs.SetString("Player", nombres[actual]);
        PlayerPrefs.SetInt("PlayerIndex", actual); 
        soundScript.PlayClickButton();
        Invoke(nameof(IrAlJuego), 0.5f);
    }

    void IrAlJuego()
    {
        SceneManager.LoadScene(2);
    }
}
