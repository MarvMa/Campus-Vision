using System.Collections.Generic;
using UnityEngine.AI;
using UnityEngine.UIElements;

namespace Resources.Scripts
{
    using UnityEngine;

    public class SearchManager : MonoBehaviour
    {
        public UIDocument uiDocument;
        public TextAsset bookJsonFile;
        public GameObject shelfList;
        public NavMeshAgent agent;
        public ManageChildVisibility manageChildrenVisibility;
        JsonReader.BookList _bookList;
        VisualElement _resultsContainer;
        VisualElement _cardContainer;
        TextField _searchBar;
        Button ScanButton;
        Transform _goal;

        const int TotalElements = 5;

        void Start()
        {
            var root = uiDocument.rootVisualElement;
            _searchBar = root.Q<TextField>("SearchBar");
            _resultsContainer = root.Q<VisualElement>("ResultsContainer");
            _cardContainer = root.Q<VisualElement>("CardContainer");
            ScanButton = root.Q<Button>("ScanButton");
            _bookList = JsonReader.GetListOfBooks(bookJsonFile);

            if (manageChildrenVisibility == null)
            {
                Debug.LogError("ManageChildrenVisibility component is missing.");
            }

            _searchBar.RegisterValueChangedCallback(OnSearchChanged);
            _searchBar.RegisterCallback<ClickEvent>(ev =>
            {
                Debug.Log("SearchBar Clicked");

                _searchBar.Q("unity-text-input").Focus();

                if (_searchBar.value == "Gebe einen Buchtitel ein...")
                {
                    _searchBar.value = "";
                }
            });

            ScanButton = root.Q<Button>("ScanButton"); // Button initialisieren
            ScanButton.RegisterCallback<ClickEvent>(ev =>
            {
                Debug.Log("ScanButton Clicked");
                SwitchToImageTargetScanning();
            });
        }




        void OnSearchChanged(ChangeEvent<string> evt)
        {
            string searchText = evt.newValue.ToLower();
            ClearResults();

            if (searchText.Length <= 0)
                return;
            List<JsonReader.Book> books = _bookList.books.FindAll(book => book.titel.ToLower().Contains(searchText.ToLower()));
            if (books.Count > TotalElements)
            {
                books = books.GetRange(0, TotalElements);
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

        void ClearResults()
        {
            // Deactivate goal
            if (_goal != null)
            {
                // _goal.gameObject.SetActive(false);
            }
            // Deactivate shelfs
            //manageChildrenVisibility.HideAllChildren();
            // Clear the results container
            _resultsContainer.Clear();
        }

        void DisplayResults(List<JsonReader.Book> books)
        {
            foreach (var book in books)
            {
                var card = new VisualElement();
                var cardContent = new VisualElement();
                var title = new Label
                {
                    text = book.titel
                };
                title.AddToClassList("card-title");
                cardContent.Add(title);

                var author = new Label
                {
                    text = book.verfasser
                };
                author.AddToClassList("card-author");
                cardContent.Add(author);

                card.Add(cardContent);

                card.AddToClassList("card");

                card.AddToClassList("resultItem");
                card.RegisterCallback<ClickEvent>(ev => OnBookSelected(book));
                _resultsContainer.Add(card);
            }
        }
        // Detail-Button deactivates/ activates MultiArea to enable/disable ImageTargets 
        void SwitchToImageTargetScanning()
        {
            GameObject multiArea = GameObject.Find("MultiArea");
            
            if (multiArea.activeSelf)
            {
                multiArea.SetActive(false);
            }
            else
            {
                multiArea.SetActive(true);
            }
        }

        

        void OnBookSelected(JsonReader.Book book)
        {
            Debug.Log("Selected Book: " + book.titel);

            // In "ShelfList" there are objects "ShelfRow_1", etc. with children "Shelf_1", etc. and "Level_1", etc.
            // Find the correct shelf and level and highlight it by setting color to green
            _goal = shelfList.transform
                .Find("ShelfRow_" + book.bookLocation.shelfRow)
                .Find("Shelf_" + book.bookLocation.shelf)
                .Find("Level_" + book.bookLocation.level);

            if (_goal != null)
            {
                _goal.gameObject.layer = LayerMask.NameToLayer("Default");
                _goal.GetComponent<Renderer>().material.color = new Color(0, 1, 0, 0.5f);
                manageChildrenVisibility.ShowChild(_goal);
                VisualizeRoute(_goal);
                ClearResults();

                // Remove previous card
                _cardContainer.Clear();

                // Show card
                var card = new VisualElement();

                // Image on the left
                var image = new Image();
                image.AddToClassList("card-image");
                card.Add(image);

                var cardContent = new VisualElement();

                var title = new Label
                {
                    text = book.titel
                };
                title.AddToClassList("card-title");
                cardContent.Add(title);

                var author = new Label
                {
                    text = book.verfasser
                };
                author.AddToClassList("card-author");
                cardContent.Add(author);

                card.Add(cardContent);

                card.AddToClassList("card");
                _cardContainer.Add(card);
            }
            else
            {
                Debug.LogWarning("Shelf not found for the selected book.");
            }
        }


        void VisualizeRoute(Transform goal)
        {
            agent.destination = goal.position;
        }
    }
}
