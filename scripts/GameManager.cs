using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public static class DatosEstadisticas
{
    public static bool datosDisponibles = false;
    public static bool ganoPartida = false;
    public static float porcentajeFinal = 0f;
    public static int zonasRecuperadas = 0;
    public static int plantasYAnimalesSalvados = 0;
    public static int animalesSinHogar = 0;
    public static int cristalesRecogidos = 0;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [System.Serializable]
    public class DatosCiudad
    {
        public string nombre;
        public int edificiosTotales;
        public int edificiosDestruidos;
        public int zonasBosqueTotales;
        public int zonasRecuperadas;

        public bool estaLimpia => edificiosTotales == 0 || edificiosDestruidos >= edificiosTotales;
        public bool mensajeDemolicionMostrado = false; 
    }

    [Header("Configuración de Ciudades")]
    public DatosCiudad[] ciudades = new DatosCiudad[3];

    [Header("Coleccionables (Cristales)")]
    public int cristalesRecogidos = 0;
    public int cristalesTotales = 5;

    [Header("UI Global")]
    [SerializeField] private TextMeshProUGUI textoDestruccionGlobal;
    [SerializeField] private TextMeshProUGUI textoRecuperacionGlobal;

    [Header("Mensajes en Pantalla")]
    [SerializeField] private TextMeshProUGUI textoMensaje;

    private Coroutine mensajeActualCoroutine; 

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        ContarElementosIniciales();
        ActualizarUI();
        

        StartCoroutine(SecuenciaTutorialInicial());
    }


    private IEnumerator SecuenciaTutorialInicial()
    {
        // Pequeña pausa antes de que hable el sistema
        yield return new WaitForSeconds(1.5f);
        
        MostrarMensaje("SISTEMA INICIADO: Unidad Izzi, tu misión es identificar y demoler las ciudades industriales.", 5f);
        yield return new WaitForSeconds(5.5f);

        MostrarMensaje("ADVERTENCIA CLIMÁTICA: La lluvia ácida es letal. Escóndete bajo los hongos rojos gigantes para sobrevivir.", 6f);
        yield return new WaitForSeconds(6.5f);

        MostrarMensaje("ENERGÍA LIMITADA: Si tus niveles bajan críticamente, busca la cima de la montaña para recargar tus sistemas.", 6f);
    }

    private void ContarElementosIniciales()
    {
        foreach (var c in ciudades)
        {
            c.edificiosTotales = 0;
            c.edificiosDestruidos = 0;
            c.zonasBosqueTotales = 0;
            c.zonasRecuperadas = 0;
            c.mensajeDemolicionMostrado = false;
        }

        IdentificadorCiudad[] todosLosIdentificadores = FindObjectsOfType<IdentificadorCiudad>();

        foreach (IdentificadorCiudad id in todosLosIdentificadores)
        {
            if (id.idCiudad < ciudades.Length)
            {
                if (id.CompareTag("Edificio")) ciudades[id.idCiudad].edificiosTotales++;
                else if (id.GetComponent<ZonaBosque>() != null) ciudades[id.idCiudad].zonasBosqueTotales++;
            }
        }
    }

    public void RegistrarEdificioDestruido(int idCiudad)
    {
        if (idCiudad >= 0 && idCiudad < ciudades.Length)
        {
            ciudades[idCiudad].edificiosDestruidos++;
            ActualizarUI();


            if (ciudades[idCiudad].estaLimpia && !ciudades[idCiudad].mensajeDemolicionMostrado)
            {
                ciudades[idCiudad].mensajeDemolicionMostrado = true;
                MostrarMensaje("¡Área desmantelada! Busca los aros de luz en el cielo e inicia la siembra masiva.", 5f);
                
               
            }
        }
    }

    public void RegistrarZonaRecuperada(int idCiudad)
    {
        if (idCiudad >= 0 && idCiudad < ciudades.Length)
        {
            ciudades[idCiudad].zonasRecuperadas++;
            ActualizarUI();
            VerificarCondicionesVictoria(); 
        }
    }

    public void RecogerCristal() 
    {
        if (cristalesRecogidos < cristalesTotales)
        {
            cristalesRecogidos++;
            ActualizarUI();


            if (cristalesRecogidos < cristalesTotales)
            {
                MostrarMensaje($"Has recuperado {cristalesRecogidos} de {cristalesTotales} cristales. ¡Cuidado, la inestabilidad del entorno aumenta, corre!", 4f);
                
            }
            else
            {
                MostrarMensaje("¡Todos los cristales reunidos! Completa la recuperación del bosque para ganar.", 5f);
            }

            VerificarCondicionesVictoria();
        }
    }

    private void VerificarCondicionesVictoria()
    {
        int totalZ = 0, recuperadasZ = 0;

        foreach (var c in ciudades)
        {
            totalZ += c.zonasBosqueTotales;
            recuperadasZ += c.zonasRecuperadas;
        }

        bool bosquesListos = (totalZ > 0 && recuperadasZ >= totalZ);
        bool cristalesListos = (cristalesRecogidos >= cristalesTotales);

        if (bosquesListos && cristalesListos)
        {
            TerminarJuego(true);
        }
    }

    public bool PuedeSembrarEnCiudad(int idCiudad)
    {
        if (idCiudad < 0 || idCiudad >= ciudades.Length) return false;
        return ciudades[idCiudad].estaLimpia;
    }

    private void ActualizarUI()
    {
        int totalE = 0, destruidosE = 0;
        int totalZ = 0, recuperadasZ = 0;

        foreach (var c in ciudades)
        {
            totalE += c.edificiosTotales;
            destruidosE += c.edificiosDestruidos;
            totalZ += c.zonasBosqueTotales;
            recuperadasZ += c.zonasRecuperadas;
        }

        float porcDestruccion = totalE > 0 ? Mathf.Clamp((float)destruidosE / totalE * 100f, 0f, 100f) : (destruidosE > 0 ? 100f : 0f);
        float porcRecuperacion = totalZ > 0 ? Mathf.Clamp((float)recuperadasZ / totalZ * 100f, 0f, 100f) : 0f;

        if (textoDestruccionGlobal != null) textoDestruccionGlobal.text = $"{Mathf.RoundToInt(porcDestruccion)}%";
        if (textoRecuperacionGlobal != null) textoRecuperacionGlobal.text = $"{Mathf.RoundToInt(porcRecuperacion)}%";
    }

    public void TerminarJuego(bool victoria)
    {
        int totalZ = 0, recuperadasZ = 0;
        foreach (var c in ciudades)
        {
            totalZ += c.zonasBosqueTotales;
            recuperadasZ += c.zonasRecuperadas;
        }

        float porc = totalZ > 0 ? Mathf.Clamp((float)recuperadasZ / totalZ * 100f, 0f, 100f) : 0f;

        DatosEstadisticas.datosDisponibles = true;
        DatosEstadisticas.ganoPartida = victoria;
        DatosEstadisticas.porcentajeFinal = porc;
        DatosEstadisticas.zonasRecuperadas = recuperadasZ;
        DatosEstadisticas.cristalesRecogidos = cristalesRecogidos;

        if (victoria)
        {
            DatosEstadisticas.plantasYAnimalesSalvados = Random.Range(450, 800);
            DatosEstadisticas.animalesSinHogar = 0; 
        }
        else
        {
            DatosEstadisticas.plantasYAnimalesSalvados = Mathf.RoundToInt((porc / 100f) * Random.Range(100f, 300f));
            DatosEstadisticas.animalesSinHogar = Mathf.RoundToInt(((100f - porc) / 100f) * Random.Range(300f, 600f));
        }

        StartCoroutine(CargarEscenaFinal());
    }
    
    private IEnumerator CargarEscenaFinal()
    {
        if (!DatosEstadisticas.ganoPartida) yield return new WaitForSeconds(3f);
        SceneManager.LoadScene("Pantalla de Final"); 
    }


    public void MostrarMensaje(string mensaje, float duracion = 3f)
    {
        if (mensajeActualCoroutine != null)
        {
            StopCoroutine(mensajeActualCoroutine);
        }
        mensajeActualCoroutine = StartCoroutine(MostrarMensajeCoroutine(mensaje, duracion));
    }

    private IEnumerator MostrarMensajeCoroutine(string mensaje, float duracion)
    {
        if (textoMensaje != null)
        {
            textoMensaje.text = mensaje;
            textoMensaje.gameObject.SetActive(true);
            yield return new WaitForSeconds(duracion);
            textoMensaje.gameObject.SetActive(false);
        }
    }
}