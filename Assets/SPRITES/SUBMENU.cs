using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SUBMENU : MonoBehaviour
{
    public TMP_Dropdown nivel1Dropdown;
    public TMP_Dropdown nivel2Dropdown;
    public TMP_Dropdown nivel3Dropdown;
    public TMP_Dropdown nivel4Dropdown;
    public TMP_Dropdown nivel5Dropdown;

    public void JUGAR()
    {
        // Guarda los valores seleccionados en GameData
        GameData.repsNivel1 = int.Parse(nivel1Dropdown.options[nivel1Dropdown.value].text);
        GameData.repsNivel2 = int.Parse(nivel2Dropdown.options[nivel2Dropdown.value].text);
        GameData.repsNivel3 = int.Parse(nivel3Dropdown.options[nivel3Dropdown.value].text);
        GameData.repsNivel4 = int.Parse(nivel4Dropdown.options[nivel4Dropdown.value].text);
        GameData.repsNivel5 = int.Parse(nivel5Dropdown.options[nivel5Dropdown.value].text);

        // Carga el primer nivel
        SceneManager.LoadScene("NIVEL 1");
    }
}
