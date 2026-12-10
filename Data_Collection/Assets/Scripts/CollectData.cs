using System;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.InputSystem;
using System.IO;
using System.Net;
using UnityEngine.Networking;

public class CollectData : MonoBehaviour
{

    [SerializeField] private GameObject player;
    private PlayerController controller;
    
    private InputAction sendData;

    private float savePeriod = 0f;

    private class savedData
    {
        public float SessionLength;
        public double frameRate;

        public float playerX;
        public float playerY;
        public float playerZ;
        
        public float playerRotX;
        public float playerRotY;
    }
    
    private int frameCounter = 0;
    private float lastLogTime = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        controller = player.GetComponent<PlayerController>();
        sendData = InputSystem.actions.FindAction("LogData");
        
        string filePath = Path.Combine(UnityEngine.Application.persistentDataPath, "saveData.json");
        StreamWriter wipe = new StreamWriter(filePath, false);
        wipe.Close();
        
        lastLogTime = Time.realtimeSinceStartup;
        
    }

    // Update is called once per frame
    void Update()
    {
        frameCounter++;
        
        if (savePeriod > 0f)
        {
            savePeriod -= Time.deltaTime;
        }
        else
        {
            savePeriod = 1f;
            LogData();
        }
    }

    public void LogData()
    {
        float timeSinceLastLog = Time.realtimeSinceStartup - lastLogTime;
        double averageFps = Mathf.Round((frameCounter / timeSinceLastLog) * 10f) / 10f;
        frameCounter = 0;

        lastLogTime = Time.realtimeSinceStartup;
        
        savedData data = new savedData();
        data.SessionLength = lastLogTime;
        data.frameRate = averageFps;
        data.playerX = player.transform.position.x;
        data.playerY = player.transform.position.y;
        data.playerZ = player.transform.position.z;
        data.playerRotX = player.transform.rotation.eulerAngles.y;
        data.playerRotY = controller.lookTargetY;
        
        
        string JSON = JsonUtility.ToJson(data);
        Debug.Log(JSON);    
        
        string filePath = Path.Combine(UnityEngine.Application.persistentDataPath, "saveData.json");
        
        StreamWriter writer = new StreamWriter(filePath, true);
        writer.WriteLine(JSON);
        writer.Close();
        

    }

    private void OnApplicationQuit()
    {
        UnityWebRequest.Post("https://mixpanel.com", "");
    }
}
