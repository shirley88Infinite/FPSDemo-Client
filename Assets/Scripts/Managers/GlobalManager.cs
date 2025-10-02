using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlobalManager : MonoBehaviour
{   
    public static GlobalManager Instance;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    
    private static void OnInit()
    {
        if (Instance == null)
        {
            var GlobalManager = new GameObject("GlobalManager");
            Instance = GlobalManager.AddComponent<GlobalManager>();
            var SocketManager = new GameObject("SocketManager");
            Instance.clientSocket = SocketManager.AddComponent<ClientSocket>();
        }
    }

   public ClientSocket clientSocket;
    void Start()
    {
        OnInit();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
