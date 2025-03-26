using UnityEngine;
using TMPro;

public class text : MonoBehaviour
{
    public TMP_Text uiText; // عنصر TextMeshPro
    public float displayDistance = 7f; // المسافة المطلوبة لظهور النص
    private Transform player;
    private bool isTextVisible = false; // للتحقق من حالة النص السابقة

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        uiText.gameObject.SetActive(false); // إخفاء النص عند البداية
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(player.position, transform.position);
        bool shouldShowText = distance <= displayDistance;

        // تحديث حالة النص فقط إذا تغيرت
        if (shouldShowText != isTextVisible)
        {
            uiText.gameObject.SetActive(shouldShowText);
            isTextVisible = shouldShowText;
        }
    }
}

