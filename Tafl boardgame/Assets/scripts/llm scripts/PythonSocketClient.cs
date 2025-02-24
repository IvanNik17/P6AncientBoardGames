using System;
using UnityEngine;
using System.Net.Sockets;
using System.Text;
using System.Collections;
using System.Diagnostics;
using UnityEditor;

public class PythonSocketClient : MonoBehaviour
{
    private TcpClient _client;
    private NetworkStream _stream;
    private string _serverIp = "127.0.0.1"; //Python server IP
    private int port = 65432; //Python server port
    private Process pythonProcess;  // Keep track of the Python process

    void Start()
    {
        //StartPythonScript();
        StartCoroutine(SendGameData());
    }

    IEnumerator SendGameData()
    {
        var GameState = new
        {
            pastPositions = new string[] { "A1", "B2", "C3" },
            currentPositions = new string[] { "D4", "E5" },
            turn = "Player1"
        };

        // Convert game data to JSON string
        string jsonData = JsonUtility.ToJson(GameState);
        byte[] dataToSend = Encoding.UTF8.GetBytes(jsonData);

        try
        {
            _client = new TcpClient(_serverIp, port);
            _stream = _client.GetStream();

            // Send data to Python
            _stream.Write(dataToSend, 0, dataToSend.Length);

            // Read response from Python
            byte[] responseBuffer = new byte[1024];
            int bytesRead = _stream.Read(responseBuffer, 0, responseBuffer.Length);
            string responseData = Encoding.UTF8.GetString(responseBuffer, 0, bytesRead);

            // Handle the response
            UnityEngine.Debug.Log("Response from Python: " + responseData);
        }
        catch (Exception e)
        {
            UnityEngine.Debug.LogError("Error during communication: " + e.Message);
        }
        finally
        {
            // Close connection
            if (_client != null && _client.Connected)
            {
                _stream.Close();
                _client.Close();
            }
        }

        yield return null;
    }
}