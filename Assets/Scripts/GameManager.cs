using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public bool partidaTerminada = false;

    void Awake()
    {
        instancia = this;
        Time.timeScale = 1f; // necesario al reiniciar la escena
    }

    void Update()
    {
        if (partidaTerminada && Input.GetKeyDown(KeyCode.Return))
        {
            Reiniciar();
        }
    }

    public void Perder()
    {
        if (partidaTerminada) return;

        partidaTerminada = true;
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Debug.Log("¡DERROTA!");
    }

    void Reiniciar()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}