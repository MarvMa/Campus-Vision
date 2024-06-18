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
        public GameObject[] Elements;
        public GameObject SearchBar;
        private int totalElements = 5;

        void Start()
        {
            bookList = JsonReader.getListOfBooks(bookJsonFile);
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
            
            float currentHeight = baseElement.transform.localPosition.y;
            
            foreach (var book in books)
            {
                GameObject newElement = Instantiate(baseElement, ContentHolder.transform);
                newElement.SetActive(true);
                TextMeshProUGUI textElement = newElement.GetComponentInChildren<TextMeshProUGUI>();
                textElement.text = book.titel + " - " + book.verfasser;
                
                // Set button height to fit text content
                RectTransform rectTransform = newElement.GetComponent<RectTransform>();
                rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x, textElement.preferredHeight + 5);
                
                // Set position
                currentHeight -= 1f; // Add some padding
                newElement.transform.localPosition = new Vector3(
                    newElement.transform.localPosition.x,
                    currentHeight, 
                    newElement.transform.localPosition.z);
                currentHeight -= rectTransform.sizeDelta.y;
            }
        }
    }

}