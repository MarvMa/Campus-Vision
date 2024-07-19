using UnityEngine;
using UnityEngine.UIElements;

namespace Resources.Scripts
{
    public class MinimapIntegration : MonoBehaviour
    {
        public UIDocument uiDocument; // Referenz zu Ihrem UI-Dokument
        public RenderTexture minimapRenderTexture; // Referenz zu Ihrem Render Texture

        void Start()
        {
            // Referenz auf das UI-Dokument abrufen
            var rootVisualElement = uiDocument.rootVisualElement;

            // Das VisualElement finden, das als Platzhalter für die Minikarte dient
            var minimapContainer = rootVisualElement.Q<VisualElement>("MiniMap");

            // Ein neues VisualElement erstellen, das das RawImage enthält
            var minimapElement = new IMGUIContainer(() =>
            {
                // Zentrale Position berechnen
                float x = (minimapContainer.contentRect.width - minimapContainer.contentRect.width) / 2;
                float y = (minimapContainer.contentRect.height - minimapContainer.contentRect.height) / 2;

                GUI.DrawTexture(new Rect(x, y, minimapContainer.contentRect.width, minimapContainer.contentRect.height), minimapRenderTexture);
            });

            // Minikarte zum Container hinzufügen
            minimapContainer.Add(minimapElement);
        }
    }
}
