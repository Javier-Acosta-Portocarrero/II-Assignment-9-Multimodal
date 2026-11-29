using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Recorder : MonoBehaviour
{
   private AudioSource audioSource;


    // Start is called before the first frame update
    void Start()
    {
        // Obtener todos los micrófonos conectados, pues en mi ordenador hay uno no funcional
        string[] microfonos = Microphone.devices;
        audioSource = GetComponent<AudioSource>();
        if (microfonos.Length > 1)
        {
            audioSource.clip = Microphone.Start(microfonos[0], true, 10, 44100);  // El otro no me funciona
        } 
        else 
        {
            audioSource.clip = Microphone.Start(null, true, 10, 44100);
        }
    }


    // Update is called once per frame
    void Update()
    {
        //En cada frame verificar si se ha pulsado la tecla para iniciar la recogida de audio desde el micrófono.
        if(Input.GetKeyDown(KeyCode.R)){
            Debug.Log("Reproduciendo sonido del micrófono.");
            audioSource.Play();
        }
        //En cada frame verificar si el usuario ha decidido parar el micrófono
        if (Input.GetKeyDown(KeyCode.S)) {
            Microphone.End(null);
        }
    }
}
