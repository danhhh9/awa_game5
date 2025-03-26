using UnityEngine;

public class Bubble : MonoBehaviour
{
    public static int bubbleCount = 0;  // عدد الببلز التي جمعها اللاعب

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))  // التحقق من أن اللاعب هو الذي اصطدم
        {
            bubbleCount++;  // زيادة العدد عند جمع الببل
            Destroy(gameObject);  // حذف الكائن بعد جمعه
            UnityEngine.Debug.Log( bubbleCount);  // طباعة عدد الببلز في الكونسول
        }
    }
}
