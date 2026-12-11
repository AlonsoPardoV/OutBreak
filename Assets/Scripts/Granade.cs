using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Granada : MonoBehaviour
{
    [Header("Explosión")]
    public float tiempoMecha = 2.5f;   // segundos hasta explotar
    public float radio = 7f;           // alcance de la explosión (metros)
    public int danoMaximo = 150;       // daño en el centro
    public int danoMinimo = 40;        // daño en el borde del radio
    public LayerMask capasAfectadas = ~0;

    [Header("Efectos")]
    public Color colorExplosion = new Color(1f, 0.5f, 0.1f, 0.7f);
    public float duracionEfecto = 0.45f;
    public float intensidadLuz = 8f;
    public AudioClip sonidoExplosion;
    [Range(0f, 1f)] public float volumen = 1f;

    private bool explotada;

    void Start()
    {
        StartCoroutine(Mecha());
    }

    IEnumerator Mecha()
    {
        yield return new WaitForSeconds(tiempoMecha);
        Explotar();
    }

    void Explotar()
    {
        if (explotada)
            return;

        explotada = true;

        Vector3 centro = transform.position;

        if (sonidoExplosion != null)
            AudioSource.PlayClipAtPoint(sonidoExplosion, centro, volumen);

        // OverlapSphere devuelve todos los colliders dentro de la esfera.
        Collider[] dentro = Physics.OverlapSphere(
            centro,
            radio,
            capasAfectadas,
            QueryTriggerInteraction.Ignore);

        // Un enemigo puede tener varios colliders; solo recibe el daño una vez.
        HashSet<EnemyHealth> yaGolpeados = new HashSet<EnemyHealth>();
        int golpeados = 0;

        foreach (Collider otro in dentro)
        {
            EnemyHealth enemigo = otro.GetComponentInParent<EnemyHealth>();

            if (enemigo == null || !yaGolpeados.Add(enemigo))
                continue;

            // Más daño cerca del centro, menos en el borde.
            float distancia = Vector3.Distance(centro, enemigo.transform.position);
            float t = Mathf.Clamp01(distancia / radio);
            int dano = Mathf.RoundToInt(Mathf.Lerp(danoMaximo, danoMinimo, t));

            enemigo.RecibirDano(dano);
            golpeados++;
        }

        Debug.Log("Granada: " + dentro.Length + " colliders dentro del radio, " +
                  golpeados + " enemigos dañados.");

        // Ocultar la granada y mostrar el efecto antes de destruirla.
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        Collider propio = GetComponent<Collider>();
        if (propio != null)
            propio.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
            rb.isKinematic = true;

        StartCoroutine(EfectoExplosion(centro));
    }

    IEnumerator EfectoExplosion(Vector3 centro)
    {
        // Esfera de fuego que se expande y se desvanece.
        GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destroy(esfera.GetComponent<Collider>());
        esfera.transform.position = centro;

        Renderer rend = esfera.GetComponent<Renderer>();
        rend.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        Material material = new Material(Shader.Find("Sprites/Default"));
        rend.material = material;

        // Destello de luz (se nota mucho en la oscuridad).
        GameObject luzObjeto = new GameObject("LuzExplosion");
        luzObjeto.transform.position = centro + Vector3.up * 0.5f;

        Light luz = luzObjeto.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.55f, 0.2f);
        luz.range = radio * 2f;
        luz.intensity = intensidadLuz;

        float tiempo = 0f;

        while (tiempo < duracionEfecto)
        {
            tiempo += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracionEfecto);

            // La esfera primitiva mide 1 de diámetro, por eso el radio se duplica.
            esfera.transform.localScale = Vector3.one * Mathf.Lerp(0.5f, radio * 2f, progreso);

            Color c = colorExplosion;
            c.a = Mathf.Lerp(colorExplosion.a, 0f, progreso);
            material.color = c;

            luz.intensity = Mathf.Lerp(intensidadLuz, 0f, progreso);

            yield return null;
        }

        Destroy(esfera);
        Destroy(luzObjeto);
        Destroy(gameObject);
    }

    // Con la granada seleccionada en la Scene se ve el alcance.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}