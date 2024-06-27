using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Resources.Scripts
{
    public class PathVisualizer : MonoBehaviour
    {
        //to hold the line Renderer
        public LineRenderer line;
        //to hold the transform of the target
        public Transform target;
        //to hold the agent of this gameObject
        public NavMeshAgent agent;

        void Start()
        {
            line = GetComponent<LineRenderer>(); //get the line renderer
            agent = GetComponent<NavMeshAgent>(); //get the agent
            GetPath();
        }

        IEnumerator GetPath()
        {
            line.SetPosition(0, transform.position); //set the line's origin

            agent.SetDestination(target.position); //create the path
            yield return new WaitForEndOfFrame();
            //wait for the path to generate

            DrawPath(agent.path);

            agent.isStopped = true; //add this if you don't want to move the agent
        }

        void DrawPath(NavMeshPath path)
        {
            if (path.corners.Length < 2) //if the path has 1 or no corners, there is no need
                return;

            line.positionCount = path.corners.Length; //set the array of positions to the amount of corners

            for (var i = 1; i < path.corners.Length; i++)
            {
                line.SetPosition(i, path.corners[i]); //go through each corner and set that to the line renderer's position
            }
        }
    }
}
