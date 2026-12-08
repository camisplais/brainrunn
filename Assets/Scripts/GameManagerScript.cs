using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManagerScript : MonoBehaviour
{
   public SoundScript soundScript;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void ButtonPlay()
    {
        soundScript.PlayClickButton();
        Invoke(nameof(IrAlJuego), 0.5f);
    }

    void IrAlJuego()
    {
        SceneManager.LoadScene(1);
    }

    void newMode()
    {
        SceneManager.LoadScene(2);
    }

    public void ButtonNewChar()
    {
        soundScript.PlayClickButton();
        Invoke(nameof(IrAlJuego), 0.5f);
    }

    public void ButtonNewMode()
    {
        soundScript.PlayClickButton();
        Invoke(nameof(newMode), 0.5f);
    }




}