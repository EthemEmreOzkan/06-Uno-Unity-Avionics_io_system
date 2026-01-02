using UnityEngine;
using SerialSystem.Logic;
using SerialSystem.Core; // SerialManager burada tanımlı olmalı

namespace SerialSystem.Aircraft
{
    public class AircraftInputManager : MonoBehaviour
    {
        [Header("Veri Kaynağı")]
        // ARTIK SERIAL CONNECTOR DEĞİL, SERIAL MANAGER KULLANIYORUZ
        public SerialManager inputManager; 

        [Header("Hassasiyet Ayarları")]
        [Range(1f, 3f)] public float sensitivityCurve = 1.5f; 
        public float smoothness = 10f;
        public float deadzone = 0.05f;

        [Header("Input Ayarları")]
        public bool invertPitch = false;
        public bool invertYaw = false;
        public bool invertRoll = false;

        // --- PUBLIC ERIŞIM ---
        public float AxisX { get; private set; }
        public float AxisY { get; private set; }
        public float Roll { get; private set; }
        public float Throttle { get; private set; }

        // --- INTERNAL ---
        private float _targetAxisX, _targetAxisY, _targetRoll, _targetThrottle;

        private void Update()
        {
            // 1. VERİYİ KAYNAĞINDAN AL
            if (inputManager != null)
            {
                // DebugLogger'ın okuduğu AYNI paketi okuyoruz.
                // SerialManager zaten bunu işledi, bize sadece kullanmak kaldı.
                InputPacket packet = inputManager.LastPacket;
                HandlePacket(packet);
            }

            // 2. FİZİK YUMUŞATMA (LERP)
            float dt = Time.deltaTime * smoothness;
            AxisX = Mathf.Lerp(AxisX, (invertPitch ? -_targetAxisX : _targetAxisX), dt);      
            AxisY = Mathf.Lerp(AxisY, (invertYaw ? -_targetAxisY : _targetAxisY), dt);      
            Roll = Mathf.Lerp(Roll, (invertRoll ? -_targetRoll : _targetRoll), dt);     
            Throttle = Mathf.Lerp(Throttle, _targetThrottle, dt);
        }

        // Paketi fizik değerlerine çeviren fonksiyon
        private void HandlePacket(InputPacket packet)
        {
            // Header kontrolüne gerek yok, SerialManager zaten kontrol etti.
            
            _targetAxisX = ProcessInput(packet.X);
            _targetAxisY = ProcessInput(packet.Y);
            _targetRoll = ProcessInput(packet.SecondY);
            _targetThrottle = Mathf.Clamp01(packet.pot / 255f);
        }

        private float ProcessInput(byte rawValue)
        {
            float value = Mathf.InverseLerp(0, 255, rawValue) * 2f - 1f;
            
            // Deadzone kontrolü
            if (Mathf.Abs(value) < deadzone) return 0f;
            
            // Hassasiyet eğrisi (Kare kök veya üs alma ile kontrol hissi)
            value = Mathf.Sign(value) * ((Mathf.Abs(value) - deadzone) / (1f - deadzone));
            return Mathf.Sign(value) * Mathf.Pow(Mathf.Abs(value), sensitivityCurve);
        }
    }
}