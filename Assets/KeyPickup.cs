using UnityEngine;
using TMPro;  // تأكد من استخدام TextMeshPro هنا

public class KeyPickup : MonoBehaviour
{
    public TextMeshProUGUI messageText;  // مرجع ل TextMeshProUGUI
    public int requiredBubbles = 3;  // عدد الببلز الذي يجب جمعه
    public DoorController doorController;  // مرجع لسكربت فتح الباب
    public string messageWhenNotEnoughBubbles = "You have to collect 3 bubbles at least";  // النص عند عدم جمع العدد الكافي من الببلز
    public string messageWhenEnoughBubbles = "Now you can take it. Press E!";  // النص عند جمع العدد الكافي من الببلز

    private void Start()
    {
        messageText.enabled = false;  // تأكد أن النص غير مرئي في البداية
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))  // التحقق من أن اللاعب هو من دخل
        {
            if (Bubble.bubbleCount < requiredBubbles)
            {
                // عرض النص إذا كان اللاعب قد اقترب ولم يجمع الببلز الكافية
                messageText.enabled = true;
                messageText.text = messageWhenNotEnoughBubbles;
            }
            else
            {
                // عرض النص إذا كان اللاعب قد جمع العدد الكافي من الببلز
                messageText.enabled = true;
                messageText.text = messageWhenEnoughBubbles;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))  // التحقق من أن اللاعب هو من غادر
        {
            // إذا غادر اللاعب منطقة الـCollider، إخفاء النص
            messageText.enabled = false;
        }
    }

    private void Update()
    {
        // التحقق إذا كان اللاعب قد ضغط على زر "E" لأخذ المفتاح عندما يكون في منطقة الـCollider
        if (messageText.enabled && Input.GetKeyDown(KeyCode.E))
        {
            TakeKey();  // استدعاء الدالة التي تأخذ المفتاح
        }
    }

    // دالة لأخذ المفتاح
    private void TakeKey()
    {
        doorController.OpenDoor();  // فتح الباب
        Destroy(gameObject);  // حذف المفتاح بعد أخذه
    }
}
