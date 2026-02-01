using System;
using UnityEngine;
using UnityEngine.UI;

public class RowingSender : MonoBehaviour
{
    public SerialController serialController;
    public Slider slider;

    [Header("Communication Settings")]
    public float sendIntervalMs = 100f; // Interval in milliseconds
    private float nextSendTime = 0f;
    
    private void Awake()
    {
        //slider.onValueChanged.AddListener(SendRowingData);
    }

    private void SendRowingData(float arg0)
    {
        string data = ((int)arg0).ToString();
        //Debug.Log(data);
        serialController.SendSerialMessage(data);
    }

    private void Update()
    {
        if (Time.time >= nextSendTime) {
            SendDataToArduino();
            // Set the next time to send (Convert ms to seconds)
            nextSendTime = Time.time + (sendIntervalMs / 1000f);
        }
    }

    void SendDataToArduino()
    {
        SendRowingData(slider.value);
    }
    
    public void Update2()
    {
        string message = serialController.ReadSerialMessage();

        Debug.Log($"Sensor Data: {message}");

        // if (message == null)
        //     return;
        //
        // float value = 0;
        //
        // if (!float.TryParse(message, out value))
        // {
        //     value = 0;
        // }
        //
        // bool isTouchOn = value > 0;
        //
        // OnMessage?.Invoke(isTouchOn);
    }
}
