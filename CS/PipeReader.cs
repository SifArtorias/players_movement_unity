using System;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading;
using UnityEngine;

public class PipeReader : MonoBehaviour
{
    private Thread pipeThread;

    void Start()
    {
        pipeThread = new Thread(ReadPipe);
        pipeThread.Start();
    }

    void ReadPipe()
    {
        try
        {
            // Unity = serveur
            using (var pipe = new NamedPipeServerStream("UnityMediaPipeBody", PipeDirection.In))
            {
                Debug.Log("Waiting for Python to connect...");
                pipe.WaitForConnection(); // Stop until python connection

                using (var reader = new BinaryReader(pipe))
                {
                    while (true)
                    {
                        int length = reader.ReadInt32();
                        string msg = Encoding.UTF8.GetString(reader.ReadBytes(length));
                        Debug.Log("Python says: " + msg);
                    }
                }
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("Pipe closed or error: " + e.Message);
        }
    }

    void OnApplicationQuit()
    {
        if (pipeThread != null && pipeThread.IsAlive)
            pipeThread.Abort();
    }
}