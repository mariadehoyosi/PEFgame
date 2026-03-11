using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Globalization;

public class MAIN : MonoBehaviour
{
    // ===== UI / CUENTA REGRESIVA =====
    public TMP_Text GOText;
    private bool contando = true;

    // ===== MENSAJE AGUA =====
    public TMP_Text mensajeAguaText; // <-- Añade esto

    // ===== LINE RENDERER =====
    public LineRenderer lineRenderer;
    private Vector3 previousDrawPosition;
    private bool isDrawing = false;
    [SerializeField] private float minDrawDistance = 0.02f;

    // ===== CONEXIÓN PYTHON =====
    public UnityClient client;
    public int level = 1;
    public float sendInterval = 0.1f;
    private float sendTimer = 0f;

    // ===== ESTADO =====
    private bool isFalling = false;
    private bool puedeMoverse = false;

    // ===== SUPERFICIE =====
    private bool enAgua = false;
    private bool enTierra = false;

    // ===== DIAMANTES =====
    private int diamantesRecolectados = 0;
    public TMP_Text COUNT;

    // ===== TIEMPO =====
    private float tiempo = 0f;
    public TMP_Text TIME;

    // ===== HOYO =====
    [SerializeField] private float holeRadius = 2f;
    [SerializeField] private float radioPelota = 1f;
    [SerializeField] private float tiempoNecesarioHoyo = 1f;
    private float tiempoSobreHoyo = 0f;

    // ===== RECORRIDO =====
    private List<Vector3> recorrido = new List<Vector3>();
    private float recordInterval = 0.05f;
    private float recordTimer = 0f;

    // ===== POSICIÓN INICIAL =====
    private Vector3 posicionInicial;

    // ===== DETECCIÓN MOUSE SOBRE PELOTA =====
    private bool mouseSobrePelota = false;
    private float distanciaActivacion = 0.5f; // Puedes ajustar este valor
    private bool desbloqueoInicial = false;
    private float tiempoSobrePelota = 0f;
    private float tiempoNecesarioInicial = 1f; // Tiempo que debe estar el mouse sobre la pelota

    // ===== AGUA =====
    private Coroutine parpadeoAguaCoroutine;
    private bool parpadeandoPorAgua = false;
    private Coroutine mensajeAguaCoroutine;

    // Añade estas variables:
    private bool cuentaRegresivaIniciada = false;
    private bool esperandoCuentaRegresiva = false;

    // ===== INPUT MODE =====
    public enum InputMode { Mouse, ArmMotus }
    public InputMode inputMode = InputMode.Mouse;

    [Header("Arm Motus (calibración)")]
    public float Xmin = 0.0f;
    public float Xmax = 5.0f;
    public float Ymin = 0.0f;
    public float Ymax = 5.0f;
    public bool invertX = true;
    public bool invertY = false;

    [Header("Área jugable (World Space)")]
    public Transform bottomLeft;
    public Transform topRight;

    private volatile bool hasRobotSample = false;
    private Vector2 targetPos2D;
    private volatile float lastXRaw;
    private volatile float lastYRaw;

    [Range(0.5f, 2.0f)]
    public float robotSensitivity = 1.0f;

    // =====================================================
    void Start()
    {
        Application.targetFrameRate = 30;

        puedeMoverse = false;
        isFalling = false;
        contando = true;

        recorrido.Clear();

        if (COUNT != null) COUNT.text = "0";
        if (TIME != null) TIME.text = "0";

        if (lineRenderer != null)
            lineRenderer.positionCount = 0;

        posicionInicial = transform.position;

        SetAlpha(1f);

        // NO iniciar la cuenta regresiva aquí
        // StartCoroutine(ContadorInicio());
    }

    // =====================================================
    IEnumerator ContadorInicio()
    {
        GOText.gameObject.SetActive(true);

        GOText.text = "3";
        yield return new WaitForSeconds(1f);
        GOText.text = "2";
        yield return new WaitForSeconds(1f);
        GOText.text = "1";
        yield return new WaitForSeconds(1f);

        GOText.text = "GO";
        puedeMoverse = true;
        contando = false;
        desbloqueoInicial = true;
        esperandoCuentaRegresiva = false;

        yield return new WaitForSeconds(0.7f);
        GOText.gameObject.SetActive(false);
    }

    // =====================================================
    void Update()
    {
        if (isFalling) return;

        Vector3 mouseWorld = GetMouseWorldPosition();

        mouseSobrePelota = Vector2.Distance(mouseWorld, transform.position) <= distanciaActivacion;

        // Desbloqueo inicial: el mouse debe estar sobre la pelota cierto tiempo
        if (!desbloqueoInicial && !cuentaRegresivaIniciada)
        {
            if (mouseSobrePelota)
            {
                tiempoSobrePelota += Time.deltaTime;
                if (tiempoSobrePelota >= tiempoNecesarioInicial)
                {
                    cuentaRegresivaIniciada = true;
                    esperandoCuentaRegresiva = true;
                    StartCoroutine(ContadorInicio());
                }
            }
            else
            {
                tiempoSobrePelota = 0f;
            }
            return;
        }

        // Espera a que termine la cuenta regresiva para permitir movimiento y contador
        if (esperandoCuentaRegresiva || contando) return;

        if (puedeMoverse && mouseSobrePelota)
        {
            tiempo += Time.deltaTime;
            if (TIME != null)
                TIME.text = Mathf.FloorToInt(tiempo).ToString();
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            isDrawing = true;
            lineRenderer.positionCount = 0;
            previousDrawPosition = mouseWorld;
            AddDrawPoint(previousDrawPosition);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDrawing = false;
        }

        if (isDrawing)
        {
            Vector3 pos = mouseWorld;
            if (Vector3.Distance(pos, previousDrawPosition) > minDrawDistance)
            {
                AddDrawPoint(pos);
                previousDrawPosition = pos;
            }
        }

        transform.position = mouseWorld;

        GuardarRecorrido();
        EnviarDatosAPython();
    }

    // =====================================================
    Vector3 GetMouseWorldPosition()
    {
        Vector3 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        pos.z = transform.position.z;
        return pos;
    }

    void AddDrawPoint(Vector3 pos)
    {
        lineRenderer.positionCount++;
        lineRenderer.SetPosition(lineRenderer.positionCount - 1, pos);
    }

    // =====================================================
    void EnviarDatosAPython()
    {
        if (client == null) return;

        sendTimer += Time.deltaTime;

        if (sendTimer >= sendInterval)
        {
            sendTimer = 0f;

            Vector3 pos = transform.position;

            float x = pos.x;
            float y = pos.y;

            client.SendMessageToServer(
                x.ToString(System.Globalization.CultureInfo.InvariantCulture) + "," +
                y.ToString(System.Globalization.CultureInfo.InvariantCulture)
            );
        }
    }

    void GuardarRecorrido()
    {
        recordTimer += Time.deltaTime;
        if (recordTimer >= recordInterval)
        {
            recorrido.Add(transform.position);
            lineRenderer.positionCount = recorrido.Count;
            lineRenderer.SetPosition(recorrido.Count - 1, transform.position);
            recordTimer = 0f;
        }
    }

    // =====================================================
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("AGUA"))
        {
            enAgua = true;
            Debug.Log("ENTRÓ EN AGUA");
            if (!parpadeandoPorAgua)
            {
                parpadeandoPorAgua = true;
                if (parpadeoAguaCoroutine == null)
                    parpadeoAguaCoroutine = StartCoroutine(ParpadeoAgua());
            }
            // Mostrar mensaje "llega a la meta" durante 5 segundos
            if (mensajeAguaCoroutine != null)
                StopCoroutine(mensajeAguaCoroutine);
            mensajeAguaCoroutine = StartCoroutine(MostrarMensajeAgua());
        }

        if (other.CompareTag("TIERRA"))
        {
            enTierra = true;
            Debug.Log("ENTRÓ EN TIERRA");
        }

        if (other.CompareTag("DIAMANTE"))
        {
            RecolectarDiamante(other.gameObject);
        }
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (isFalling) return;

        if (other.CompareTag("GOAL"))
        {
            float distancia = Vector2.Distance(
                transform.position,
                other.transform.position
            );

            // Contacto por radios (NO necesita centro)
            float radioContacto = holeRadius + radioPelota;

            if (distancia <= radioContacto)
            {
                tiempoSobreHoyo += Time.deltaTime;

                if (tiempoSobreHoyo >= tiempoNecesarioHoyo)
                {
                    StartCoroutine(FallIntoHole(other.transform.position));
                }
            }
            else
            {
                tiempoSobreHoyo = 0f;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("GOAL"))
            tiempoSobreHoyo = 0f;

        if (other.CompareTag("AGUA"))
        {
            enAgua = false;
            // No detenemos el parpadeo aquí
        }

        if (other.CompareTag("TIERRA"))
            enTierra = false;
    }

    // Corrutina de parpadeo
    private IEnumerator ParpadeoAgua()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) yield break;

        while (parpadeandoPorAgua)
        {
            SetAlpha(0.3f);
            yield return new WaitForSeconds(0.2f);
            SetAlpha(1f);
            yield return new WaitForSeconds(0.2f);
        }
        SetAlpha(1f); // Asegura que quede opaco al terminar
    }

    // Corrutina para mostrar el mensaje de agua
    private IEnumerator MostrarMensajeAgua()
    {
        if (mensajeAguaText != null)
        {
            mensajeAguaText.text = "HAS PERDIDO" + "                                      " + " LLEGA A LA META PARA TERMINAR EL NIVEL";
            mensajeAguaText.gameObject.SetActive(true);
            yield return new WaitForSeconds(5f);
            mensajeAguaText.gameObject.SetActive(false);
        }
    }

    // =====================================================
    void RecolectarDiamante(GameObject diamante)
    {
        diamantesRecolectados++;

        if (COUNT != null)
            COUNT.text = diamantesRecolectados.ToString();

        Destroy(diamante);
    }

    // =====================================================
    IEnumerator FallIntoHole(Vector3 holePos)
    {
        isFalling = true;

        // Detener el parpadeo al entrar al hoyo
        parpadeandoPorAgua = false;
        if (parpadeoAguaCoroutine != null)
        {
            StopCoroutine(parpadeoAguaCoroutine);
            parpadeoAguaCoroutine = null;
            SetAlpha(1f);
        }

        float t = 0f;
        Vector3 startPos = transform.position;
        Vector3 startScale = transform.localScale;

        while (t < 1f)
        {
            t += Time.deltaTime / 0.7f;
            transform.position = Vector3.Lerp(startPos, holePos, t);
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            yield return null;
        }

        ExportarCSV();
        FindFirstObjectByType<GAME>().RepeticionCompletada();
    }

    // =====================================================
    void ExportarCSV()
    {
        string path = Application.dataPath + "/recorrido_nivel_" + level + ".csv";
        using (var sw = new System.IO.StreamWriter(path))
        {
            sw.WriteLine("tiempo,x,y,nivel");
            float t = 0f;
            foreach (var p in recorrido)
            {
                sw.WriteLine($"{t},{p.x},{p.y},{level}");
                t += recordInterval;
            }
        }
    }

    // =====================================================
    void SetAlpha(float alpha)
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }
    // =================== ROBOT ===================

    public void OnRobotCoord(float xRaw, float yRaw)
    {
        lastXRaw = xRaw;
        lastYRaw = yRaw;
        hasRobotSample = true;
    }

    private Vector2 MapRobotToWorld(float xRaw, float yRaw)
    {
        float nx = Mathf.InverseLerp(Xmin, Xmax, xRaw);
        float ny = Mathf.InverseLerp(Ymin, Ymax, yRaw);

        if (invertX) nx = 1f - nx;
        if (invertY) ny = 1f - ny;

        nx = Mathf.Clamp01(nx);
        ny = Mathf.Clamp01(ny);

        float xW = Mathf.Lerp(bottomLeft.position.x, topRight.position.x, nx);
        float yW = Mathf.Lerp(bottomLeft.position.y, topRight.position.y, ny);

        return new Vector2(xW, yW);
    }
}