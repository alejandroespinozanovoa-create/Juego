using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PanelInstrucciones : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí el panel flotante de instrucciones")]
    public GameObject panelInstruccionesUI;

    [Tooltip("(Opcional) Tecla para abrir/cerrar instrucciones")]
    public KeyCode teclaInstrucciones = KeyCode.I;

    private bool instruccionesVisibles = false;

    private void Start()
    {
        if (panelInstruccionesUI != null)
            panelInstruccionesUI.SetActive(false);
    }

    void Update()
    {
        Debug.Log("Pausa activa: " + MenuPausa.JuegoPausado);

        if (MenuPausa.JuegoPausado) return;

        if (Input.GetKeyDown(teclaInstrucciones))
        {
            Debug.Log("¡Tecla I detectada!");
            ToggleInstrucciones();
        }
    }

    public void ToggleInstrucciones()
    {
        instruccionesVisibles = !instruccionesVisibles;
        panelInstruccionesUI.SetActive(instruccionesVisibles);

        // Pausar el tiempo mientras se leen las instrucciones
        Time.timeScale = instruccionesVisibles ? 0f : 1f;

        // Mostrar cursor al leer instrucciones
        Cursor.visible = instruccionesVisibles;
        Cursor.lockState = instruccionesVisibles
            ? CursorLockMode.None
            : CursorLockMode.Locked;
    }

    public void CerrarInstrucciones()
    {
        instruccionesVisibles = false;
        panelInstruccionesUI.SetActive(false);
        Time.timeScale = 1f;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }
}