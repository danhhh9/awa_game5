using UnityEngine;

public class follow : MonoBehaviour
{
    public Transform player; // مرجع اللاعب
    public float mouseSensitivity = 80f; // حساسية الماوس

    private float rotationY = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // إخفاء مؤشر الماوس داخل اللعبة
    }

    void Update()
    {
        // الحصول على حركة الماوس
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;

        // تدوير اللاعب حول المحور Y فقط
        rotationY += mouseX;
        player.rotation = Quaternion.Euler(0, rotationY, 0);
    }
}
