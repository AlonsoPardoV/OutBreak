
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class WeaponAudio : MonoBehaviour
{
    private AudioSource fuente;
    private AudioClip sonidoDisparo;

    void Start()
    {
        fuente = GetComponent<AudioSource>();
        sonidoDisparo = CrearSonido();
    }

    AudioClip CrearSonido()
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

    public void ReproducirDisparo()
    {
        fuente.PlayOneShot(sonidoDisparo);
    }
}
