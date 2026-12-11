using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [Header("Spawn")]
    public GameObject zombiePrefab;
    public GameObject jefePrefab;
    public Transform[] puntosSpawn;

    [Header("Oleadas")]
    public int oleadaFinal = 10;
    public int zombiesPrimeraOleada = 3;
    public int zombiesExtraPorOleada = 1;
    public int zombiesEscoltaJefe = 5;
    public float pausaInicial = 3f;
    public float pausaEntreOleadas = 5f;
    public float intervaloSpawn = 1f;

    public int OleadaActual { get; private set; }
    public int ZombiesVivos { get; private set; }

    void Start()
    {
        if (zombiePrefab == null || puntosSpawn == null || puntosSpawn.Length == 0)
        {
            Debug.LogError("WaveManager: falta asignar el prefab del zombi o los puntos de spawn.");
            return;
        }

        if (jefePrefab == null)
        {
            Debug.LogWarning("WaveManager: falta asignar el prefab del jefe.");
        }

        StartCoroutine(BucleOleadas());
    }

    bool PartidaTerminada()
    {
        return GameManager.instancia != null && GameManager.instancia.partidaTerminada;
    }

    IEnumerator BucleOleadas()
    {
        yield return new WaitForSeconds(pausaInicial);

        while (!PartidaTerminada())
        {
            OleadaActual++;
            bool esOleadaDelJefe = OleadaActual >= oleadaFinal;

            int cantidad = esOleadaDelJefe
                ? zombiesEscoltaJefe
                : zombiesPrimeraOleada + (OleadaActual - 1) * zombiesExtraPorOleada;

            Debug.Log("OLEADA " + OleadaActual + " (" + cantidad + " zombis)");

            // En la oleada final aparece primero el jefe.
            if (esOleadaDelJefe && jefePrefab != null)
            {
                GenerarZombie(jefePrefab);
                yield return new WaitForSeconds(intervaloSpawn);
            }

            for (int i = 0; i < cantidad; i++)
            {
                if (PartidaTerminada()) yield break;

                GenerarZombie(zombiePrefab);
                yield return new WaitForSeconds(intervaloSpawn);
            }

            // Esperar a que mueran todos los zombis de la oleada.
            yield return new WaitUntil(() => ZombiesVivos <= 0 || PartidaTerminada());

            if (PartidaTerminada()) yield break;

            // Al limpiar la oleada final, el jugador gana.
            if (esOleadaDelJefe)
            {
                if (GameManager.instancia != null)
                    GameManager.instancia.Ganar();

                yield break;
            }

            yield return new WaitForSeconds(pausaEntreOleadas);
        }
    }

    void GenerarZombie(GameObject prefab)
    {
        Transform punto = puntosSpawn[Random.Range(0, puntosSpawn.Length)];

        // Lanza un rayo desde arriba hacia abajo para encontrar el suelo.
        Vector3 posicion = punto.position;
        RaycastHit suelo;

        if (Physics.Raycast(
            punto.position + Vector3.up * 50f,
            Vector3.down,
            out suelo,
            200f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            posicion = suelo.point;
        }
        else
        {
            Debug.LogWarning("No se encontró suelo bajo " + punto.name +
                             ". Revisa que el suelo tenga Collider.");
        }

        GameObject zombie = Instantiate(prefab, posicion, punto.rotation);

        EnemyHealth salud = zombie.GetComponentInChildren<EnemyHealth>();

        if (salud == null)
        {
            Debug.LogError("El prefab no tiene EnemyHealth.");
            Destroy(zombie);
            return;
        }

        ZombiesVivos++;
        salud.OnMuerte += ZombieMurio;
    }

    void ZombieMurio()
    {
        ZombiesVivos--;
    }
}