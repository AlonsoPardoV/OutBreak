
using UnityEngine;

public class PickupVida : MonoBehaviour
{
    public int cantidadCuracion = 25;

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            PlayerHealth jugador = otro.GetComponent<PlayerHealth>();

            if (jugador != null && jugador.vidaActual < jugador.vidaMaxima)
            {
                jugador.RecuperarVida(cantidadCuracion);
                Destroy(gameObject);
            }
        }
    }
}
