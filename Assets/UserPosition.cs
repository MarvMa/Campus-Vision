using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserPosition : MonoBehaviour
{
    public Transform referenceObject; // The GameObject whose position we want to follow
    public float yPosition = 0f; // Fixed Y position for the targetObject, if needed

    void Update()
    {
        // Get the x and z positions from the reference object
        float newX = referenceObject.position.x;
        float newZ = referenceObject.position.z;

        // Update the target object's position while keeping the fixed Y position
        transform.position = new Vector3(newX, yPosition, newZ);

    }
}
