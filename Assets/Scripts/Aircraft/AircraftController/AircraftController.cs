using UnityEngine;
using SerialSystem.Aircraft;

[RequireComponent(typeof(Rigidbody))]
public class AircraftController : MonoBehaviour
{
    [Header("Referanslar")]
    public AircraftInputManager input;
    public AircraftOutputManager output;

    [Header("Performans")]
    public float enginePower = 22000f;
    public float maxSpeed = 100f;
    public float liftFactor = 18f;

    [Header("Rotasyon Güçleri")]
    public float pitchPower = 4000f; 
    public float yawPower = 3500f;   
    public float rollPower = 5000f;  

    [Header("Stabilite")]
    public float angularDamping = 2.5f;
    public float autoLevelStrength = 2f;
    public bool useSpeedBasedControl = true;

    [Header("Gizmo Ayarları")]
    public bool showGizmos = true;
    public float gizmoScale = 2f;
    public float gizmoHeight = 3f;

    private Rigidbody rb;
    private Vector3 _lastVelocity;
    private float _controlEff = 1f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass = Vector3.down * 0.3f; // Ağırlık merkezini aşağı çek (Denge için)
        _lastVelocity = rb.velocity;
    }

    private void FixedUpdate()
    {
        if (input == null) return;

        float speed = rb.velocity.magnitude;

        // 1. Kontrol Hassasiyeti (Hıza Göre)
        if (useSpeedBasedControl)
            _controlEff = Mathf.Lerp(0.15f, 1f, Mathf.InverseLerp(15f, 40f, speed));
        else
            _controlEff = 1f;

        // 2. Motor Gücü
        if (speed < maxSpeed)
            rb.AddForce(transform.forward * input.Throttle * enginePower, ForceMode.Force);

        // 3. Rotasyon (Pitch, Yaw, Roll)
        // Control Effect ile çarpıyoruz ki yavaşken uçak hantal olsun
        rb.AddTorque(transform.right * input.AxisX * _controlEff * pitchPower, ForceMode.Force);
        rb.AddTorque(transform.up * input.AxisY * _controlEff * yawPower, ForceMode.Force);
        rb.AddTorque(-transform.forward * input.Roll * _controlEff * rollPower, ForceMode.Force);

        // 4. Kaldırma Kuvveti (Lift)
        rb.AddForce(Vector3.up * speed * liftFactor, ForceMode.Force);

        // 5. Stabilizasyon (Sürtünme ve AutoLevel)
        Vector3 av = rb.angularVelocity;
        av.x *= 1f - angularDamping * Time.fixedDeltaTime;
        av.z *= 1f - angularDamping * Time.fixedDeltaTime;
        rb.angularVelocity = av;

        // Elini kumandadan çekince (Roll yoksa) uçağı düzle
        if (autoLevelStrength > 0 && Mathf.Abs(input.Roll) < 0.1f)
        {
            Vector3 correction = Vector3.Cross(transform.up, Vector3.up);
            rb.AddTorque(correction * autoLevelStrength * 100f);
        }

        // 6. G-Force ve Titreşim Hesapla
        CalculateGForceAndVibration();
    }

    private void CalculateGForceAndVibration()
    {
        if (output == null) return;

        // G-Force Hesabı
        Vector3 acceleration = (rb.velocity - _lastVelocity) / Time.fixedDeltaTime;
        _lastVelocity = rb.velocity;
        
        // 1.2 ile çarparak biraz hassasiyet ekledik
        float gForce = (acceleration.magnitude / 9.81f) * 1.2f; 

        // LED Göstergesi
        output.VisualGForce = Mathf.Clamp(Mathf.FloorToInt(gForce), 0, 5);
        output.currentSpeed = rb.velocity.magnitude;

        // --- TİTREŞİM DÜZELTİLDİ ---
        if (output.enableVibration)
        {
            // Zamanlayıcı (Timer) kaldırıldı. Artık anlık tepki veriyor.
            // 1.2G'de titremeye başlar, 4.0G'de maksimuma ulaşır.
            float targetVibration = Mathf.InverseLerp(1.2f, 4.0f, gForce);

            // Gaz kolu (Throttle) açıksa hafif motor titreşimi ekle (%10)
            targetVibration = Mathf.Max(targetVibration, input.Throttle * 0.1f);

            // Değeri yumuşakça uygula
            output.vibrationPower = Mathf.Lerp(output.vibrationPower, targetVibration, Time.fixedDeltaTime * 10f);
        }
        else
        {
            output.vibrationPower = 0f;
        }
    }

    // ============================================
    // GIZMO SİSTEMİ - TÜM INPUTLARI GÖSTERİR
    // ============================================
    private void OnDrawGizmos()
    {
        if (!showGizmos || input == null) return;

        Vector3 basePos = transform.position + Vector3.up * gizmoHeight;
        float scale = gizmoScale;

        // === THROTTLE (GAZ) - Yeşil Yukarı Ok ===
        float throttleHeight = input.Throttle * scale;
        Gizmos.color = Color.Lerp(Color.gray, Color.green, input.Throttle);
        Gizmos.DrawLine(basePos, basePos + Vector3.up * throttleHeight);
        DrawArrow(basePos + Vector3.up * throttleHeight, Vector3.up, 0.3f * scale, Color.green);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(basePos + Vector3.up * (throttleHeight + 0.5f), 
            $"THROTTLE: {input.Throttle:F2}");
        #endif

        // === PITCH (X Ekseni) - Kırmızı İleri/Geri ===
        Vector3 pitchDir = transform.forward * input.AxisX;
        Vector3 pitchEnd = basePos + pitchDir * scale;
        Gizmos.color = input.AxisX > 0 ? Color.red : new Color(1f, 0.5f, 0.5f);
        Gizmos.DrawLine(basePos, pitchEnd);
        if (Mathf.Abs(input.AxisX) > 0.01f)
            DrawArrow(pitchEnd, pitchDir.normalized, 0.3f * scale, Gizmos.color);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(pitchEnd + Vector3.up * 0.3f, 
            $"PITCH: {input.AxisX:F2}");
        #endif

        // === YAW (Y Ekseni) - Mavi Sağ/Sol ===
        Vector3 yawDir = transform.right * input.AxisY;
        Vector3 yawEnd = basePos + yawDir * scale;
        Gizmos.color = input.AxisY > 0 ? Color.blue : Color.cyan;
        Gizmos.DrawLine(basePos, yawEnd);
        if (Mathf.Abs(input.AxisY) > 0.01f)
            DrawArrow(yawEnd, yawDir.normalized, 0.3f * scale, Gizmos.color);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(yawEnd + Vector3.up * 0.3f, 
            $"YAW: {input.AxisY:F2}");
        #endif

        // === ROLL - Sarı Rotasyon Halkası ===
        Gizmos.color = Color.yellow;
        Vector3 rollOffset = basePos + Vector3.down * 0.5f;
        DrawCircle(rollOffset, transform.forward, 0.8f * scale, 32);
        
        // Roll değerine göre gösterge çizgisi
        float rollAngle = input.Roll * 90f; // -90 ile +90 derece arası
        Vector3 rollIndicator = Quaternion.AngleAxis(rollAngle, transform.forward) * transform.right;
        Gizmos.color = Color.Lerp(Color.yellow, Color.red, Mathf.Abs(input.Roll));
        Gizmos.DrawLine(rollOffset, rollOffset + rollIndicator * 0.8f * scale);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(rollOffset + Vector3.down * 0.5f, 
            $"ROLL: {input.Roll:F2}");
        #endif

        // === MERKEZ KÜRE ===
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(basePos, 0.15f * scale);

        // === KONTROL ETKİNLİĞİ GÖSTERGESİ ===
        #if UNITY_EDITOR
        if (Application.isPlaying && useSpeedBasedControl)
        {
            UnityEditor.Handles.Label(basePos + Vector3.up * (scale + 1f), 
                $"Control Eff: {_controlEff:F2}\nSpeed: {(rb != null ? rb.velocity.magnitude : 0):F1} m/s");
        }
        #endif
    }

    // Ok Çizimi
    private void DrawArrow(Vector3 pos, Vector3 direction, float size, Color color)
    {
        Gizmos.color = color;
        Vector3 right = Vector3.Cross(direction, Vector3.up).normalized;
        if (right == Vector3.zero) right = Vector3.Cross(direction, Vector3.forward).normalized;
        
        Vector3 left = pos - direction * size + right * size * 0.5f;
        Vector3 rightTip = pos - direction * size - right * size * 0.5f;
        
        Gizmos.DrawLine(pos, left);
        Gizmos.DrawLine(pos, rightTip);
    }

    // Daire Çizimi
    private void DrawCircle(Vector3 center, Vector3 normal, float radius, int segments)
    {
        Vector3 forward = Vector3.Slerp(normal, -normal, 0.5f);
        Vector3 right = Vector3.Cross(normal, forward).normalized;
        forward = Vector3.Cross(right, normal).normalized;

        Vector3 prevPoint = center + right * radius;
        
        for (int i = 1; i <= segments; i++)
        {
            float angle = (float)i / segments * 2f * Mathf.PI;
            Vector3 newPoint = center + (right * Mathf.Cos(angle) + forward * Mathf.Sin(angle)) * radius;
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }
    }
}