using UnityEngine;

public class MainCamera : MonoBehaviour
{
  [Header("=== Target ===")]
    [Tooltip("Tarik GameObject Player kamu ke slot ini.")]
    public Transform target;

    [Header("=== Pengaturan Posisi ===")]
    [Tooltip("Jarak kamera dengan karakter. Untuk 2D, Z biasanya diisi -10.")]
    public Vector3 offset = new Vector3(0f, 2f, -10f);

    [Header("=== Efek Gerakan ===")]
    [Tooltip("Seberapa cepat kamera mengejar karakter. Semakin kecil semakin lembut.")]
    [Range(0.01f, 1f)]
    public float smoothSpeed = 0.125f;

    [Header("=== Batas Map (Clamp) ===")]
    public bool gunakanBatasMap = true;
    [Tooltip("Batas paling kiri kamera boleh bergerak")]
    public float minX = -10f;
    [Tooltip("Batas paling kanan kamera boleh bergerak")]
    public float maxX = 10f;
    [Tooltip("Batas paling bawah")]
    public float minY = -2f;
    [Tooltip("Batas paling atas")]
    public float maxY = 5f;

    private void LateUpdate()
    {
        if (target == null) return;

        // 1. Hitung posisi ideal yang seharusnya dituju kamera
        Vector3 desiredPosition = target.position + offset;

        // 2. Terapkan batasan (Clamping) agar kamera mentok di ujung map
        if (gunakanBatasMap)
        {
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, minX, maxX);
            desiredPosition.y = Mathf.Clamp(desiredPosition.y, minY, maxY);
        }

        // 3. Buat pergerakan transisi yang mulus
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // 4. Pindahkan posisi kamera
        transform.position = smoothedPosition;
    }
}
