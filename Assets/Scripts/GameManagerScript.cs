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



}