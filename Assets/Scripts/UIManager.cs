using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI textoVida;
    public TextMeshProUGUI textoMunicion;
    public TextMeshProUGUI textoGranadas;
    public TextMeshProUGUI textoOleada;
    public TextMeshProUGUI textoResultado;

    public PlayerHealth jugador;
    public WeaponController arma;
    public GranadaLanzador lanzador;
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

        if (lanzador != null && textoGranadas != null)
            textoGranadas.text = "GRANADAS: " + lanzador.granadas +
                                 " / " + lanzador.maximo;

        if (oleadas != null && textoOleada != null)
        {
            if (oleadas.OleadaActual == 0)
            {
                textoOleada.text = "PREPÁRATE...";
            }
            else if (oleadas.OleadaActual >= oleadas.oleadaFinal)
            {
                textoOleada.text = "OLEADA FINAL: ¡JEFE!  |  ZOMBIS: " + oleadas.ZombiesVivos;
            }
            else
            {
                textoOleada.text = "OLEADA " + oleadas.OleadaActual + " / " + oleadas.oleadaFinal +
                                   "  |  ZOMBIS: " + oleadas.ZombiesVivos;
            }
        }

        if (GameManager.instancia != null &&
            GameManager.instancia.partidaTerminada &&
            textoResultado != null)
        {
            int oleada = oleadas != null ? oleadas.OleadaActual : 0;

            if (GameManager.instancia.victoria)
            {
                textoResultado.text = "¡VICTORIA!\n" +
                                      "Sobreviviste a las " + oleada + " oleadas\n" +
                                      "Pulsa ENTER para jugar de nuevo";
            }
            else
            {
                textoResultado.text = "¡HAS PERDIDO!\n" +
                                      "Llegaste a la oleada " + oleada + "\n" +
                                      "Pulsa ENTER para reiniciar";
            }
        }
    }
}