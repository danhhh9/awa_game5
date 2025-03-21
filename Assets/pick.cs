using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pick : MonoBehaviour
{


    private Collider boxCollider; //1
    private GameObject carriedBox; //2
    private bool isCarryingBox = false; //3
    /// 
    void Update()
    {
        if (Input.GetKeyUp(KeyCode.F)) // عند الضغط على 
        {
            if (isCarryingBox)
            {
                // Drop the box
                carriedBox.transform.parent = null;
                boxCollider.enabled = true;

                carriedBox.GetComponent<Rigidbody>().useGravity = true;


                isCarryingBox = false;
                carriedBox = null;
            }
            else
            {
                // Pick up the box
                Collider[] colliders = Physics.OverlapSphere(transform.position, 2.5f);//لتغيير حجم المساحة الي لازم الصندوق يكون فيها عشان الاعب يقد يشيله
                foreach (Collider collider in colliders)
                {
                    if (collider.CompareTag("Pickup"))//اي أوبجكت يحمل نفس التاق هذا
                    {
                        carriedBox = collider.gameObject;
                        boxCollider = carriedBox.GetComponent<Collider>();
                        boxCollider.enabled = false;
                        carriedBox.transform.parent = transform;

                        carriedBox.GetComponent<Rigidbody>().useGravity = false;
                        carriedBox.transform.localPosition = new Vector3(0f, 0.5f, 2f); // تتحكم بالبوزشن للأوبجكت في حال اخذه الاعب

                        isCarryingBox = true;
                        break;
                    }
                }
            }
        }
    }

}