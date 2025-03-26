using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public GameObject door; // مرجع للباب
    private bool hasKey = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && hasKey)
        {
            door.GetComponent<DoorController>().OpenDoor(); // استدعاء فتح الباب
            Destroy(gameObject); // حذف المستشعر بعد التفعيل
        }
    }

    public void GiveKey()
    {
        hasKey = true;
    }
}
