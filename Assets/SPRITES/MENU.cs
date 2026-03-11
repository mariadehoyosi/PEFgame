using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MENU : MonoBehaviour
{
    [Header("Referencias UI")]
    public TMP_InputField campoNombre;

    private string nombreJugador = "";

    void Start()
    {
        // Cargar nombre guardado
        if (PlayerPrefs.HasKey("NombreJugador"))
        {
            nombreJugador = PlayerPrefs.GetString("NombreJugador");

            if (campoNombre != null)
                campoNombre.text = nombreJugador;
        }

        if (campoNombre != null)
            campoNombre.onValueChanged.AddListener(GuardarNombreAutomatico);
    }

    private void GuardarNombreAutomatico(string nuevoNombre)
    {
        nombreJugador = nuevoNombre;
        PlayerPrefs.SetString("NombreJugador", nombreJugador);
        PlayerPrefs.Save();
    }

    // 🎮 BOTÓN JUGAR
    public void Jugar()
    {
        GAME gameManager = FindObjectOfType<GAME>();
        if (gameManager != null)
            gameManager.ReiniciarJuego();

        SceneManager.LoadScene("NIVEL 1");
    }

    // ⚙️ BOTÓN CALIBRACIÓN
    public void Calibracion()
    {
        SceneManager.LoadScene("CALIBRACION"); // Nombre exacto de tu escena
    }

    // 🏥 BOTÓN MODO CLÍNICO
    public void ModoClinico()
    {
        SceneManager.LoadScene("SUBMENU"); // Escena donde eliges repeticiones
    }
}