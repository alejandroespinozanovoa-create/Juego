using UnityEngine;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(CharacterController))]
public class PlayerMovimiento : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform camara;
    private CharacterController controlador;
    private Animator anim;
    private VidaJugador vida;
    private AudioSource audioSource;

    [Header("Movimiento")]
    [SerializeField] private float velocidadCaminar = 5f;
    [SerializeField] private float velocidadCorrer = 9f;
    [SerializeField] private float velocidadAgachado = 2.5f;
    [SerializeField] private float fuerzaSalto = 7f;
    [SerializeField] private float velocidadRotacion = 10f; 

    [Header("Física")]
    [SerializeField] private float gravedad = -20f;
    private float velocidadVertical;

    [Header("Costos de Energía")]
    [SerializeField] private float costoDemolicion = 30f;

    [Header("Demolición (E)")]
    [SerializeField] private float radioDemolicion = 8f;
    [SerializeField] private LayerMask capaEdificios;
    [SerializeField] private float fuerzaExplosion = 20f;
    [SerializeField] private GameObject particulasDestruccion;
    [SerializeField] private AudioClip sonidoDemolicion;

    [Header("Siembra (C)")]
    [SerializeField] private float radioSiembra = 15f;
    [SerializeField] private LayerMask capaBosques;
    [SerializeField] private GameObject particulasSiembra;
    [SerializeField] private AudioClip sonidoSiembra;

    private bool realizandoAccion = false;
    private bool estaMuerto = false;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
        vida = GetComponent<VidaJugador>();
        audioSource = GetComponent<AudioSource>();

        if (camara == null && Camera.main != null)
            camara = Camera.main.transform;
    }

    void Update()
    {
        if (MenuPausa.JuegoPausado) return;

        // 1. Verificar Muerte (Estado 6)
        if (vida != null && vida.vidaActual <= 0)
        {
            if (!estaMuerto)
            {
                estaMuerto = true;
                realizandoAccion = true;
                if (anim != null) anim.SetInteger("state", 6);
            }
            AplicarGravedadAislada(); 
            return; 
        }


        if (!realizandoAccion)
        {
            ProcesarMovimientoYGravedad();
            ProcesarInteracciones();
        }
        else
        {
            AplicarGravedadAislada(); 
        }
    }

    private void ProcesarMovimientoYGravedad()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        
        Vector3 inputDir = new Vector3(h, 0f, v).normalized;
       
        bool moviendose = inputDir.magnitude >= 0.1f;

        int state = 0; 
        float velocidadActual = 0f;


        if (Input.GetKey(KeyCode.LeftControl))
        {
            state = 4; 
            velocidadActual = moviendose ? velocidadAgachado : 0f;
        }
        else if (moviendose)
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                state = 2; 
                velocidadActual = velocidadCorrer;
            }
            else
            {
                state = 1; 
                velocidadActual = velocidadCaminar;
            }
        }

        Vector3 movimientoFinal = Vector3.zero;


        if (moviendose)
        {
            Vector3 camForward = camara.forward;
            Vector3 camRight = camara.right;
            camForward.y = 0; 
            camRight.y = 0;
            camForward.Normalize();
            camRight.Normalize();

            Vector3 direccionDeseada = (camForward * v + camRight * h).normalized;
            movimientoFinal = direccionDeseada * velocidadActual;


            if (direccionDeseada != Vector3.zero) 
            {
                Quaternion rotacionObjetivo = Quaternion.LookRotation(direccionDeseada);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotacionObjetivo, Time.deltaTime * velocidadRotacion);
            }
        }


        if (controlador.isGrounded)
        {
            if (velocidadVertical < 0) velocidadVertical = -2f;

            if (Input.GetButtonDown("Jump") && state != 4)
            {
                velocidadVertical = Mathf.Sqrt(fuerzaSalto * -2f * gravedad);
            }
        }
        else
        {
            velocidadVertical += gravedad * Time.deltaTime;
            
            
            if (velocidadVertical < -4f) 
            {
                state = 3; 
            }
        }


        movimientoFinal.y = velocidadVertical;
        controlador.Move(movimientoFinal * Time.deltaTime);


        if (anim != null) anim.SetInteger("state", state);
    }

    private void AplicarGravedadAislada()
    {
        if (controlador.isGrounded && velocidadVertical < 0) velocidadVertical = -2f;
        velocidadVertical += gravedad * Time.deltaTime;
        controlador.Move(new Vector3(0, velocidadVertical, 0) * Time.deltaTime);
    }

    private void ProcesarInteracciones()
    {
        if (Input.GetKeyDown(KeyCode.E) && controlador.isGrounded)
        {
            if (vida != null && vida.IntentarGastarEnergia(costoDemolicion))
                StartCoroutine(SecuenciaDemolicion());
        }

        if (Input.GetKeyDown(KeyCode.C) && controlador.isGrounded)
        {
            if (vida != null && vida.IntentarGastoMaximo())
                StartCoroutine(SecuenciaSiembra());
        }
    }

    private IEnumerator SecuenciaDemolicion()
    {
        realizandoAccion = true;
        if (anim != null) anim.SetInteger("state", 5);
        if (sonidoDemolicion != null) audioSource.PlayOneShot(sonidoDemolicion);

        yield return new WaitForSeconds(5f);

        Collider[] edificios = Physics.OverlapSphere(transform.position, radioDemolicion, capaEdificios);
        foreach (Collider col in edificios)
        {
            if (col == null || !col.gameObject.activeInHierarchy) continue;

            GameObject edificio = col.gameObject;
            IdentificadorCiudad id = edificio.GetComponent<IdentificadorCiudad>();
            int idC = (id != null) ? id.idCiudad : 0;

            col.enabled = false;
            Rigidbody rb = edificio.GetComponent<Rigidbody>();
            if (rb == null) rb = edificio.AddComponent<Rigidbody>();

            Vector3 dir = (edificio.transform.position - transform.position).normalized;
            dir.y = 1.5f;

            rb.AddForce(dir * fuerzaExplosion, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 10f, ForceMode.Impulse);

            GameManager.Instance?.RegistrarEdificioDestruido(idC);
            StartCoroutine(FinalizarEdificio(edificio));
        }

        if (anim != null) anim.SetInteger("state", 0);
        realizandoAccion = false;
    }

    private IEnumerator FinalizarEdificio(GameObject edificio)
    {
        yield return new WaitForSeconds(1.5f);
        if (particulasDestruccion != null) Instantiate(particulasDestruccion, edificio.transform.position, Quaternion.identity);
        edificio.SetActive(false);
    }

    private IEnumerator SecuenciaSiembra()
        {
            realizandoAccion = true;
            if (anim != null) anim.SetInteger("state", 7);
            if (sonidoSiembra != null) audioSource.PlayOneShot(sonidoSiembra);

            yield return new WaitForSeconds(4f);

            Collider[] zonas = Physics.OverlapSphere(transform.position, radioSiembra, capaBosques, QueryTriggerInteraction.Collide);
            bool sePlantoAlgo = false;

            foreach (Collider col in zonas)
            {
                if (col == null) continue;

                ZonaBosque zona = col.GetComponent<ZonaBosque>();
                if (zona == null || zona.yaRecuperada) continue;

                IdentificadorCiudad id = col.GetComponent<IdentificadorCiudad>();
                if (id == null) continue;

                int idC = id.idCiudad;
                if (!GameManager.Instance.PuedeSembrarEnCiudad(idC)) continue;


                foreach (Transform hijo in col.transform) hijo.gameObject.SetActive(true);

                zona.yaRecuperada = true;
                

                if (vida != null) vida.Curar(30f); 

                if (particulasSiembra != null) Instantiate(particulasSiembra, col.transform.position, Quaternion.identity);

                GameManager.Instance.RegistrarZonaRecuperada(idC);
                sePlantoAlgo = true;
            }

            if (!sePlantoAlgo) GameManager.Instance?.MostrarMensaje("No estás en una zona válida para sembrar");

            if (anim != null) anim.SetInteger("state", 0);
            realizandoAccion = false;
        }
}