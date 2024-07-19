using UnityEngine;

namespace Resources.Scripts
{
    public class ManageChildVisibility : MonoBehaviour
    {
        // Methode, um alle Child-Elemente unsichtbar zu machen (rekursiv)
        public void HideAllChildren()
        {
            HideChildrenRecursive(transform);
        }

        void HideChildrenRecursive(Transform parent)
        {
            foreach (Transform child in parent)
            {
                // Renderer-Komponente deaktivieren, um das Objekt unsichtbar zu machen
                Renderer renderer = child.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = false;
                }

                // Optional: Collider-Komponente deaktivieren, wenn auch keine Kollisionen erkannt werden sollen
                Collider collider = child.GetComponent<Collider>();
                if (collider != null)
                {
                    collider.enabled = false;
                }

                // Rekursiv die Methode aufrufen, um alle nested Child-Elemente zu verarbeiten
                HideChildrenRecursive(child);
            }
        }

        // Methode, um ein bestimmtes Child-Element sichtbar zu machen
        public void ShowChild(Transform child)
        {
            if (child != null)
            {
                // Renderer-Komponente aktivieren, um das Objekt sichtbar zu machen
                Renderer renderer = child.GetComponent<Renderer>();
                if (renderer != null)
                {
                    renderer.enabled = true;
                }

                // Optional: Collider-Komponente aktivieren, wenn auch Kollisionen erkannt werden sollen
                Collider collider = child.GetComponent<Collider>();
                if (collider != null)
                {
                    collider.enabled = true;
                }
            }
            else
            {
                Debug.LogWarning("Child not found!");
            }
        }
    }
}
