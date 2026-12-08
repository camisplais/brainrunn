using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class ElegirModoScript : MonoBehaviour
{
    public SoundScript soundScript;
    public GameObject canvas_modo;  
    public GameObject[] tarjetasModo; 
    int modoActual = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SeleccionarModo(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SeleccionarModo(int i)
    {
        modoActual = i;
        for (int k = 0; k < tarjetasModo.Length; k++)
        {
            Color c = (k == i) ? Color.white : Color.gray;
            foreach (Graphic g in tarjetasModo[k].GetComponentsInChildren<Graphic>())
                g.color = c;
        }
    }
    public void SiguienteModo()
    { 
        SeleccionarModo((modoActual + 1) % tarjetasModo.Length); 
        soundScript.PlayFlechas();
    }
    public void AnteriorModo() 
    {
        SeleccionarModo((modoActual - 1 + tarjetasModo.Length) % tarjetasModo.Length); 
        soundScript.PlayFlechas();
    }
    public void elegirModo()
    {
        PlayerPrefs.SetInt("Modo", modoActual);
        soundScript.PlayClickButton();

        //0 = Grand Prix, 1 = Trial, 2 = Battle
        //por ahora solo Battle carga su escena desde aqui
        if (modoActual == 2)
        {
            Invoke(nameof(IrABattle), 0.5f);
        }
    }

    void IrABattle()
    {
        SceneManager.LoadScene("ModoBattle");
    }

    void IrATrial()
    {
        SceneManager.LoadScene("ModoTrial");
    }

    //boton "Records": abre la escena del modo seleccionado solo para ver su ranking
    public void verRecords()
    {
        soundScript.PlayClickButton();
        PlayerPrefs.SetInt("Modo", modoActual);

        if (modoActual == 2)
        {
            PlayerPrefs.SetInt("SoloVerRanking", 1);
            Invoke(nameof(IrABattle), 0.5f);
        }
        else if (modoActual == 1)
        {
            PlayerPrefs.SetInt("SoloVerRanking", 1);
            Invoke(nameof(IrATrial), 0.5f);
        }
        else
        {
            //Grand Prix todavia no tiene escena
            Debug.Log("Grand Prix todavia no tiene escena para mostrar sus records");
        }
    }

}
