using System.Collections.Generic;

namespace Resources.Scripts
{
    using UnityEngine;
    using TMPro;
    public class SearchManager : MonoBehaviour
    {
        public TextAsset bookJsonFile;
        private JsonReader.BookList bookList;

        public GameObject ContentHolder;
        public GameObject SearchBar;
        public GameObject ShelfList;
        private int totalElements = 5;

        void Start()
        {
            bookList = JsonReader.GetListOfBooks(bookJsonFile);
            gameObject.SetActive(false);
            
            ContentHolder.transform.GetChild(0).gameObject.SetActive(false);
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void Search()
        {
            string SearchText = SearchBar.GetComponent<TMP_InputField>().text;
            
            ClearResults();
            if (SearchText.Length > 0)
            {
                List<JsonReader.Book> books = bookList.books.FindAll(book => book.titel.ToLower().Contains(SearchText.ToLower()));
                if (books.Count > totalElements)
                {
                    books = books.GetRange(0, totalElements);
                }
                
                Debug.Log("Current Books:");
                foreach (var book in books)
                {
                    Debug.Log(book.titel);
                }
                    
                if (books.Count > 0)
                {
                    DisplayResults(books);
                }
            }
        }
        
        private void ClearResults()
        {
            // Remove all but first element
            for (int i = ContentHolder.transform.childCount - 1; i > 0; i--)
            {
                Destroy(ContentHolder.transform.GetChild(i).gameObject);
            }
        }

        private void DisplayResults(List<JsonReader.Book> books)
        {
            GameObject baseElement = ContentHolder.transform.GetChild(0).gameObject;
            baseElement.SetActive(false);
            
            foreach (var book in books)
            {
                GameObject newElement = Instantiate(baseElement, ContentHolder.transform);
                newElement.SetActive(true);
                TextMeshProUGUI textElement = newElement.GetComponentInChildren<TextMeshProUGUI>();
                textElement.text = book.titel + " - " + book.verfasser;
                
                BookSelectManager bookSelectManager = newElement.GetComponent<BookSelectManager>();
                bookSelectManager.SetBook(book);
            }
        }
        
        public void SelectBook(JsonReader.Book book)
        {
            Debug.Log("Selected Book: " + book.titel);
            
            // In "ShelfList" there are objects "ShelfRow_1", etc. with children "Shelf_1", etc. and "Level_1", etc.
            // Find the correct shelf and level and highlight it by setting color to green
            ShelfList.transform
                .Find("ShelfRow_" + book.bookLocation.shelfRow)
                .Find("Shelf_" + book.bookLocation.shelf)
                .Find("Level_" + book.bookLocation.level)
                .GetComponent<Renderer>().material.color = Color.green;
        }
    }

}