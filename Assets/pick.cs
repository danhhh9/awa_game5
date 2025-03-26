using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class pick : MonoBehaviour
{
    private Collider boxCollider;
    private GameObject carriedBox;
    private bool isCarryingBox = false;

    void Update()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.F))
        {
            if (isCarryingBox)
            {
                carriedBox.transform.parent = null;
                boxCollider.enabled = true;
                carriedBox.GetComponent<Rigidbody>().useGravity = true;
                carriedBox.GetComponent<Rigidbody>().isKinematic = false;
                isCarryingBox = false;
                carriedBox = null;
            }
            else
            {
                Collider[] colliders = Physics.OverlapSphere(transform.position, 2.5f, LayerMask.GetMask("Default"));

                foreach (Collider collider in colliders)
                {
                    if (collider.CompareTag("Pickup"))
                    {
                        carriedBox = collider.gameObject;
                        boxCollider = carriedBox.GetComponent<Collider>();
                        boxCollider.enabled = false;
                        carriedBox.transform.parent = transform;
                        carriedBox.GetComponent<Rigidbody>().useGravity = false;
                        carriedBox.GetComponent<Rigidbody>().isKinematic = true;

                        carriedBox.transform.position = transform.position + transform.forward * 2f + Vector3.up * 0.5f;

                        isCarryingBox = true;
                        break;
                    }
                }
            }
        }
    }
}

