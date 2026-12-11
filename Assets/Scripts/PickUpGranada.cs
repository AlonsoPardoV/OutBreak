using UnityEngine;

public class PickupGranada : MonoBehaviour
{
    public int cantidad = 1;
    public float tiempoDeVida = 30f;   // desaparece sola si nadie la recoge
    public AudioClip sonidoRecoger;    // opcional

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (!otro.CompareTag("Player"))
            return;

        GranadaLanzador lanzador = otro.GetComponentInChildren<GranadaLanzador>();

        if (lanzador == null)
            return;

        if (lanzador.AgregarGranadas(cantidad))
        {
            if (sonidoRecoger != null)
                AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position, 0.8f);

            Debug.Log("GRANADA RECOGIDA. Total: " + lanzador.granadas);
            Destroy(gameObject);
        }
    }
}