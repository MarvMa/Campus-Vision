using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Resources.Scripts
{
    public class JsonReader : MonoBehaviour
    {
        private static BookList _bookList;

        public static BookList GetListOfBooks(TextAsset bookJsonFile)
        {
            if (bookJsonFile != null)
            {
                try
                {
                    _bookList = JsonUtility.FromJson<BookList>(bookJsonFile.text);

                    // Filter all Books without Location
                    _bookList.books = _bookList.books.Where(book => !(book.bookLocation.shelfRow == 0 && book.bookLocation.shelf == 0 && book.bookLocation.level == 0)).ToList();

                    // Assign book IDs and print details
                    for (var i = 0; i < _bookList.books.Count; i++)
                    {
                        _bookList.books[i].bookId = i + 1;
                        Debug.Log(_bookList.books[i].ToString());
                    }
                }
                catch (System.Exception e)
                {
                    Debug.LogError("Error parsing JSON: " + e.Message);
                }
            }
            else
            {
                Debug.LogError("Book JSON file not assigned.");
                return null;
            }
            return _bookList;
        }

        public static Book GetBookByISBN(string isbn)
        {
            return _bookList?.books.FirstOrDefault(book => book.isbn == isbn);
        }

        [System.Serializable]
        public class BookList
        {
            public List<Book> books;
        }


        [System.Serializable]
        public class Book
        {
            public int bookId;
            public string verfasser;
            public string titel;
            public string verlag;
            public string erschjahr;
            public string isbn;
            public string issn;
            public string dupkateg_1;
            public string dupkateg_3;
            public BookLocation bookLocation;

            public override string ToString()
            {
                return $"Book ID: {bookId}\n" +
                    $"Verfasser: {verfasser}\n" +
                    $"Titel: {titel}\n" +
                    $"Verlag: {verlag}\n" +
                    $"Erschjahr: {erschjahr}\n" +
                    $"ISBN: {isbn}\n" +
                    $"ISSN: {issn}\n" +
                    $"DupKateg 1: {dupkateg_1}\n" +
                    $"DupKateg 3: {dupkateg_3}\n" +
                    $"BookLocation: {(bookLocation != null ? $"ShelfRow: {bookLocation.shelfRow}, Shelf: {bookLocation.shelf}, Level: {bookLocation.level}" : "None")}\n" +
                    "-----";
            }
        }

        [System.Serializable]
        public class BookLocation
        {
            public int shelfRow;
            public int shelf;
            public int level;
        }
    }
}
