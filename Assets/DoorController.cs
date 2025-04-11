using UnityEngine;
using TMPro;

public class DoorController : MonoBehaviour
{
    public float openHeight = 3f;
    public float speed = 2f;
    public TextMeshProUGUI doorMessageText; // مرجع للنص
    private Vector3 closedPosition;
    private bool isOpening = false;
    private bool isDoorOpened = false;

    void Start()
    {
        closedPosition = transform.position;
        if (doorMessageText != null)
        {
            doorMessageText.enabled = false; // إخفاء النص عند البداية
        }
    }

    void Update()
    {
        if (isOpening)
        {
            transform.position = Vector3.Lerp(transform.position, closedPosition + Vector3.up * openHeight, Time.deltaTime * speed);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isDoorOpened)
        {
            if (doorMessageText != null)
            {
                doorMessageText.enabled = true; // إظهار النص عند دخول اللاعب الكوليدر
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (doorMessageText != null)
            {
                doorMessageText.enabled = false; // إخفاء النص عند خروج اللاعب من الكوليدر
            }
        }
    }

    public void OpenDoor()
    {
        isOpening = true;
        isDoorOpened = true; // يمنع ظهور النص مرة أخرى بعد فتح الباب

        if (doorMessageText != null)
        {
            doorMessageText.enabled = false; // إخفاء النص عند فتح الباب
        }
    }
}
