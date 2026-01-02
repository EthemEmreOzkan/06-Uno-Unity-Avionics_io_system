using UnityEngine;
using System.IO.Ports;
using System;
using System.Collections.Generic;

namespace SerialSystem.Core
{
    public class SerialConnector : MonoBehaviour
    {
        [Header("Bağlantı Ayarları")]
        public string portName = "COM3";
        public int baudRate = 115200;

        public Action<List<byte>> OnDataReceived;

        private SerialPort _serialPort;
        private List<byte> _byteBuffer = new List<byte>();

        void Start() => Connect();

        public void Connect()
        {
            if (_serialPort != null && _serialPort.IsOpen) _serialPort.Close();

            try
            {
                _serialPort = new SerialPort(portName, baudRate);
                
                _serialPort.ReadTimeout = 50;
                _serialPort.WriteTimeout = 50;
                
                _serialPort.DtrEnable = true;
                _serialPort.RtsEnable = true;
                
                _serialPort.Open();
                _serialPort.DiscardInBuffer(); 
                
                Debug.Log($"<color=green>Seri Port Açıldı: {portName}</color>");
            }
            catch (Exception e)
            {
                Debug.LogError($"Port Hatası: {e.Message}");
            }
        }

        void Update()
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    int bytesToRead = _serialPort.BytesToRead;
                    if (bytesToRead > 0)
                    {
                        byte[] tempBuffer = new byte[bytesToRead];
                        int readCount = _serialPort.Read(tempBuffer, 0, bytesToRead);

                        if (readCount > 0)
                        {
                            for (int i = 0; i < readCount; i++)
                                _byteBuffer.Add(tempBuffer[i]);
                            OnDataReceived?.Invoke(_byteBuffer);
                        }
                    }
                }
                catch { /* Timeout vb. hataları yoksay */ }
            }
        }

        public void SendData(byte[] data)
        {
            if (_serialPort != null && _serialPort.IsOpen)
            {
                try
                {
                    _serialPort.Write(data, 0, data.Length);
                }
                catch (Exception e)
                {
                    Debug.LogWarning($"Veri Gönderilemedi: {e.Message}");
                }
            }
        }

        private void OnDestroy()
        {
            if (_serialPort != null && _serialPort.IsOpen) _serialPort.Close();
        }
    }
}