using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public float distanciaAtaque = 2f;

    [Header("Ataque")]
    public int dano = 10;
    public float tiempoEntreAtaques = 1f;

    [Header("Animaciones")]
    public Animator animador;

    // Otros scripts (por ejemplo el golpe del jefe) lo usan para detenerlo.
    [HideInInspector] public bool pausado;

    private NavMeshAgent agente;
    private Transform jugador;
    private PlayerHealth vidaJugador;
    private ZombieAudio sonidos;
    private float siguienteAtaque;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        agente.speed = velocidad;
        agente.stoppingDistance = distanciaAtaque * 0.8f;

        sonidos = GetComponent<ZombieAudio>();

        GameObject objetoJugador =
            GameObject.FindGameObjectWithTag("Player");

        if (objetoJugador != null)
        {
            jugador = objetoJugador.transform;
            vidaJugador = objetoJugador.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogError("No se encontró al jugador con Tag Player.");
        }

        if (animador == null)
        {
            animador = GetComponentInChildren<Animator>();
        }
    }

    void Update()
    {
        if (jugador == null || !agente.isOnNavMesh)
            return;

        if (pausado)
        {
            agente.isStopped = true;

            if (animador != null)
                animador.SetBool("Caminando", false);

            return;
        }

        // Distancia en el plano horizontal, ignorando la altura.
        Vector3 diferencia = jugador.position - transform.position;
        diferencia.y = 0f;
        float distancia = diferencia.magnitude;

        if (distancia > distanciaAtaque)
        {
            // Perseguir al jugador.
            agente.isStopped = false;
            agente.SetDestination(jugador.position);

            if (animador != null)
                animador.SetBool("Caminando", true);
        }
        else
        {
            // Detenerse, mirar al jugador y atacar.
            agente.isStopped = true;

            if (diferencia.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(diferencia);

            if (animador != null)
                animador.SetBool("Caminando", false);

            Atacar();
        }
    }

    void Atacar()
    {
        if (vidaJugador == null)
            return;

        if (Time.time >= siguienteAtaque)
        {
            if (animador != null)
                animador.SetTrigger("Atacar");

            if (sonidos != null)
                sonidos.ReproducirAtaque();

            vidaJugador.RecibirDano(dano);

            siguienteAtaque = Time.time + tiempoEntreAtaques;
        }
    }
}