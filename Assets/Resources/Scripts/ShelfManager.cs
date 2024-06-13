using System.Collections.Generic;
using UnityEngine;

namespace Resources.Scripts
{
    public class RegalHandler : MonoBehaviour
    {
        public GameObject childToDuplicate; // Das Child-GameObject, das dupliziert werden soll
        public int numberOfDuplicates = 5; // Anzahl der Duplikate
        public float offset = 0.05f; // Abstand zwischen den Duplikaten

        private readonly List<GameObject> _duplicatedChildren = new List<GameObject>();
        private float _lastOffset; // speichert den letzten Offset-Wert

        void Start()
        {
            if (childToDuplicate != null)
            {
                GameObject firstChild = Instantiate(childToDuplicate, transform);
                firstChild.name = childToDuplicate.name + "_" + 1;
                _duplicatedChildren.Add(firstChild);

                // Initiale Duplikate erstellen
                for (var i = 1; i <= numberOfDuplicates; i++)
                {
                    // Dupliziere das Child-GameObject
                    GameObject newChild = Instantiate(childToDuplicate, transform);

                    // Setze die Position des neuen Child-GameObjects
                    Vector3 newPosition = childToDuplicate.transform.localPosition;
                    newPosition.z += i * (childToDuplicate.transform.localScale.z + offset); // Verschiebe entlang der X-Achse
                    newChild.transform.localPosition = newPosition;

                    // Optional: Duplikate benennen
                    newChild.name = childToDuplicate.name + "_" + (i + 1);

                    // Füge das neue Child zur Liste hinzu
                    _duplicatedChildren.Add(newChild);
                }

                // Speichere den initialen Offset-Wert
                _lastOffset = offset;
            }
            else
            {
                Debug.LogError("Child GameObject is not assigned.");
            }
        }

        void Update()
        {
            // Prüfen, ob der Offset-Wert geändert wurde
            if (Mathf.Abs(_lastOffset - offset) > Mathf.Epsilon)
            {
                UpdateChildPositions();
                _lastOffset = offset;
            }
        }

        void UpdateChildPositions()
        {
            for (int i = 0; i < _duplicatedChildren.Count; i++)
            {
                GameObject child = _duplicatedChildren[i];
                Vector3 newPosition = childToDuplicate.transform.localPosition;
                newPosition.z -= (i + 2) * gameObject.transform.localScale.z + offset; // Verschiebe entlang der Z-Achse
                child.transform.localPosition = newPosition;
            }
        }
    }
}
