using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponAudio : MonoBehaviour
{
    [Header("Sonidos")]
    public AudioClip sonidoDisparo;
    public AudioClip sonidoRecarga;
    [Range(0f, 1f)] public float volumen = 0.8f;

    private AudioSource fuente;

    void Awake()
    {
        fuente = GetComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.spatialBlend = 0f; // sonido 2D

        if (sonidoDisparo == null)
            sonidoDisparo = CrearSonidoDisparo();

        if (sonidoRecarga == null)
            sonidoRecarga = CrearSonidoRecarga();
    }

    AudioClip CrearSonidoDisparo()
    {
        int frecuencia = 44100;
        float duracion = 0.18f;
        int muestras = Mathf.RoundToInt(frecuencia * duracion);

        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float tiempo = (float)i / frecuencia;
            float envolvente = Mathf.Exp(-tiempo * 25f);
            float ruido = Random.Range(-1f, 1f);
            float tono = Mathf.Sin(2 * Mathf.PI * 100 * tiempo);

            datos[i] = (ruido * 0.7f + tono * 0.3f) * envolvente;
        }

        AudioClip clip = AudioClip.Create(
            "SonidoDisparo", muestras, 1, frecuencia, false
        );

        clip.SetData(datos, 0);
        return clip;
    }

    // Sonido de respaldo: dos "clics" metálicos (sacar y meter el cargador).
    AudioClip CrearSonidoRecarga()
    {
        int frecuencia = 44100;
        float duracion = 1.2f;
        int muestras = Mathf.RoundToInt(frecuencia * duracion);

        float[] datos = new float[muestras];
        float[] momentos = { 0.1f, 0.9f };

        foreach (float inicio in momentos)
        {
            int desde = Mathf.RoundToInt(inicio * frecuencia);
            int largo = Mathf.RoundToInt(0.06f * frecuencia);

            for (int i = 0; i < largo && desde + i < muestras; i++)
            {
                float t = (float)i / frecuencia;
                float envolvente = Mathf.Exp(-t * 70f);
                float ruido = Random.Range(-1f, 1f);
                float tono = Mathf.Sin(2 * Mathf.PI * 1800 * t);

                datos[desde + i] += (ruido * 0.5f + tono * 0.5f) * envolvente * 0.8f;
            }
        }

        AudioClip clip = AudioClip.Create(
            "SonidoRecarga", muestras, 1, frecuencia, false
        );

        clip.SetData(datos, 0);
        return clip;
    }

    public void ReproducirDisparo()
    {
        // Pequeña variación de tono para que no suene idéntico cada vez.
        fuente.pitch = Random.Range(0.95f, 1.05f);
        fuente.PlayOneShot(sonidoDisparo, volumen);
    }

    public void ReproducirRecarga()
    {
        fuente.pitch = 1f;
        fuente.PlayOneShot(sonidoRecarga, volumen);
    }
}