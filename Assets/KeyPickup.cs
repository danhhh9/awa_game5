using UnityEngine;
using TMPro;

public class KeyPickup : MonoBehaviour
{
    public TextMeshProUGUI messageText;  // مرجع للنص
    public int requiredBubbles = 3;  // عدد الببلز المطلوب
    public DoorController doorController;  // مرجع لفتح الباب
    public Collider keyCollider; // كوليدر المفتاح
    public float interactionDistance = 5f;  // المسافة المطلوبة لظهور النص
    public string messageWhenNotEnoughBubbles = "You have to collect 3 bubbles at least";
    public string messageWhenEnoughBubbles = "Now you can take it. Press E!";

    private bool hasTakenKey = false; // للتحقق إذا أخذ اللاعب المفتاح
    private Transform player; // مرجع لموضع اللاعب

    private void Start()
    {
        messageText.enabled = false;  // إخفاء النص عند البداية

        // نحاول نلاقي اللاعب باستخدام التاج
        GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");
        if (foundPlayer != null)
        {
            player = foundPlayer.transform;
        }
    }

    private void Update()
    {
        if (hasTakenKey || player == null) return; // إذا المفتاح مأخوذ أو ما لقينا اللاعب، نوقف

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        if (distanceToPlayer <= interactionDistance)
        {
            if (Bubble.bubbleCount < requiredBubbles)
            {
                messageText.enabled = true;
                messageText.text = messageWhenNotEnoughBubbles;
            }
            else
            {
                messageText.enabled = true;
                messageText.text = messageWhenEnoughBubbles;

                if (Input.GetKeyDown(KeyCode.E))
                {
                    TakeKey();
                }
            }
        }
        else
        {
            messageText.enabled = false;
        }
    }

    private void TakeKey()
    {
        hasTakenKey = true; // تحديث الحالة بأن المفتاح قد أُخذ
        messageText.enabled = false; // إخفاء النص بعد أخذ المفتاح
        doorController.OpenDoor(); // فتح الباب
        keyCollider.enabled = false; // تعطيل الكوليدر حتى لا يبقى تفاعليًا
        Destroy(gameObject); // حذف المفتاح
    }
}