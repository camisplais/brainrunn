using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public List<AudioClip> audioClips;

    public AudioSource flechas;
    public AudioSource click_boton;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void PlayFlechas()
    {
        click_boton.PlayOneShot(audioClips[0]);
    }

    public void PlayClickButton()
    {
        flechas.PlayOneShot(audioClips[1]);
    }

}
