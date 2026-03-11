using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GAME : MonoBehaviour
{
    private static GAME instance;

    private int contadorActual = 0;
    private int repeticionesTotales = 0;
    private int nivelIndex = 0;
    private bool segundaEscena = false;

    public TextMeshProUGUI textoRepeticiones; // TEXTO EN PANTALLA

    private readonly string[] niveles = { "NIVEL 1", "NIVEL 2", "NIVEL 3", "NIVEL 4", "NIVEL 5" };

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReiniciarJuego()
    {
        contadorActual = 0;
        nivelIndex = 0;
        segundaEscena = false;
        ActualizarTexto();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string escena = scene.name;

        // Buscar el texto por nombre fijo
        GameObject textoObj = GameObject.Find("TextoRepeticiones");
        if (textoObj != null)
            textoRepeticiones = textoObj.GetComponent<TextMeshProUGUI>();
        else
            textoRepeticiones = null;

        // Determinar el nivel actual
        for (int i = 0; i < niveles.Length; i++)
        {
            if (escena == niveles[i] || escena == niveles[i].Replace(" ", ""))
            {
                nivelIndex = i;
                break;
            }
        }

        // Repeticiones por nivel
        switch (nivelIndex)
        {
            case 0: repeticionesTotales = GameData.repsNivel1; break;
            case 1: repeticionesTotales = GameData.repsNivel2; break;
            case 2: repeticionesTotales = GameData.repsNivel3; break;
            case 3: repeticionesTotales = GameData.repsNivel4; break;
            case 4: repeticionesTotales = GameData.repsNivel5; break;
        }

        ActualizarTexto();
    }

    void ActualizarTexto()
    {
        if (textoRepeticiones != null)
        {
            textoRepeticiones.text = "Repetición " + (contadorActual + 1) + " / " + repeticionesTotales;
        }
    }

    public void RepeticionCompletada()
    {
        string escenaActual = SceneManager.GetActiveScene().name;
        string escenaSinEspacios = niveles[nivelIndex].Replace(" ", "");

        if (escenaActual == niveles[nivelIndex])
        {
            SceneManager.LoadScene(escenaSinEspacios);
        }
        else if (escenaActual == escenaSinEspacios)
        {
            contadorActual++;
            ActualizarTexto();

            if (contadorActual >= repeticionesTotales)
            {
                nivelIndex++;
                contadorActual = 0;

                if (nivelIndex < niveles.Length)
                    SceneManager.LoadScene(niveles[nivelIndex]);
                else
                    SceneManager.LoadScene("Menu");
            }
            else
            {
                SceneManager.LoadScene(niveles[nivelIndex]);
            }
        }
    }
}