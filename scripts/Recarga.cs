using UnityEngine;

public class PuntoRecarga : MonoBehaviour
{
    [Tooltip("Tiempo exacto en segundos para recargar la barra completa")]
    [SerializeField] private float tiempoParaLlenar = 15f; 

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            VidaJugador vida = other.GetComponent<VidaJugador>();
            if (vida != null && vida.energiaActual < vida.energiaMaxima)
            {

                float velocidadCalculada = vida.energiaMaxima / tiempoParaLlenar;
                

                vida.RecargarEnergia(velocidadCalculada * Time.deltaTime);
            }
        }
    }
}