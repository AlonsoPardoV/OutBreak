using UnityEngine;

public class WeaponAnimation : MonoBehaviour
{
    [Header("Retroceso al disparar")]
    public float retrocesoAtras = 0.06f;   // cuánto se echa hacia atrás
    public float retrocesoArriba = 10f;    // grados que sube el cañón
    public float velocidadRetorno = 14f;   // qué tan rápido vuelve a su sitio

    [Header("Recarga")]
    public float bajadaRecarga = 0.15f;    // cuánto baja la pistola
    public float giroRecarga = 35f;        // cuánto se inclina

    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    private float retroceso;               // 1 al disparar, vuelve a 0
    private bool recargando;
    private float duracionRecarga;
    private float tiempoRecarga;
    private float valorRecarga;            // 0 -> 1 -> 0 durante la recarga

    void Awake()
    {
        posicionInicial = transform.localPosition;
        rotacionInicial = transform.localRotation;
    }

    public void AnimarDisparo()
    {
        retroceso = 1f;
    }

    public void AnimarRecarga(float duracion)
    {
        duracionRecarga = Mathf.Max(0.1f, duracion);
        tiempoRecarga = 0f;
        recargando = true;
    }

    void LateUpdate()
    {
        // El retroceso vuelve suavemente a 0.
        retroceso = Mathf.Lerp(retroceso, 0f, velocidadRetorno * Time.deltaTime);

        if (recargando)
        {
            tiempoRecarga += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempoRecarga / duracionRecarga);
            valorRecarga = Mathf.Sin(progreso * Mathf.PI);

            if (progreso >= 1f)
            {
                recargando = false;
                valorRecarga = 0f;
            }
        }

        Vector3 desplazamiento =
            new Vector3(0f, -bajadaRecarga * valorRecarga, -retrocesoAtras * retroceso);

        Quaternion giro = Quaternion.Euler(
            -retrocesoArriba * retroceso + giroRecarga * valorRecarga,
            0f,
            giroRecarga * 0.5f * valorRecarga);

        transform.localPosition = posicionInicial + desplazamiento;
        transform.localRotation = giro * rotacionInicial;
    }
}