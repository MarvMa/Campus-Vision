using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserPosition : MonoBehaviour
{
    public Transform referenceObject; // The GameObject whose position we want to follow
    public float yPosition = 0f; // Fixed Y position for the targetObject, if needed

    void Update()
    {
        // Check if referenceObject is assigned
        if (referenceObject != null)
        {
            // Get the x and z positions from the reference object
            float newX = referenceObject.position.x;
            float newZ = referenceObject.position.z;

            // Update the target object's position while keeping the fixed Y position
            transform.position = new Vector3(newX, yPosition, newZ);

            // Update the target object's rotation to match the reference object's rotation
            transform.rotation = Quaternion.Euler(transform.rotation.eulerAngles.x, referenceObject.rotation.eulerAngles.y, transform.rotation.eulerAngles.z);
        }
    }
}


