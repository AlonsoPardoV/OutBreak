
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoResultado;

    public PlayerHealth jugador;
    public WeaponController arma;

    void Start()
    {
        textoResultado.text = "";
    }

    void Update()
    {
        if (jugador != null)
            textoVida.text = "VIDA: " + jugador.vidaActual;

        if (arma != null)
            textoMunicion.text = "MUNICIÓN: " +
                arma.municionActual + " / " +
                arma.cargadorMaximo;

        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada)
        {
            if (jugador != null && jugador.vidaActual <= 0)
                textoResultado.text = "¡HAS PERDIDO!";
            else
                textoResultado.text = "¡VICTORIA!";
        }
    }
}
