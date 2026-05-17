using UnityEngine;
using DigitalRuby.RainMaker; 

public class ClimaDanino : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RainScript rainScript; 
    [SerializeField] private VidaJugador vidaJugador;
    [SerializeField] private LayerMask capaRefugio;

    [Header("Configuración de Daño")]
    [SerializeField] private float danoPorSegundo = 10f;
    [SerializeField] private float intervaloDano = 1f; 
    
    private float timerDano;
    private bool estaBajoTecho;

    void Update()
    {
        if (rainScript == null || vidaJugador == null) return;


        if (rainScript.RainIntensity > 0.05f)
        {
            VerificarRefugio();

            if (!estaBajoTecho)
            {
                ManejarDano();
            }
        }
    }

    void ManejarDano()
    {
        timerDano += Time.deltaTime;

        if (timerDano >= intervaloDano)
        {

            float danoReal = danoPorSegundo * rainScript.RainIntensity;
            vidaJugador.RecibirDano(danoReal);
            timerDano = 0;
        }
    }

    void VerificarRefugio()
    {

        RaycastHit hit;
        Vector3 origen = vidaJugador.transform.position + Vector3.up * 2f;
        estaBajoTecho = Physics.Raycast(origen, Vector3.up, out hit, 50f, capaRefugio);
        

        Debug.DrawRay(origen, Vector3.up * 50f, estaBajoTecho ? Color.green : Color.red);
    }
}