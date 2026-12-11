using UnityEngine;

public class GranadaLanzador : MonoBehaviour
{
    [Header("Granadas")]
    public GameObject granadaPrefab;
    public Camera camara;
    public int granadas = 2;           // las que tienes al empezar
    public int maximo = 5;

    [Header("Lanzamiento")]
    public float fuerza = 14f;
    public float fuerzaVertical = 3f;
    public float tiempoEntreLanzamientos = 0.8f;
    public AudioClip sonidoLanzar;     // opcional

    private float siguienteLanzamiento;

    void Awake()
    {
        if (camara == null)
            camara = Camera.main;
    }

    void Update()
    {
        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada)
            return;

        // No lanzar si el cursor está liberado (por ejemplo, tras pulsar Escape).
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        // Botón derecho del mouse.
        if (Input.GetMouseButtonDown(1))
        {
            Lanzar();
        }
    }

    void Lanzar()
    {
        if (granadas <= 0 || Time.time < siguienteLanzamiento)
            return;

        if (granadaPrefab == null || camara == null)
        {
            Debug.LogError("GranadaLanzador: falta asignar el prefab de la granada o la cámara.");
            return;
        }

        siguienteLanzamiento = Time.time + tiempoEntreLanzamientos;
        granadas--;

        Vector3 posicion = camara.transform.position + camara.transform.forward * 0.8f;
        GameObject granada = Instantiate(granadaPrefab, posicion, Quaternion.identity);

        // La granada no debe chocar con el jugador que la lanza.
        Collider colisionGranada = granada.GetComponent<Collider>();

        if (colisionGranada != null)
        {
            foreach (Collider propio in GetComponentsInParent<Collider>())
                Physics.IgnoreCollision(colisionGranada, propio);
        }

        Rigidbody rb = granada.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                camara.transform.forward * fuerza + Vector3.up * fuerzaVertical,
                ForceMode.VelocityChange);
        }

        if (sonidoLanzar != null)
            AudioSource.PlayClipAtPoint(sonidoLanzar, posicion, 0.8f);

        Debug.Log("Granada lanzada. Quedan: " + granadas);
    }

    // Devuelve false si ya tienes el máximo (así la granada del suelo no se pierde).
    public bool AgregarGranadas(int cantidad)
    {
        if (granadas >= maximo)
            return false;

        granadas = Mathf.Min(maximo, granadas + cantidad);
        return true;
    }
}