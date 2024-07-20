using UnityEngine;
using UnityEngine.XR.ARSubsystems;


namespace Resources.Scripts
{
    public class VisualizeBookInformations : DefaultObserverEventHandler
    {
        JsonReader.Book _book;
        public string isbn;

        protected override void Start()
        {
            base.Start();
        }

        protected override void OnTrackingFound()
        {
            base.OnTrackingFound();
            DisplayBookInformations();
        }

        protected override void OnTrackingLost()
        {
            base.OnTrackingLost();
        }

        void DisplayBookInformations()
        {
            Debug.Log("Target found: ");
            _book = JsonReader.GetBookByISBN(isbn);
            if (_book != null)
            {
                Debug.Log($"Displaying information for book: {_book.titel} by {_book.verfasser}");
                // Implement your logic to display book information here
            }
        }
    }
}
