using System.Collections.Generic;
using UnityEngine;

namespace Resources.Scripts
{
    public class JsonReader : MonoBehaviour
    {
        public TextAsset bookJsonFile;

        void Start()
        {
            if (bookJsonFile != null)
            {
                // Ensure the JSON is formatted as an array for JsonUtility
                string json = "{\"books\":" + bookJsonFile.text + "}";
                BookList bookList = JsonUtility.FromJson<BookList>(json);

                foreach (Book book in bookList.books)
                {
                    Debug.Log("Verfasser: " + book.verfasser);
                    Debug.Log("Titel: " + book.titel);
                    Debug.Log("Verlag: " + book.verlag);
                    Debug.Log("Erschjahr: " + book.erschjahr);
                    Debug.Log("ISBN: " + book.isbn);
                    Debug.Log("ISSN: " + book.issn);
                    Debug.Log("DupKateg 1: " + book.dupkateg_1);
                    Debug.Log("DupKateg 3: " + book.dupkateg_3);
                    Debug.Log("-----");
                }
            }
            else
            {
                Debug.LogError("Book JSON file not assigned.");
            }
        }
    }
}

[System.Serializable]
public class BookList
{
    public List<Book> books;
}

[System.Serializable]
public class Book
{
    public string verfasser;
    public string titel;
    public string verlag;
    public string erschjahr;
    public string isbn;
    public string issn;
    public string dupkateg_1;
    public string dupkateg_3;
}
