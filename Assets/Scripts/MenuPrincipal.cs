using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipal : MonoBehaviour
{
    [Header("Escena del juego (nombre exacto)")]
    public string nombreEscenaJuego = "SampleScene";

    void Start()
    {
        // Por si vienes de una partida que terminó con el tiempo detenido.
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Jugar()
    {
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir (solo funciona en el juego compilado).");
    }
}