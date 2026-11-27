
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    public int enemigosRestantes = 1;
    public bool partidaTerminada = false;

    void Awake()
    {
        instancia = this;
    }

    public void EnemigoEliminado()
    {
        enemigosRestantes--;

        Debug.Log("Enemigos restantes: " + enemigosRestantes);

        if (enemigosRestantes <= 0)
        {
            Ganar();
        }
    }

    void Ganar()
    {
        partidaTerminada = true;
        Debug.Log("¡VICTORIA! TODOS LOS ENEMIGOS ELIMINADOS!");
        Time.timeScale = 0f;
    }

    public void Perder()
    {
        if (partidaTerminada) return;

        partidaTerminada = true;
        Debug.Log("¡DERROTA!");
        Time.timeScale = 0f;
    }
}
