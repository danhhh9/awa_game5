using UnityEngine;

public class distroy : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // التحقق من أن اللاعب هو الذي اصطدم
        {
            Destroy(gameObject); // حذف الكائن الحالي
        }
    }
}

