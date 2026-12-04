using UnityEngine;
using System.Collections;

public class WeaponController : MonoBehaviour
{
    [Header("Disparo")]
    public Camera camara;
    public float alcance = 50f;
    public int dano = 25;
    public float tiempoEntreDisparos = 0.25f;

    [Header("Municion")]
    public int cargadorMaximo = 12;
    public int municionActual = 12;
    public float tiempoRecarga = 1.5f;

    private float siguienteDisparo;
    private bool recargando = false;
    private WeaponAudio audioArma;
    private WeaponAnimation animacionArma;

    void Awake()
    {
        audioArma = GetComponent<WeaponAudio>();
        animacionArma = GetComponentInChildren<WeaponAnimation>();
    }

    void Update()
    {
        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada)
            return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartCoroutine(Recargar());
        }

        if (Input.GetMouseButtonDown(0))
        {
            Disparar();
        }
    }

    void Disparar()
    {
        // No disparar si el cursor está liberado (por ejemplo, tras pulsar Escape).
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (recargando || Time.time < siguienteDisparo)
            return;

        if (municionActual <= 0)
        {
            Debug.Log("Sin municion. Presiona R para recargar.");
            return;
        }

        siguienteDisparo = Time.time + tiempoEntreDisparos;
        municionActual--;

        if (audioArma != null)
            audioArma.ReproducirDisparo();

        if (animacionArma != null)
            animacionArma.AnimarDisparo();

        // Lanza el rayo y obtiene TODOS los impactos, ordenados de cerca a lejos.
        RaycastHit[] impactos = Physics.RaycastAll(
            camara.transform.position,
            camara.transform.forward,
            alcance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore);

        System.Array.Sort(impactos, (a, b) => a.distance.CompareTo(b.distance));

        bool algoGolpeado = false;

        foreach (RaycastHit impacto in impactos)
        {
            // Ignorar todo lo que pertenezca al jugador (cuerpo, arma, manos).
            if (impacto.collider.GetComponentInParent<PlayerHealth>() != null)
                continue;

            algoGolpeado = true;
            Debug.Log("Impacto en: " + impacto.collider.name);

            EnemyHealth enemigo =
                impacto.collider.GetComponentInParent<EnemyHealth>();

            if (enemigo != null)
            {
                enemigo.RecibirDano(dano);
            }

            break; // solo el primer objeto válido recibe el disparo
        }

        if (!algoGolpeado)
        {
            Debug.Log("El disparo no alcanzó nada.");
        }
    }

    IEnumerator Recargar()
    {
        if (recargando || municionActual == cargadorMaximo)
            yield break;

        recargando = true;

        Debug.Log("Recargando...");

        if (audioArma != null)
            audioArma.ReproducirRecarga();

        if (animacionArma != null)
            animacionArma.AnimarRecarga(tiempoRecarga);

        yield return new WaitForSeconds(tiempoRecarga);

        municionActual = cargadorMaximo;

        Debug.Log("Recarga completada.");

        recargando = false;
    }
}