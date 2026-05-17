using UnityEngine;

public class Cristal : MonoBehaviour
{
    [Header("Efectos Visuales")]
    [SerializeField] private GameObject efectoRecoleccion; 

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            GestionarInventario inv = other.GetComponent<GestionarInventario>();

            if (inv != null)
            {

                inv.RecibirCristalFisico();

                if (efectoRecoleccion != null)
                {
                    Instantiate(efectoRecoleccion, transform.position, Quaternion.identity);
                }


                Destroy(gameObject);
            }
        }
    }
}