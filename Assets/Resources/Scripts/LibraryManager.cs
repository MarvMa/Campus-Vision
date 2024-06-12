namespace Resources.Scripts
{
    using UnityEngine;

    public class LibraryManager : MonoBehaviour
    {
        public TextAsset jsonFile; // JSON-Datei als TextAsset
        private BookData bookData;

        void Start()
        {
            LoadBookData();
            MapBookToGameObject();
        }

        void LoadBookData()
        {
            if (jsonFile != null)
            {
                bookData = BookData.CreateFromJSON(jsonFile.text);
                Debug.Log("Book data loaded successfully.");
            }
            else
            {
                Debug.LogError("JSON file not assigned.");
            }
        }

        void MapBookToGameObject()
        {
            if (bookData != null)
            {
                // Finde das shelfRow GameObject
                GameObject shelfRowObject = GameObject.Find("ShelfRow_" + bookData.location.shelfRow);
                if (shelfRowObject != null)
                {
                    // Finde das Regal GameObject im shelfRow
                    Transform shelfObject = shelfRowObject.transform.Find("Shelf_" + bookData.location.shelf);
                    if (shelfObject != null)
                    {
                        // Finde das Level GameObject im Regal
                        Transform levelObject = shelfObject.Find("Level_" + bookData.location.level);
                        if (levelObject != null)
                        {
                            // Erstelle ein neues GameObject für das Buch und setze es als Kind des Levels
                            GameObject bookObject = new GameObject("Book_" + bookData.id);
                            bookObject.transform.SetParent(levelObject);
                            bookObject.transform.localPosition = Vector3.zero; // Setze die Position des Buches relativ zum Level

                            // Optional: Füge Komponenten oder weitere Logik zum Buch-GameObject hinzu
                            // z.B. ein TextMeshPro-Textfeld mit dem Buchtitel und Autor
                            TextMesh bookText = bookObject.AddComponent<TextMesh>();
                            bookText.text = $"{bookData.bookTitle}\nby {bookData.author}";
                        }
                        else
                        {
                            Debug.LogError("Level not found: " + bookData.location.level);
                        }
                    }
                    else
                    {
                        Debug.LogError("Shelf not found: " + bookData.location.shelf);
                    }
                }
                else
                {
                    Debug.LogError("ShelfRow not found: " + bookData.location.shelfRow);
                }
            }
        }

        [System.Serializable]
        public class BookLocation
        {
            public int shelfRow;
            public int shelf;
            public int level;
        }

        [System.Serializable]
        public class BookData
        {
            public int id;
            public string bookTitle;
            public string author;
            public BookLocation location;

            public static BookData CreateFromJSON(string jsonString)
            {
                return JsonUtility.FromJson<BookData>(jsonString);
            }
        }
    }
}
