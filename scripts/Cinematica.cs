using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class Cinematica : MonoBehaviour
{
    public enum TipoTransicion { FadeSuave, CorteBrusco, FadeLento, Flash }

    [System.Serializable]
    public class Diapositiva
    {
        [Header("Contenido")]
        public Sprite imagen;
        [TextArea(3, 6)]
        public string dialogo;
        public AudioClip audio;
        
        [Header("Configuración")]
        public float duracion = 6f;
        public TipoTransicion transicionSalida = TipoTransicion.FadeSuave;
    }

    [Header("Elementos UI y Audio")]
    public Diapositiva[] diapositivas;
    public Image imagenDisplay;
    public TextMeshProUGUI textoDisplay;
    public Image panelFade;
    public AudioSource audioSource;

    [Header("Configuración de Escena")]
    public string nombreEscenaSiguiente = "Juego";

    private bool saltando = false; // Para evitar llamar el salto dos veces

    private void Start()
    {
        panelFade.color = Color.black;
        StartCoroutine(ReproducirCinematica());
    }

    private void Update()
    {
        // Cualquier tecla salta la cinemática
        if (!saltando && Input.anyKeyDown)
        {
            saltando = true;
            StopAllCoroutines();
            StartCoroutine(SaltarCinematica());
        }
    }

    private IEnumerator SaltarCinematica()
    {
        if (audioSource != null) audioSource.Stop();

        // Fade rápido a negro y carga la siguiente escena
        panelFade.color = Color.black;
        yield return StartCoroutine(Fade(0f, 1f, 0.3f));
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private IEnumerator ReproducirCinematica()
    {
        for (int i = 0; i < diapositivas.Length; i++)
        {
            var slide = diapositivas[i];

            imagenDisplay.sprite = slide.imagen;
            textoDisplay.text = slide.dialogo;

            if (slide.audio != null && audioSource != null)
            {
                audioSource.clip = slide.audio;
                audioSource.Play();
            }

            if (i == 0 || diapositivas[i - 1].transicionSalida == TipoTransicion.FadeSuave || diapositivas[i - 1].transicionSalida == TipoTransicion.FadeLento)
            {
                panelFade.color = Color.black;
                yield return StartCoroutine(Fade(1f, 0f, 0.8f));
            }
            else if (i > 0 && diapositivas[i - 1].transicionSalida == TipoTransicion.Flash)
            {
                panelFade.color = Color.white;
                yield return StartCoroutine(Fade(1f, 0f, 0.5f));
            }

            yield return new WaitForSeconds(slide.duracion);

            switch (slide.transicionSalida)
            {
                case TipoTransicion.FadeSuave:
                    panelFade.color = Color.black;
                    yield return StartCoroutine(Fade(0f, 1f, 0.8f));
                    break;
                case TipoTransicion.FadeLento:
                    panelFade.color = Color.black;
                    yield return StartCoroutine(Fade(0f, 1f, 2f));
                    break;
                case TipoTransicion.Flash:
                    panelFade.color = Color.white;
                    yield return StartCoroutine(Fade(0f, 1f, 0.1f));
                    break;
                case TipoTransicion.CorteBrusco:
                    break;
            }
        }

        panelFade.color = Color.black;
        yield return StartCoroutine(Fade(0f, 1f, 1f));
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    private IEnumerator Fade(float desde, float hasta, float tiempo)
    {
        float t = 0f;
        Color c = panelFade.color;
        while (t < tiempo)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(desde, hasta, t / tiempo);
            panelFade.color = c;
            yield return null;
        }
    }
}