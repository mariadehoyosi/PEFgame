using System;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using System.Globalization;

public class UnityClient : MonoBehaviour
{
    public static UnityClient Instance;

    public string host = "127.0.0.1";
    public int port = 12345;

    private TcpClient client;
    private NetworkStream stream;
    private byte[] buffer = new byte[1024];

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Connect();
    }

    void Update()
    {
        ReceiveData();
    }

    void Connect()
    {
        try
        {
            client = new TcpClient(host, port);
            stream = client.GetStream();
            Debug.Log("[UNITY] Connected to Python");
        }
        catch (Exception e)
        {
            Debug.LogError(e.Message);
        }
    }

    void ReceiveData()
    {
        if (client == null || !client.Connected || !stream.DataAvailable)
            return;

        int bytes = stream.Read(buffer, 0, buffer.Length);
        string message = Encoding.ASCII.GetString(buffer, 0, bytes).Trim();

        Debug.Log("[UNITY] Received: " + message);

        if (message.StartsWith("DATA:"))
        {
            string data = message.Replace("DATA:", "");
            AnalizarRecorrido(data);
        }
    }

    // 🔹 Enviar mensaje genérico a Python
    public void SendMessageToPython(string message)
    {
        if (client == null || !client.Connected) return;

        byte[] data = Encoding.ASCII.GetBytes(message + "\n");
        stream.Write(data, 0, data.Length);
    }

    // 🔹 Enviar punto del recorrido
    public void EnviarPunto(Vector2 pos, float tiempo)
    {
        string msg = $"SAVE:{pos.x.ToString(CultureInfo.InvariantCulture)}," +
                     $"{pos.y.ToString(CultureInfo.InvariantCulture)}," +
                     $"{tiempo.ToString(CultureInfo.InvariantCulture)}";

        SendMessageToPython(msg);
    }

    // 🔹 Pedir recorrido
    public void PedirRecorrido()
    {
        SendMessageToPython("GET");
    }

    // 🔹 Limpiar datos
    public void LimpiarDatos()
    {
        SendMessageToPython("CLEAR");
    }

    void AnalizarRecorrido(string data)
    {
        string[] puntos = data.Split(';');

        foreach (string p in puntos)
        {
            Debug.Log("[PUNTO] " + p);
        }
    }

    void OnApplicationQuit()
    {
        SendMessageToPython("CLOSE");

        if (stream != null) stream.Close();
        if (client != null) client.Close();
    }
    // UNITY CLIENT
    public void SendMessageToServer(string message)
    {
        if (client == null || !client.Connected) return;

        try
        {
            byte[] data = Encoding.ASCII.GetBytes(message + "\n");
            stream.Write(data, 0, data.Length);
        }
        catch (Exception e)
        {
            Debug.LogError("[UNITY] Send error: " + e.Message);
        }
    }
}
