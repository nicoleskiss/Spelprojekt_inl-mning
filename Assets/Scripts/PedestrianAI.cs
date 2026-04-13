using UnityEngine;
using UnityEngine.AI;

public class PedestrianAI : MonoBehaviour
{
    public Transform[] waypoints;
    private int current = 0;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GoToNext();
    }

    void Update()
    {
        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            GoToNext();
        }
    }

    void GoToNext()
    {
        if (waypoints.Length == 0) return;

        agent.destination = waypoints[current].position;
        current = (current + 1) % waypoints.Length;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PlayerCar"))
        {
            Debug.Log("NPC påkörd!");
            // Här triggar du polis senare
        }
    }
}
