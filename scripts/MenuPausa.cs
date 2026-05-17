using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Arrastra aquí el objeto principal del Canvas de Pausa")]
    public GameObject menuPausaUI;

    public static bool JuegoPausado = false;

    private void Start()
    {
        JuegoPausado = false;
        Time.timeScale = 1f;
        
        if (menuPausaUI != null)
        {
            menuPausaUI.SetActive(false);
        }

  
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (JuegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Reanudar()
    {
        if (menuPausaUI != null) menuPausaUI.SetActive(false);
        Time.timeScale = 1f;
        JuegoPausado = false;
        
     
        Cursor.visible = false; 
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void Pausar()
    {
        if (menuPausaUI != null) menuPausaUI.SetActive(true);
        Time.timeScale = 0f;
        JuegoPausado = true;
        
   
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void SalirAlInicio()
    {
        Time.timeScale = 1f; 
        JuegoPausado = false;
        

        Cursor.visible = true; 
        Cursor.lockState = CursorLockMode.None;
        
        SceneManager.LoadScene(0); 
    }
}