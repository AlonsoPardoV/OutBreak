
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidad = 2f;
    public float distanciaAtaque = 1.5f;

    [Header("Ataque")]
    public int dano = 10;
    public float tiempoEntreAtaques = 1f;

    [Header("Animaciones")]
    public Animator animador;

    private Transform jugador;
    private PlayerHealth vidaJugador;
    private float siguienteAtaque;

    void Start()
    {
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

        // Busca el Animator en este objeto o en sus hijos.
        if (animador == null)
        {
            animador = GetComponentInChildren<Animator>();
        }

        if (animador == null)
        {
            Debug.LogError("No se encontró el Animator del zombi.");
        }
    }

    void Update()
    {
        if (jugador == null)
            return;

        float distancia = Vector3.Distance(
            transform.position,
            jugador.position
        );

        Vector3 direccion = jugador.position - transform.position;
        direccion.y = 0;

        if (direccion.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        if (distancia > distanciaAtaque)
        {
            // Perseguir al jugador.
            transform.position = Vector3.MoveTowards(
                transform.position,
                new Vector3(
                    jugador.position.x,
                    transform.position.y,
                    jugador.position.z
                ),
                velocidad * Time.deltaTime
            );

            // Activar animación de caminar.
            if (animador != null)
                animador.SetBool("Caminando", true);
        }
        else
        {
            // Dejar de caminar.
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
            // Activar animación de ataque.
            if (animador != null)
                animador.SetTrigger("Atacar");

            // Hacer daño al jugador.
            vidaJugador.RecibirDano(dano);

            siguienteAtaque = Time.time + tiempoEntreAtaques;

            Debug.Log("¡El zombi atacó al jugador!");
        }
    }
}
