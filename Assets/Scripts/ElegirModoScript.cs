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
    }

}
