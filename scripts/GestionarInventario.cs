using UnityEngine;
using TMPro;
using System.Collections;

public class GestionarInventario : MonoBehaviour
{
    [Header("Referencias de UI")]
    [SerializeField] private TextMeshProUGUI textoDialogo;
    [SerializeField] private TextMeshProUGUI contadorCristales; // Renombrado para consistencia

    [Header("Configuración")]
    [SerializeField] private int totalCristales = 5;

    private void Start()
    {
        if (textoDialogo != null) textoDialogo.gameObject.SetActive(false);
        

        ActualizarUI();
    }


    public void RecibirCristalFisico()
    {
        if (GameManager.Instance != null)
        {

            GameManager.Instance.RecogerCristal(); 
            

            ActualizarUI();
        }
    }

    private void ActualizarUI()
    {
        if (contadorCristales != null && GameManager.Instance != null)
        {

            contadorCristales.text = $"{GameManager.Instance.cristalesRecogidos} / {totalCristales}";
        }
    }


    public void MostrarMensaje(string mensaje)
    {
        if (textoDialogo != null)
        {
            StopAllCoroutines();
            StartCoroutine(EfectoMensaje(mensaje));
        }
    }

    private IEnumerator EfectoMensaje(string mensaje)
    {
        textoDialogo.text = mensaje;
        textoDialogo.gameObject.SetActive(true);
        yield return new WaitForSeconds(4f);
        textoDialogo.gameObject.SetActive(false);
    }
}