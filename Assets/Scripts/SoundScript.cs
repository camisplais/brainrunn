using System.Collections.Generic;
using UnityEngine;

public class SoundScript : MonoBehaviour
{
    public List<AudioClip> audioClips;

    public AudioSource flechas;
    public AudioSource click_boton;
    public AudioSource carro_avanzando;
    public AudioSource powerup;
    public AudioSource charco_aceite;
    public AudioSource crash;
    public AudioSource recoger_bomba;
    public AudioSource lanzar_objeto;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
           if (carro_avanzando != null && audioClips.Count > 2)
            {
                carro_avanzando.clip = audioClips[2];
                carro_avanzando.loop = true;
            }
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

    public void PlayCarroAvanzando()
    {
        if (carro_avanzando != null && carro_avanzando.clip != null && !carro_avanzando.isPlaying)
        {
            carro_avanzando.Play();
        }
    }

    public void StopCarroAvanzando()
    {
        if (carro_avanzando != null && carro_avanzando.isPlaying)
        {
            carro_avanzando.Stop();
        }
    }
    public void PlayPowerup()
    {
        powerup.PlayOneShot(audioClips[3]);
    }

    public void PlayCharcoAceite()
    {
        charco_aceite.PlayOneShot(audioClips[4]);
    }

    public void PlayCrash()
    {
        crash.PlayOneShot(audioClips[5]);
    }

    public void PlayRecogerBomba()
    {
        recoger_bomba.PlayOneShot(audioClips[6]);
    }

    public void PlayLanzarObjeto()
    {
        lanzar_objeto.PlayOneShot(audioClips[7]);
    }

}
