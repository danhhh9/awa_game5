using UnityEngine;

public class DoorController : MonoBehaviour
{
    public float openHeight = 3f;
    public float speed = 2f;
    private Vector3 closedPosition;
    private bool isOpening = false;

    void Start()
    {
        closedPosition = transform.position;
    }

    void Update()
    {
        if (isOpening)
        {
            transform.position = Vector3.Lerp(transform.position, closedPosition + Vector3.up * openHeight, Time.deltaTime * speed);
        }
    }

    public void OpenDoor()
    {
        isOpening = true;
    }
}
