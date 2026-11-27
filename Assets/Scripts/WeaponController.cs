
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

    void Update()
    {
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
        if (recargando || Time.time < siguienteDisparo)
            return;

        if (municionActual <= 0)
        {
            Debug.Log("Sin municion. Presiona R para recargar.");
            return;
        }

        siguienteDisparo = Time.time + tiempoEntreDisparos;
        municionActual--;
        GetComponent<WeaponAudio>()?.ReproducirDisparo();

        Debug.Log("DISPARO! Municion: " +
                  municionActual + "/" + cargadorMaximo);

        RaycastHit impacto;

        if (Physics.Raycast(
            camara.transform.position,
            camara.transform.forward,
            out impacto,
            alcance))
        {
            Debug.Log("Impacto en: " + impacto.collider.name);

            EnemyHealth enemigo =
    impacto.collider.GetComponentInParent<EnemyHealth>();

        if (enemigo != null)
        {
        enemigo.RecibirDano(dano);
        }
        else
        {
        Debug.Log("El objeto no es un enemigo.");
        }
            
        }
        else
        {
            Debug.Log("El disparo no alcanzo ningun objeto.");
        }
    }

    IEnumerator Recargar()
    {
        if (recargando || municionActual == cargadorMaximo)
            yield break;

        recargando = true;

        Debug.Log("Recargando...");

        yield return new WaitForSeconds(tiempoRecarga);

        municionActual = cargadorMaximo;

        Debug.Log("Recarga completada.");

        recargando = false;
    }
}
