using UnityEngine;

public class BallController : MonoBehaviour
{
    public GameObject mensajeUI;     // Texto "REGRESA AL INICIO"
    public Transform puntoInicio;    // Objeto Inicio

    private SpriteRenderer sprite;
    private bool enAgua = false;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        mensajeUI.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("AGUA"))
        {
            enAgua = true;
            // Pelota transparente
            Color c = sprite.color;
            c.a = 0.4f;
            sprite.color = c;

            // Mostrar mensaje
            mensajeUI.SetActive(true);

        }
    }

    void Update()
    {
        if (enAgua)
        {
            // Si regresa al inicio
            if (Vector2.Distance(transform.position, puntoInicio.position) < 0.3f)
            {
                VolverNormal();
            }
        }
    }

    void VolverNormal()
    {
        enAgua = false;

        // Pelota normal
        Color c = sprite.color;
        c.a = 1f;
        sprite.color = c;

        // Ocultar mensaje
        mensajeUI.SetActive(false);
    }
}