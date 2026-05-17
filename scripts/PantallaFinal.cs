using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PantallaFinal : MonoBehaviour
{
    [Header("UI Textos")]
    [SerializeField] private TextMeshProUGUI tituloText;
    [SerializeField] private TextMeshProUGUI descripcionText;
    [SerializeField] private TextMeshProUGUI estadisticasCifras; 

    [Header("Modelos de Personaje")]
    [SerializeField] private GameObject personajeVictoria;
    [SerializeField] private GameObject personajeDerrota;

    [Header("Audios")]
    [SerializeField] private AudioClip musicaVictoria;
    [SerializeField] private AudioClip musicaDerrota;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();


        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarResultados();
    }

    void MostrarResultados()
    {
        if (personajeVictoria != null) personajeVictoria.SetActive(false);
        if (personajeDerrota != null) personajeDerrota.SetActive(false);

        if (!DatosEstadisticas.datosDisponibles)
        {
            tituloText.text = "ERROR DE SISTEMA";
            descripcionText.text = "La base de datos de la misión está corrupta.";
            return;
        }

        if (DatosEstadisticas.ganoPartida)
        {
            ConfigurarVictoria();
        }
        else
        {
            ConfigurarDerrota();
        }
    }

    private void ConfigurarVictoria()
    {
        tituloText.text = "¡EL DESPERTAR DE LA TIERRA!";
        tituloText.color = new Color(0.2f, 0.8f, 0.2f); 


        descripcionText.text = "¡Lo lograste, Clovis! Tu valor ha purificado el aire y la tierra. " +
                               "Las tres zonas críticas han sido restauradas y el equilibrio natural comienza a sanar. " +
                               "El rugido de los jaguares y el canto de las aves regresan a un hogar que creíamos perdido.";

        estadisticasCifras.text = $"<b>IMPACTO POSITIVO:</b>\n" +
                                  $"● {DatosEstadisticas.porcentajeFinal}% del ecosistema recuperado.\n" +
                                  $"● {DatosEstadisticas.plantasYAnimalesSalvados} especies han regresado a sus hogares.\n" +
                                  $"● {DatosEstadisticas.zonasRecuperadas} zonas forestales libres de industria.";

        if (personajeVictoria != null) personajeVictoria.SetActive(true);
        if (musicaVictoria != null) audioSource.PlayOneShot(musicaVictoria);
    }

    private void ConfigurarDerrota()
    {
        tituloText.text = "EL SILENCIO DEL BOSQUE";
        tituloText.color = new Color(0.8f, 0.2f, 0.2f); 

        // Narrativa fatalista basada en la contaminación industrial
        descripcionText.text = "La toxicidad fue superior a tu voluntad. Mientras Clovis cae, " +
                               "la maquinaria industrial devora los últimos vestigios de vida verde. " +
                               "El aire se vuelve irrespirable y el lamento de la naturaleza se apaga bajo el cemento.";

        estadisticasCifras.text = $"<b>REPORTE DE DAÑOS:</b>\n" +
                                  $"● Apenas un {DatosEstadisticas.porcentajeFinal}% de resistencia.\n" +
                                  $"● {DatosEstadisticas.animalesSinHogar} especies han desaparecido para siempre.\n" +
                                  $"● La industrialización ha ganado la batalla final.";

        if (personajeDerrota != null) personajeDerrota.SetActive(true);
        if (musicaDerrota != null) audioSource.PlayOneShot(musicaDerrota);
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Pantalla de Inicio");
    }
}