using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    public event Action OnMuerte;

    void Start()
    {
        vidaActual = vidaMaxima;
    }

    public void RecibirDano(int dano)
    {
        if (vidaActual <= 0) return;

        vidaActual -= dano;

        if (vidaActual <= 0)
        {
            vidaActual = 0;

            ZombieAudio sonidos = GetComponent<ZombieAudio>();

            if (sonidos != null)
                sonidos.ReproducirMuerte();
            else
                Debug.LogWarning("El zombi no tiene el componente ZombieAudio en el objeto raíz.");

            OnMuerte?.Invoke();
            Destroy(gameObject);
        }
    }
}