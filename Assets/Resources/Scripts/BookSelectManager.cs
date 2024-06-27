using System.Collections;
using System.Collections.Generic;

namespace Resources.Scripts
{
    using UnityEngine;
    
    public class BookSelectManager : MonoBehaviour
    {
        public JsonReader.Book book;
        public GameObject searchManager;
        
        public void SetBook(JsonReader.Book newBook)
        {
            book = newBook;
        }

        public void SelectBook()
        {
            searchManager.GetComponent<SearchManager>().SelectBook(book);
        }
    }
}