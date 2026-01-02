using UnityEngine;

namespace SerialSystem.Core
{
    [CreateAssetMenu(fileName = "NewSerialConfig", menuName = "SerialSystem/Config")]
    public class SerialConfigSO : ScriptableObject
    {
        [Header("Port Settings")]
        [Tooltip("Windows: COM3, COM4")]
        public string portName = "COM5";

        [Tooltip("Arduino: Serial.begin(9600) ile aynı olmalı")]
        public int baudRate = 9600;

        [Tooltip("Okuma zaman aşımı (ms)")]
        public int readTimeout = 500;
        
        [Tooltip("Yazma zaman aşımı (ms)")]
        public int writeTimeout = 500;
    }
}