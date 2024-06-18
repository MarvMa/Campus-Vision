using UnityEngine;

namespace Resources.Scripts
{
    public class BookComponent : MonoBehaviour
    {
        public int bookId;
        public string author;
        public string title;

        public void Setup(JsonReader.Book book)
        {
            bookId = book.bookId;
            author = book.verfasser;
            title = book.titel;

        }
    }
}
