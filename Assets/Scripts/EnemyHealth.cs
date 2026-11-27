
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    void Start()
    {
        vidaActual = vidaMaxima;
    }

    public void RecibirDano(int dano)
    {
        vidaActual -= dano;

        Debug.Log("VIDA DEL ENEMIGO: " + vidaActual);

        if (vidaActual <= 0)
        {
            vidaActual = 0;

            Debug.Log("ENEMIGO ELIMINADO");

            if (GameManager.instancia != null)
            {
                GameManager.instancia.EnemigoEliminado();
            }

            Destroy(gameObject);
        }
    }
}
