using System;
using System.Collections.Generic;
using UnityEngine;

namespace Resources.Scripts
{
    public class RegalHandler : MonoBehaviour
    {
        // BookJSON
        public TextAsset bookJsonFile;
        JsonReader.BookList _bookList;

        // Prefab for the book object
        public GameObject bookPrefab;

        void Start()
        {
            try
            {
                _bookList = JsonReader.GetListOfBooks(bookJsonFile);
                if (_bookList == null)
                {
                    throw new MissingFieldException("The BookList is missing");
                }
                AttachBooksToShelves(_bookList);
            }
            catch (Exception e)
            {
                Debug.LogError(e.Message);
            }

        }

        void AttachBooksToShelves(JsonReader.BookList listOfBooks)
        {
            foreach (var book in listOfBooks.books)
            {
                try
                {
                    Transform level = FindLevelTransform(book.bookLocation);
                    if (level != null)
                    {
                        CreateAndSetupBookInstance(book, level);
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error attaching book ID {book.bookId}: {e.Message}");
                }
            }
        }

        Transform FindLevelTransform(JsonReader.BookLocation bookLocation)
        {
            var shelfRowName = $"ShelfRow_{bookLocation.shelfRow}";
            var shelfName = $"Shelf_{bookLocation.shelf}";
            var levelName = $"Level_{bookLocation.level}";

            GameObject shelfRow = GameObject.Find(shelfRowName);
            if (shelfRow == null)
            {
                Debug.LogError($"Shelf row '{shelfRowName}' is not present in the scene.");
                return null;
            }

            Transform shelf = shelfRow.transform.Find(shelfName);
            if (shelf == null)
            {
                Debug.LogError($"Shelf '{shelfName}' is not present in '{shelfRowName}'.");
                return null;
            }

            Transform level = shelf.transform.Find(levelName);
            if (level == null)
            {
                Debug.LogError($"Level '{levelName}' is not present in '{shelfName}'.");
                return null;
            }

            return level;
        }

        void CreateAndSetupBookInstance(JsonReader.Book book, Transform parent)
        {
            // Create the book instance
            GameObject bookInstance = Instantiate(bookPrefab, parent, false);

            // Set the book instance as a child of the corresponding level
            bookInstance.transform.localPosition = Vector3.zero; // Reset position if necessary

            // Set the name of the book instance for easier identification
            bookInstance.name = $"Book_{book.bookId}";

            // Optionally, set other properties of the bookInstance here
            if (bookInstance.TryGetComponent(out BookComponent bookComponent))
            {
                bookComponent.Setup(book);
            }
            else
            {
                Debug.LogError($"BookComponent missing on prefab for Book ID: {book.bookId}");
            }
        }
    }
}
