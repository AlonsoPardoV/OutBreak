using UnityEngine;
using TMPro;

public class TituloParpadeo : MonoBehaviour
{
    [Range(0f, 1f)] public float alphaMinimo = 0.15f;
    public float velocidad = 8f;

    private TextMeshProUGUI texto;
    private float semilla;

    void Awake()
    {
        texto = GetComponent<TextMeshProUGUI>();
        semilla = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (texto == null)
            return;

        float ruido = Mathf.PerlinNoise(semilla, Time.unscaledTime * velocidad);

        // El ruido suele quedarse cerca de 0.5; esto lo estira para usar todo el rango.
        float intensidad = Mathf.InverseLerp(0.3f, 0.7f, ruido);

        Color color = texto.color;
        color.a = Mathf.Lerp(alphaMinimo, 1f, intensidad);
        texto.color = color;
    }
}