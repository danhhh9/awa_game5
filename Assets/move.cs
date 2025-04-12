using UnityEngine;

public class move : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    public CharacterController controller;

    private Vector3 velocity;
    private bool isGrounded;

    public Transform cameraTransform; // الكاميرا اللي بنتبع اتجاهها
    public float rotationSpeed = 10f; // سرعة دوران اللاعب

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        // اتجاه الحركة بناءً على الكاميرا
        Vector3 moveDirection = cameraTransform.right * moveX + cameraTransform.forward * moveZ;
        moveDirection.y = 0f; // نتجاهل الارتفاع

        // تحريك اللاعب
        controller.Move(moveDirection.normalized * moveSpeed * Time.deltaTime);

        // تدوير اللاعب باتجاه الحركة
        if (moveDirection.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // القفز
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // الجاذبية
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
}
