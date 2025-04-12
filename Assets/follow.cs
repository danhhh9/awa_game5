using UnityEngine;

public class follow : MonoBehaviour
{
    public Transform player; // مرجع اللاعب
    public float distance = 4f; // المسافة من اللاعب
    public float height = 2f; // ارتفاع الكاميرا فوق اللاعب
    public float rotationSmoothTime = 0.12f; // سرعة التنعيم في دوران الكاميرا

    private float currentRotation = 0f;
    private float rotationVelocity;

    void LateUpdate()
    {
        // الحصول على اتجاه اللاعب الحالي حول المحور Y
        float targetRotation = player.eulerAngles.y;

        // التنعيم في الدوران لجعل الحركة أكثر سلاسة
        currentRotation = Mathf.SmoothDampAngle(currentRotation, targetRotation, ref rotationVelocity, rotationSmoothTime);

        // حساب موضع الكاميرا بناءً على المسافة والارتفاع والدوران
        Quaternion rotation = Quaternion.Euler(0, currentRotation, 0);
        Vector3 offset = new Vector3(0, height, -distance);

        transform.position = player.position + rotation * offset;

        // الكاميرا دائما تنظر للاعب
        transform.LookAt(player.position + Vector3.up * height);
    }
}
