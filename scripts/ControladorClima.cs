using UnityEngine;
using DigitalRuby.RainMaker;
using TMPro; // Necesario para el texto

public class ControladorClima : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RainScript rainScript; 
    [SerializeField] private VidaJugador vidaJugador;
    [SerializeField] private LayerMask capaRefugio;
    [SerializeField] private TextMeshProUGUI textoAlertaLluvia;

    [Header("Configuración de Daño Base")]
    public float danoBase = 8f;
    [Range(0, 1)] public float intensidadBase = 0.3f;

    [Header("Intervalos de Tiempo Base")]
    public float tiempoSecoMin = 20f;
    public float tiempoSecoMax = 40f;
    public float tiempoLluvia = 15f;
    public float tiempoAvisoPrevia = 10f;

    private bool estaLloviendo = false;
    private float tiempoParaCambiar;
    private float danoActual;
    private float intensidadActual;

    void Start()
    {
        CalcularSiguienteEstado();
        if (rainScript != null) rainScript.RainIntensity = 0;
        if (textoAlertaLluvia != null) textoAlertaLluvia.gameObject.SetActive(false);
    }

    void Update()
    {
        ManejarCicloDeTiempo();
        if (estaLloviendo) AplicarDanoPorLluvia();
    }

    void ManejarCicloDeTiempo()
    {
        tiempoParaCambiar -= Time.deltaTime;


        if (!estaLloviendo && tiempoParaCambiar <= tiempoAvisoPrevia)
        {
            if (textoAlertaLluvia != null)
            {
                textoAlertaLluvia.gameObject.SetActive(true);
                textoAlertaLluvia.text = $"¡ALERTA! Lluvia ácida en: {Mathf.CeilToInt(tiempoParaCambiar)}s";

                textoAlertaLluvia.color = Color.Lerp(Color.white, Color.red, Mathf.PingPong(Time.time * 2, 1));
            }
        }

        if (tiempoParaCambiar <= 0)
        {
            estaLloviendo = !estaLloviendo;
            
            if (estaLloviendo)
            {
                if (textoAlertaLluvia != null)
                {
                    textoAlertaLluvia.text = "¡LLUVIA ÁCIDA ACTIVA! Busca refugio";
                    Invoke("DesactivarTexto", 3f); 
                }

                ActualizarDificultad();
                if (rainScript != null) rainScript.RainIntensity = intensidadActual;
                tiempoParaCambiar = tiempoLluvia;
            }
            else
            {
                if (rainScript != null) rainScript.RainIntensity = 0;
                CalcularSiguienteEstado();
                DesactivarTexto();
            }
        }
    }

    void DesactivarTexto()
    {
        if (textoAlertaLluvia != null) textoAlertaLluvia.gameObject.SetActive(false);
    }

    
    void ActualizarDificultad()
    {
        int cristales = GameManager.Instance != null ? GameManager.Instance.cristalesRecogidos : 0;
        danoActual = danoBase + (cristales * 2.5f);
        intensidadActual = Mathf.Clamp(intensidadBase + (cristales * 0.15f), 0, 1f);
    }

    void AplicarDanoPorLluvia()
    {
        Vector3 origenRayo = vidaJugador.transform.position + Vector3.up * 1.5f;
        bool bajoTecho = Physics.Raycast(origenRayo, Vector3.up, 30f, capaRefugio);
        if (!bajoTecho) vidaJugador.RecibirDano(danoActual * Time.deltaTime);
    }

    void CalcularSiguienteEstado()
    {
        int cristales = GameManager.Instance != null ? GameManager.Instance.cristalesRecogidos : 0;
        float minReducido = Mathf.Max(5f, tiempoSecoMin - (cristales * 3f));
        float maxReducido = Mathf.Max(10f, tiempoSecoMax - (cristales * 4f));
        tiempoParaCambiar = Random.Range(minReducido, maxReducido);
    }
}