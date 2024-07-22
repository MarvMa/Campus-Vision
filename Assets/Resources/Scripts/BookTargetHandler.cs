using UnityEngine;
using Vuforia;

public class ImageTargetHandler : MonoBehaviour
{
    private ObserverBehaviour mObserverBehaviour;
    private Renderer objectRenderer;

    void Start()
    {
        mObserverBehaviour = GetComponent<ObserverBehaviour>();
        if (mObserverBehaviour)
        {
            mObserverBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }

        // Nehmen wir an, dass das zu verändernde Objekt ein Kind des Image Targets ist
        objectRenderer = GetComponentInChildren<Renderer>();
    }

    private void OnDestroy()
    {
        if (mObserverBehaviour)
        {
            mObserverBehaviour.OnTargetStatusChanged -= OnTargetStatusChanged;
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus targetStatus)
    {
        var status = targetStatus.Status;
        if (status == Status.TRACKED || status == Status.EXTENDED_TRACKED || status == Status.LIMITED)
        {
            OnTrackingFound();
        }
        else
        {
            OnTrackingLost();
        }
    }

    private void OnTrackingFound()
    {
        // Aktionen ausführen, wenn das Bild erkannt wird
        Debug.Log("Image Target erkannt: " + mObserverBehaviour.TargetName);

        // Das Objekt grün aufleuchten lassen
        if (objectRenderer != null)
        {
            objectRenderer.material.color = Color.green;
        }
    }

    private void OnTrackingLost()
    {
        // Aktionen ausführen, wenn das Bild nicht mehr erkannt wird
        Debug.Log("Image Target verloren: " + mObserverBehaviour.TargetName);

        // Das Objekt wieder in die ursprüngliche Farbe ändern (hier weiß)
        if (objectRenderer != null)
        {
            objectRenderer.material.color = Color.white;
        }
    }
}
