using System;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Collections.Generic;
using UnityEngine;

public class TcpJsonReceiver : MonoBehaviour
{
    [SerializeField] private int port = 5005;
    [SerializeField] private int boardWidth = 6;
    [SerializeField] private int boardHeight = 6;

    private TcpListener tcpListener;
    private TcpClient activeClient;
    private Thread listenerThread;
    private volatile bool isRunning;

    private readonly ConcurrentQueue<string> receivedMessages =
        new ConcurrentQueue<string>();

    private readonly ConcurrentQueue<string> statusMessages =
        new ConcurrentQueue<string>();

    // Each entry represents one complete camera-frame snapshot.
    public readonly ConcurrentQueue<tile[]> snapshotQueue =
        new ConcurrentQueue<tile[]>();

    // Called by StartPuzzle1.
    public void StartListening()
    {
        if (isRunning)
            return;

        try
        {
            tcpListener = new TcpListener(
                IPAddress.Loopback, port
            );

            tcpListener.Start();
            isRunning = true;

            listenerThread = new Thread(ListenForConnections);
            listenerThread.IsBackground = true;
            listenerThread.Start();

            Debug.Log($"TCP listener started on port {port}.");
        }
        catch (Exception exception)
        {
            isRunning = false;
            Debug.LogError("TCP startup error: " + exception.Message);
        }
    }

    private void Update()
    {
        while (statusMessages.TryDequeue(out string status))
        {
            Debug.Log(status);
        }

        while (receivedMessages.TryDequeue(out string json))
        {
            ParseAndValidate(json);
        }
    }

    private void ListenForConnections()
    {
        try
        {
            while (isRunning)
            {
                TcpClient client = tcpListener.AcceptTcpClient();

                activeClient = client;

                statusMessages.Enqueue("Python sender connected.");

                HandleClient(client);

                activeClient = null;
            }
        }
        catch (SocketException exception)
        {
            if (isRunning)
                statusMessages.Enqueue("TCP error: " + exception.Message);
        }
        catch (Exception exception)
        {
            if (isRunning)
                statusMessages.Enqueue("Listener error: " + exception.Message);
        }
    }

    private void HandleClient(TcpClient client)
    {
        try
        {
            using (client)
            using (NetworkStream stream = client.GetStream())
            using (StreamReader reader = new StreamReader(stream))
            {
                while (isRunning)
                {
                    string line = reader.ReadLine();

                    if (line == null)
                        break;

                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        receivedMessages.Enqueue(line);
                    }
                }
            }
        }
        catch (IOException exception)
        {
            if (isRunning)
                statusMessages.Enqueue("Connection ended: " + exception.Message);
        }
        finally
        {
            statusMessages.Enqueue("Python sender disconnected.");
        }
    }

    private void ParseAndValidate(string json)
    {
        TileMessage message;

        try
        {
            message = JsonUtility.FromJson<TileMessage>(json);
        }
        catch (Exception exception)
        {
            Debug.LogWarning("Invalid JSON: " + exception.Message);
            return;
        }

        if (message == null || message.tiles == null)
        {
            Debug.LogWarning("Invalid message: missing tiles array.");
            return;
        }

        List<tile> newSnapshot = new List<tile>();

        foreach (TileData data in message.tiles)
        {
            if (data == null)
                continue;

            if (!ValidateTile(data))
                continue;

            tile newTile = new tile(
                data.id,
                data.x_coord,
                data.y_coord,
                data.orientation_norm,
                null,
                false
            );

            newSnapshot.Add(newTile);
        }

        // Enqueue the entire frame as one snapshot.
        snapshotQueue.Enqueue(newSnapshot.ToArray());
    }

    private bool ValidateTile(TileData data)
    {
        if (data.id < 0)
            return false;

        if (data.x_coord < 0 || data.x_coord >= boardWidth)
            return false;

        if (data.y_coord < 0 || data.y_coord >= boardHeight)
            return false;

        return true;
    }

    public void StopListening()
    {
        if (!isRunning)
            return;

        isRunning = false;

        if (activeClient != null)
        {
            activeClient.Close();
            activeClient = null;
        }

        if (tcpListener != null)
        {
            tcpListener.Stop();
            tcpListener = null;
        }

        if (listenerThread != null && listenerThread.IsAlive)
        {
            listenerThread.Join(1000);
        }

        listenerThread = null;
    }

    private void OnDestroy()
    {
        StopListening();
    }

    [Serializable]
    public class TileMessage
    {
        public int tile;
        public TileData[] tiles;
    }

    [Serializable]
    public class TileData
    {
        public int id;
        public int x_coord;
        public int y_coord;
        public int orientation_norm;
    }
}
