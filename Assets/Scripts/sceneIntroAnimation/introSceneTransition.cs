using System.Collections;
using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;

public class CinematicaIntro : MonoBehaviour
{
    [Header("Referencias Visuales")]
    public Transform transformAstronauta;
    public Animator animadorAstronauta;
    public TextMeshProUGUI textoDialogo;
    public ParticleSystem partic; 

    [Header("Configuración de Audio")]
    public AudioSource audioEfectos;
    public AudioSource audioPasos;
    public AudioSource audioMusica;

    [Range(0f, 1f)] public float volumenMusicaTenue = 0.2f;

    [Header("Ajustes de Movimiento")]
    public float velocidadCorrer = 5f;
    public float tiempoCorriendo = 4.5f; 


    void Start()
    {
        if (textoDialogo != null) textoDialogo.text = "";
        StartCoroutine(SecuenciaCinematica());
    }

    private IEnumerator SecuenciaCinematica()
    {
        yield return new WaitForSeconds(1f);

        yield return new WaitForSeconds(5f);

        // Dialogos
        textoDialogo.text = "Yo, y mi maldita suerte";
        yield return new WaitForSeconds(2.5f); 

        textoDialogo.text = "Que es eso?, una coca de pina?";
        yield return new WaitForSeconds(3f);

        textoDialogo.text = "Quien haria esa diablura?, me cachas en la porra";
        yield return new WaitForSeconds(3f);

        textoDialogo.text = "Acabemos con esto!";
        yield return new WaitForSeconds(2f);

        textoDialogo.text = "";

        // 4. MÚSICA DE GAMEPLAY TENUE
        if (audioMusica != null)
        {
            audioMusica.volume = volumenMusicaTenue;
            audioMusica.Play();
        }

        // 5. ACTIVAR ANIMACIÓN DE CORRER
        if (animadorAstronauta != null)
        {
            animadorAstronauta.enabled = true;
            animadorAstronauta.Play("playerRun");
        }

        if (partic != null)
        {
            partic.Play();
        }

        if (audioPasos != null)
        {
            audioPasos.loop = true; // Forzamos el loop
            audioPasos.Play();
        }

        // 6. MOVER AL ASTRONAUTA FUERA DE LA CÁMARA
        float tiempoPasado = 0f;
        while (tiempoPasado < tiempoCorriendo)
        {
            tiempoPasado += Time.deltaTime;

            // Movemos el transform hacia la derecha de la pantalla
            if (transformAstronauta != null)
            {
                transformAstronauta.Translate(Vector3.right * velocidadCorrer * Time.deltaTime);
            }

            yield return null; // Esperamos al siguiente fotograma
        }

        // 7. CARGAR LA ESCENA DE GAMEPLAY
        SceneManager.LoadScene("SampleScene");
    }
}