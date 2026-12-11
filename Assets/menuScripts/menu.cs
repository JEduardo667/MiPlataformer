using UnityEngine;
using TMPro; // Necesario para modificar TextMeshPro

public class EfectoMinecraft : MonoBehaviour
{
    [Header("Referencias")]
    public TextMeshProUGUI textoSplash;

    [Header("Textos Aleatorios")]
    public string[] frases = {
        "Cuidado con la silla!",
        "100% libre de bugs!, o no?",
        "¿Dónde dejé mi nave?",
        "Mejor que un set de aniversario!",
        "Cargando polígonos!..."
    };
    public float tiempoEntreCambios = 20f;
    private float temporizador;

    [Header("Efecto de profundidad")]
    public float velocidadLatido = 5f;   // Qué tan rapido palpita
    public float amplitudLatido = 0.1f;  // Qué tanto crece y se encoge

    private Vector3 escalaInicial;

    void Start()
    {
        escalaInicial = transform.localScale;
        CambiarFrase();
        temporizador = tiempoEntreCambios;
    }

    void Update()
    {
        // Efecto de profundidad
        float variacion = Mathf.Sin(Time.time * velocidadLatido) * amplitudLatido;

        transform.localScale = escalaInicial + new Vector3(variacion, variacion, variacion);
        temporizador -= Time.deltaTime;

        if (temporizador <= 0f)
        {
            CambiarFrase();
            temporizador = tiempoEntreCambios; 
        }
    }

    private void CambiarFrase()
    {
        if (frases.Length > 0 && textoSplash != null)
        {
            int indiceAleatorio = Random.Range(0, frases.Length);
            textoSplash.text = frases[indiceAleatorio];
        }
    }
}