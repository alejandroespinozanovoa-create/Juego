using UnityEngine;
using UnityEngine.SceneManagement; 
using TMPro;

public class VidaJugador : MonoBehaviour
{
    [Header("Ajustes de Salud")]
    public float vidaMaxima = 100f;
    public float vidaActual;

    [Header("Ajustes de Energía")]
    public float energiaMaxima = 100f;
    public float energiaActual;

    [Header("Interfaz de Usuario")]
    public TextMeshProUGUI textoVidaUI;
    public TextMeshProUGUI textoEnergiaUI; 

    [Header("Efectos de Sonido")]
    [SerializeField] private AudioClip sonidoHerido;
    [SerializeField] private AudioClip sonidoMuerte;
    private AudioSource audioSource;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        vidaActual = vidaMaxima;
        energiaActual = energiaMaxima;
        ActualizarInterfaz();
    }

    public void RecibirDano(float cantidadDano)
    {
        if (vidaActual <= 0) return;

        vidaActual -= cantidadDano;
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima);
        ActualizarInterfaz();

        if (vidaActual <= 0) 
        {
            MuerteInstantanea();
        }

        else if (cantidadDano > 1f) 
        {
            ReproducirSonido(sonidoHerido);
        }
    }
    public void Curar(float cantidadCura)
    {
        vidaActual += cantidadCura;
        
        vidaActual = Mathf.Clamp(vidaActual, 0, vidaMaxima); 
        ActualizarInterfaz();
    }

    public bool IntentarGastarEnergia(float cantidadRequerida)
    {
        if (energiaActual >= cantidadRequerida)
        {
            energiaActual -= cantidadRequerida;
            ActualizarInterfaz();
            return true; 
        }
        return false; 
    }

    public bool IntentarGastoMaximo()
    {
        if (energiaActual >= energiaMaxima)
        {
            energiaActual = 0f; 
            ActualizarInterfaz();
            return true; 
        }
        return false; 
    }

    public void RecargarEnergia(float cantidad)
    {
        energiaActual += cantidad;
        energiaActual = Mathf.Clamp(energiaActual, 0, energiaMaxima);
        ActualizarInterfaz();
    }

    public void MuerteInstantanea()
    {
        if (IsInvoking("IrAMenuDerrota")) return; 

        vidaActual = 0;
        ActualizarInterfaz();


        PlayerMovimiento mov = GetComponent<PlayerMovimiento>();
        if(mov != null) mov.enabled = false;


        Invoke("IrAMenuDerrota", 1.5f);
    }

    private void IrAMenuDerrota()
    {

        GameManager.Instance.TerminarJuego(false); 
    }

    private void ReproducirSonido(AudioClip clip)
    {
        if (clip != null && audioSource != null) audioSource.PlayOneShot(clip);
    }

    private void CargarMenuInicio()
    {

        SceneManager.LoadScene(0);
    }

    void ActualizarInterfaz()
    {
        if (textoVidaUI != null) textoVidaUI.text = Mathf.RoundToInt(vidaActual).ToString(); 
        if (textoEnergiaUI != null) textoEnergiaUI.text = Mathf.RoundToInt(energiaActual).ToString();
    }
}