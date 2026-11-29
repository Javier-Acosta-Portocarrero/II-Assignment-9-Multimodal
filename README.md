# Interfaces inteligentes - Práctica 9 - Interfaces Multimodales

Autor: Javier Acosta Portocarrero

En esta práctica he trabajado con los componentes de entrada de Unity para utilizar el micrófono y la cámara del ordenador. Para ello, he reutilizado la escena de los guerreros de una práctica anterior, modificando algunos de los scripts e incorporando nuevos elementos a la escena para reproducir sonidos, mostrar las imágenes captadas por la cámara y guardar fotogramas.

## Ejercicio 1

En este primer ejercicio reutilicé la escena de los guerreros y los scripts `FirstExerciseCubeMovement`, `FirstExerciseCylinderNotifier` y `FirstExerciseSphereObserver` de una práctica anterior, en la que había utilizado eventos y delegados para implementar el patrón observador.

Cuando el personaje controlado por el jugador colisiona con el cilindro, el script `FirstExerciseCylinderNotifier` lanza el evento `OnCubeCollision` mediante un delegado. Los guerreros están suscritos a este evento desde el script `FirstExerciseSphereObserver` y, al recibirlo, comienzan a desplazarse hacia su objetivo correspondiente en función de su etiqueta. De esta manera, se mantiene separada la lógica del objeto que notifica la colisión de la de los guerreros que reaccionan a ella.

Para incorporar los sonidos, añadí un componente `AudioSource` a los guerreros y le asigné uno de los clips de audio proporcionados para la práctica. Modifiqué el script `FirstExerciseSphereObserver` para recuperar dicho componente y reproducir el sonido mediante `AudioSource.Play()` cuando un guerrero colisiona con otro objeto, utilizando el método `OnCollisionEnter()`.

## Ejercicio 2

En este ejercicio incorporé a la escena una pantalla y un elemento encargado de reproducir el sonido captado por el micrófono del ordenador.

Para implementar esta funcionalidad creé el script `Recorder`, en el que recupero el componente `AudioSource` y los micrófonos disponibles mediante `Microphone.devices`. Realicé esta comprobación porque en mi ordenador aparecen varios dispositivos de entrada, pero uno de ellos no funciona correctamente.

Utilicé la función `Microphone.Start()` para iniciar la captación de audio al comenzar la ejecución de la escena, generando un `AudioClip` de 10 segundos en bucle y con una frecuencia de muestreo de 44100 Hz. Este clip se asigna al `AudioSource` para poder reproducirlo posteriormente.

Al pulsar la tecla **R** se reproduce el sonido captado por el micrófono, mientras que al pulsar la tecla **S** se llama a `Microphone.End(null)` para detener la captación del dispositivo predeterminado.

## Ejercicio 3

Para mostrar en la pantalla de la escena las imágenes captadas por la cámara del ordenador creé el script `TV`.

En este script recupero el material de la pantalla a través de su componente `Renderer` y utilizo la clase `WebCamTexture` para obtener las imágenes de la cámara.

Al pulsar la tecla **S**, asigno la textura de la cámara a la propiedad `mainTexture` del material de la pantalla e inicio la captura de vídeo mediante `Play()`. Al pulsar la tecla **P**, se detiene la captura utilizando `Stop()`.

También añadí el método `OnDestroy()` para liberar la cámara al finalizar la ejecución si esta sigue capturando imágenes.

## Ejercicio 4

Antes de inicializar la cámara, recupero los dispositivos disponibles mediante `WebCamTexture.devices`. Si no se encuentra ninguna cámara, se muestra un mensaje de error en la consola y no se inicializa la textura.

En caso de que existan cámaras disponibles, se muestra el nombre de cada una de ellas en la consola mediante `Debug.Log()` y se selecciona la primera para crear el objeto `WebCamTexture`.

## Ejercicio 5

Por último, añadí al script `TV` la posibilidad de capturar fotogramas aislados de la cámara al pulsar la tecla **X**.

Para ello, compruebo previamente que la cámara esté capturando imágenes y que la textura se haya inicializado correctamente. A continuación, creo un objeto `Texture2D` con las dimensiones de la imagen captada, copio sus píxeles mediante `GetPixels()` y `SetPixels()` y aplico los cambios mediante `Apply()`.

Finalmente, utilizo `EncodeToPNG()` y `System.IO.File.WriteAllBytes()` para guardar la imagen en formato PNG dentro del directorio `Capturas`, que se crea automáticamente si no existe. También utilizo un contador para asignar un nombre diferente a cada captura y evitar que se sobrescriban las imágenes anteriores durante la misma ejecución.

## Controles

| Tecla | Acción |
| --- | --- |
| WASD o flechas de dirección | Desplazamiento del personaje |
| R | Reproducir el sonido del micrófono |
| S | Iniciar la cámara y detener la captación del micrófono predeterminado |
| P | Detener la captura de vídeo |
| X | Capturar y guardar un fotograma |

## Resultados de la práctica

Durante la sesión de prácticas pude comprobar el funcionamiento de la cámara utilizando una webcam que nos proporcionaron en el laboratorio. En la siguiente captura se puede observar la imagen de la cámara reproduciéndose en la pantalla de la escena, así como el mensaje de la consola que indica que se ha guardado correctamente un fotograma.

![Funcionamiento de la cámara](./media/captura-cámara-y-micrófono.png)

Como en casa no dispongo de una webcam, no he podido mostrar el funcionamiento de la cámara en el vídeo de la entrega, por lo que he incluido la captura realizada durante la sesión de prácticas. En el vídeo se puede comprobar el funcionamiento de los eventos que provocan el desplazamiento de los guerreros, la reproducción de sus sonidos al colisionar y la reproducción del audio captado por el micrófono.

[Vídeo de ejecución de la práctica](./media/video-multimodal-sin-cámara.mp4)