using UnityEngine;
using TMPro;

public class text : MonoBehaviour
{
    public TMP_Text uiText; // عنصر TextMeshPro
    public float displayDistance = 7f; // المسافة المطلوبة لظهور النص
    private Transform player;
    private bool isTextVisible = false; // للتحقق من حالة النص السابقة
    private bool hasTakenKey = false; // هل أخذ اللاعب المفتاح؟

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        uiText.gameObject.SetActive(false); // إخفاء النص عند البداية
    }

    void Update()
    {
        if (player == null || hasTakenKey) return; // إذا أخذ المفتاح، لا تفعل أي شيء

        float distance = Vector3.Distance(player.position, transform.position);
        bool shouldShowText = distance <= displayDistance;

        // تحديث حالة النص فقط إذا تغيرت
        if (shouldShowText != isTextVisible)
        {
            uiText.gameObject.SetActive(shouldShowText);
            isTextVisible = shouldShowText;
        }
    }

    // دالة لاستدعائها عندما يأخذ اللاعب المفتاح
    public void HideTextOnKeyPickup()
    {
        hasTakenKey = true;
        uiText.gameObject.SetActive(false); // إخفاء النص نهائيًا
    }
}
