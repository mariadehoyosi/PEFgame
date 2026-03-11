using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CALIBRACION : MonoBehaviour
{
    public TMP_Text instrucciones;

    private Vector2 puntoMin;
    private Vector2 puntoMax;

    private bool minGuardado = false;
    private bool maxGuardado = false;

    void Start()
    {
        instrucciones.text = "Coloca el cursor en el punto MÁS A LA IZQUIERDA y MÁS ABAJO que puedas alcanzar y presiona GUARDAR MIN";
    }

    Vector2 ObtenerPosicion()
    {
        Vector2 pos = Input.mousePosition;
        pos = Camera.main.ScreenToWorldPoint(pos);
        return pos;
    }

    public void GuardarMin()
    {
        puntoMin = ObtenerPosicion();
        minGuardado = true;

        instrucciones.text = "Ahora mueve el cursor al punto MÁS A LA DERECHA y MÁS ARRIBA y presiona GUARDAR MAX";

        Debug.Log("MIN GUARDADO: " + puntoMin);
    }

    public void GuardarMax()
    {
        puntoMax = ObtenerPosicion();
        maxGuardado = true;

        instrucciones.text = "Área lista. Presiona CONFIRMAR ÁREA";

        Debug.Log("MAX GUARDADO: " + puntoMax);
    }

    public void ConfirmarArea()
    {
        if (!minGuardado || !maxGuardado)
        {
            Debug.Log("Falta calibrar un punto");
            return;
        }

        float minX = Mathf.Min(puntoMin.x, puntoMax.x);
        float maxX = Mathf.Max(puntoMin.x, puntoMax.x);
        float minY = Mathf.Min(puntoMin.y, puntoMax.y);
        float maxY = Mathf.Max(puntoMin.y, puntoMax.y);

        PlayerPrefs.SetFloat("MinX", minX);
        PlayerPrefs.SetFloat("MaxX", maxX);
        PlayerPrefs.SetFloat("MinY", minY);
        PlayerPrefs.SetFloat("MaxY", maxY);

        PlayerPrefs.Save();

        Debug.Log("AREA GUARDADA");

        SceneManager.LoadScene("Menu");
    }
}