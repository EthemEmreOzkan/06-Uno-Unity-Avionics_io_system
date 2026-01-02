using UnityEngine;
using SerialSystem.Core;
using SerialSystem.Logic; 

namespace SerialSystem.Aircraft
{
    [RequireComponent(typeof(Rigidbody))] // Rigidbody şart
    public class AircraftOutputManager : MonoBehaviour
    {
        [Header("Bağlantı Ayarları")]
        public SerialConnector connector;
        public Transform dataTarget; 

        [Header("Telemetri (İzleme)")]
        public float currentSpeed; 
        
        [Header("Efektler")]
        [Range(0, 5)] public int VisualGForce = 0; 
        public bool enableVibration = true;
        [Range(0f, 1f)] public float vibrationPower = 0f; 

        [Header("İletişim")]
        [Range(0.02f, 1f)] public float sendRate = 0.05f; 

        // Bellek tahsisini sadece bir kere yapıyoruz
        private byte[] _sendBuffer; 
        private float _timer;
        
        // Verileri tutan private değişken
        private OutputPacket _cachedData;
        private Rigidbody _rb; // Hız vektörü için gerekli

        // DebugLogger'ın erişebilmesi için dışarı açıyoruz (Read-Only)
        public OutputPacket CurrentPacket => _cachedData;

        private void Start()
        {
            if (dataTarget == null) dataTarget = transform;
            
            _rb = GetComponent<Rigidbody>(); // Rigidbody'yi al

            // 11 Byte'lık buffer (Header + 9 Data + Footer)
            // Önceki 9 byte idi, FpmX ve FpmY eklendiği için 11 oldu.
            _sendBuffer = new byte[11]; 

            _cachedData = new OutputPacket();
            _cachedData.Initialize();
        }

        private void Update()
        {
            if (connector == null) return;

            _timer += Time.deltaTime;
            if (_timer >= sendRate)
            {
                _timer = 0;
                SendUpdate();
            }
        }

        private void SendUpdate()
        {
            CalculatePhysicsData();
            FillBuffer();
            connector.SendData(_sendBuffer);
        }

        private void CalculatePhysicsData()
        {
            // --- 1. ROTATION ---
            float rawPitch = -CheckAngle(dataTarget.localEulerAngles.x);
            float rawRoll = CheckAngle(dataTarget.localEulerAngles.z);

            _cachedData.Pitch = (sbyte)Mathf.Clamp(rawPitch, -90, 90);
            _cachedData.Roll = (sbyte)Mathf.Clamp(rawRoll, -127, 127);
            
            // --- 2. HEADING ---
            float rawHeading = dataTarget.localEulerAngles.y;
            _cachedData.Heading = (byte)(rawHeading * (255f / 360f));
            
            // --- 3. ALTITUDE ---
            float altitudeInFeet = dataTarget.position.y * 3.28084f;
            _cachedData.Altitude = (byte)Mathf.Clamp(altitudeInFeet / 100f, 0, 255);
            
            // --- 4. SPEED ---
            _cachedData.Speed = (byte)Mathf.Clamp(currentSpeed / 10f, 0, 255);

            // --- 5. G-FORCE ---
            _cachedData.GForce = (byte)(VisualGForce * 50); 

            // --- 6. VIBRATION ---
            if (enableVibration)
                _cachedData.Vibration = (byte)(vibrationPower * 255f);
            else
                _cachedData.Vibration = 0;

            // --- 7. FPM (Flight Path Marker / Velocity Vector) --- [YENİ]
            CalculateFPM();
        }

        private void CalculateFPM()
        {
            // Eğer uçak duruyorsa veya çok yavaşsa, FPM'i merkeze sabitle
            if (_rb.velocity.sqrMagnitude < 0.1f)
            {
                _cachedData.FpmX = 127;
                _cachedData.FpmY = 127;
                return;
            }

            // Hız vektörünü Local Space'e çevir (Uçağın bakış açısına göre hız)
            // Örneğin: Uçak burnunu yukarı kaldırmış ama aşağı düşüyorsa, local velocity.y negatif çıkar.
            Vector3 localVel = dataTarget.InverseTransformDirection(_rb.velocity).normalized;

            // [-1, 1] aralığını [0, 255] aralığına map et.
            // 0 -> Sol/Aşağı (-1)
            // 127 -> Merkez (0)
            // 255 -> Sağ/Yukarı (1)
            
            // X Ekseni (Sideslip)
            float mapX = (localVel.x * 127f) + 127f;
            
            // Y Ekseni (Angle of Attack)
            float mapY = (localVel.y * 127f) + 127f;

            _cachedData.FpmX = (byte)Mathf.Clamp(mapX, 0, 255);
            _cachedData.FpmY = (byte)Mathf.Clamp(mapY, 0, 255);
        }

        private void FillBuffer()
        {
            // Manuel Buffer Doldurma (Sıralama Arduino ile BİREBİR AYNI olmalı)
            _sendBuffer[0] = _cachedData.Header;      // 0
            _sendBuffer[1] = (byte)_cachedData.Pitch; // 1
            _sendBuffer[2] = (byte)_cachedData.Roll;  // 2
            _sendBuffer[3] = _cachedData.Heading;     // 3
            _sendBuffer[4] = _cachedData.Speed;       // 4
            _sendBuffer[5] = _cachedData.Altitude;    // 5
            _sendBuffer[6] = _cachedData.GForce;      // 6
            _sendBuffer[7] = _cachedData.Vibration;   // 7
            _sendBuffer[8] = _cachedData.FpmX;        // 8 [YENİ]
            _sendBuffer[9] = _cachedData.FpmY;        // 9 [YENİ]
            _sendBuffer[10] = _cachedData.Footer;     // 10
        }

        private float CheckAngle(float angle)
        {
            if (angle > 180) angle -= 360;
            return angle;
        }
    }
}