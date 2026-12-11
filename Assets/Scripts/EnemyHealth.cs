using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int vidaMaxima = 100;
    public int vidaActual;

    [Header("Botín")]
    public GameObject granadaPickupPrefab;
    [Range(0f, 1f)] public float probabilidadGranada = 0.3f; // 0.3 = 30%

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

            SoltarGranada();

            OnMuerte?.Invoke();
            Destroy(gameObject);
        }
    }

    void SoltarGranada()
    {
        if (granadaPickupPrefab == null)
            return;

        // 30% de probabilidad (UnityEngine.Random para no chocar con System.Random).
        if (UnityEngine.Random.value >= probabilidadGranada)
            return;

        Instantiate(
            granadaPickupPrefab,
            transform.position + Vector3.up * 0.6f,
            Quaternion.identity);

        Debug.Log("El zombi soltó una granada.");
    }
}