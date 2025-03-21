using UnityEngine;

public class move : MonoBehaviour
{
    public float moveSpeed = 5f; // سرعة الحركة
    public float jumpHeight = 2f; // ارتفاع القفز
    public float gravity = -9.81f; // قوة الجاذبية
    public CharacterController controller; // مكون CharacterController

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // التأكد مما إذا كان اللاعب على الأرض
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // إعادة تعيين السرعة الرأسية لمنع تراكم الجاذبية
        }

        // الحصول على مدخلات الحركة من لوحة المفاتيح
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // حساب اتجاه الحركة بالنسبة لموضع اللاعب
        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        controller.Move(move * moveSpeed * Time.deltaTime); // تحريك اللاعب

        // القفز
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // تطبيق الجاذبية
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
