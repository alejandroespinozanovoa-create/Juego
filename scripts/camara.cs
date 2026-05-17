using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Ajustes Principales")]
    [SerializeField] private Transform objetivo; 
    [SerializeField] private float sensibilidad = 3f; 
    [SerializeField] private Vector3 offset = new Vector3(0, 2f, -4f); 
    
    [Header("Ajustes de Mira")]
    [Tooltip("Altura a la que mirará la cámara respecto a los pies del objetivo")]
    [SerializeField] private float alturaMira = 1.5f;

    [Header("Colisiones (Antitraspaso)")]
    [Tooltip("Capas de los objetos que bloquearán la cámara (ej. Suelo, Paredes)")]
    [SerializeField] private LayerMask capaObstaculos;
    [Tooltip("Distancia extra para evitar que la cámara atraviese un poco la pared antes de detenerse")]
    [SerializeField] private float paddingColision = 0.2f;

    [Header("Estados")]
    private float rotacionX = 0f;
    private float rotacionY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        

        if (objetivo != null)
        {
            rotacionX = objetivo.eulerAngles.y;
        }
    }

    void LateUpdate()
    {
        if (objetivo == null) return;
        

        if (MenuPausa.JuegoPausado) return;


        rotacionX += Input.GetAxis("Mouse X") * sensibilidad;
        rotacionY -= Input.GetAxis("Mouse Y") * sensibilidad;
        

        rotacionY = Mathf.Clamp(rotacionY, -20f, 60f);

        Quaternion rotacion = Quaternion.Euler(rotacionY, rotacionX, 0);
        

        Vector3 posicionDeseada = objetivo.position + rotacion * offset;
        

        Vector3 puntoDeMira = objetivo.position + Vector3.up * alturaMira;
        Vector3 direccionRayo = posicionDeseada - puntoDeMira;

        RaycastHit hit;

        if (Physics.Raycast(puntoDeMira, direccionRayo.normalized, out hit, direccionRayo.magnitude, capaObstaculos))
        {

            transform.position = hit.point - (direccionRayo.normalized * paddingColision);
        }
        else
        {

            transform.position = posicionDeseada;
        }


        transform.LookAt(puntoDeMira); 
    }
}