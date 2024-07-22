using UnityEngine;
using UnityEngine.AI;

namespace Resources.Scripts
{
    public class MoveTo : MonoBehaviour
    {
        public Transform goal;

        void Start()
        {
            NavMeshAgent agent = GetComponent<NavMeshAgent>();
            agent.destination = goal.position;
        }
    }
}
// ist jetzt in SearchManager drin 