using System;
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

        // BookJSON
        public TextAsset bookJsonFile;
        JsonReader.BookList _bookList;


        // constants
        String SHELF_ROW_NAME = "ShelfRow";
        String SHELF_NAME = "Shelf";
        String LEVEL_NAME = "Level";

        void Start()
        {
            _bookList = JsonReader.getListOfBooks(bookJsonFile);
            Debug.Log(_bookList);
            if (childToDuplicate != null)
            {
                GameObject firstChild = Instantiate(childToDuplicate, transform);
                _duplicatedChildren.Add(firstChild);

                for (var i = 1; i <= numberOfDuplicates; i++)
                {
                    GameObject newChild = Instantiate(childToDuplicate, transform);

                    Vector3 newPosition = childToDuplicate.transform.localPosition;
                    newPosition.z += i * (childToDuplicate.transform.localScale.z + offset); // Verschiebe entlang der X-Achse
                    newChild.transform.localPosition = newPosition;

                    newChild.name = SHELF_NAME + "_" + (i + 1);

                    _duplicatedChildren.Add(newChild);
                }

                _lastOffset = offset;
            }
            else
            {
                Debug.LogError("Child GameObject is not assigned.");
            }
        }
    }
}
