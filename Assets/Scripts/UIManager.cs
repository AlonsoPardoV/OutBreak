using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoOleada;
    public TextMeshProUGUI textoResultado;

    public PlayerHealth jugador;
    public WeaponController arma;
    public WaveManager oleadas;

    void Start()
    {
        if (textoResultado != null)
            textoResultado.text = "";
    }

    void Update()
    {
        if (jugador != null && textoVida != null)
            textoVida.text = "VIDA: " + jugador.vidaActual;

        if (arma != null && textoMunicion != null)
            textoMunicion.text = "MUNICIÓN: " +
                arma.municionActual + " / " +
                arma.cargadorMaximo;

        if (oleadas != null && textoOleada != null)
        {
            if (oleadas.OleadaActual == 0)
                textoOleada.text = "PREPÁRATE...";
            else
                textoOleada.text = "OLEADA " + oleadas.OleadaActual +
                                   "  |  ZOMBIS: " + oleadas.ZombiesVivos;
        }

        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada &&
            textoResultado != null)
        {
            int oleada = oleadas != null ? oleadas.OleadaActual : 0;

            textoResultado.text = "¡HAS PERDIDO!\n" +
                                  "Llegaste a la oleada " + oleada + "\n" +
                                  "Pulsa ENTER para reiniciar";
        }
    }
}