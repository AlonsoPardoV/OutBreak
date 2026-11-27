
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
    }

    public void RecibirDano(int dano)
    {
        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada) return;

        vidaActual -= dano;

        if (vidaActual < 0)
            vidaActual = 0;

        Debug.Log("VIDA DEL JUGADOR: " + vidaActual);

        if (vidaActual <= 0)
        {
            Morir();
        }
    }

    void Morir()
    {
        Debug.Log("¡HAS PERDIDO! JUGADOR ELIMINADO.");

        if (GameManager.instancia != null)
            GameManager.instancia.Perder();
        else
            Time.timeScale = 0f;
    }

    public void RecuperarVida(int cantidad)
    {
        vidaActual += cantidad;

        if (vidaActual > vidaMaxima)
            vidaActual = vidaMaxima;

        Debug.Log("BOTIQUÍN RECOGIDO. VIDA: " + vidaActual);
    }

}
