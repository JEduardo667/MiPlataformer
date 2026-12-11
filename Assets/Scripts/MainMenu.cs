using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Ajustes de transicion")]
    [SerializeField] CanvasGroup panelTransicion;
    [SerializeField] float tiempoTransicion = 1f;
    [SerializeField] string escenaJuego = "SampleScene";

    bool transicionActiva;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (panelTransicion != null)
        {
            panelTransicion.alpha = 0f;
            panelTransicion.blocksRaycasts = false;
        }
    }

    public void Jugar()
    {
        IniciarTransicion(escenaJuego);
    }

    public void Continuar()
    {
        IniciarTransicion(escenaJuego);
    }

    public void Salir()
    {
        if (transicionActiva) return;
        transicionActiva = true;

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                Application.Quit();
        #endif
    }

    void IniciarTransicion(string nombreEscena)
    {
        if (transicionActiva) return;
        transicionActiva = true;
        Time.timeScale = 1f;

        if (panelTransicion != null)
        {
            StartCoroutine(RutinaTransicion(nombreEscena));
        }
        else
        {
            SceneManager.LoadScene(nombreEscena);
        }
    }

    IEnumerator RutinaTransicion(string nombreEscena)
    {
        float tiempoPasado = 0f;
        panelTransicion.blocksRaycasts = true;

        while (tiempoPasado < tiempoTransicion)
        {
            tiempoPasado += Time.unscaledDeltaTime;
            panelTransicion.alpha = Mathf.Lerp(0f, 1f, tiempoPasado / tiempoTransicion);
            yield return null;
        }

        panelTransicion.alpha = 1f;
        SceneManager.LoadScene(nombreEscena);
    }
}
