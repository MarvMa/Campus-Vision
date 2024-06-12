using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RegalHandler : MonoBehaviour
{
    public GameObject childToDuplicate; // Das Child-GameObject, das dupliziert werden soll
    public int numberOfDuplicates = 5; // Anzahl der Duplikate
    public float offset = 0.05f; // Abstand zwischen den Duplikaten

    private List<GameObject> duplicatedChildren = new List<GameObject>();
    private float lastOffset; // speichert den letzten Offset-Wert

    void Start()
    {
        if (childToDuplicate != null)
        {
            // Initiale Duplikate erstellen
            for (int i = 1; i <= numberOfDuplicates; i++)
            {
                // Dupliziere das Child-GameObject
                GameObject newChild = Instantiate(childToDuplicate, transform);

                // Setze die Position des neuen Child-GameObjects
                Vector3 newPosition = childToDuplicate.transform.localPosition;
                newPosition.z += i * (childToDuplicate.transform.localScale.z + offset); // Verschiebe entlang der X-Achse
                Debug.Log(i * (childToDuplicate.transform.localScale.z + offset));
                newChild.transform.localPosition = newPosition;

                // Optional: Duplikate benennen
                newChild.name = childToDuplicate.name + "_" + i;

                // Füge das neue Child zur Liste hinzu
                duplicatedChildren.Add(newChild);
            }

            // Speichere den initialen Offset-Wert
            lastOffset = offset;
        }
        else
        {
            Debug.LogError("Child GameObject is not assigned.");
        }
    }

    void Update()
    {
        // Prüfen, ob der Offset-Wert geändert wurde
        if (Mathf.Abs(lastOffset - offset) > Mathf.Epsilon)
        {
            UpdateChildPositions();
            lastOffset = offset;
        }
    }

    void UpdateChildPositions()
    {
        for (int i = 0; i < duplicatedChildren.Count; i++)
        {
            GameObject child = duplicatedChildren[i];
            Vector3 newPosition = childToDuplicate.transform.localPosition;
            newPosition.z -= (i + 2) * gameObject.transform.localScale.z + offset; // Verschiebe entlang der Z-Achse
            child.transform.localPosition = newPosition;
        }
    }
}
