using UnityEngine;

namespace Resources.Scripts
{
    public class TestScript : MonoBehaviour
    {
        public GameObject planeToDuplicate; // Das Child-GameObject, das dupliziert werden soll
        public int numberOfDuplicates = 30; // Das Child-GameObject, das dupliziert werden soll

        // Start is called before the first frame update
        void Start()
        {
            if (planeToDuplicate != null)
            {

                for (int i = 1; i <= numberOfDuplicates; i++)
                {
                    // Dupliziere das Child-GameObject
                    GameObject newChild = Instantiate(planeToDuplicate, transform);

                    // Setze die Position des neuen Child-GameObjects
                    Vector3 newPosition = planeToDuplicate.transform.localPosition;
                    newPosition.z += i * (planeToDuplicate.transform.localScale.z + 1.0f);
                    newChild.transform.localPosition = newPosition;

                    // Optional: Duplikate benennen
                    newChild.name = planeToDuplicate.name + "_" + (i + 1);
                }
            }
        }
    }
}
