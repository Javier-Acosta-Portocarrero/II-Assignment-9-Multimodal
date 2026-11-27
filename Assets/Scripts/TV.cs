using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class TV : MonoBehaviour
{
    // Declaración de variables: Material, WebCamTexture y String para almacenar el path del directorio donde almacenar las imágenes.
    private Material tvMaterial;
    private WebCamTexture webcamTexture;
    private string savePath = "Capturas/";
    int captureCounter = 1;

    // Start is called before the first frame update
    void Start()
    {
        // Inicializar el material al que posteriormente se asignará cada imagen-frame de la cámara.
        // Es necesario obtener el Renderer del objeto sobre el que se pinta, y acceder a su material.
        tvMaterial = GetComponent<Renderer>().material;

        // Recuperar los dispositivos disponibles.
        WebCamDevice[] devices = WebCamTexture.devices;

        if (devices.Length == 0)
        {
            Debug.LogError("No se han encontrado cámaras disponibles.");
            return;
        }

        // Mostrar el nombre de las cámaras disponibles.
        foreach (WebCamDevice device in devices)
        {
            Debug.Log("Cámara disponible: " + device.name);
        }

        // Inicializar WebCamTexture utilizando la primera cámara disponible.
        webcamTexture = new WebCamTexture(devices[0].name);

        // Crear el directorio donde se almacenarán las capturas.
        if (!Directory.Exists(savePath))
        {
            Directory.CreateDirectory(savePath);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (webcamTexture == null)
            return;

        if (Input.GetKeyDown("s"))
        {
            // Asignar a la mainTexture del material lo que capta la cámara.
            tvMaterial.mainTexture = webcamTexture;

            // Iniciar la captura de vídeo.
            webcamTexture.Play();
        }

        if (Input.GetKeyDown("p"))
        {
            // Parar la captura de vídeo.
            webcamTexture.Stop();
        }

        if (Input.GetKeyDown("x"))
        {
            // Tomar fotogramas.
            if (webcamTexture.isPlaying && webcamTexture.width > 16)
            {
                Texture2D snapshot = new Texture2D(webcamTexture.width, webcamTexture.height);

                snapshot.SetPixels(webcamTexture.GetPixels());
                snapshot.Apply();

                System.IO.File.WriteAllBytes(savePath + captureCounter.ToString() + ".png", snapshot.EncodeToPNG());

                Debug.Log("Imagen guardada: " + savePath + captureCounter.ToString() + ".png");

                captureCounter++;
            }
            else
            {
                Debug.LogWarning("La cámara no está capturando imágenes.");
            }
        }
    }

    private void OnDestroy()
    {
        // Liberar la cámara al destruir el objeto.
        if (webcamTexture != null && webcamTexture.isPlaying)
        {
            webcamTexture.Stop();
        }
    }
}