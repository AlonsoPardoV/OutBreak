using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSlam : MonoBehaviour
{
    [Header("Golpe al suelo")]
    public float radio = 6f;               // alcance del golpe (metros)
    public int dano = 30;
    public float distanciaActivacion = 10f; // el jefe golpea si estás a menos de esto
    public float primerGolpeEn = 4f;       // segundos hasta el primer golpe
    public float tiempoEntreGolpes = 8f;   // pausa entre un golpe y el siguiente
    public float tiempoAviso = 1.2f;       // lo que dura el aviso (anillo parpadeante)
    public float tiempoRecuperacion = 0.8f;// el jefe queda quieto tras el golpe
    public LayerMask capasAfectadas = ~0;

    [Header("Efectos")]
    public Color colorAviso = new Color(1f, 0.1f, 0.1f, 0.8f);
    public Color colorOnda = new Color(1f, 0.25f, 0.1f, 1f);
    public float duracionOnda = 0.4f;

    [Header("Sonidos")]
    public AudioClip sonidoAparicion;      // rugido al aparecer
    public AudioClip sonidoGrito;          // grito al empezar el golpe
    public AudioClip sonidoGolpe;          // impacto contra el suelo
    [Range(0f, 1f)] public float volumen = 1f;
    public float distanciaMaximaSonido = 60f;

    private EnemyController controlador;
    private Animator animador;
    private Transform jugador;
    private Material materialAnillo;
    private LineRenderer anilloAviso;

    private const int SEGMENTOS = 64;

    void Awake()
    {
        controlador = GetComponent<EnemyController>();
        animador = GetComponentInChildren<Animator>();

        // Material simple y siempre disponible para dibujar los anillos.
        materialAnillo = new Material(Shader.Find("Sprites/Default"));
    }

    void Start()
    {
        GameObject objetoJugador = GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
            jugador = objetoJugador.transform;

        Reproducir(sonidoAparicion);

        StartCoroutine(BucleGolpes());
    }

    IEnumerator BucleGolpes()
    {
        yield return new WaitForSeconds(primerGolpeEn);

        while (true)
        {
            // Esperar a que el jugador esté cerca.
            while (!JugadorCerca())
                yield return null;

            yield return StartCoroutine(Golpear());
            yield return new WaitForSeconds(tiempoEntreGolpes);
        }
    }

    bool JugadorCerca()
    {
        if (jugador == null)
            return false;

        if (GameManager.instancia != null && GameManager.instancia.partidaTerminada)
            return false;

        Vector3 diferencia = jugador.position - transform.position;
        diferencia.y = 0f;

        return diferencia.magnitude <= distanciaActivacion;
    }

    IEnumerator Golpear()
    {
        // 1. El jefe se detiene y ruge.
        if (controlador != null)
            controlador.pausado = true;

        if (animador != null && TieneParametro("Golpe"))
            animador.SetTrigger("Golpe");

        Reproducir(sonidoGrito);

        // 2. Anillo de aviso parpadeando en el suelo.
        anilloAviso = CrearAnillo(radio, colorAviso, 0.15f);

        float tiempo = 0f;

        while (tiempo < tiempoAviso)
        {
            tiempo += Time.deltaTime;

            float parpadeo = Mathf.PingPong(tiempo * 6f, 1f);
            Color c = colorAviso;
            c.a = Mathf.Lerp(0.2f, 0.9f, parpadeo);
            anilloAviso.startColor = c;
            anilloAviso.endColor = c;

            yield return null;
        }

        Destroy(anilloAviso.gameObject);
        anilloAviso = null;

        // 3. El golpe: detecta todo lo que esté dentro del radio.
        AplicarGolpe();
        StartCoroutine(OndaExpansiva());

        // 4. Breve recuperación antes de volver a perseguir.
        yield return new WaitForSeconds(tiempoRecuperacion);

        if (controlador != null)
            controlador.pausado = false;
    }

    void AplicarGolpe()
    {
        Reproducir(sonidoGolpe);

        // OverlapSphere devuelve todos los colliders dentro de la esfera.
        Collider[] golpeados = Physics.OverlapSphere(
            transform.position,
            radio,
            capasAfectadas,
            QueryTriggerInteraction.Ignore);

        // Un jugador puede tener varios colliders; solo recibe el daño una vez.
        HashSet<PlayerHealth> yaGolpeados = new HashSet<PlayerHealth>();

        foreach (Collider otro in golpeados)
        {
            PlayerHealth vida = otro.GetComponentInParent<PlayerHealth>();

            if (vida != null && yaGolpeados.Add(vida))
            {
                vida.RecibirDano(dano);
                Debug.Log("El golpe al suelo del jefe alcanzó al jugador.");
            }
        }

        Debug.Log("Golpe al suelo: " + golpeados.Length + " colliders dentro del radio.");
    }

    IEnumerator OndaExpansiva()
    {
        LineRenderer onda = CrearAnillo(0.5f, colorOnda, 0.5f);

        float tiempo = 0f;

        while (tiempo < duracionOnda)
        {
            tiempo += Time.deltaTime;
            float progreso = Mathf.Clamp01(tiempo / duracionOnda);

            DibujarCirculo(onda, Mathf.Lerp(0.5f, radio, progreso));

            Color c = colorOnda;
            c.a = 1f - progreso;
            onda.startColor = c;
            onda.endColor = c;

            yield return null;
        }

        Destroy(onda.gameObject);
    }

    // Reproduce un sonido desde un objeto temporal, así no se corta si el jefe muere.
    void Reproducir(AudioClip clip)
    {
        if (clip == null)
            return;

        GameObject temporal = new GameObject("SonidoJefe");
        temporal.transform.position = transform.position;

        AudioSource fuente = temporal.AddComponent<AudioSource>();
        fuente.clip = clip;
        fuente.volume = volumen;
        fuente.spatialBlend = 0.4f;
        fuente.rolloffMode = AudioRolloffMode.Linear;
        fuente.minDistance = 10f;
        fuente.maxDistance = distanciaMaximaSonido;
        fuente.Play();

        Destroy(temporal, clip.length + 0.1f);
    }

    LineRenderer CrearAnillo(float radioAnillo, Color color, float grosor)
    {
        GameObject obj = new GameObject("AnilloGolpe");
        obj.transform.position = transform.position + Vector3.up * 0.05f;
        obj.transform.rotation = Quaternion.Euler(90f, 0f, 0f); // tumbado sobre el suelo

        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.useWorldSpace = false;
        lr.loop = true;
        lr.alignment = LineAlignment.TransformZ;
        lr.positionCount = SEGMENTOS;
        lr.widthMultiplier = grosor;
        lr.material = materialAnillo;
        lr.startColor = color;
        lr.endColor = color;
        lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        DibujarCirculo(lr, radioAnillo);
        return lr;
    }

    void DibujarCirculo(LineRenderer lr, float radioCirculo)
    {
        for (int i = 0; i < SEGMENTOS; i++)
        {
            float angulo = (float)i / SEGMENTOS * Mathf.PI * 2f;

            lr.SetPosition(i, new Vector3(
                Mathf.Cos(angulo) * radioCirculo,
                Mathf.Sin(angulo) * radioCirculo,
                0f));
        }
    }

    bool TieneParametro(string nombre)
    {
        foreach (AnimatorControllerParameter p in animador.parameters)
        {
            if (p.name == nombre)
                return true;
        }

        Debug.LogWarning("BossSlam: el Animator no tiene el parámetro '" + nombre + "'.");
        return false;
    }

    void OnDestroy()
    {
        if (anilloAviso != null)
            Destroy(anilloAviso.gameObject);
    }

    // Con el jefe seleccionado en la Scene se ve el alcance del golpe.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0f, 0f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, radio);
    }
}