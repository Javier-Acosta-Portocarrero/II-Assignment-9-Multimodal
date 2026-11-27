using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TV : MonoBehaviour
{
    //Declaración de variables: Material, WebCamTexture y String para almacenar el path del directorio donde almacenar las imágenes.
    private Material tvMaterial;
   
    int captureCounter = 1;


    // Start is called before the first frame update
    void Start()
    {
        //Inicializar el material al que posteriormente se asignará cada imagen-frame de la cámara. Es necesario obtener el Renderer del objeto sobre el que se pinta, y acceder a su material.
        //Usar el constructor de WebCamTexture para inicializar una variable de ese tipo.
       
    }


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey("s")) {
           //Asignar a la mainTexture del material lo que capta la cámara. La captura se inicia con nombrevariable_webcamtexture.Start()
        }
        if (Input.GetKey("p")) {
          //parar la captura de video
        }
        if (Input.GetKey("x")) {
           
           //Tomar fotogramas
        }
    }
}
