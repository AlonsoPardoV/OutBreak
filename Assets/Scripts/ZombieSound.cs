using UnityEngine;

public class ZombieAudio : MonoBehaviour
{
    [Header("Sonidos")]
    public AudioClip sonidoAtaque;
    public AudioClip sonidoMuerte;
    [Range(0f, 1f)] public float volumen = 1f;

    [Header("Distancia")]
    [Range(0f, 1f)] public float efecto3D = 0.5f; // 0 = se oye igual desde cualquier lado, 1 = muy direccional
    public float distanciaMinima = 5f;   // hasta aquí suena a volumen completo
    public float distanciaMaxima = 40f;  // más allá de aquí no se oye

    public void ReproducirAtaque()
    {
        if (sonidoAtaque == null)
        {
            Debug.LogWarning("ZombieAudio: falta asignar Sonido Ataque en el prefab.");
            return;
        }

        Reproducir(sonidoAtaque);
    }

    public void ReproducirMuerte()
    {
        if (sonidoMuerte == null)
        {
            Debug.LogWarning("ZombieAudio: falta asignar Sonido Muerte en el prefab.");
            return;
        }

        Reproducir(sonidoMuerte);
    }

    void Reproducir(AudioClip clip)
    {
        // Se crea un objeto temporal para que el sonido siga aunque el zombi se destruya.
        GameObject temporal = new GameObject("SonidoZombi");
        temporal.transform.position = transform.position;

        AudioSource fuente = temporal.AddComponent<AudioSource>();
        fuente.clip = clip;
        fuente.volume = volumen;
        fuente.spatialBlend = efecto3D;
        fuente.rolloffMode = AudioRolloffMode.Linear;
        fuente.minDistance = distanciaMinima;
        fuente.maxDistance = distanciaMaxima;
        fuente.Play();

        Destroy(temporal, clip.length + 0.1f);
    }
}