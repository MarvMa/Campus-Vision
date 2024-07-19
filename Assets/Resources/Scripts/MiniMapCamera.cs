using UnityEngine;

namespace Resources.Scripts
{
    public class MiniMapCamera : MonoBehaviour
    {
        public Transform target; // Des isch des GameObject, wo die Kamera druf fokussiert soll sei

        void LateUpdate()
        {
            if (target != null)
            {
                // Optional: Kamera auf das Ziel ausrichte, wenn net schun gemacht
                transform.LookAt(target);
            }
        }
    }
}
