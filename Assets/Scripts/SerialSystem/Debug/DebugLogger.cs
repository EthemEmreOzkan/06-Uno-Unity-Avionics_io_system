using UnityEngine;
using SerialSystem.Aircraft; 
using System.Text;
using System;

namespace SerialSystem.Monitoring
{
    public class DebugLogger : MonoBehaviour
    {
        [Header("Terminal Kaynakları")]
        public SerialManager inputManager; 
        
        public AircraftOutputManager outputManager;

        [Header("Matrix Akış Hızı")]
        [Range(0.01f, 0.5f)]
        public float logInterval = 0.1f; 

        [Header("Görünüm Filtreleri")]
        public bool showTX = true; 
        public bool showRX = true; 

        private string txPrefix = "<color=#FF3030><b>[TX] >></b></color> "; 
        private string rxPrefix = "<color=#00FFFF><b>[RX] <<</b></color> "; 

        private float _timer;
        private StringBuilder _sb = new StringBuilder();

        private void Update()
        {
            _timer += Time.deltaTime;

            if (_timer >= logInterval)
            {
                _timer = 0;
                if (showTX) LogTX();
                if (showRX) LogRX();
            }
        }

        private void LogTX()
        {
            if (outputManager == null) return;
            
            var p = outputManager.CurrentPacket;

            _sb.Clear();
            
            _sb.Append("<color=#00FF00>"); 
            _sb.Append(ByteToBinary(p.Header));
            _sb.Append("</color> ");

            _sb.Append(ByteToBinary((byte)p.Pitch) + " "); 
            _sb.Append(ByteToBinary((byte)p.Roll) + " ");
            _sb.Append(ByteToBinary(p.Heading) + " ");
            _sb.Append(ByteToBinary(p.Speed) + " ");
            _sb.Append(ByteToBinary(p.Altitude) + " ");
            _sb.Append(ByteToBinary(p.GForce) + " ");
            _sb.Append(ByteToBinary(p.Vibration) + " ");

            _sb.Append("<color=#FF0000>"); 
            _sb.Append(ByteToBinary(p.Footer));
            _sb.Append("</color>");

            Debug.Log(txPrefix + _sb.ToString());
        }

        private void LogRX()
        {
            if (inputManager == null) return;

            var p = inputManager.LastPacket;

            _sb.Clear();

            _sb.Append("<color=#00FF00>");
            _sb.Append(ByteToBinary(p.Header));
            _sb.Append("</color> ");

            _sb.Append(ByteToBinary(p.X) + " ");
            _sb.Append(ByteToBinary(p.Y) + " ");
            _sb.Append(ByteToBinary(p.SecondY) + " ");
            _sb.Append(ByteToBinary(p.pot) + " ");

            _sb.Append("<color=#FF0000>");
            _sb.Append(ByteToBinary(p.Footer));
            _sb.Append("</color>");

            Debug.Log(rxPrefix + _sb.ToString());
        }

        private string ByteToBinary(byte b)
        {
            return Convert.ToString(b, 2).PadLeft(8, '0');
        }
    }
}